namespace RepairCostApp.Forms
{
    partial class FormReportPdf
    {
        private System.ComponentModel.IContainer components = null;
        private Label LabelDate;
        private DateTimePicker DateTimePickerDate;
        private Button ButtonSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.LabelDate = new Label();
            this.DateTimePickerDate = new DateTimePicker();
            this.ButtonSave = new Button();
            this.SuspendLayout();

            this.LabelDate.AutoSize = true;
            this.LabelDate.Location = new Point(30, 20);
            this.LabelDate.Text = "Дата:";

            this.DateTimePickerDate.Location = new Point(30, 40);
            this.DateTimePickerDate.Size = new Size(200, 27);

            this.ButtonSave.Location = new Point(30, 90);
            this.ButtonSave.Size = new Size(150, 40);
            this.ButtonSave.Text = "Сформировать";
            this.ButtonSave.Click += new EventHandler(this.ButtonSave_Click);

            this.ClientSize = new Size(350, 180);
            this.Controls.Add(this.ButtonSave);
            this.Controls.Add(this.DateTimePickerDate);
            this.Controls.Add(this.LabelDate);
            this.Name = "FormReportPdf";
            this.Text = "Отчет: Диаграмма работ (PDF)";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}