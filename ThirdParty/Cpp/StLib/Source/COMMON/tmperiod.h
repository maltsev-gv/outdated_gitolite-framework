/////////////////////////////////////////////////////////////////////////////////////////
// tmperiod.h
//
// time period implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __TMPERIOD_H_
#define __TMPERIOD_H_

//
// CTimePeriod class
//
// this class is helper for definition of some time interval. At the begging of the period you
// should call Start(), after that you can call any timer's functions. WARNING: better don't use
// this timer if you want to get high-resultion time of function execution (because in this case
// you have to get real time of the function execution in kernel mode and in user mode, but such
// simple timer can't do it)

class CTimePeriod
{
public:
    // constructor/destructor
    NOTW CTimePeriod();
    NOTW ~CTimePeriod();

    // timer initialization. Can be called several times
    NOTW void Start();

    // implementation. Returns time interval since Start has been called
    NOTW UINT32 GetSeconds(); // returns time interval in seconds
    NOTW UINT32 GetMinutes(); // returns time interval in minutes

private:
#ifdef _DEBUG
    bool m_bStart; // true if timer has already remembered time of the start
#endif

    DWORD m_dwStart; // time of the start. Valid only if m_bStart is true
};

//
// CTimePeriodR class. Reverse timer
//

class CTimePeriodR
{
public:
    // constructor/destructor
    NOTW CTimePeriodR();
    NOTW ~CTimePeriodR();

    // second level initialization
    NOTW void Init(UINT32 nTime); // sets limit time for timer in milliseconds. Sets timer at 
        // free state. Can be called several times

    // implementation
    NOTW void Start(); // sets timer at busy state. Timer will be freed when limit time run out
    NOTW bool IsStop(); // returns state of the timer: true if timer is free, false otherwise
    NOTW void Stop(); // set the timer at free state forcedly

private:
#ifdef _DEBUG
    bool m_bInited;
#endif

    DWORD m_dwStart; // time of the start
    UINT32 m_nLimit; // time limit

    bool m_bFree; // indicates state of the timer
};

// TODO: implement high-resolution timer

#endif //__TMPERIOD_H_
