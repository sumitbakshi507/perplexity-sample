using System.Text;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using UglyToad.PdfPig;

namespace ChatPromptApi.Services;

public class DocumentParserService : IDocumentParserService
{
    private readonly ILogger<DocumentParserService> _logger;
    private static readonly string[] SupportedExtensions = { ".pdf", ".doc", ".docx", ".xls", ".xlsx" };

    public DocumentParserService(ILogger<DocumentParserService> logger)
    {
        _logger = logger;
    }

    public bool IsSupportedFileType(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return SupportedExtensions.Contains(extension);
    }

    public async Task<string> ExtractTextAsync(Stream fileStream, string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        try
        {
            return extension switch
            {
                ".pdf" => await ExtractFromPdfAsync(fileStream),
                ".docx" => await ExtractFromDocxAsync(fileStream),
                ".xlsx" => await ExtractFromXlsxAsync(fileStream),
                ".doc" => throw new NotSupportedException("Legacy .doc format is not supported. Please convert to .docx"),
                ".xls" => throw new NotSupportedException("Legacy .xls format is not supported. Please convert to .xlsx"),
                _ => throw new NotSupportedException($"File type {extension} is not supported")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error extracting text from file: {FileName}", fileName);
            throw;
        }
    }

    private async Task<string> ExtractFromPdfAsync(Stream fileStream)
    {
        using var document = PdfDocument.Open(fileStream);
        var text = new StringBuilder();

        foreach (var page in document.GetPages())
        {
            text.AppendLine(page.Text);
        }

        return await Task.FromResult(text.ToString());
    }

    private async Task<string> ExtractFromDocxAsync(Stream fileStream)
    {
        using var document = WordprocessingDocument.Open(fileStream, false);
        var body = document.MainDocumentPart?.Document.Body;
        
        if (body == null)
            return string.Empty;

        var text = new StringBuilder();
        foreach (var paragraph in body.Descendants<Paragraph>())
        {
            text.AppendLine(paragraph.InnerText);
        }

        return await Task.FromResult(text.ToString());
    }

    private async Task<string> ExtractFromXlsxAsync(Stream fileStream)
    {
        using var document = SpreadsheetDocument.Open(fileStream, false);
        var workbookPart = document.WorkbookPart;
        
        if (workbookPart == null)
            return string.Empty;

        var text = new StringBuilder();
        var sheets = workbookPart.Workbook.Descendants<Sheet>();

        foreach (var sheet in sheets)
        {
            var worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id!);
            var sheetData = worksheetPart.Worksheet.Elements<SheetData>().First();

            text.AppendLine($"--- Sheet: {sheet.Name} ---");

            foreach (var row in sheetData.Elements<Row>())
            {
                var rowText = new List<string>();
                foreach (var cell in row.Elements<Cell>())
                {
                    var cellValue = GetCellValue(cell, workbookPart);
                    if (!string.IsNullOrWhiteSpace(cellValue))
                    {
                        rowText.Add(cellValue);
                    }
                }
                if (rowText.Any())
                {
                    text.AppendLine(string.Join("\t", rowText));
                }
            }
            text.AppendLine();
        }

        return await Task.FromResult(text.ToString());
    }

    private string GetCellValue(Cell cell, WorkbookPart workbookPart)
    {
        if (cell.CellValue == null)
            return string.Empty;

        var value = cell.CellValue.InnerText;

        if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
        {
            var stringTable = workbookPart.SharedStringTablePart?.SharedStringTable;
            if (stringTable != null)
            {
                value = stringTable.ElementAt(int.Parse(value)).InnerText;
            }
        }

        return value;
    }
}
