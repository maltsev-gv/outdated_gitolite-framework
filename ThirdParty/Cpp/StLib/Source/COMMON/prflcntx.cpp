/////////////////////////////////////////////////////////////////////////////////////////
// prflcntx.h
//
// prifiler context implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "prflcntx.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif // _DEBUG

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CProfileContextI class
//

// lock functions
bool CProfileContextI::Lock()
{
    return m_guard.Lock() ? true : false;
}

bool CProfileContextI::UnLock()
{
    return m_guard.Unlock() ? true : false;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CTraceProfileContext class
//

CTraceProfileContext::CTraceProfileContext()
{
}

CTraceProfileContext::~CTraceProfileContext()
{
}

// CProfileContextI implementation
bool CTraceProfileContext::Push(LPCTSTR lpcszClassName, LPCTSTR lpcszFunctionName,
                                UINT32 nDuration)
{
    ASSERT_STRING(lpcszClassName);
    ASSERT_STRING(lpcszFunctionName);

    bool bRes = false;
TRY
{
    CString strF;
    strF.Format(_T("ProfileInfo: Class - %s, Function - %s, Duration - %d(ms)\n"),
              lpcszClassName, lpcszFunctionName, nDuration); // exception

    ::OutputDebugString(strF);
    bRes = true;
}
END_TRY

    return bRes;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CMBoxProfileContext class
//

CMBoxProfileContext::CMBoxProfileContext()
{
}

CMBoxProfileContext::~CMBoxProfileContext()
{
}

// CProfileContextI implementation
bool CMBoxProfileContext::Push(LPCTSTR lpcszClassName, LPCTSTR lpcszFunctionName,
                               UINT32 nDuration)
{
    ASSERT_STRING(lpcszClassName);
    ASSERT_STRING(lpcszFunctionName);

    bool bRes = false;
TRY
{
    CString strF;
    strF.Format(_T("ProfileInfo: Class - %s, Function - %s, Duration - %d(ms)\n"),
              lpcszClassName, lpcszFunctionName, nDuration); // exception

    ::MessageBox(NULL, strF, _T("Profiler"), MB_OK);
    bRes = true;
}
END_TRY

    return bRes;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CFileProfileContext class
//

CFileProfileContext::CFileProfileContext(LPCTSTR lpcszFileName)
{
    ASSERT_STRING(lpcszFileName);

    UINT32 nFlags = CFile::modeWrite | CFile::modeCreate | CFile::shareDenyWrite | 
                    CFile::modeNoTruncate;

    m_bOpened = false;
TRY
{
    m_file.Open(lpcszFileName, nFlags); // exception
    m_bOpened = true;
}
END_TRY
}

CFileProfileContext::~CFileProfileContext()
{
    if ( m_bOpened )
    {
TRY
{
        m_file.Close(); // exception
}
CATCH_ALL(e)
{
        m_file.Abort();
}
END_CATCH_ALL
    }
}

// CProfileContextI implementation
bool CFileProfileContext::Push(LPCTSTR lpcszClassName, LPCTSTR lpcszFunctionName,
                               UINT32 nDuration)
{
    ASSERT_STRING(lpcszClassName);
    ASSERT_STRING(lpcszFunctionName);

    if ( !m_bOpened )
        return false; // log file was not opened

    bool bRes = false;
TRY
{
    CString strF;
    strF.Format(_T("ProfileInfo: Class - %s, Function - %s, Duration - %d(ms)\n"),
              lpcszClassName, lpcszFunctionName, nDuration); // exception

    m_file.SeekToEnd(); // exception
    m_file.Write(strF, lstrlen(strF) * sizeof(TCHAR)); // exception
    m_file.Flush(); // exception

    bRes = true;
}
END_TRY

    return bRes;
}

