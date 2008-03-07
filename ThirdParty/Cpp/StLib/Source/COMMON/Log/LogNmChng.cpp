/////////////////////////////////////////////////////////////////////////////////////////
// LogNmChng.cpp
// Implementation Declaration of CFileNameChangerL class to 
// rename log file name after midnight
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "LogNmChng.h"

// stlib
#include "fileutil.h"
#include "Log/Logger.h"
#include "Log/logcntx.h"
#include "Log/filelog.h"

#include "KeyDecodI.h"
#include "KeyDecodIm.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif


//
// static helpers
//

static NOTW void _AddEndedSlashIfNeeded( 
    LPTSTR szRootLogDirPath, UINT32 unRootLogDirPath); // in symbols!!!


/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CFileNameChangerL class
//

// constructor
CLogNameChanger::CLogNameChanger(CFileLog& rLog, DWORD dwIntervalInMS, CLogNameBuilderI* pBuilderI)
:   m_pFileLog(&rLog),
    m_dwIntervalInMS(dwIntervalInMS), // 7 sec
    m_TodayDay( CTime::GetCurrentTime().GetDay()),
    m_pBuilderI(pBuilderI)
{
    ASSERT_ADDRESS(m_pBuilderI, CLogNameBuilderI);
    ASSERT(dwIntervalInMS);
}

// CActionI interface
bool CLogNameChanger::Run()
{
    CTime CurDate = CTime::GetCurrentTime();
    INT32 CurDay = CurDate.GetDay();
    if (CurDay != m_TodayDay)
    {
        m_TodayDay = CurDay;
        TRY
        {
            CString strLogName;
            m_pBuilderI->BuildLogName(&strLogName); // exception
            _ChangeLog(strLogName);       
        }
        CATCH_ALL(e)
        {
            return false;
        }
        END_CATCH_ALL
    }

    return true;
}


void CLogNameChanger::_ChangeLog( LPCTSTR szNewLogFileName)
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

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CLogNameBuilderW class
//

static const TCHAR c_szDefaultRootLogDir[] = _T("C:\\KftStory\\");

// constructor/destructor
CLogNameBuilderW::CLogNameBuilderW(LPCTSTR  szSuffix, LPCTSTR szRootLogDirPath/* = NULL*/)
{
    ASSERT_STRING_OR_NULL(szSuffix);
    ASSERT_STRING_OR_NULL(szRootLogDirPath);

    _InitSuffix(szSuffix);
    _InitRootLogDir(szRootLogDirPath);
}

CLogNameBuilderW::CLogNameBuilderW(const CKeyDecoderI* pCoderI, LPCTSTR szKeyName, LPCTSTR  szSuffix)
{
    ASSERT_ADDRESS(pCoderI, CKeyDecoderI);
    ASSERT_STRING(szKeyName);
    ASSERT_STRING_OR_NULL(szSuffix);
    
    _InitSuffix(szSuffix);
    
    bool bIsDone = _SetRootLogDir(pCoderI, szKeyName);
    if (!bIsDone)
    {
        // it fails to read record by the key name...
        _InitRootLogDir(NULL);
    }
}

CLogNameBuilderW::~CLogNameBuilderW()
{
}

// protected initialization helpers
void CLogNameBuilderW::_InitSuffix(LPCTSTR szSuffix)
{
    m_szSuffix[0] = _T('\x0');
    m_szRootLogDirPath[0] = _T('\x0');

    if (szSuffix)
    {
        m_szSuffix[COUNTOF(m_szSuffix) - 1] = _T('\x0');
        _tcsncpy(m_szSuffix, szSuffix, COUNTOF(m_szSuffix));
        if (_T('\x0') != m_szSuffix[COUNTOF(m_szSuffix) - 1])
        {
            // buffer overrun has been detected!
            // reset to zero len
            m_szSuffix[0] = _T('\x0');
        }
    }   
}

void CLogNameBuilderW::_InitRootLogDir(LPCTSTR szRootLogDirPath)
{
    m_szRootLogDirPath[0] = _T('\x0');

    if (!szRootLogDirPath) 
        szRootLogDirPath = c_szDefaultRootLogDir; // set default value...
        
    
    m_szRootLogDirPath[COUNTOF(m_szRootLogDirPath) - 1] = _T('\x0');
    _tcsncpy(m_szRootLogDirPath, szRootLogDirPath, COUNTOF(m_szRootLogDirPath));
    if (_T('\x0') != m_szRootLogDirPath[COUNTOF(m_szRootLogDirPath) - 1])
    {
        // buffer overrun has been detected!
        // reset to zero len
        m_szRootLogDirPath[0] = _T('\x0');
    }
    else
    {
        _AddEndedSlashIfNeeded(m_szRootLogDirPath, COUNTOF(m_szRootLogDirPath));
    }
}

