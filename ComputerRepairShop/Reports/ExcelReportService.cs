using ComputerRepairShop.Builders;
using ComputerRepairShop.Data;
using ComputerRepairShop.Extensions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ComputerRepairShop.Reports
{
    public class ExcelReportService : IExcelReportService
    {
        private readonly DataContext _context;
        private readonly ILogger<ExcelReportService> _logger;


        public int? SelectedEmployeeId { get; set; }

        public ExcelReportService(DataContext context, ILogger<ExcelReportService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void GenerateReport(string filePath, DateTime startDate, DateTime endDate)
        {
            var employeeLog = SelectedEmployeeId.HasValue
                ? SelectedEmployeeId.Value.ToString()
                : "все";

            _logger.LogInformation(
                "Формирование Excel отчета. Период: {Start:dd.MM.yyyy} - {End:dd.MM.yyyy}, Работник: {EmployeeId}, Путь: {Path}",
                startDate, endDate, employeeLog, filePath);

            try
            {
                var builder = new ExcelBuilder();
                builder.AddTitle($"Отчет с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}");

          
                var ordersQuery = _context.RepairOrders
                    .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate);

      
                if (SelectedEmployeeId.HasValue)
                    ordersQuery = ordersQuery.Where(o => o.EmployeeId == SelectedEmployeeId.Value);

                var orders = ordersQuery
                    .Select(o => new
                    {
                        o.Id,
                        ClientName = (o.Device.Client.FirstName + " " + o.Device.Client.LastName).Trim(),
                        DeviceModel = o.Device.Model,
                        EmployeeName = (o.Employee.FirstName + " " + o.Employee.LastName).Trim(),
                        o.OrderDate,
                        o.TotalCost
                    })
                    .OrderBy(o => o.OrderDate)
                    .ToList();

                if (!orders.Any())
                {
                    builder.AddText("За указанный период заказов не найдено.");
                    builder.Save(filePath);

                    _logger.LogInformation(
                        "Excel отчет сформирован (нет данных). Период: {Start:dd.MM.yyyy} - {End:dd.MM.yyyy}, Работник: {EmployeeId}, Путь: {Path}",
                        startDate, endDate, employeeLog, filePath);
                    return;
                }

                builder.AddTitle("Заказы на ремонт");
                builder.AddTable(orders,
                    new[] { "ID", "Клиент", "Устройство", "Работник", "Дата", "Стоимость" },
                    o => new object[]
                    {
                        o.Id,
                        o.ClientName,
                        o.DeviceModel,
                        o.EmployeeName,
                        o.OrderDate.ToString("dd.MM.yyyy"),
                        o.TotalCost
                    });

         
                var dailyTotals = orders
                    .GroupBy(o => o.OrderDate.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        Count = g.Count(),
                        Total = g.Sum(x => x.TotalCost)
                    })
                    .OrderBy(x => x.Date)
                    .ToList();

                builder.AddText("Подытоги по дням:");
                builder.AddTable(dailyTotals,
                    new[] { "Дата", "Количество", "Сумма" },
                    d => new object[] { d.Date.ToString("dd.MM.yyyy"), d.Count, d.Total });


                decimal totalCost = orders.Sum(o => o.TotalCost);
                builder.AddTotalRow("Итого:", new[] { totalCost });

                builder.Save(filePath);

                _logger.LogInformation(
                    "Excel отчет успешно сформирован: {Path}. Период: {Start:dd.MM.yyyy} - {End:dd.MM.yyyy}, Работник: {EmployeeId}, Заказов: {Count}, Сумма: {Total}",
                    filePath, startDate, endDate, employeeLog, orders.Count, totalCost);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Ошибка формирования Excel отчета. Период: {Start:dd.MM.yyyy} - {End:dd.MM.yyyy}, Работник: {EmployeeId}, Путь: {Path}",
                    startDate, endDate, employeeLog, filePath);
                throw;
            }
        }
    }
}