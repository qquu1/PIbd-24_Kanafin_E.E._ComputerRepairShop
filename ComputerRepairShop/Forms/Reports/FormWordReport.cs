using ComputerRepairShop.Reports;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ComputerRepairShop.Forms.Reports
{
    public partial class FormWordReport : Form
    {
        private readonly IWordReportService _reportService;

        public FormWordReport(IWordReportService reportService)
        {
            InitializeComponent();
            _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            var selectedEntities = new List<string>();
            if (checkBoxClients.Checked) selectedEntities.Add("Client");
            if (checkBoxDevices.Checked) selectedEntities.Add("Device");
            if (checkBoxEmployees.Checked) selectedEntities.Add("Employee");

            if (selectedEntities.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один справочник!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Документ Word (*.docx)|*.docx";
                sfd.FileName = "Справочники.docx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _reportService.GenerateReport(sfd.FileName, selectedEntities);
                        MessageBox.Show("Отчет успешно сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при формировании: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}