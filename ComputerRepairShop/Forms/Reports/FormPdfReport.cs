using ComputerRepairShop.Reports;
using System;
using System.Windows.Forms;

namespace ComputerRepairShop.Forms.Reports
{
    public partial class FormPdfReport : Form
    {
        private readonly IPdfReportService _reportService;

        public FormPdfReport(IPdfReportService reportService)
        {
            InitializeComponent();
            _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
            dateTimePickerDate.Value = DateTime.Now; // По умолчанию сегодня
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            var targetDate = dateTimePickerDate.Value.Date;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Документ PDF (*.pdf)|*.pdf";
                sfd.FileName = $"Диаграмма_{targetDate:dd.MM.yyyy}.pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _reportService.GenerateReport(sfd.FileName, targetDate);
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