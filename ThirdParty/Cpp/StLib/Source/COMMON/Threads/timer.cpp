/////////////////////////////////////////////////////////////////////////////////////////
// timer.h
//
// timer helpers
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "timer.h"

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

static const UINT32 gs_nMilliPerSec = 1000; // number of milliseconds in a second
static const UINT32 gs_nMilliPerMin = 60000; // number of milliseconds in a minute

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CTimer class
//

// constructor/destructor
#pragma warning(disable : 4355)
CTimer::CTimer(UINT32 nDelay) : m_thread(this, &CTimer::_Run), m_nDelay(nDelay), m_hAbort(NULL),
                                m_bStopped(false)
{
    ASSERT(nDelay > 0 && nDelay < UINT32_MAX); // invalid delay
}
#pragma warning(default : 4355)

CTimer::~CTimer()
{
    if ( IsRunning() )
        Finish();

    ASSERT(m_hAbort == NULL); // all resources must be already freed
}

// third level initialization
void CTimer::SetDelay ( UINT32 iDelay )
{
    ASSERT(iDelay > 0 && iDelay < UINT32_MAX); // invalid delay
    m_nDelay = iDelay;
}

// implementation
bool CTimer::Run()
{
    ASSERT(m_hAbort == NULL); // perhaps Stop was not called

    bool bRes = true;
TRY
{
    // create abort event
    m_hAbort = ::CreateEvent(
        NULL,  // use default security descriptor
        FALSE, // the system automatically resets the state of the object to nonsignaled
        FALSE, // the initial state of the object is nonsignaled
        NULL   // unnamed event
        );

    VRF_RESOURCE(m_hAbort != NULL); // exception

    // create thread
    VRF_MEMORY(m_thread.Create(CThread::eRunning)); // exception
}
CATCH_ALL(e)
{
    _RemoveAll(); // remove created handles to set the object state like before Create
    bRes = false;
}
END_CATCH_ALL

    return bRes;
}

bool CTimer::Finish()
{
    if ( m_hAbort )
    {
        VERIFY(_SetAbortEvent()); // abort handle is incorrect
        m_thread.WaitForFinish();

        // the thread has already finished therefore we may remove all handles
        _RemoveAll();
    }

    else
        NULL_OP(); // perhaps Run wasn't called

    return true; // always ok
}

// selectors
bool CTimer::IsRunning()
{
    return (m_hAbort == NULL) ? false : true; // m_hAbort == null then timer isn't running
}

UINT32 CTimer::GetDelay()
{
    return m_nDelay;
}

// start/stop support
bool CTimer::Start()
{
    m_bStopped = false;
    return true;
}

bool CTimer::Stop()
{
    m_bStopped = true;
    return true;
}

// helper
bool CTimer::_Run()
{
    ASSERT(m_hAbort); // must be created in Start()

    while ( true )
    {
        DWORD dwRes = ::WaitForSingleObject(m_hAbort, m_nDelay); // time in milliseconds

        if ( WAIT_OBJECT_0 == dwRes )
            break; // abort event was set, need to terminate the thread

        else if ( WAIT_TIMEOUT == dwRes )
        {
            if ( m_bStopped )
                NULL_OP(); // we are state in stop mode, don't react and sleep again

            else
                if ( !_Pump() ) // call handler of the derived class
                    return false; // some error occured in the derived class
        }

        else
        {
            ASSERT(WAIT_FAILED == dwRes); // unknown error

            NOT_TESTED1(_PAVEL_); // never tested
            return false; // some error occured while we were waiting for abort event
        }
    }

    return true;
}

bool CTimer::_SetAbortEvent() const
{
    if ( m_hAbort )
        return (::SetEvent(m_hAbort) != FALSE);

    else
        NULL_OP(); // abort event was not created. How it could happen?

    return false;
}

void CTimer::_RemoveAll()
{
    // WARNING: if a handle is invalid then it can raise an exception when the application
    // is running under a debugger (see MSDN comments about CloseHandle function). Therefore
    // we use exception frame in debug mode

#ifdef _DEBUG
try
{
#endif

    if ( m_hAbort != NULL )
    {
        VERIFY(::CloseHandle(m_hAbort)); // may throw an exception in debug mode
        m_hAbort = NULL;
    }

#ifdef _DEBUG
}
catch(...)
{
    ASSERT(false); // one of the handle is invalid and it is caused the exception
}
#endif

}
