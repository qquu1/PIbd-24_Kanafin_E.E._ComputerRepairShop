using System.ComponentModel;

namespace ComputerRepairShop.Entities.Enums
{
    public enum DeviceType
    {
        [Description("Не указано")]
        None = 0,
        [Description("Ноутбук")]
        Laptop = 1,
        [Description("Компьютер")]
        Desktop = 2,
        [Description("Планшет")]
        Tablet = 3,
        [Description("Принтер")]
        Printer = 4
    }
}