/////////////////////////////////////////////////////////////////////////////////////////
// CycleProc.cpp
//
// Cycle processor class implementation
/////////////////////////////////////////////////////////////////////////////////////////
#include "StdAfx.h"
#include "CycleProc.h"

// StLib
#include <MemEx.h>

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

//
// CDispatcher class
//
class CActionDispatcher: private CThread
{
public:
    
    // constructor/destructor
    // Every 1 sec check actions by default
    NOTW CActionDispatcher();
    NOTW ~CActionDispatcher();
    
    // second level initialization
    void Process(); // exception

    // operation
    void Add( DWORD dwIntervalInSec, HANDLE  hevtAction); // exception
    NOTW void Abort(); 

private:
    
    // CThread interface implementation
    virtual NOTW unsigned _Run();
    
private:
    
    // NOTE: do not call CloseHandle for them
    // CCycleProcessor does it correctly. This class
    // store copy of handles. Original handles is stored 
    // in CCycleProcessor.
    HANDLE          m_mhevtTasks[c_dwnMaxTasks]; 
    DWORD           m_mdwActionsIntervalsInMS[c_dwnMaxTasks]; 
    DWORD           m_mdwActionsExecutionTickCounts[c_dwnMaxTasks]; 
    DWORD           m_dwnTasks;
    long            m_lAbortProcessing;
    // After this period in MS CActionDispatcher check intervals of tasks
    // see Process method
    DWORD           m_dwCheckTasksIntervalInMS;
};



/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CCycleProcessor class
//


// constructor/destructor
CCycleProcessor::CCycleProcessor()
:   m_dwnTasks(0),
    m_dwWaitTimeoutInMS(10000), // 10 sec
    m_pDispatcher(NULL)  
{
    TRY
    {
        m_pDispatcher = new CActionDispatcher; // exception
    }
    END_TRY
}

CCycleProcessor::~CCycleProcessor()
{
    ASSERT(m_pDispatcher);

    Abort();
    
    if (m_pDispatcher)
    {
        delete m_pDispatcher;
        m_pDispatcher = NULL;
    }
}

// second level initialization
void CCycleProcessor::Process() // exception
{
    ASSERT(m_pDispatcher);    
    VRF_USER(NULL != m_pDispatcher); // exception
    
    VRF_USER( CThread::Create(CThread::eRunning)); // exception
    
    m_pDispatcher->Process(); // exception
}

// operation
void CCycleProcessor::Add( CRunnableI* pTaskI, DWORD dwIntervalInMS) // exception
{
    ASSERT_ADDRESS( pTaskI ,CRunnableI);
    ASSERT(m_pDispatcher);    
    
    VRF_USER (c_dwnMaxTasks > m_dwnTasks); // exception
    
    if (m_dwnTasks == 0)
    {
        // add abort action first... It must be first in handle's array
        // because it must have highest priority in WaitForMultipleObjects...
		// BUGFIX: Abort event must be manual reset!!!!
        m_mhevtTasks[m_dwnTasks] = ::CreateEvent( NULL, TRUE, FALSE, NULL);
        VRF_USER(m_mhevtTasks[m_dwnTasks] != NULL); // exception
        m_mTasks[m_dwnTasks] = this;
        m_dwnTasks++;
    }
    
    m_mhevtTasks[m_dwnTasks] = ::CreateEvent( NULL, FALSE, FALSE, NULL);
    VRF_USER(m_mhevtTasks[m_dwnTasks] != NULL); // exception
    m_mTasks[m_dwnTasks] = pTaskI;
    
    m_pDispatcher->Add(dwIntervalInMS, m_mhevtTasks[m_dwnTasks]); // exception
    
    m_dwnTasks++;
}


