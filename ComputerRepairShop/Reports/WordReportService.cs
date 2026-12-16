using ComputerRepairShop.Builders;
using ComputerRepairShop.Data;
using ComputerRepairShop.Extensions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ComputerRepairShop.Reports
{
    public class WordReportService : IWordReportService
    {
        private readonly DataContext _context;
        private readonly ILogger<WordReportService> _logger;

        public WordReportService(DataContext context, ILogger<WordReportService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void GenerateReport(string filePath, List<string> selectedEntities)
        {
            var entitiesLog = selectedEntities != null && selectedEntities.Any()
                ? string.Join(", ", selectedEntities)
                : "(не выбрано)";

            _logger.LogInformation(
                "Формирование Word отчета. Сущности: {Entities}, Путь: {Path}",
                entitiesLog, filePath);

            try
            {
                var builder = new WordBuilder();
                builder.AddTitle("Справочники сервисного центра");

                if (selectedEntities == null || !selectedEntities.Any())
                {
                    builder.AddText("Сущности для выгрузки не выбраны.");
                    builder.Save(filePath);

                    _logger.LogInformation(
                        "Word отчет сформирован (пустой). Сущности: {Entities}, Путь: {Path}",
                        entitiesLog, filePath);
                    return;
                }

                if (selectedEntities.Contains("Client"))
                {

                    var clients = _context.Clients
                        .Where(c => !string.IsNullOrEmpty(c.Phone))
                        .Select(c => new { c.Id, c.FirstName, c.LastName, c.Phone })
                        .ToList();

                    if (clients.Any())
                    {
                        builder.AddTitle("Клиенты");
                        builder.AddTable(clients,
                            new[] { "ID", "Имя", "Фамилия", "Телефон" },
                            c => new object[] { c.Id, c.FirstName, c.LastName, c.Phone },
                            new[] { 100, 200, 200, 200 });
                    }
                }

                if (selectedEntities.Contains("Device"))
                {
                    var devices = _context.Devices
                        .Where(d => !string.IsNullOrEmpty(d.SerialNumber))
                        .Select(d => new { d.Id, d.DeviceType, d.Model, d.SerialNumber })
                        .ToList();

                    if (devices.Any())
                    {
                        builder.AddTitle("Устройства");
                        builder.AddTable(devices,
                            new[] { "ID", "Тип", "Модель", "Серийный номер" },
                            d => new object[] { d.Id, d.DeviceType.GetDescription(), d.Model, d.SerialNumber },
                            new[] { 100, 200, 200, 200 });
                    }
                }

                if (selectedEntities.Contains("Employee"))
                {
                    var employees = _context.Employees
                        .Where(e => !string.IsNullOrEmpty(e.LastName))
                        .Select(e => new { e.Id, e.FirstName, e.LastName, e.EmployeePost })
                        .ToList();

                    if (employees.Any())
                    {
                        builder.AddTitle("Сотрудники");
                        builder.AddTable(employees,
                            new[] { "ID", "Имя", "Фамилия", "Должность" },
                            e => new object[] { e.Id, e.FirstName, e.LastName, e.EmployeePost.GetDescription() },
                            new[] { 100, 200, 200, 200 });
                    }
                }

                builder.Save(filePath);

                _logger.LogInformation(
                    "Word отчет успешно сформирован: {Path}. Сущности: {Entities}",
                    filePath, entitiesLog);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Ошибка формирования Word отчета. Сущности: {Entities}, Путь: {Path}",
                    entitiesLog, filePath);
                throw;
            }
        }
    }
}