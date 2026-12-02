using System;
using System.ComponentModel;

namespace ComputerRepairShop.Entities.Enums
{
    [Flags]
    public enum PartCategory
    {
        [Description("Не указано")]
        None = 0,
        [Description("Процессор")]
        CPU = 1,
        [Description("Оперативная память")]
        RAM = 2,
        [Description("Накопитель")]
        Storage = 4,
        [Description("Питание")]
        Power = 8,
        [Description("Периферия")]
        Peripherals = 16
    }
}