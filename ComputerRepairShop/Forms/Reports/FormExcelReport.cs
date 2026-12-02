using ComputerRepairShop.Reports;
using System;
using System.Windows.Forms;

namespace ComputerRepairShop.Forms.Reports
{
    public partial class FormExcelReport : Form
    {
        private readonly IExcelReportService _reportService;

        public FormExcelReport(IExcelReportService reportService)
        {
            InitializeComponent();
            _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));

            // По умолчанию: начало месяца - конец текущего дня
            dateTimePickerStart.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dateTimePickerEnd.Value = DateTime.Now;
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            var startDate = dateTimePickerStart.Value.Date;
            var endDate = dateTimePickerEnd.Value.Date.AddDays(1).AddSeconds(-1); // Включаем весь последний день

            if (startDate > endDate)
            {
                MessageBox.Show("Дата начала не может быть позже даты окончания!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Документ Excel (*.xlsx)|*.xlsx";
                sfd.FileName = $"Отчет_Ремонты_{startDate:dd.MM.yyyy}_{endDate:dd.MM.yyyy}.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _reportService.GenerateReport(sfd.FileName, startDate, endDate);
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