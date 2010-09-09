
namespace Resto.Framework.Common.DataTerminal
{
    #region IDataTerminal

    /// <summary>
    /// Интерфейс для описания ТСД (терминал сбора данных).
    /// </summary>
    public interface IDataTerminal
    {
        string Name { get; set; }
        string OutputPath { get; set; }
        string InputPath { get; set; }
        bool IsActive { get; set; }
        void Update(IDataTerminal newTerminal);
    }

    #endregion IDataTerminal
}
