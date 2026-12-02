using ComputerRepairShop.Builders;
using ComputerRepairShop.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;

namespace ComputerRepairShop.Reports
{
    public class ExcelReportService : IExcelReportService
    {
        private readonly DataContext _context;
        private readonly ILogger<ExcelReportService> _logger;

        public ExcelReportService(DataContext context, ILogger<ExcelReportService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void GenerateReport(string filePath, DateTime startDate, DateTime endDate)
        {
            try
            {
                var builder = new ExcelBuilder();
                builder.AddTitle($"Отчет по ремонтам с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}");

                var orders = _context.RepairOrders
                    .Include(o => o.Device).ThenInclude(d => d.Client)
                    .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
                    .Select(o => new
                    {
                        o.Id,
                        ClientName = o.Device.Client.FirstName + " " + o.Device.Client.LastName,
                        DeviceModel = o.Device.Model,
                        o.OrderDate,
                        o.TotalCost
                    })
                    .OrderBy(o => o.OrderDate)
                    .ToList();

                if (!orders.Any())
                {
                    builder.AddText("За указанный период заказов не найдено.");
                    builder.Save(filePath);
                    return;
                }

                builder.AddTable(orders, new[] { "ID", "Клиент", "Устройство", "Дата", "Стоимость" },
                    o => new object[] { o.Id, o.ClientName, o.DeviceModel, o.OrderDate.ToString("dd.MM.yyyy"), o.TotalCost });

                decimal totalCost = orders.Sum(o => o.TotalCost);
                builder.AddTotalRow("Итого:", new[] { totalCost });

                builder.Save(filePath);
                _logger.LogInformation("Excel отчет сформирован: {Path}", filePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка Excel отчета");
                throw;
            }
        }
    }
}