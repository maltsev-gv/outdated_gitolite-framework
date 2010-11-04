
namespace Resto.Framework.Common.DataTerminal
{
    #region IDataTerminal

    /// <summary>
    /// Интерфейс для описания ТСД (терминал сбора данных) драйвера.
    /// </summary>
    public interface IDataTerminalDriver
    {
        string Name { get; set; }
        string OutputPath { get; set; }
        string InputPath { get; set; }
        bool IsActive { get; set; }
        void Update(IDataTerminalDriver newTerminal);
    }

    #endregion IDataTerminal
}
