/////////////////////////////////////////////////////////////////////////////////////////
// thread.cpp
//
// thread implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "thread.h"

// system
#include <process.h>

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
// thread working function
//

static unsigned WINAPI __ThreadFunc(void* pvCntx)
{
    ASSERT_ADDRESS(pvCntx, CThread);
    return ((CThread*)pvCntx)->_Run();
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CThread class
//

// constructor/destructor
CThread::CThread() : m_hThread(NULL), m_nTreadID(0)
{
}

CThread::~CThread()
{
    if ( m_hThread )
    {
        if ( IsActive() )
        {
            ASSERT(false); // WARNING: bad thread's life time logic: the thread is still
                // active. Perhaps there is an incorrect thread's life time logic. So we
                // have to terminate it to avoid blocking
            Terminate(); // the thread is still active, terminate it
        }

        else
        {
            ASSERT(!_IsAlive()); // IsActive has a bug, because thread is still alive
            _RemoveAll(); // lets free the resources
        }
    }

    ASSERT(m_hThread == NULL); // all resources must be already freed
}

// second level initialization
bool CThread::Create(CThread::EMode nState)
{
    ASSERT(m_hThread == NULL); // init can be called only once
    ASSERT(sizeof(unsigned) == sizeof(UINT32)); // UINT32 cannot be used as type of thread id

    bool bRes = true;
TRY
{
    // create thread
    unsigned nThreadState; // the initial state of the thread
    VRF_NOT_SUPPORTED(_ThreadMode2Uint(nState, &nThreadState)); // exception

    m_hThread = (HANDLE)_beginthreadex(
        NULL,           // use default security descriptor
        0,              // default stack size
        __ThreadFunc,
        this,           // param for thread function
        nThreadState,   // initial thread state (suspended or resumed)
        (unsigned*)&m_nTreadID
        );

    VRF_RESOURCE(m_hThread != NULL); // exception
}
CATCH_ALL(e)
{
    _RemoveAll(); // remove created handles to set the object state like before Create
    bRes = false;
}
END_CATCH_ALL

    return bRes;
}

// implementation
UINT32 CThread::GetID()
{
    ASSERT(m_hThread); // the thread was not created, call Create the first
    ASSERT(IsHandle(m_hThread)); // it seems the handle is invalid

    return m_nTreadID;
}

HANDLE CThread::GetHandle()
{
    return m_hThread;
}

bool CThread::IsActive()
{
    ASSERT(m_hThread); // the thread was not created, call Create the first
    ASSERT(IsHandle(m_hThread)); // it seems the handle is invalid

    DWORD dwState; // thread state
    VERIFY(::GetExitCodeThread(m_hThread, &dwState)); // can't get the thread state

    if ( STILL_ACTIVE == dwState )
        return true;

    return false; // the thread has already finished
}

// thread termination
void CThread::WaitForFinish()
{
    ASSERT(m_hThread); // the thread was not created, call Create the first
    ASSERT(IsHandle(m_hThread)); // it seems the handle is invalid

    VERIFY(::WaitForSingleObject(m_hThread, INFINITE) == WAIT_OBJECT_0);
    _RemoveAll();
}

void CThread::Terminate()
{
    ASSERT(m_hThread); // the thread was not created, call Create the first
    ASSERT(IsHandle(m_hThread)); // it seems the handle is invalid

    VERIFY(::TerminateThread(m_hThread, (DWORD)-1)); // the thread can't be terminated
    _RemoveAll();
}

// thread priority
bool CThread::GetPriority(QThread::EPriority* pLevel) const
{
    ASSERT(m_hThread); // the thread was not created, call Create the first
    ASSERT(IsHandle(m_hThread)); // it seems the handle is invalid
    ASSERT_ADDRESS(pLevel, QThread::EPriority);

    int nLevel = ::GetThreadPriority(m_hThread);

    if ( THREAD_PRIORITY_ERROR_RETURN == nLevel )
        return false; // some error occured

    return _Int2Priority(nLevel, pLevel);
}

bool CThread::SetPriority(QThread::EPriority nLevel)
{
    ASSERT(m_hThread); // the thread was not created, call Create the first
    ASSERT(IsHandle(m_hThread)); // it seems the handle is invalid

    int nPriority;
    if ( !_Priority2Int(nLevel, &nPriority) )
        return false; // unknown priority level

    BOOL bRes = ::SetThreadPriority(m_hThread, nPriority);
    return bRes ? true : false;
}

// lock/unlock functions
UINT32 CThread::Resume()
{
    ASSERT(m_hThread != NULL); // the thread was not created, call Create the first
    ASSERT(IsHandle(m_hThread)); // it seems the handle is invalid

    DWORD dwCount = ::ResumeThread(m_hThread);

    if ( -1 == dwCount )
        return UINT32_MAX; // the call of ::ResumeThread failed, return invalid value

    ASSERT(sizeof(DWORD) == sizeof(UINT32)); // never tested
    return (UINT32)dwCount;
}

UINT32 CThread::Suspend()
{
    ASSERT(m_hThread != NULL); // the thread was not created, call Create the first
    ASSERT(IsHandle(m_hThread)); // it seems the handle is invalid

    DWORD dwCount = ::SuspendThread(m_hThread);

    if ( dwCount == -1 )
        return UINT32_MAX; // the call of ::SuspendThread failed, return invalid value

    ASSERT(sizeof(DWORD) == sizeof(UINT32)); // never tested
    return (UINT32)dwCount;
}

// helper functions
bool CThread::_IsAlive()
{
    ASSERT(m_hThread);
    ASSERT(IsHandle(m_hThread)); // it seems the handle is invalid

    DWORD dw1Sec = 1000; // it's enough to know the thread has finished working

    bool bFree = (::WaitForSingleObject(m_hThread, dw1Sec) == WAIT_OBJECT_0);
    return (!bFree);
}

void CThread::_RemoveAll()
{
    // WARNING: if a handle is invalid then it can raise an exception when the application
    // is running under a debugger (see MSDN comments about CloseHandle function). Therefore
    // we use exception frame in debug mode

#ifdef _DEBUG
try
{
#endif

    if ( m_hThread != NULL )
    {
        VERIFY(::CloseHandle(m_hThread)); // may throw an exception in debug mode
        m_hThread = NULL;
    }

#ifdef _DEBUG
}
catch(...)
{
    ASSERT(false); // one of the handle is invalid and it is caused the exception
}
#endif

}

// type helpers
bool CThread::_ThreadMode2Uint(CThread::EMode nMode, unsigned* pnRes) const
{
    ASSERT_ADDRESS(pnRes, unsigned);

    if ( nMode == eSuspended )
        *pnRes = CREATE_SUSPENDED;

    else if ( nMode == eRunning )
        *pnRes = 0;

    else
    {
        ASSERT(false); // unknown thread state
        return false;
    }

    return true;
}

bool CThread::_Uint2ThreadMode(unsigned nMode, CThread::EMode* pnRes) const
{
    ASSERT_ADDRESS(pnRes, CThread::EMode);

    if ( nMode == CREATE_SUSPENDED )
        *pnRes = eSuspended;

    else if ( nMode == 0 )
        *pnRes = eRunning;

    else
    {
        ASSERT(false); // unknown thread state
        return false;
    }

    return true;
}

bool CThread::_Priority2Int(QThread::EPriority nPriority, int* pnRes) const
{
    ASSERT_ADDRESS(pnRes, int);

    switch ( nPriority )
    {
    case QThread::eTimeCritical:*pnRes = THREAD_PRIORITY_TIME_CRITICAL; break;
    case QThread::eHighest:     *pnRes = THREAD_PRIORITY_HIGHEST; break;
    case QThread::eAboveNormal: *pnRes = THREAD_PRIORITY_ABOVE_NORMAL; break;
    case QThread::eNormal:      *pnRes = THREAD_PRIORITY_NORMAL; break;
    case QThread::eBelowNormal: *pnRes = THREAD_PRIORITY_BELOW_NORMAL; break;
    case QThread::eLowest:      *pnRes = THREAD_PRIORITY_LOWEST; break;
    case QThread::eIdle:        *pnRes = THREAD_PRIORITY_IDLE; break;

    default:
        {
        ASSERT(false); // unknown thread priority
        return false;
        }
    }

    return true;
}

bool CThread::_Int2Priority(int nPriority, QThread::EPriority* pnRes) const
{
    ASSERT_ADDRESS(pnRes, QThread::EPriority);

    switch ( nPriority )
    {
    case THREAD_PRIORITY_TIME_CRITICAL:*pnRes = QThread::eTimeCritical; break;
    case THREAD_PRIORITY_HIGHEST:      *pnRes = QThread::eHighest; break;
    case THREAD_PRIORITY_ABOVE_NORMAL: *pnRes = QThread::eAboveNormal; break;
    case THREAD_PRIORITY_NORMAL:       *pnRes = QThread::eNormal; break;
    case THREAD_PRIORITY_BELOW_NORMAL: *pnRes = QThread::eBelowNormal; break;
    case THREAD_PRIORITY_LOWEST:       *pnRes = QThread::eLowest; break;
    case THREAD_PRIORITY_IDLE:         *pnRes = QThread::eIdle; break;

    default:
        {
        ASSERT(false); // unknown thread priority
        return false;
        }
    }

    return true;
}