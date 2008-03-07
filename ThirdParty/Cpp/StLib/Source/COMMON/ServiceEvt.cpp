//////////////////////////////////////////////////////////////////////////////////////////////
// ServiceEvt.cpp
//
// helper for install/uninstall message .dll to write message in the EventVwr.exe
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "ServiceEvt.h"

#pragma warning( push, 3)

// ATL util calasses
#include <atlbase.h>

#pragma warning(pop)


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
// CEventDllInstaller class
//

// constructor
CEventDllInstaller::CEventDllInstaller()
:   m_unCategories(0),
    m_dwTypesMask(0)
{
}


// second level initialization
void CEventDllInstaller::Init(
    LPCTSTR szServiceDisplayName,
    DWORD dwTypesMask,
    LPCTSTR szEventMsgFileName,
    LPCTSTR szParameterMsgFileName,
    LPCTSTR szCategoryMsgFileName,
    UINT32 unCategories) // exception
{
    m_strServiceDisplayName = szServiceDisplayName; // exception
    m_strEventMsgFileName = szEventMsgFileName; // exception
    m_strParameterMsgFileName = szParameterMsgFileName; // exception
    m_strCategoryMsgFileName = szCategoryMsgFileName; // exception
    m_unCategories = unCategories;
    m_dwTypesMask = dwTypesMask;
}

// operation
void CEventDllInstaller::Install() // exception
{
    // Make sure at least one valid Support Type is specified
    ASSERT(m_dwTypesMask&(EVENTLOG_INFORMATION_TYPE|EVENTLOG_WARNING_TYPE|EVENTLOG_ERROR_TYPE));

    CString strRegSubKey = 
        _T("System\\CurrentControlSet\\Services\\EventLog\\Application\\") + 
        m_strServiceDisplayName;    

    CRegKey RegKey;    
    LONG lRet = RegKey.Create(
        HKEY_LOCAL_MACHINE, 
        strRegSubKey, 
        0, 
        REG_OPTION_NON_VOLATILE, 
        KEY_SET_VALUE, 
        NULL, 
        NULL
        );
    if (NO_ERROR != lRet)
        VRF_WIN_ERROR(::GetLastError()); // exception

#if _MSC_VER < 1300
    // for Microsoft Visual C++ 6.0 and early
    lRet = RegKey.SetValue(m_dwTypesMask, _T("TypesSupported"));

#else
    // for Microsoft Visual C++ .NET and later
    NOT_TESTED1(_PAVEL_); // never tested
    lRet = RegKey.SetValue(_T("TypesSupported"), REG_DWORD, &m_dwTypesMask, sizeof(m_dwTypesMask));
#endif

    if (NO_ERROR != lRet)
        VRF_WIN_ERROR(::GetLastError()); // exception
    
    if (!m_strEventMsgFileName.IsEmpty())
    {
        lRet = RegSetValueEx(
            RegKey.m_hKey, 
            _T("EventMessageFile"), 
            0, 
            REG_EXPAND_SZ, 
            (BYTE *)(LPCTSTR)m_strEventMsgFileName, 
            sizeof(TCHAR)*(m_strEventMsgFileName.GetLength() + 1) // Add '/x0' to signal about end of string array
            );
        if (NO_ERROR != lRet)
            VRF_WIN_ERROR(::GetLastError()); // exception
    }    

    if (!m_strParameterMsgFileName.IsEmpty())
    {
    
        lRet = RegSetValueEx(
            RegKey.m_hKey,
            _T("ParameterMessageFile"), 
            0, 
            REG_EXPAND_SZ,  
            (BYTE *)(LPCTSTR)m_strParameterMsgFileName, 
            sizeof(TCHAR)*(m_strParameterMsgFileName.GetLength() + 1) // Add '/x0' to signal about end of string array
            );
        if (NO_ERROR != lRet)
            VRF_WIN_ERROR(::GetLastError()); // exception
    }

    if (m_unCategories > 0 && !m_strCategoryMsgFileName.IsEmpty()) 
    {
        lRet = RegSetValueEx(
            RegKey.m_hKey, 
            _T("CategoryMessageFile"), 
            0, 
            REG_EXPAND_SZ,   
            (BYTE *) (LPCTSTR)m_strCategoryMsgFileName, 
            sizeof(TCHAR)*(m_strCategoryMsgFileName.GetLength() + 1)
            );
        if (NO_ERROR != lRet)
            VRF_WIN_ERROR(::GetLastError()); // exception

#if _MSC_VER < 1300
        // for Microsoft Visual C++ 6.0 and early
        lRet = RegKey.SetValue( m_unCategories, _T("CategoryCount"));

#else
        // for Microsoft Visual C++ .NET and later
        NOT_TESTED1(_PAVEL_); // never tested
        lRet = RegKey.SetValue( _T("CategoryCount"), REG_SZ, &m_unCategories, sizeof(m_unCategories));
#endif

        if (NO_ERROR != lRet)
            VRF_WIN_ERROR(::GetLastError()); // exception    
    }
}

void CEventDllInstaller::Uninstall() // exception
{
    // Make sure at least one valid Support Type is specified
    ASSERT(m_dwTypesMask&(EVENTLOG_INFORMATION_TYPE|EVENTLOG_WARNING_TYPE|EVENTLOG_ERROR_TYPE));

    CString strRegSubKey = 
        _T("System\\CurrentControlSet\\Services\\EventLog\\Application\\") + 
        m_strServiceDisplayName;
    

    CRegKey RegKey;
    
    LONG lRet = RegKey.Open(
        HKEY_LOCAL_MACHINE, 
        _T("System\\CurrentControlSet\\Services\\EventLog\\Application"), 
        KEY_WRITE
        );
    if (NO_ERROR != lRet)
        VRF_WIN_ERROR(::GetLastError()); // exception
    
    CRegKey RegSubKey;
    lRet = RegSubKey.Open(
        RegKey.m_hKey,
        m_strServiceDisplayName,
        KEY_WRITE
        );

    if (NO_ERROR == lRet)
    {
        RegSubKey.Close();

        lRet = RegKey.RecurseDeleteKey(m_strServiceDisplayName);
        if (NO_ERROR != lRet)
            VRF_WIN_ERROR(::GetLastError()); // exception
    }
}



