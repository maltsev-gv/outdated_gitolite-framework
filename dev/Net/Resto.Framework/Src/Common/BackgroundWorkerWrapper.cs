using System.ComponentModel;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Обертка над BackroundWorker, реализующая интерфейс IWorkerState
    /// В частности, используется для отвязывания различных экспортов от BackgroundWorker, 
    /// т.к. код экспорта может использоваться в окружении, имеющем собственные служебные 
    /// потоки и не нуждающемся во внешних BackgroundWorker'ах
    /// </summary>
    public sealed class BackgroundWorkerWrapper : IWorkerState
    {
        private readonly BackgroundWorker worker;

        public BackgroundWorkerWrapper(BackgroundWorker worker)
        {
            if (worker == null)
                throw new RestoException("BackgroundWorker must be specified.");

            this.worker = worker;
        }

        #region IWorkerState Members

        /// <summary>
        /// Запрошена отмена операции
        /// </summary>
        public bool CancellationPending
        {
            get { return worker.CancellationPending; }
        }

        #endregion
    }
}