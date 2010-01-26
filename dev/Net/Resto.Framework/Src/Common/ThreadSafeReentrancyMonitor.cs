using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resto.Framework.Common
{

    public class ThreadSafeReentrancyMonitor : IDisposable
    {
        private readonly object SyncObject;
        // Fields
        private int busyCount;

        public ThreadSafeReentrancyMonitor(object syncObject)
        {
            SyncObject = syncObject;
        }

        public void Dispose()
        {
            lock (SyncObject)
            {
                busyCount--;   
            }
        }

        public void Enter()
        {
            lock (SyncObject)
            {
                busyCount++;
            }
        }

        public bool IsBusy
        {
            get
            {
                lock (SyncObject)
                {
                    return (busyCount > 0);
                }
            }
        }
    }
}
