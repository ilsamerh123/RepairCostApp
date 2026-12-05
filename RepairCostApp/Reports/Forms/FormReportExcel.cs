using Microsoft.Extensions.Logging;
using RepairCostApp.Reports.Builders;
using RepairCostApp.Repositories;
using Unity;

namespace RepairCostApp.Forms
{
    public partial class FormReportExcel : Form
    {
        private readonly ILogger<FormReportExcel> _logger;
        private readonly IUnityContainer _container;
        private readonly IRoomRepository _roomRepo;
        private readonly IRepairWorkRepository _workRepo;
        private readonly IEstimateRepository _estimateRepo;

        public FormReportExcel(
            ILogger<FormReportExcel> logger,
            IUnityContainer container,
            IRoomRepository roomRepo,
            IRepairWorkRepository workRepo,
            IEstimateRepository estimateRepo)
        {
            InitializeComponent();
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _container = container ?? throw new ArgumentNullException(nameof(container));
            _roomRepo = roomRepo ?? throw new ArgumentNullException(nameof(roomRepo));
            _workRepo = workRepo ?? throw new ArgumentNullException(nameof(workRepo));
            _estimateRepo = estimateRepo ?? throw new ArgumentNullException(nameof(estimateRepo));


            ComboBoxRooms.DataSource = _roomRepo.ReadRooms().ToList();
            ComboBoxRooms.DisplayMember = "Address";
            ComboBoxRooms.ValueMember = "Id";
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            if (ComboBoxRooms.SelectedValue == null)
            {
                MessageBox.Show("Выберите помещение.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int roomId = (int)ComboBoxRooms.SelectedValue;

            var displayFrom = DateTimePickerFrom.Value.Date;
            var displayTo = DateTimePickerTo.Value.Date;

            var dateFrom = displayFrom.ToUniversalTime();
            var dateTo = displayTo.AddDays(1).AddTicks(-1).ToUniversalTime();

            using var dialog = new SaveFileDialog
            {
                Filter = "Excel документ (*.xlsx)|*.xlsx",
                FileName = $"Отчет_{ComboBoxRooms.Text}.xlsx"
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                _logger.LogInformation("Формирование Excel-отчета по помещению {Id} за период {From} - {To}", roomId, displayFrom, displayTo);

                var works = _workRepo.ReadRepairWorks(dateFrom, dateTo).Where(w => w.RoomId == roomId).ToList();
                var estimates = _estimateRepo.ReadEstimates(dateFrom, dateTo).Where(est => est.RoomId == roomId).ToList();

                var rows = new List<object[]>();

                foreach (var w in works)
                {
                    rows.Add(new object[] { w.Date.ToString("dd.MM.yyyy"), "Работа", w.Category.ToString(), w.Quantity, w.Price, w.Quantity * (double)w.Price });
                }

                foreach (var est in estimates)
                {
                    rows.Add(new object[] { est.Date.ToString("dd.MM.yyyy"), "Смета", "—", "—", "—", est.TotalAmount });
                }

                double totalQty = works.Sum(w => w.Quantity);
                decimal totalSum = works.Sum(w => (decimal)w.Quantity * w.Price) + estimates.Sum(est => est.TotalAmount);

                using var builder = _container.Resolve<ExcelBuilder>();

                builder.AddTitle("Отчет по операциям");
       
                builder.AddText($"Помещение: {ComboBoxRooms.Text}");
                builder.AddText($"Период: {displayFrom:dd.MM.yyyy} - {displayTo:dd.MM.yyyy}");
                builder.AddText("");

                builder.AddTable(
                    new[] { "Дата", "Тип операции", "Категория/Примечание", "Количество", "Цена", "Сумма" },
                    rows
                );

                builder.AddTotalRow(new object[] { "ИТОГО", "", "", totalQty, "", totalSum });

                var bytes = builder.Build();
                File.WriteAllBytes(dialog.FileName, bytes);

                _logger.LogInformation("Excel-отчет сохранен в {File}", dialog.FileName);
                MessageBox.Show("Отчет успешно сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании Excel-отчета");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}