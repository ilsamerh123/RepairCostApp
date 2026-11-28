namespace RepairCostApp.Forms
{
    partial class FormReportWord
    {
        private System.ComponentModel.IContainer components = null;
        private CheckBox CheckBoxRooms;
        private CheckBox CheckBoxContractors;
        private CheckBox CheckBoxCostArticles;
        private Button ButtonSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.CheckBoxRooms = new CheckBox();
            this.CheckBoxContractors = new CheckBox();
            this.CheckBoxCostArticles = new CheckBox();
            this.ButtonSave = new Button();
            this.SuspendLayout();

            this.CheckBoxRooms.AutoSize = true;
            this.CheckBoxRooms.Location = new Point(30, 30);
            this.CheckBoxRooms.Text = "Помещения";
            this.CheckBoxRooms.Name = "CheckBoxRooms";

            this.CheckBoxContractors.AutoSize = true;
            this.CheckBoxContractors.Location = new Point(30, 60);
            this.CheckBoxContractors.Text = "Подрядчики";
            this.CheckBoxContractors.Name = "CheckBoxContractors";

            this.CheckBoxCostArticles.AutoSize = true;
            this.CheckBoxCostArticles.Location = new Point(30, 90);
            this.CheckBoxCostArticles.Text = "Статьи затрат";
            this.CheckBoxCostArticles.Name = "CheckBoxCostArticles";

            this.ButtonSave.Location = new Point(30, 150);
            this.ButtonSave.Size = new Size(150, 40);
            this.ButtonSave.Text = "Сформировать";
            this.ButtonSave.Name = "ButtonSave";
            this.ButtonSave.Click += new EventHandler(this.ButtonSave_Click);

            this.ClientSize = new Size(400, 240);
            this.Controls.Add(this.ButtonSave);
            this.Controls.Add(this.CheckBoxCostArticles);
            this.Controls.Add(this.CheckBoxContractors);
            this.Controls.Add(this.CheckBoxRooms);
            this.Name = "FormReportWord";
            this.Text = "Отчет: Справочники (Word)";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}