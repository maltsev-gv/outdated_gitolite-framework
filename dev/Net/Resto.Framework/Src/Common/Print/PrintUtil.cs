namespace Resto.CashServer
{
    /// <summary>
    /// Класс-хелпер, содержащий впомогательные функции для печати
    /// </summary>
    public static class PrintUtil
    {
        public const string SEPARATOR = 
            "==========================================";
        
        public const string SEPARATOR2 = 
            "------------------------------------------";
        
        public const string PAPERCUT = 
            "-------------разрез принтера----------\n";

        public const string KITCHEN_BELL =
            "-------------кухонный звонок----------\n";
        
        public static readonly string[] ORDER_DELETION_CAUSES = 
            {"Уронил", "Долго нес", "Ошибка ввода", "Отказ гостя", "Стоп-лист"};
        
        public const int ORDER_DELETION_STD_CAUSE = 2;
    }
}