void CCycleProcessor::Abort()
{
    if ((HANDLE)*this)
    {
        _SetAbortEvent();
        CThread::WaitForFinish();
    }
    if (m_pDispatcher)
        m_pDispatcher->Abort();
    for(DWORD i = 0;i < m_dwnTasks; i++)
    {
        CloseHandle(m_mhevtTasks[i]);
        m_mhevtTasks[i] = NULL;
    }
    
    m_dwnTasks = 0;
}


// CThread interface implementation
unsigned CCycleProcessor::_Run()
{
    ASSERT(m_dwnTasks); // objects must be added...
    
    while (true)
    {
        // waits actions events or abort event...
        // simply execute action by events...
        // waits m_dwWaitTimeoutInMS and call _OnWaitTimeout
        // and again and again until abort event is not received
        DWORD dwRet = ::WaitForMultipleObjects( 
            m_dwnTasks, 
            m_mhevtTasks, 
            FALSE, 
            m_dwWaitTimeoutInMS
            );
        if ((dwRet >= WAIT_OBJECT_0)&&
            (dwRet < (WAIT_OBJECT_0 + m_dwnTasks)))
        {
            m_mTasks[dwRet - WAIT_OBJECT_0]->Run();
			if (WAIT_OBJECT_0 == dwRet)
				break;
        }
        else 
        {
            _OnWaitTimeout();
        }
    }
    
    TRACE( _T("\r\n CCycleProcessor::Process: Exit thread...")); // exception
    
    return 0;
}

// CRunnableI interface
bool CCycleProcessor::Run() // fake stub of object internal abort logic
{
    //m_bAbortProcessing = true;
    return true;
}
    
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CActionDispatcher class
//

// constructor/destructor
CActionDispatcher::CActionDispatcher()
    :   m_dwnTasks(0),
        m_lAbortProcessing(false),
        m_dwCheckTasksIntervalInMS(c_dwCheckTasksIntervalInMS)
{
#ifdef _DEBUG
    ::memset( m_mhevtTasks, 0, sizeof(m_mhevtTasks));
#endif
}


CActionDispatcher::~CActionDispatcher()
{
    // Do not close handlels in m_mhevtTasks. It is a copy of original handles
    Abort();
}

// operation
void CActionDispatcher::Add( DWORD dwIntervalInMS, HANDLE  hevtAction) // exception
{
    ASSERT( m_dwnTasks < c_dwnMaxTasks);
    
    m_mhevtTasks[m_dwnTasks] = hevtAction;
    m_mdwActionsIntervalsInMS[m_dwnTasks] = dwIntervalInMS;
    m_mdwActionsExecutionTickCounts[m_dwnTasks] = ::GetTickCount();
    m_dwnTasks++;
    
    // set check interval for tasks.
    // This interval depends on minimal task interval...
    if (m_dwCheckTasksIntervalInMS > dwIntervalInMS)
        m_dwCheckTasksIntervalInMS = dwIntervalInMS; 
    
}

void CActionDispatcher::Process() // exception
{
    ASSERT(!m_lAbortProcessing);
    
    m_lAbortProcessing = false;
    VRF_USER( CThread::Create(CThread::eRunning)); // exception
}

void CActionDispatcher::Abort()
{
	::InterlockedIncrement(&m_lAbortProcessing);
    if ((HANDLE)*this)
        CThread::WaitForFinish();
    m_dwnTasks = 0; // reset number of actions
}

// CThread interface implementation
unsigned CActionDispatcher::_Run()
{
    while(!m_lAbortProcessing)
    {
        DWORD dwCurrentTick = ::GetTickCount();
        for(DWORD i = 0; i < m_dwnTasks; i++)
        {
            if ((dwCurrentTick - m_mdwActionsExecutionTickCounts[i]) > 
                    m_mdwActionsIntervalsInMS[i])
            {
                m_mdwActionsExecutionTickCounts[i] = dwCurrentTick;
                ::SetEvent(m_mhevtTasks[i]);
            }
        }
        ::Sleep(m_dwCheckTasksIntervalInMS); // wait to avoid 
    }
    
    return 0;
}


