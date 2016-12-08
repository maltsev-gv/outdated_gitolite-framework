namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Интерфейс для строк грида способных выполнять проверку на заполненность критическими данными
    /// </summary>
    public interface IDataRowWithEmptyCheck
    {
        bool IsEmptyRow { get; }
    }
}