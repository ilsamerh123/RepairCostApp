using Microsoft.Extensions.Logging;
using RepairCostApp.Reports.Builders;
using RepairCostApp.Repositories;
using Unity;

namespace RepairCostApp.Forms
{
    public partial class FormReportWord : Form
    {
        private readonly ILogger<FormReportWord> _logger;
        private readonly IUnityContainer _container;
        private readonly IRoomRepository _roomRepo;
        private readonly IContractorRepository _contractorRepo;
        private readonly ICostArticleRepository _costArticleRepo;

        public FormReportWord(
            ILogger<FormReportWord> logger,
            IUnityContainer container,
            IRoomRepository roomRepo,
            IContractorRepository contractorRepo,
            ICostArticleRepository costArticleRepo)
        {
            InitializeComponent();
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _container = container ?? throw new ArgumentNullException(nameof(container));
            _roomRepo = roomRepo ?? throw new ArgumentNullException(nameof(roomRepo));
            _contractorRepo = contractorRepo ?? throw new ArgumentNullException(nameof(contractorRepo));
            _costArticleRepo = costArticleRepo ?? throw new ArgumentNullException(nameof(costArticleRepo));
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            if (!CheckBoxRooms.Checked && !CheckBoxContractors.Checked && !CheckBoxCostArticles.Checked)
            {
                MessageBox.Show("Выберите хотя бы один справочник.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Word документ (*.docx)|*.docx",
                FileName = "Справочники.docx"
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                _logger.LogInformation("Формирование Word-отчета. Помещения: {R}, Подрядчики: {C}, Статьи: {A}",
                    CheckBoxRooms.Checked, CheckBoxContractors.Checked, CheckBoxCostArticles.Checked);

                using var builder = _container.Resolve<WordBuilder>();

                builder.AddTitle("Выгрузка справочников");
                builder.AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
                builder.AddText("");

                if (CheckBoxRooms.Checked)
                {
                    var rooms = _roomRepo.ReadRooms().ToList();
                    builder.AddTitle("Помещения");
                    builder.AddTable(
                        new[] { "ID", "Адрес", "Площадь", "Тип" },
                        rooms.Select(r => new[] { r.Id.ToString(), r.Address, r.Area.ToString("F2"), r.Type.ToString() })
                    );
                }

                if (CheckBoxContractors.Checked)
                {
                    var contractors = _contractorRepo.ReadContractors().ToList();
                    builder.AddTitle("Подрядчики");
                    builder.AddTable(
                        new[] { "ID", "Название", "ИНН", "Телефон" },
                        contractors.Select(c => new[] { c.Id.ToString(), c.Name, c.INN, c.Phone })
                    );
                }

                if (CheckBoxCostArticles.Checked)
                {
                    var articles = _costArticleRepo.ReadCostArticles().ToList();
                    builder.AddTitle("Статьи затрат");
                    builder.AddTable(
                        new[] { "ID", "Название", "Ед. изм." },
                        articles.Select(a => new[] { a.Id.ToString(), a.Name, a.Unit })
                    );
                }

                var bytes = builder.Build();
                File.WriteAllBytes(dialog.FileName, bytes);

                _logger.LogInformation("Word-отчет сохранен в {File}", dialog.FileName);
                MessageBox.Show("Отчет успешно сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании Word-отчета");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}