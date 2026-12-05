namespace RepairCostApp.Forms
{
    partial class FormReportExcel
    {
        private System.ComponentModel.IContainer components = null;
        private Label LabelRoom;
        private ComboBox ComboBoxRooms;
        private Label LabelFrom;
        private DateTimePicker DateTimePickerFrom;
        private Label LabelTo;
        private DateTimePicker DateTimePickerTo;
        private Button ButtonSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.LabelRoom = new Label();
            this.ComboBoxRooms = new ComboBox();
            this.LabelFrom = new Label();
            this.DateTimePickerFrom = new DateTimePicker();
            this.LabelTo = new Label();
            this.DateTimePickerTo = new DateTimePicker();
            this.ButtonSave = new Button();
            this.SuspendLayout();

            this.LabelRoom.AutoSize = true;
            this.LabelRoom.Location = new Point(30, 20);
            this.LabelRoom.Text = "Помещение:";

            this.ComboBoxRooms.DropDownStyle = ComboBoxStyle.DropDownList;
            this.ComboBoxRooms.Location = new Point(30, 40);
            this.ComboBoxRooms.Size = new Size(300, 28);

            this.LabelFrom.AutoSize = true;
            this.LabelFrom.Location = new Point(30, 80);
            this.LabelFrom.Text = "С:";

            this.DateTimePickerFrom.Location = new Point(30, 100);
            this.DateTimePickerFrom.Size = new Size(150, 27);

            this.LabelTo.AutoSize = true;
            this.LabelTo.Location = new Point(200, 80);
            this.LabelTo.Text = "По:";

            this.DateTimePickerTo.Location = new Point(200, 100);
            this.DateTimePickerTo.Size = new Size(150, 27);

            this.ButtonSave.Location = new Point(30, 160);
            this.ButtonSave.Size = new Size(150, 40);
            this.ButtonSave.Text = "Сформировать";
            this.ButtonSave.Click += new EventHandler(this.ButtonSave_Click);

            this.ClientSize = new Size(400, 250);
            this.Controls.Add(this.ButtonSave);
            this.Controls.Add(this.DateTimePickerTo);
            this.Controls.Add(this.LabelTo);
            this.Controls.Add(this.DateTimePickerFrom);
            this.Controls.Add(this.LabelFrom);
            this.Controls.Add(this.ComboBoxRooms);
            this.Controls.Add(this.LabelRoom);
            this.Name = "FormReportExcel";
            this.Text = "Отчет: Операции (Excel)";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}