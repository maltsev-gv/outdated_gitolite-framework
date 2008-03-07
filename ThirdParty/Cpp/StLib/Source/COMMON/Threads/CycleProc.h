/////////////////////////////////////////////////////////////////////////////////////////
// CycleProc.h
//
// Cycle processor class definition
/////////////////////////////////////////////////////////////////////////////////////////
#ifndef _CYCLE_PROC_H__
#define _CYCLE_PROC_H__

// StLib
#include <threads\\runnablei.h>
#include <threads\\thread.h>

static const DWORD c_dwnMaxTasks = 8;
static const DWORD c_dwCheckTasksIntervalInMS = 1000; // 1 sec 

// forward declaration
class CActionDispatcher;

//
// CCycleProcessor class
//

class CCycleProcessor: private CThread, private CRunnableI
{
public:
    // constructor/destructor
    NOTW CCycleProcessor();
    NOTW ~CCycleProcessor();
    
    // second level initialization
    
    // operation
    void Add(CRunnableI* pTaskI, DWORD dwIntervalInMS); // exception    
    NOTW void Process();    
    NOTW void Abort(); // can be called several times (maybe called even for
        // already terminated object)
    
protected:
    // process timeout
    virtual NOTW void _OnWaitTimeout()
    {
    }

	// Do custom thread initialization by overriding this method, for example com initialization
	// CThread interface implementation
    virtual NOTW unsigned _Run(); // thread's handler
        
    bool _SetAbortEvent() const 
    {
        if (m_dwnTasks)
            return ::SetEvent(m_mhevtTasks[0]) != FALSE;
        return false;
    }
    
private:
    
    // CRunnableI interface implementation
    
    // main interface. When an object implementing interface Runnable is used to create a
    // thread, starting the thread causes the object's run method to be called in that
    // separately executing thread
    virtual NOTW bool Run(); // returns false in case of any error
    
private:
    
    CActionDispatcher*  m_pDispatcher;
    //HANDLE              m_hthrThread;
    HANDLE              m_mhevtTasks[c_dwnMaxTasks];
    CRunnableI*         m_mTasks[c_dwnMaxTasks];
    DWORD               m_dwnTasks;
    DWORD               m_dwWaitTimeoutInMS;
    //bool                m_bAbortProcessing;
};



#endif // _CYCLE_PROC_H__

