/////////////////////////////////////////////////////////////////////////////////////////
// tmperiod.cpp
//
// time period implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "tmperiod.h"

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
// CTimePeriod class
//

// constructor/destructor
CTimePeriod::CTimePeriod()
{
    DBG_CODE(m_bStart = false);
}

CTimePeriod::~CTimePeriod()
{
}

// timer initialization
void CTimePeriod::Start()
{
    m_dwStart = ::GetTickCount();
    DBG_CODE(m_bStart = true);
}

// implementation
UINT32 CTimePeriod::GetSeconds()
{
    ASSERT(m_bStart); // timer hasn't been started yet

    DWORD dwStop = ::GetTickCount();
    ASSERT(m_dwStart <= dwStop); // incorrect time interval

    DWORD dwPeriod = dwStop - m_dwStart; // time interval in milliseconds
    UINT32 nSecs = UINT32 (dwPeriod / gs_nMilliPerSec); // time interval in seconds

    return nSecs;
}

UINT32 CTimePeriod::GetMinutes()
{
    ASSERT(m_bStart); // timer hasn't been started yet

    DWORD dwStop = ::GetTickCount();
    ASSERT(m_dwStart <= dwStop); // incorrect time interval

    DWORD dwPeriod = dwStop - m_dwStart; // time interval in milliseconds
    UINT32 nMins = UINT32 (dwPeriod / gs_nMilliPerMin); // time interval in minutes

    return nMins;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CTimePeriod class
//

// constructor/destructor
CTimePeriodR::CTimePeriodR()
{
    DBG_CODE(m_bInited = false);
}

CTimePeriodR::~CTimePeriodR()
{
}

// second level initialization
void CTimePeriodR::Init(UINT32 nTime)
{
    m_nLimit = nTime;
    DBG_CODE(m_bInited = true);
    m_bFree = true;
}

// implementation
void CTimePeriodR::Start()
{
    ASSERT(m_bInited); // call init first
    m_dwStart = ::GetTickCount();
    m_bFree = false; // we are not free now
}

bool CTimePeriodR::IsStop()
{
    ASSERT(m_bInited); // call init first

    if ( m_bFree )
        return true; // we are already free

    // check if now the time to become free
    DWORD dwTimeNow = ::GetTickCount();
    ASSERT(m_dwStart <= dwTimeNow); // incorrect time interval

    DWORD dwPeriod = dwTimeNow - m_dwStart; // time interval in milliseconds

    if ( dwPeriod >= m_nLimit )
        m_bFree = true; // time is up, we are free now

    else
        m_bFree = false; // we are still busy, time limit is not up

    return m_bFree; // return our state
}

void CTimePeriodR::Stop()
{
    ASSERT(m_bInited); // call init first
    m_bFree = true;
}
