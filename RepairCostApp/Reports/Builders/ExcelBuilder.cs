using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Extensions.Logging;
using Font = DocumentFormat.OpenXml.Spreadsheet.Font;
using Color = DocumentFormat.OpenXml.Spreadsheet.Color;

namespace RepairCostApp.Reports.Builders
{
    public class ExcelBuilder : IDisposable
    {
        private readonly ILogger<ExcelBuilder> _logger;
        private readonly MemoryStream _stream;
        private readonly SpreadsheetDocument _document;
        private readonly SheetData _sheetData;
        private bool _built;

        private const uint StyleTitle = 1;
        private const uint StyleHeader = 2;
        private const uint StyleTotal = 3;

        public ExcelBuilder(ILogger<ExcelBuilder> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _stream = new MemoryStream();

            _document = SpreadsheetDocument.Create(_stream, SpreadsheetDocumentType.Workbook);
            var workbookPart = _document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            _sheetData = new SheetData();
            worksheetPart.Worksheet = new Worksheet(_sheetData);

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            sheets.Append(new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Отчет"
            });

            AddStylesheet(workbookPart);
        }

        private static void AddStylesheet(WorkbookPart workbookPart)
        {
            var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = new Stylesheet();

            // fonts: 0 - обычный, 1 - жирный
            var fonts = new Fonts(
                new Font(new FontSize { Val = 11 }),
                new Font(new Bold(), new FontSize { Val = 11 }));
            stylesPart.Stylesheet.Append(fonts);

            // fills: 0 - none, 1 - gray125 (обязательные), 2 - серый для шапки
            var fills = new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),
                new Fill(new PatternFill(
                    new ForegroundColor { Rgb = "FFD9D9D9" },
                    new BackgroundColor { Indexed = 64 })
                { PatternType = PatternValues.Solid }));
            stylesPart.Stylesheet.Append(fills);

            var borders = new Borders(
                new Border(),
                new Border(
                    new LeftBorder(new Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new RightBorder(new Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new TopBorder(new Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new BottomBorder(new Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new DiagonalBorder()));
            stylesPart.Stylesheet.Append(borders);

            var cellStyleFormats = new CellStyleFormats(new CellFormat());
            stylesPart.Stylesheet.Append(cellStyleFormats);

            var cellFormats = new CellFormats(
                new CellFormat { FontId = 0, FillId = 0, BorderId = 0 },
                new CellFormat
                {
                    FontId = 1,
                    FillId = 0,
                    BorderId = 0,
                    Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center },
                    ApplyAlignment = true
                },
                new CellFormat
                {
                    FontId = 1,
                    FillId = 2,
                    BorderId = 1,
                    Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center },
                    ApplyFont = true,
                    ApplyFill = true,
                    ApplyBorder = true,
                    ApplyAlignment = true
                },
                new CellFormat
                {
                    FontId = 1,
                    FillId = 0,
                    BorderId = 1,
                    ApplyFont = true,
                    ApplyBorder = true
                });
            stylesPart.Stylesheet.Append(cellFormats);

            stylesPart.Stylesheet.Save();
        }

        public ExcelBuilder AddTitle(string text)
        {
            var row = new Row();
            row.AppendChild(new Cell
            {
                DataType = CellValues.String,
                CellValue = new CellValue(text ?? string.Empty),
                StyleIndex = StyleTitle
            });
            _sheetData.AppendChild(row);
            return this;
        }

        public ExcelBuilder AddText(string text)
        {
            var row = new Row();
            row.AppendChild(new Cell
            {
                DataType = CellValues.String,
                CellValue = new CellValue(text ?? string.Empty)
            });
            _sheetData.AppendChild(row);
            return this;
        }

        public ExcelBuilder AddTable(
            IEnumerable<string> headers,
            IEnumerable<IEnumerable<object?>> rows)
        {
            var headerList = headers.ToList();
            if (headerList.Count == 0)
                throw new ArgumentException("Заголовки таблицы не могут быть пустыми", nameof(headers));

            var firstHeader = headerList.First(); 
            var rowList = rows.ToList();

            var headerRow = new Row();
            headerList
                .Select(h => new Cell
                {
                    DataType = CellValues.String,
                    CellValue = new CellValue(h ?? string.Empty),
                    StyleIndex = StyleHeader
                })
                .ToList()
                .ForEach(c => headerRow.AppendChild(c));
            _sheetData.AppendChild(headerRow);

            rowList
                .Skip(0) 
                .Select((r, index) =>
                {
                    var cellList = r.ToList();
                    if (cellList.Count != headerList.Count)
                        throw new InvalidOperationException(
                            $"Строка {index + 1}: ожидалось {headerList.Count} колонок, получено {cellList.Count}.");

                    var row = new Row();
                    cellList
                        .Select(v => new Cell
                        {
                            DataType = IsNumeric(v) ? CellValues.Number : CellValues.String,
                            CellValue = new CellValue(v?.ToString() ?? string.Empty)
                        })
                        .ToList()
                        .ForEach(c => row.AppendChild(c));
                    return row;
                })
                .ToList()
                .ForEach(row => _sheetData.AppendChild(row));

            _logger.LogInformation(
                "ExcelBuilder: добавлена таблица '{Header}', строк: {Rows}",
                firstHeader, rowList.Count);

            return this;
        }

        public ExcelBuilder AddTotalRow(IEnumerable<object?> values)
        {
            var row = new Row();
            values
                .Select(v => new Cell
                {
                    DataType = IsNumeric(v) ? CellValues.Number : CellValues.String,
                    CellValue = new CellValue(v?.ToString() ?? string.Empty),
                    StyleIndex = StyleTotal
                })
                .ToList()
                .ForEach(c => row.AppendChild(c));
            _sheetData.AppendChild(row);
            return this;
        }

        private static bool IsNumeric(object? value) =>
            value is int or long or double or decimal or float;

        public byte[] Build()
        {
            if (_built)
                throw new InvalidOperationException("Документ уже сформирован.");

            _built = true;
            _document.WorkbookPart!.Workbook?.Save();
            _document.Dispose();
            var result = _stream.ToArray();
            _stream.Dispose();

            _logger.LogInformation("Excel-документ сформирован, размер {Size} байт", result.Length);
            return result;
        }

        public void Dispose()
        {
            _document?.Dispose();
            _stream?.Dispose();
        }
    }
}