bool CLogNameBuilderW::_SetRootLogDir(LPCTSTR szRootLogDir)
{
    _InitRootLogDir(szRootLogDir);
    return _T('\x0') != szRootLogDir[0];
}

bool CLogNameBuilderW::_SetRootLogDir( 
    const CKeyDecoderI* pCoderI, LPCTSTR szKeyName)
{
    bool bIsDone = pCoderI->DecodeKey( szKeyName, m_szRootLogDirPath, COUNTOF(m_szRootLogDirPath));
    if (bIsDone)
        _AddEndedSlashIfNeeded(m_szRootLogDirPath, COUNTOF(m_szRootLogDirPath));
    
    return bIsDone;
}   

// operation
/*
CString CLogNameBuilderW::GetLogName()
{
    CString strLogName;
    TRY
    {
        BuildLogName(&strLogName); // exception
    }
    CATCH_ALL(e)
    {
        return CString();
    }
    END_CATCH_ALL
    
    return strLogName;
}
*/

// protected accessor
LPCTSTR CLogNameBuilderW::_GetSuffix() const
{
    return m_szSuffix;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CKftLogNameBuilderIm class 
//

// constructor/destructor    
CKftLogNameBuilderIm::CKftLogNameBuilderIm(
    HKEY hKey, // for example HKEY_CURRENT_USER,
    LPCTSTR lpcszRegKeyName, // path in the registry...
    LPCTSTR  szSuffix)
:   CLogNameBuilderW(NULL)
{
    _InitSuffix(szSuffix);
    
    CRegKeyDecoder KeyDecoder;
    KeyDecoder.Init( lpcszRegKeyName, hKey);
    
    bool bIsDone = _SetRootLogDir( &KeyDecoder, _T("KftLogDir"));
    if (!bIsDone)
    {
        // it fails to read record by the key name...
        _InitRootLogDir(NULL);
    }
}

CKftLogNameBuilderIm::~CKftLogNameBuilderIm()
{
}


// build method
// CLogNameBuilderI interface implementation    
void CKftLogNameBuilderIm::BuildLogName(CString* pstrLogName) // exception
{
    ASSERT(_T('\x0') != m_szRootLogDirPath);
    VRF_USER(_T('\x0') != m_szRootLogDirPath); // exception
    
    // get current day, month and year
    CTime stamp = CTime::GetCurrentTime();
    
    // create tha name of the report file according to current datestamp
    CString strDir; // file directory formater
    
    // Note: get dir path with ended slash!
    strDir.Format(
        _T("%s%s\\%s"), 
        m_szRootLogDirPath, // exception
        stamp.Format(_T("%Y%m")),
        stamp.Format(_T("%Y%m%d"))
        ); // exception
    
    VRF_WIN_ERROR(DirectoryCreater(strDir)); // exception

    pstrLogName->Format(
        _T("%s\\%s%s.txt"), strDir, stamp.Format(_T("%y%m%d")), m_szSuffix); // exception
}        

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CSimpleLogNameBuilderIm class 
//

// constructor/destructor
CSimpleLogNameBuilderIm::CSimpleLogNameBuilderIm(LPCTSTR szSuffix)
:   CLogNameBuilderW(szSuffix)
{
}

CSimpleLogNameBuilderIm::~CSimpleLogNameBuilderIm()
{
}

// build method
// CLogNameBuilderI interface implementation    
void CSimpleLogNameBuilderIm::BuildLogName(CString* pstrLogName) // exception
{
    *pstrLogName = m_szRootLogDirPath; // exception
    *pstrLogName += _T("\\Log\\"); // exception
    
    
    // create folder if not exist
    VRF_WIN_ERROR(DirectoryCreater( *pstrLogName)); // exception
    
    *pstrLogName += CTime::GetCurrentTime().Format( 
        _T("%Y%m%d")
        ); // exception
    if (_GetSuffix())
        *pstrLogName += _GetSuffix(); // exception
    
    *pstrLogName += _T(".log"); // exception
}        


/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// static helpers
//

void _AddEndedSlashIfNeeded(LPTSTR szRootLogDirPath, UINT32 unRootLogDirPath) // in symbols!!!
{
    ASSERT_ARRAY_ADDRESS(szRootLogDirPath, TCHAR, unRootLogDirPath);

    size_t usRootLogDirPath = _tcslen(szRootLogDirPath);

    if (usRootLogDirPath && (_T('\\') != szRootLogDirPath[usRootLogDirPath - 1]))
    {
        if ((usRootLogDirPath + 1) < unRootLogDirPath)
        {
            szRootLogDirPath[usRootLogDirPath] = _T('\\');
            szRootLogDirPath[usRootLogDirPath + 1] = _T('\x0');
        }
        else
        {
            // buffer overrun
            szRootLogDirPath[0] = _T('\x0');
        }
    }
}