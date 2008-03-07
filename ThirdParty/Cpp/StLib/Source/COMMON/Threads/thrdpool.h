/////////////////////////////////////////////////////////////////////////////////////////
// thrdpool.h
//
// threads pool implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __THRDPOOL_H_
#define __THRDPOOL_H_

#include "thread.h"

// forward declaration
class CRunnableI;

// consts
static const DWORD gs_nMaxThreadsNum = 64;

//
// CThreadsPool class
//
// Executes some task on the several threads. WARNING_MT: mt-safe after Init()

class CThreadsPool
{
    // consts
    static const DWORD ms_dwTimeout; // timeout interval for the threads

public:
    // constructor/destructor
    NOTW CThreadsPool();
    NOTW ~CThreadsPool(); // calls RemoveAll() inside

    // second level initialization
    void Init(CRunnableI* pTask, UINT32 nThreadsNum, QThread::EPriority nLevel); // exception
        //  WARNING: the pointer is stored inside. Can be called several times, in such
        // case the old threads will be removed and the new are allocated. The new threads 
        // created running, but don't rely on fact that the threads start working immediately
        // when the function finished (time of threads initialization is undefined)

    // implementation
    NOTW bool Execute(); // executes the task on some thread. WARNING: we can't guarantee
        // that all calls of the function cause the execution of the task on some thread
        // from the pool. If all threads are busy then the task may not be executed
    NOTW void RemoveAll(); // waits while all threads finish executing their tasks. Can 
        // block the program execution for a long time if some tasks need a long time for
        // their finish

    NOTW void Start(); // starts execution of all threads if they were stopped before
    NOTW void Stop(); // stops execution of all threads until Start() is not called

protected:
    // protected accessors for derived classes
    NOTW HANDLE _GetAbortEvent();

private:
    // helpers for uninitialization
    NOTW bool _ThreadsAlive(); // returns true only in case if all threads are active

    NOTW void _StopThreads(); // when the function finished then all threads are stopped.
        // Nothing happens if the threads have been already stopped. WARNING: the function
        // may be blocked if some of the threads are suspended
    NOTW void _RemoveEvents();

    // threads processing
    NOTW bool _Process();
    void _ExecTask(); // exception

private:
    CThreadT<CThreadsPool>* m_aThreads[gs_nMaxThreadsNum]; // threads pool
    UINT32 m_nThreadsNum; // real number of working threads

    HANDLE m_hAbort; // signals about termination
    HANDLE m_hLock; // signals about temporary locking
    HANDLE m_hRequest; // signals about an input request

    bool m_bIsTerminated;
    CRunnableI* m_pTask;
};


#endif // __THRDPOOL_H_

