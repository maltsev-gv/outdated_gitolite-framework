
namespace Resto.Framework.Common.DataTerminal
{
    #region DataTerminalBase

    /// <summary>
    /// Базовый класс драйвера под ТСД.
    /// Используется в качестве родителя, для реализации прослойки между конкретным 
    /// программным обеспечением ТСД и iiko.
    /// (Один и тот же ТСД, может сканировать используя программы от разных производителей)
    /// </summary>
    public class DataTerminalDriverBase : IDataTerminalDriver
    {
        #region Data members

        private string name;
        private string outputPath;
        private string inputPath;
        private bool isActive;

        #endregion Data members

        #region Constructor

        public DataTerminalDriverBase()
        {            
        }

        public DataTerminalDriverBase(string name)
        {
            this.name = name;
        }

        #endregion Constructor

        #region IDataTerminalDriver Members

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        /// <summary>
        /// Путь для выгрузки csv файлов из iiko.
        /// </summary>
        public string OutputPath
        {
            get
            {
                return outputPath;
            }
            set
            {
                outputPath = value;
            }
        }

        /// <summary>
        /// Путь для загрузки csv файлов в iiko.
        /// </summary>
        public string InputPath
        {
            get
            {
                return inputPath;
            }
            set
            {
                inputPath = value;
            }
        }

        /// <summary>
        /// true - если ТСД в рабочем режиме.
        /// </summary>
        public bool IsActive
        {
            get
            {
                return isActive;
            }
            set
            {
                isActive = value;
            }
        }

        public void Update(IDataTerminalDriver newTerminal)
        {
            isActive = newTerminal.IsActive;
            outputPath = newTerminal.OutputPath;
            inputPath = newTerminal.InputPath;
        }

        #endregion IDataTerminalDriver

        #region Virtual methods

        /// <summary>
        /// Выгружает данные на терминал/устройство.
        /// </summary>
        public virtual void UploadToDevice()
        {            
        }

        /// <summary>
        /// Загружает ланные с терминала.
        /// </summary>
        public virtual void DownloadFromDevice()
        {
        }

        #endregion Virtual methods

        #region Overriden members

        public override string ToString()
        {
            return Name;
        }

        #endregion Overriden members
    }
    #endregion DataTerminalBase
}
