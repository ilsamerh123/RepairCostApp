using System;
using System.Windows.Forms;

namespace RepairCostApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip1;

        // Справочники
        private ToolStripMenuItem directoryToolStripMenuItem;
        private ToolStripMenuItem roomsToolStripMenuItem;
        private ToolStripMenuItem contractorsToolStripMenuItem;
        private ToolStripMenuItem costArticlesToolStripMenuItem; 

        // Операции
        private ToolStripMenuItem operationsToolStripMenuItem;
        private ToolStripMenuItem repairWorksToolStripMenuItem;
        private ToolStripMenuItem estimatesToolStripMenuItem; 

        // Отчеты
        private ToolStripMenuItem reportsToolStripMenuItem;
        private ToolStripMenuItem reportWordMenuItem;
        private ToolStripMenuItem reportExcelMenuItem;
        private ToolStripMenuItem reportPdfMenuItem;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            directoryToolStripMenuItem = new ToolStripMenuItem();
            roomsToolStripMenuItem = new ToolStripMenuItem();
            contractorsToolStripMenuItem = new ToolStripMenuItem();
            costArticlesToolStripMenuItem = new ToolStripMenuItem();
            operationsToolStripMenuItem = new ToolStripMenuItem();
            repairWorksToolStripMenuItem = new ToolStripMenuItem();
            estimatesToolStripMenuItem = new ToolStripMenuItem();
            reportsToolStripMenuItem = new ToolStripMenuItem();
            reportWordMenuItem = new ToolStripMenuItem();
            reportExcelMenuItem = new ToolStripMenuItem();
            reportPdfMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { directoryToolStripMenuItem, operationsToolStripMenuItem, reportsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            // 
            // directoryToolStripMenuItem
            // 
            directoryToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { roomsToolStripMenuItem, contractorsToolStripMenuItem, costArticlesToolStripMenuItem });
            directoryToolStripMenuItem.Name = "directoryToolStripMenuItem";
            directoryToolStripMenuItem.Size = new Size(117, 24);
            directoryToolStripMenuItem.Text = "Справочники";
            // 
            // roomsToolStripMenuItem
            // 
            roomsToolStripMenuItem.Name = "roomsToolStripMenuItem";
            roomsToolStripMenuItem.Size = new Size(186, 26);
            roomsToolStripMenuItem.Text = "Помещения";
            roomsToolStripMenuItem.Click += RoomsToolStripMenuItem_Click;
            // 
            // contractorsToolStripMenuItem
            // 
            contractorsToolStripMenuItem.Name = "contractorsToolStripMenuItem";
            contractorsToolStripMenuItem.Size = new Size(186, 26);
            contractorsToolStripMenuItem.Text = "Подрядчики";
            contractorsToolStripMenuItem.Click += ContractorsToolStripMenuItem_Click;
            // 
            // costArticlesToolStripMenuItem
            // 
            costArticlesToolStripMenuItem.Name = "costArticlesToolStripMenuItem";
            costArticlesToolStripMenuItem.Size = new Size(186, 26);
            costArticlesToolStripMenuItem.Text = "Статьи затрат";
            costArticlesToolStripMenuItem.Click += CostArticlesToolStripMenuItem_Click;
            // 
            // operationsToolStripMenuItem
            // 
            operationsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { repairWorksToolStripMenuItem, estimatesToolStripMenuItem });
            operationsToolStripMenuItem.Name = "operationsToolStripMenuItem";
            operationsToolStripMenuItem.Size = new Size(95, 24);
            operationsToolStripMenuItem.Text = "Операции";
            // 
            // repairWorksToolStripMenuItem
            // 
            repairWorksToolStripMenuItem.Name = "repairWorksToolStripMenuItem";
            repairWorksToolStripMenuItem.Size = new Size(227, 26);
            repairWorksToolStripMenuItem.Text = "Ремонтные работы";
            repairWorksToolStripMenuItem.Click += RepairWorksToolStripMenuItem_Click;
            // 
            // estimatesToolStripMenuItem
            // 
            estimatesToolStripMenuItem.Name = "estimatesToolStripMenuItem";
            estimatesToolStripMenuItem.Size = new Size(227, 26);
            estimatesToolStripMenuItem.Text = "Сметы";
            estimatesToolStripMenuItem.Click += EstimatesToolStripMenuItem_Click;
            // 
            // reportsToolStripMenuItem
            // 
            reportsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { reportWordMenuItem, reportExcelMenuItem, reportPdfMenuItem });
            reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            reportsToolStripMenuItem.Size = new Size(73, 24);
            reportsToolStripMenuItem.Text = "Отчеты";
            // 
            // reportWordMenuItem
            // 
            reportWordMenuItem.Name = "reportWordMenuItem";
            reportWordMenuItem.Size = new Size(227, 26);
            reportWordMenuItem.Text = "Справочники (Word)";
            reportWordMenuItem.Click += reportWordMenuItem_Click;
            // 
            // reportExcelMenuItem
            // 
            reportExcelMenuItem.Name = "reportExcelMenuItem";
            reportExcelMenuItem.Size = new Size(227, 26);
            reportExcelMenuItem.Text = "Операции (Excel)";
            reportExcelMenuItem.Click += reportExcelMenuItem_Click;
            // 
            // reportPdfMenuItem
            // 
            reportPdfMenuItem.Name = "reportPdfMenuItem";
            reportPdfMenuItem.Size = new Size(227, 26);
            reportPdfMenuItem.Text = "Диаграмма (PDF)";
            reportPdfMenuItem.Click += reportPdfMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "Учет стоимости ремонтных работ";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}