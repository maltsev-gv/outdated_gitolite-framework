
namespace Resto.Framework.Common.DataTerminal
{
    #region DataTerminalBase

    public class DataTerminalBase : IDataTerminal
    {
        #region Data members

        private string name;
        private string outputPath;
        private string inputPath;
        private bool isActive;

        #endregion Data members

        #region Constructor

        public DataTerminalBase()
        {            
        }

        public DataTerminalBase(string name)
        {
            this.name = name;
        }

        #endregion Constructor

        #region Properties

        #region IDataTerminalConfig Members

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

        public void Update(IDataTerminal newTerminal)
        {
            isActive = newTerminal.IsActive;
            outputPath = newTerminal.OutputPath;
            inputPath = newTerminal.InputPath;
        }

        #endregion

        public override string ToString()
        {
            return Name;
        }

        #endregion Properties
    }
    #endregion DataTerminalBase
}
