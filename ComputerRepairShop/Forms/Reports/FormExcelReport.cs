using ComputerRepairShop.Data;
using ComputerRepairShop.Reports;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ComputerRepairShop.Forms.Reports
{
    public partial class FormExcelReport : Form
    {
        private readonly IExcelReportService _reportService;
        private readonly DataContext _context;
        private readonly ILogger<FormExcelReport> _logger;

        public FormExcelReport(
            IExcelReportService reportService,
            DataContext context,
            ILogger<FormExcelReport> logger)
        {
            InitializeComponent();
            _reportService = reportService;
            _context = context;
            _logger = logger;

            dtpStart.Value = DateTime.Today.AddMonths(-1);
            dtpEnd.Value = DateTime.Today;

            LoadEmployees();
        }

        private void LoadEmployees()
        {
        
            cmbEmployee.Items.Clear();
            cmbEmployee.Items.Add(new EmployeeItem(0, "Все работники"));

            var employees = _context.Employees
                .OrderBy(e => e.LastName)
                .ThenBy(e => e.FirstName)
                .Select(e => new EmployeeItem(e.Id, $"{e.LastName} {e.FirstName}".Trim()))
                .ToList();

            foreach (var e in employees)
                cmbEmployee.Items.Add(e);

            cmbEmployee.SelectedIndex = 0;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (dtpStart.Value.Date > dtpEnd.Value.Date)
            {
                MessageBox.Show("Дата начала не может быть позже даты окончания.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                FileName = $"Отчет_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
            
                if (_reportService is ExcelReportService concrete)
                {
                    var item = cmbEmployee.SelectedItem as EmployeeItem;
                    concrete.SelectedEmployeeId = item != null && item.Id > 0 ? item.Id : (int?)null;
                }

                _reportService.GenerateReport(
                    sfd.FileName,
                    dtpStart.Value.Date,
                    dtpEnd.Value.Date);

                MessageBox.Show("Отчёт сформирован.", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании Excel отчёта");
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

   
        private sealed class EmployeeItem
        {
            public int Id { get; }
            public string Name { get; }

            public EmployeeItem(int id, string name)
            {
                Id = id;
                Name = name;
            }

            public override string ToString() => Name;
        }
    }
}