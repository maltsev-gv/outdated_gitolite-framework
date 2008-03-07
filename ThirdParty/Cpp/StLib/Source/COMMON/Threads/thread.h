/////////////////////////////////////////////////////////////////////////////////////////
// thread.h
//
// thread implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __THREAD_H_
#define __THREAD_H_

//
// QThread::EPriority enum
//

namespace QThread
{
enum EPriority
{
    eTimeCritical,
    eHighest,
    eAboveNormal,
    eNormal,
    eBelowNormal,
    eLowest,
    eIdle,
};
} // namespace QThread

//
// CThread class
//

class CThread
{
public:
    //
    // EMode enum
    //
    enum EMode
    {
        eSuspended, // create the thread in a suspended state
        eRunning, // the thread runs immediately after creation
    };

public:
    // constructor/destructor
    NOTW CThread();
    NOTW ~CThread(); // if thread was not stopped then calls Terminate

    // second level initialization
    NOTW bool Create(CThread::EMode nState); // creates a thread in given mode. If the thread
        // is created in suspended mode then you have to call Resume() method to start thread
        // execution. Returns false if the thread is not created. Can be called only once
        // WARNING: don't rely on fact that the thread starts working immediately when the
        // function finished (time of thread initialization is undefined)

    // implementation. The following functions can be called only for created thread
    NOTW UINT32 GetID();
    NOTW HANDLE GetHandle();
    NOTW bool IsActive(); // returns true if the thread is executing

    // thread termination. The following functions return the thread object in a state like
    // before initialization
    NOTW void WaitForFinish(); // wait while thread finish. WARNING: can block execution
        // for a long time
    NOTW void Terminate(); // extreme thread termination. Avoid calling Terminate because
        // thread resource is not freed and other problem can occur. You should call this
        // function only if you know exactly what the target thread is doing

    // thread priority
    NOTW bool GetPriority(QThread::EPriority* pLevel) const;
    NOTW bool SetPriority(QThread::EPriority nLevel);

    // lock/unlock functions. The return value is the thread's previous suspend count. The
    // invalid value (UINT32_MAX) is returned if the functions fail. Asserts if the thread
    // is not created
    NOTW UINT32 Resume();
    NOTW UINT32 Suspend();

    // attributes
    NOTW operator HANDLE() const 
    { 
        // ASSERT(m_hThread != NULL); 
        return m_hThread; 
    }

protected:
    // hooks for derived classes
    virtual NOTW unsigned _Run() = 0; // thread's handler

private:
    // helper functions
    NOTW bool _IsAlive(); // returns true if the thread handle is not free
    NOTW void _RemoveAll(); // closes all handles

    // type helpers
    NOTW bool _ThreadMode2Uint(CThread::EMode nMode, unsigned* pnRes) const;
    NOTW bool _Uint2ThreadMode(unsigned nMode, CThread::EMode* pnRes) const;

    NOTW bool _Priority2Int(QThread::EPriority nPriority, int* pnRes) const;
    NOTW bool _Int2Priority(int nPriority, QThread::EPriority* pnRes) const;

    // friend declaration
    friend static unsigned WINAPI __ThreadFunc(void* pvCntx);

private:

    HANDLE m_hThread;
    UINT32 m_nTreadID;
};

//
// CThreadT class
//

template<class TType>
class CThreadT : public CThread
{
public:
    typedef bool (TType::*TFunc)() throw(); // must not throw any exception

public:
    // constructor/destructor
    NOTW CThreadT(TType* pObj, TFunc func);
    NOTW ~CThreadT();

protected:
    // hooks of the base class
    virtual NOTW unsigned _Run();

private:
    TType* m_pObj;
    TFunc m_func;
};

// constructor/destructor
template<class TType>
CThreadT<TType>::CThreadT(TType* pObj, TFunc func)
{
    ASSERT_ADDRESS(pObj, TType);
    m_pObj = pObj;

    m_func = func;
}

template<class TType>
CThreadT<TType>::~CThreadT()
{
}

// hooks of base class
template<class TType>
unsigned CThreadT<TType>::_Run()
{
    ASSERT_ADDRESS(m_pObj, TType); // WARNING: perhapse the object has already died

    if ( !(m_pObj->*m_func)() )
        return (unsigned)-1; // some error occured

    return 0; // everything was ok
}

//
// define helper macroes
//

#define DECLARE_THREAD_MEMBER(CLASS_NAME) CThreadT<CLASS_NAME> m_thread

#endif // __THREAD_H_



