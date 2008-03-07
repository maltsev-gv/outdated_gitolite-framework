/////////////////////////////////////////////////////////////////////////////////////////
// thrdpool.cpp
//
// threads pool implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "thrdpool.h"
#include "mathex.h"
#include "runnablei.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// consts
//

static const UINT32 gs_nMaxHndlsNum = 64; // max handles is used by WaitForMultipleObjects

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CThreadsWaiter class
//

class CThreadsWaiter
{
public:
    // constructor/destructor
    NOTW CThreadsWaiter();
    NOTW ~CThreadsWaiter();

    // second level initialization
    void Init(CThreadT<CThreadsPool>* pThreads[], UINT32 nThreadsNum); // exception

    // implementation
    NOTW void WaitNext();
    NOTW bool AllStopped() const; // returns true if all threads are stopped

private:
    HANDLE m_aHandles[gs_nMaxThreadsNum];
    UINT32 m_nHandles;
};

// constructor/destructor
CThreadsWaiter::CThreadsWaiter() : m_nHandles(0)
{
}

CThreadsWaiter::~CThreadsWaiter()
{
    ASSERT(AllStopped()); // the waiter must stop all threads, but some threads aren't
}

// second level initialization
void CThreadsWaiter::Init(CThreadT<CThreadsPool>* pThreads[], UINT32 nThreadsNum) // exception
{
    ASSERT(nThreadsNum <= COUNTOF(m_aHandles)); // buffer overflow
    VRF_MEMORY(nThreadsNum <= COUNTOF(m_aHandles)); // exception

    for ( UINT32 nT = 0; nT < nThreadsNum; nT++ )
    {
        ASSERT_ADDRESS(pThreads[nT], CThreadT<CThreadsPool>); // somebody destoyed thread

        m_aHandles[nT] = (HANDLE)*pThreads[nT];
        ASSERT(m_aHandles[nT] != NULL); // invalid handle
    }

    m_nHandles = nThreadsNum;
}

void CThreadsWaiter::WaitNext()
{
    ASSERT(m_nHandles > 0);

    DWORD dwError = ::WaitForMultipleObjects(
        m_nHandles, // number of handles in array
        m_aHandles, // object-handle array
        FALSE,      // bWaitAll, wait option
        INFINITE    // time-out interval in milliseconds
        );

    if ( (dwError >= WAIT_OBJECT_0) && (dwError < (WAIT_OBJECT_0 + m_nHandles)) )
    {
        // copy processed handle to the end of array
        m_nHandles--;

        ASSERT(dwError >= WAIT_OBJECT_0);
        UINT32 nStopped = dwError - WAIT_OBJECT_0;

        if ( nStopped != m_nHandles )
            Swap(&m_aHandles[nStopped], &m_aHandles[m_nHandles]); // swap with the last

        else
            NULL_OP(); // the stopped thread is the last, nothing to swap
    }
    else
        NOT_TESTED1(_PAVEL_); // never tested
}

