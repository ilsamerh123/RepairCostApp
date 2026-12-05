using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using Microsoft.Extensions.Logging;
using System.Drawing.Imaging;

namespace RepairCostApp.Reports.Builders
{
    public class PdfBuilder : IDisposable
    {
        private readonly ILogger<PdfBuilder> _logger;
        private readonly Document _document;
        private readonly Section _section;
        private readonly List<string> _tempFiles = new();
        private bool _built;

        public PdfBuilder(ILogger<PdfBuilder> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _document = new Document();
            _document.Info.Title = "Отчет";

            var normalStyle = _document.Styles["Normal"]!;
            normalStyle.Font.Name = "Arial";
            normalStyle.Font.Size = 12;

            _section = _document.AddSection();
        }

        public PdfBuilder AddTitle(string text)
        {
            var p = _section.AddParagraph();
            p.Format.Font.Bold = true;
            p.Format.Font.Size = 16;
            p.Format.Alignment = ParagraphAlignment.Center;
            p.AddText(text ?? string.Empty);
            return this;
        }

        public PdfBuilder AddText(string text)
        {
            var p = _section.AddParagraph();
            p.Format.Font.Size = 12;
            p.AddText(text ?? string.Empty);
            return this;
        }

        public PdfBuilder AddPieChart(IDictionary<string, double> values)
        {
            if (values == null || values.Count == 0)
                throw new ArgumentException("Нет данных для диаграммы", nameof(values));

            var total = values.Values.Sum();
            if (total <= 0)
                throw new InvalidOperationException("Сумма значений должна быть > 0.");

            _logger.LogInformation("PdfBuilder: диаграмма, категорий {Count}, сумма {Total}", values.Count, total);

            using var bitmap = new System.Drawing.Bitmap(500, 320);
            using (var g = System.Drawing.Graphics.FromImage(bitmap))
            {
                g.Clear(System.Drawing.Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                var colors = new[]
                {
                    System.Drawing.Color.Crimson, System.Drawing.Color.RoyalBlue,
                    System.Drawing.Color.ForestGreen, System.Drawing.Color.Orange,
                    System.Drawing.Color.Purple, System.Drawing.Color.Brown,
                    System.Drawing.Color.Teal, System.Drawing.Color.Gold
                };

                var rect = new System.Drawing.Rectangle(20, 20, 260, 260);
                double startAngle = 0;
                int i = 0;

                using var font = new System.Drawing.Font("Arial", 10);

                foreach (var pair in values)
                {
                    float sweep = (float)(pair.Value / total * 360.0);
                    using var brush = new System.Drawing.SolidBrush(colors[i % colors.Length]);
                    g.FillPie(brush, rect, (float)startAngle, sweep);

                    using var legendBrush = new System.Drawing.SolidBrush(colors[i % colors.Length]);
                    g.FillRectangle(legendBrush, 300, 40 + i * 25, 15, 15);
                    double percent = pair.Value / total * 100.0;
                    g.DrawString($"{pair.Key}: {percent:F1}%", font, System.Drawing.Brushes.Black, 320, 40 + i * 25);

                    startAngle += sweep;
                    i++;
                }

                using var pen = new System.Drawing.Pen(System.Drawing.Color.Black, 1);
                g.DrawEllipse(pen, rect);
            }

            var tempPath = Path.Combine(Path.GetTempPath(), $"pie_{Guid.NewGuid():N}.png");
            bitmap.Save(tempPath, ImageFormat.Png);
            _tempFiles.Add(tempPath);

            var image = _section.AddImage(tempPath);
            image.Width = Unit.FromPoint(450);
            image.Height = Unit.FromPoint(290);
            image.LockAspectRatio = true;

            return this;
        }

        public byte[] Build()
        {
            if (_built)
                throw new InvalidOperationException("Документ уже сформирован.");

            _built = true;
            var renderer = new PdfDocumentRenderer();
            renderer.Document = _document;
            renderer.RenderDocument();

            using var ms = new MemoryStream();
            renderer.PdfDocument.Save(ms, false);
            var result = ms.ToArray();

            _logger.LogInformation("PDF-документ сформирован, размер {Size} байт", result.Length);
            return result;
        }

        public void Dispose()
        {
            foreach (var path in _tempFiles)
            {
                try { if (File.Exists(path)) File.Delete(path); }
                catch {}
            }
        }
    }
}