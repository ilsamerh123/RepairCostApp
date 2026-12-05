using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Extensions.Logging;

namespace RepairCostApp.Reports.Builders
{
    public class WordBuilder : IDisposable
    {
        private readonly ILogger<WordBuilder> _logger;
        private readonly MemoryStream _stream;
        private readonly WordprocessingDocument _document;
        private readonly Body _body;

        public WordBuilder(ILogger<WordBuilder> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _stream = new MemoryStream();

            _document = WordprocessingDocument.Create(_stream, WordprocessingDocumentType.Document);
            var mainPart = _document.AddMainDocumentPart();
            mainPart.Document = new Document();
            _body = mainPart.Document.AppendChild(new Body());
        }

        public WordBuilder AddTitle(string text)
        {
            var paragraph = new Paragraph(
                new ParagraphProperties(
                    new Justification { Val = JustificationValues.Center }),
                new Run(
                    new RunProperties(new Bold()),
                    new Text(text ?? string.Empty)));

            _body.AppendChild(paragraph);
            return this;
        }

        public WordBuilder AddText(string text)
        {
            _body.AppendChild(new Paragraph(new Run(new Text(text ?? string.Empty))));
            return this;
        }

        public WordBuilder AddTable(
     IEnumerable<string> headers,
     IEnumerable<IEnumerable<string>> rows)
        {
            var headerList = headers.ToList();
            if (headerList.Count == 0)
                throw new ArgumentException("Заголовки таблицы не могут быть пустыми", nameof(headers));

            var firstHeader = headerList.First();
            var rowList = rows.ToList();

            var table = new Table();
            var borders = new TableBorders(
                new TopBorder { Val = BorderValues.Single },
                new BottomBorder { Val = BorderValues.Single },
                new LeftBorder { Val = BorderValues.Single },
                new RightBorder { Val = BorderValues.Single },
                new InsideHorizontalBorder { Val = BorderValues.Single },
                new InsideVerticalBorder { Val = BorderValues.Single });

            var tableProperties = new TableProperties(
                borders,
                new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct } 
            );
            table.AppendChild(tableProperties);
            int colWidthPercent = 5000 / headerList.Count;

            var headerRow = new TableRow();
            headerList
                .Select(h =>
                {
                    var cell = new TableCell(
                        new Paragraph(
                            new Run(
                                new RunProperties(new Bold()),
                                new Text(h ?? string.Empty))));

                    // --- ШИРИНА: применяем ширину к ячейке ---
                    cell.AppendChild(new TableCellProperties(
                        new TableCellWidth { Width = colWidthPercent.ToString(), Type = TableWidthUnitValues.Pct }));

                    return cell;
                })
                .ToList()
                .ForEach(cell => headerRow.AppendChild(cell));
            table.AppendChild(headerRow);
            rowList
                .Skip(0)
                .Select(r =>
                {
                    var row = new TableRow();
                    r.Select(cellValue =>
                    {
                        var cell = new TableCell(
                            new Paragraph(new Run(new Text(cellValue ?? string.Empty))));

                        cell.AppendChild(new TableCellProperties(
                            new TableCellWidth { Width = colWidthPercent.ToString(), Type = TableWidthUnitValues.Pct }));

                        return cell;
                    })
                    .ToList()
                    .ForEach(cell => row.AppendChild(cell));
                    return row;
                })
                .ToList()
                .ForEach(row => table.AppendChild(row));

            _body.AppendChild(table);
            _body.AppendChild(new Paragraph());

            _logger.LogInformation(
                "WordBuilder: добавлена таблица с шапкой '{Header}', строк: {Rows}",
                firstHeader, rowList.Count);

            return this;
        }

        private bool _built;

        public byte[] Build()
        {
            if (_built)
                throw new InvalidOperationException("Документ уже сформирован. Создайте новый WordBuilder.");

            _built = true;
            _document.MainDocumentPart!.Document?.Save();
            _document.Dispose();
            var result = _stream.ToArray();
            _stream.Dispose();

            _logger.LogInformation("Word-документ сформирован, размер {Size} байт", result.Length);
            return result;
        }

        public void Dispose()
        {
            _document?.Dispose();
            _stream?.Dispose();
        }
    }
}