bool CThreadsWaiter::AllStopped() const
{
    return 0 == m_nHandles;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CThreadsPool class
//

// consts
/*static*/ const DWORD CThreadsPool::ms_dwTimeout = 1000;

// constructor/destructor
CThreadsPool::CThreadsPool() : m_pTask(NULL), m_nThreadsNum(0), 
                               m_hAbort(NULL), m_hLock(NULL), m_hRequest(NULL),
                               m_bIsTerminated(false)
{
    for ( UINT32 nT = 0; nT < COUNTOF(m_aThreads); nT++ )
        m_aThreads[nT] = NULL;
}

CThreadsPool::~CThreadsPool()
{
    RemoveAll();

#ifdef _DEBUG
    for ( UINT32 nT = 0; nT < COUNTOF(m_aThreads); nT++ )
        ASSERT(NULL == m_aThreads[nT]); // memory/resource leaks
#endif // _DEBUG

    ASSERT(NULL == m_hAbort);
    ASSERT(NULL == m_hLock);
    ASSERT(NULL == m_hRequest);
    ASSERT(0 == m_nThreadsNum); // all threads must be already destroyed
}

// second level initialization
void CThreadsPool::Init(CRunnableI* pTask, UINT32 nThreadsNum, 
                        QThread::EPriority nLevel) // exception
{
    ASSERT_ADDRESS(pTask, CRunnableI);

    ASSERT(nThreadsNum <= gs_nMaxHndlsNum); // OS limit for handles in WaitForMultipleObjects
    ASSERT(nThreadsNum <= gs_nMaxThreadsNum); // possible threads limit is exceeded

    VRF_NOT_SUPPORTED(nThreadsNum <= gs_nMaxHndlsNum); // exception
    VRF_NOT_SUPPORTED(nThreadsNum <= gs_nMaxThreadsNum); // exception

    RemoveAll(); // allow a repeated initialization

    ASSERT(NULL == m_hAbort); // resource leak
    ASSERT(NULL == m_hLock); // resource leak
    ASSERT(NULL == m_hRequest); // resource leak
    ASSERT(NULL == m_pTask);

    // create events
    m_hAbort = ::CreateEvent( NULL, FALSE/*reset type*/, FALSE/*initial state*/, NULL);
    VRF_RESOURCE(m_hAbort!= NULL); // exception

    m_hLock  = ::CreateEvent(NULL, TRUE/*manual reset*/, TRUE/*initial state*/, NULL);
    VRF_RESOURCE(m_hLock != NULL); // exception

    m_hRequest  = ::CreateEvent(NULL, FALSE/*reset type*/, FALSE/*initial state*/, NULL);
    VRF_RESOURCE(m_hRequest != NULL); // exception

    // initialize all threads
    ASSERT(0 == m_nThreadsNum); // we have to start allocating the thread from the beginning
    m_pTask = pTask;

    for ( UINT32 nT = 0; nT < nThreadsNum; nT++ )
    {
        // allocate a new thread
        ASSERT(NULL == m_aThreads[nT]); // memory/resource leaks
        m_aThreads[nT] = new CThreadT<CThreadsPool>(this, &CThreadsPool::_Process); // exception

        // create the thread and start him
        m_nThreadsNum++;

        VRF_RESOURCE(m_aThreads[nT]->Create(CThread::eRunning)); // exception
        VRF_RESOURCE(m_aThreads[nT]->SetPriority(nLevel)); // exception
    }

    ASSERT(m_nThreadsNum == nThreadsNum); // we have to allocated asked threads number
    ASSERT(!m_bIsTerminated); // sync error
}

// implementation
NOTW bool CThreadsPool::Execute()
{
    if ( m_bIsTerminated )
        return true; // we are being terminated, nothing to execute

    ASSERT(m_hRequest); // call Init() first
    VERIFY(::SetEvent(m_hRequest)); // event object is incorrect
    return true; // always OK, because the function can't fail if Init was called
}

void CThreadsPool::RemoveAll()
{
    m_bIsTerminated = true;

    _StopThreads();
    _RemoveEvents();

    m_pTask = NULL;
    m_bIsTerminated = false;
}

void CThreadsPool::Start()
{
    ASSERT(m_hLock); // call Init() first
    VERIFY(::SetEvent(m_hLock)); // event object is incorrect
}

void CThreadsPool::Stop()
{
    ASSERT(m_hLock); // call Init() first
    VERIFY(::ResetEvent(m_hLock)); // event object is incorrect
}

// helpers
bool CThreadsPool::_ThreadsAlive()
{
    for ( UINT32 nT = 0; nT < m_nThreadsNum; nT++ )
    {
        ASSERT_ADDRESS(m_aThreads[nT], CThreadT<CThreadsPool>); // somebody destoyed thread

        if ( !m_aThreads[nT]->IsActive() )
            return false; // we found an inactive thread
    }

    return true; // all threads are active
}

void CThreadsPool::_StopThreads()
{
    ASSERT(m_nThreadsNum <= gs_nMaxHndlsNum); // OS limit for handles in WaitForMultipleObjects
    ASSERT(m_nThreadsNum <= gs_nMaxThreadsNum); // possible threads limit is exceeded

    if ( 0 == m_nThreadsNum )
        return; // the threads have already been stopped

    Start(); // all threads should be active so that we can stop them

    ASSERT(_ThreadsAlive()); // WARNING: some thread is inactive. Probably, the waiter will
        // block us, and we will get an infinite loop. Why the thread was stopped, who did
        // it?

TRY
{
    CThreadsWaiter waiter;
    waiter.Init(m_aThreads, m_nThreadsNum); // exception. Practically impossible

    while ( !waiter.AllStopped() )
    {
        ASSERT(m_hAbort != NULL); // must be valid
        VERIFY(::SetEvent(m_hAbort)); // it seems the handle was corrupted
        waiter.WaitNext(); // wait while some thread finishes its own work
    }

    for ( UINT32 nT = 0; nT < m_nThreadsNum; nT++ )
    {
        ASSERT_ADDRESS(m_aThreads[nT], CThreadT<CThreadsPool>); // somebody destoyed thread
        ASSERT(!m_aThreads[nT]->IsActive()); // WARNING: the thread was not stopped. So it
            // seems the waiter has a bug and doesn't stop some threads

        delete m_aThreads[nT];
        m_aThreads[nT] = NULL;
    }

    m_nThreadsNum = 0;
}
END_TRY
}

void CThreadsPool::_RemoveEvents()
{
    // WARNING: ::CloseHandle() may throw an exception in debug mode, so enclose it in the
    // exception frame (see MSDN comments about CloseHandle function)

#ifdef _DEBUG
try
{
#endif
    if ( m_hAbort )
    {
        VERIFY(::CloseHandle(m_hAbort)); // may throw an exception in debug
        m_hAbort = NULL;
    }

    if ( m_hLock )
    {
        VERIFY(::CloseHandle(m_hLock)); // may throw an exception in debug
        m_hLock = NULL;
    }

    if ( m_hRequest != NULL )
    {
        VERIFY(::CloseHandle(m_hRequest)); // may throw an exception in debug
        m_hRequest = NULL;
    }
#ifdef _DEBUG
}
catch(...)
{
    ASSERT(false); // one of the handle is invalid and it is caused the exception
}
#endif
}

// threads processing
bool CThreadsPool::_Process()
{
    ASSERT(m_hAbort); // must be initialized in Init()
    ASSERT(m_hLock); // must be initialized in Init()
    ASSERT(m_hRequest); // must be initialized in Init()

    HANDLE hRequests[2];

    hRequests[0] = m_hAbort; // set abort request
    hRequests[1] = m_hRequest; // set processing request

    bool bRes = false;
TRY
{
    while ( !m_bIsTerminated )
    {
        DWORD dwRes = ::WaitForMultipleObjects( 
            COUNTOF(hRequests), // number of handles in array
            hRequests,          // object-handle array
            FALSE,              // wait option
            ms_dwTimeout        // time-out interval in milliseconds
            );

        ::WaitForSingleObject(m_hLock, INFINITE); // wait if temp

        if ( WAIT_OBJECT_0  == dwRes )
            break; // it's abort event, abort processing

        else if ( (WAIT_OBJECT_0 + 1) == dwRes )
            _ExecTask(); // exception

        else if ( WAIT_TIMEOUT == dwRes )
            NULL_OP(); // timeout, nothing to do

        else
            VRF_OS_ERROR(HRESULT_FROM_WIN32(dwRes)); // exception
    }

    _ExecTask(); // exception. Process remaining request
    bRes = true;
}
END_TRY

    return bRes;
}

void CThreadsPool::_ExecTask() // exception
{
    ASSERT(m_pTask != NULL); // the memory was corrupted or sync error
    ASSERT_ADDRESS(m_pTask, CRunnableI); // somebody deleted our task
    VRF_MEMORY(m_pTask->Run()); // exception
}

// protected accessors for derived classes
HANDLE CThreadsPool::_GetAbortEvent()
{
    ASSERT(m_hAbort);

    return m_hAbort;
}
