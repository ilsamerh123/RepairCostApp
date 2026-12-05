using Microsoft.Extensions.Logging;
using RepairCostApp.Reports.Builders;
using RepairCostApp.Repositories;
using Unity;

namespace RepairCostApp.Forms
{
    public partial class FormReportPdf : Form
    {
        private readonly ILogger<FormReportPdf> _logger;
        private readonly IUnityContainer _container;
        private readonly IRepairWorkRepository _workRepo;

        public FormReportPdf(
            ILogger<FormReportPdf> logger,
            IUnityContainer container,
            IRepairWorkRepository workRepo)
        {
            InitializeComponent();
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _container = container ?? throw new ArgumentNullException(nameof(container));
            _workRepo = workRepo ?? throw new ArgumentNullException(nameof(workRepo));
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            var dateStart = DateTimePickerDate.Value.Date.ToUniversalTime();
            var dateEnd = DateTimePickerDate.Value.Date.AddDays(1).AddTicks(-1).ToUniversalTime();

            using var dialog = new SaveFileDialog
            {
                Filter = "PDF документ (*.pdf)|*.pdf",
                FileName = $"Диаграмма_{DateTimePickerDate.Value:dd_MM_yyyy}.pdf"
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                _logger.LogInformation("Формирование PDF-отчета за {Date}", DateTimePickerDate.Value.Date);

                var works = _workRepo.ReadRepairWorks(dateStart, dateEnd).ToList();

                if (!works.Any())
                {
                    MessageBox.Show("За выбранную дату нет ремонтных работ.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var chartData = works
                    .GroupBy(w => w.Category)
                    .ToDictionary(
                        g => g.Key.ToString(),
                        g => g.Sum(w => w.Quantity * (double)w.Price)
                    );

                using var builder = _container.Resolve<PdfBuilder>();

                builder.AddTitle("Распределение ремонтных работ по категориям");
                builder.AddText($"Дата: {DateTimePickerDate.Value:dd.MM.yyyy}");
                builder.AddText($"Всего работ: {works.Count}");
                builder.AddText("");

                builder.AddPieChart(chartData);

                var bytes = builder.Build();
                File.WriteAllBytes(dialog.FileName, bytes);

                _logger.LogInformation("PDF-отчет сохранен в {File}", dialog.FileName);
                MessageBox.Show("Отчет успешно сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании PDF-отчета");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}