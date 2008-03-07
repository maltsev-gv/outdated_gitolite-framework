/////////////////////////////////////////////////////////////////////////////////////////
// thrdisp.h
//
// threads dispatcher implementation. Realization tghe model threads-dispatcher-queue
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __THRDISP_H_
#define __THRDISP_H_

#include "runnablei.h"
#include "mtqueue.h"
#include "thrdpool.h"

//
// CThreadsDisp class. WARNING_MT: mt-safe only after Init()
//

template <class T, class TQueue = CMtQueue<T>, class TPool = CThreadsPool>
class CThreadsDisp : private CRunnableI
{
public:
    // constructor/destructor
    NOTW CThreadsDisp();
    NOTW ~CThreadsDisp();

    // second level initialization. WARNING: repeated initialization is not supported
    void Init(CRunnableT<T>* pTask, UINT32 nThreadsNum, 
                                            QThread::EPriority nLevel); // exception.

    // implementation
    void Execute(const T& data); // exception

    // start/stop
    NOTW void Start();
    NOTW void Stop();

    // third level initialization
    NOTW void Attach(TQueue* pQueue); // WARNING: the pointer is stored inside. Change
        // requests queue to given. Be carefull, if some requests are already in old
        // queue then they never be processed

    // TODO: add Attach(TPool* pPool);

private:
    // CRunnableI interface
    virtual NOTW bool Run(); // executed on different threads from the threads pool

private:
    // WANING: DON'T CHANGE THE ORDER OF THE MEMBERS because it's critical. The pool of
    // the threads must be destroyed before the queue, because the threads can use the
    // queue during the destruction

    TQueue m_queue; // default requests queue
    TPool m_pool; // threads pool

    TQueue* m_pQueue; // real queue, can be either default or attached
    CRunnableT<T>* m_pTask;

    DBG_CODE(bool m_bInited);
};

// constructor/destructor
template <class T, class TQueue, class TPool>
CThreadsDisp<T, TQueue, TPool>::CThreadsDisp() : m_pTask(NULL)
{
    DBG_CODE(m_bInited = false);
    m_pQueue = &m_queue; // by default we use our inner queue
}

template <class T, class TQueue, class TPool>
CThreadsDisp<T, TQueue, TPool>::~CThreadsDisp()
{
    m_pool.RemoveAll();

    m_pTask = NULL;
    m_pQueue = NULL;
}

// second level initialization
template <class T, class TQueue, class TPool>
void CThreadsDisp<T, TQueue, TPool>::Init(CRunnableT<T>* pTask,
                                          UINT32 nThreadsNum,
                                          QThread::EPriority nLevel) // exception
{
    ASSERT(!m_bInited); // repeated initialization is not supported
    ASSERT_ADDRESS(pTask, CRunnableT<T>);

    m_pTask = pTask;
    CRunnableI* pRunnable = static_cast<CRunnableI*>(this);

    m_pool.Init(pRunnable, nThreadsNum, nLevel); // exception. Threads pool
    DBG_CODE(m_bInited = true);
}

// implementation
template <class T, class TQueue, class TPool>
void CThreadsDisp<T, TQueue, TPool>::Execute(const T& data) // exception
{
    ASSERT(m_bInited); // call Init() first
    ASSERT_ADDRESS(m_pQueue, TQueue);

    m_pQueue->Put(data); // exception. Store the data to process it on another thread
    VRF_MEMORY(m_pool.Execute()); // exception. Let's process given data on another thread
}

// qeueu specific
template <class T, class TQueue, class TPool>
void CThreadsDisp<T, TQueue, TPool>::Attach(TQueue* pQueue)
{
    ASSERT_ADDRESS(pQueue, TQueue);
    ASSERT(m_pQueue->GetSize() == 0); // some requests are already in old queue, some
        // data can be lost

    m_pQueue = pQueue;
}

// CRunnableI interface
template <class T, class TQueue, class TPool>
bool CThreadsDisp<T, TQueue, TPool>::Run()
{
    ASSERT(m_pTask); // perhaps, the memory is corrupted
    ASSERT_ADDRESS(m_pQueue, TQueue);
    ASSERT_ADDRESS(m_pTask, CRunnableT<T>);

    size_t nWritten = 0;
    bool bRes = true;
TRY
{
    do
    {
        static const unsigned nOnlyOne = 1; // otherwise never tested
        T requests[nOnlyOne];

        m_pQueue->Get(requests, COUNTOF(requests), &nWritten); // exception
        ASSERT(nWritten <= COUNTOF(requests)); // buffer overflow

        for ( size_t nR = 0; nR < nWritten; nR++ )
            VRF_MEMORY(m_pTask->Run(requests[nR])); // exception

    }
    while ( nWritten != 0 );
}
CATCH_ALL(e)
{
    TRACE0("Execution of the request failed\r\n");
    bRes = false;
}
END_CATCH_ALL

    return bRes;
}

// start/stop
template <class T, class TQueue, class TPool>
void CThreadsDisp<T, TQueue, TPool>::Start()
{
    ASSERT(m_bInited); // call Init() first
    m_pool.Start(); // start all threads in pool, nothing happens if stop was not called
        // before
}

template <class T, class TQueue, class TPool>
void CThreadsDisp<T, TQueue, TPool>::Stop()
{
    ASSERT(m_bInited);
    m_pool.Stop(); // stop all threads in pool, nothing happens if the threads are already
        // stopped
}

#endif // __THRDISP_H_

