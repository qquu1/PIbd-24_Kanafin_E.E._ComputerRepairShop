using System.ComponentModel;

namespace ComputerRepairShop.Entities.Enums
{
    public enum EmployeePost
    {
        [Description("Не указано")]
        None = 0,
        [Description("Стажер")]
        Intern = 1,
        [Description("Мастер")]
        Master = 2,
        [Description("Старший мастер")]
        SeniorMaster = 3,
        [Description("Начальник")]
        Head = 4
    }
}