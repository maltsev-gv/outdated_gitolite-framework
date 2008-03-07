/////////////////////////////////////////////////////////////////////////////////////////
// timer.h
//
// timer helpers
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __TIMER_H
#define __TIMER_H

#include "thread.h"

//
// CTimer class
//

class CTimer
{
public:
    // constructor/destructor
    NOTW CTimer(UINT32 nDelay); // time in milliseconds
    NOTW ~CTimer(); // calls Stop if the timer is working

    // third level initialization
    void SetDelay ( UINT32 iDelay ); // time in milliseconds

    // implementation
    NOTW bool Run(); // call it to run the timer
    NOTW bool Finish(); // finish the running timer in normal way, and correctly closes
        // all handles. Returns the object in the state like before inititialization

    // start/stop support
    NOTW bool Start();
    NOTW bool Stop(); // stop sending events to its listeners while Start isn't called
    NOTW bool IsStopped() { return m_bStopped; }

    // selectors
    NOTW bool IsRunning(); // returns true if the timer has been started
    NOTW UINT32 GetDelay(); // return initial delay in milliseconds

protected:
    // hooks for derived classes
    virtual NOTW bool _Pump() = 0; // timer's handler. Do a step

private:
    // helpers
    NOTW bool _Run(); // used as the handler of the inner thread. Returns from the function
        // when the abort event is received

    NOTW bool _SetAbortEvent() const; // returns false if abort handle is incorrect
    NOTW void _RemoveAll(); // closes all used handles

private:
    DECLARE_THREAD_MEMBER(CTimer); // declare m_thread
    volatile bool m_bStopped;

    HANDLE m_hAbort; // null if the timer is not running, true otherwise
    UINT32 m_nDelay; // delay time in milliseconds
};

//
// CTimerT class
//

template<class TType, UINT32 TTime> // time in milliseconds
class CTimerT : public CTimer
{
public:
    typedef bool (TType::*TFunc)() throw();

public:
    // constructor/destructor
    NOTW CTimerT(TType* pObj, TFunc func);
    NOTW ~CTimerT();

protected:
    // hooks of base class
    virtual NOTW bool _Pump();

private:
    TType* m_pObj;
    TFunc m_func;
};

// constructor/destructor
template<class TType, UINT32 TTime>
CTimerT<TType, TTime>::CTimerT(TType* pObj, TFunc func) : CTimer(TTime)
{
    ASSERT_ADDRESS(pObj, TType);
    m_pObj = pObj;

    m_func = func;
}

template<class TType, UINT32 TTime>
CTimerT<TType, TTime>::~CTimerT()
{
}

// hooks of base class
template<class TType, UINT32 TTime>
bool CTimerT<TType, TTime>::_Pump()
{
    ASSERT_ADDRESS(m_pObj, TType); // WARNING: perhapse the object has already died
    return (m_pObj->*m_func)(); // call 
}

//
// define helper macroes
//

#define DECLARE_TIMER_MEMBER(CLASS_NAME, DELAY_TIME) \
    CTimerT<CLASS_NAME, DELAY_TIME> m_timer


#endif //__TIMER_H
