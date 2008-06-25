namespace Resto.Framework.UI.Common
{    
    public enum DataType
    {
        Text,       //Обычный текст
        Amount,     //Decimal, 3 знака после запятой (количество чего-либо)
        Sum,        //Decimal, 2 знака после запятой (денежная сумма)
        Integer,    //Обычное целое
        Decimal,     //Decimal без дробной части (для будущего использования)
        AmountSpecial
    }
}