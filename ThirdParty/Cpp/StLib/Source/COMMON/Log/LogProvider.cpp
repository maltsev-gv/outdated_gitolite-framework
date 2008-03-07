/////////////////////////////////////////////////////////////////////////////////////////
// LogProvider.cpp
//
// Implementation of a CLogProvider class
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "LogProvider.h"

// stlib
#include <fileutil.h>
#include <OsVerInfo.h>
#include <VerInfo.h>

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CLogProvider class
//

// constructor
CLogProvider::CLogProvider(CFileLogCntx& rCntx, CLogNameBuilderI* pBuilderI)
    :   m_pFileLog(&rCntx.GetFileLog()),
        m_dwIntervalInMS(7000), // 7 sec
        m_hevtStopProcessing(NULL),
        m_pBuilderI(pBuilderI)
{
    ASSERT_ADDRESS(m_pBuilderI, CLogNameBuilderI);
    TRY
    {
        _Init(); // exception
    }
    END_TRY
}

CLogProvider::CLogProvider(CFileLog& rLog, CLogNameBuilderI* pBuilderI)
    :   m_pFileLog(&rLog),
        m_dwIntervalInMS(7000), // 7 sec
        m_hevtStopProcessing(NULL),
        m_pBuilderI(pBuilderI)
{

    ASSERT_ADDRESS(m_pBuilderI, CLogNameBuilderI);

    TRY
    {
        _Init(); // exception
    }
    END_TRY
}

CLogProvider::~CLogProvider()
{
    _Uninit();
}
    

//second level initialization
void CLogProvider::_Init() // exception
{
    m_hevtStopProcessing = ::CreateEvent(NULL, FALSE, FALSE, NULL);
    VRF_USER(m_hevtStopProcessing != NULL); // exception   

    VRF_USER( CThread::Create(CThread::eRunning)); // exception 
}   

NOTW void CLogProvider::_Uninit()
{
    if (m_hevtStopProcessing)
    {
        _StopProcessing();
        if (CThread::IsActive())
        {
            CThread::WaitForFinish();
        }
        ::CloseHandle( m_hevtStopProcessing);
        m_hevtStopProcessing = NULL;
    }
}


// CThread interface implementation
unsigned CLogProvider::_Run()
{
    DWORD dwTodayDay = CTime::GetCurrentTime().GetDay();
    DWORD dwRet = WAIT_ABANDONED;
    while (1)
    {
        dwRet = ::WaitForSingleObject( m_hevtStopProcessing, m_dwIntervalInMS);
        
        if (WAIT_TIMEOUT == dwRet)
        {
            CTime CurDate = CTime::GetCurrentTime();
            DWORD dwCurDay = CurDate.GetDay();
            if (dwCurDay != dwTodayDay)
            {
                CString strLogName;
                m_pBuilderI->BuildLogName(&strLogName); // exception
                _ChangeLog(strLogName); 
                dwTodayDay = dwCurDay;
            }
        }
        else 
            break; // leave cycle...
    }
    
    ASSERT(dwRet == WAIT_OBJECT_0); // must leave cycle by the right way...
    TRACE(_T("CLogProvider::Process(): Leave Tread...\r\n"));
    LogTS( LOG_LEVEL__DEBUG, _T("CLogProvider::Process(): Leave Tread...\r\n"));
    return NO_ERROR;
}


void CLogProvider::_ChangeLog(LPCTSTR szNewLogFileName)
{
    CLogControl::Lock();
    m_pFileLog->Uninit(); // close log
    TRY
    {
        m_pFileLog->Init(szNewLogFileName); // exception
    }
    END_TRY
    CLogControl::UnLock();
}



