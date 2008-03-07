/////////////////////////////////////////////////////////////////////////////////////////
// OsVerInfo.cpp
//
// class for getting OS version information
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "OsVerInfo.h"

#include <windows.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

// take from WinNT.h of SDK
#define VER_NT_WORKSTATION                  0x0000001
#define VER_NT_DOMAIN_CONTROLLER            0x0000002
#define VER_NT_SERVER                       0x0000003

#define VER_SERVER_NT                       0x80000000
#define VER_WORKSTATION_NT                  0x40000000
#define VER_SUITE_SMALLBUSINESS             0x00000001
#define VER_SUITE_ENTERPRISE                0x00000002
#define VER_SUITE_BACKOFFICE                0x00000004
#define VER_SUITE_COMMUNICATIONS            0x00000008
#define VER_SUITE_TERMINAL                  0x00000010
#define VER_SUITE_SMALLBUSINESS_RESTRICTED  0x00000020
#define VER_SUITE_EMBEDDEDNT                0x00000040
#define VER_SUITE_DATACENTER                0x00000080
#define VER_SUITE_SINGLEUSERTS              0x00000100
#define VER_SUITE_PERSONAL                  0x00000200
#define VER_SUITE_BLADE                     0x00000400

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// COsVerInfo class
//

// constructor/destructor
COsVerInfo::COsVerInfo() : m_bIsExtendefOsVersionInfo(false)
{
    ::memset( &m_osVerInfo, 0, sizeof(m_osVerInfo));
}

COsVerInfo::~COsVerInfo()
{
}

// second level initialization
void COsVerInfo::Init() // exception
{
    m_osVerInfo.dwOSVersionInfoSize = sizeof(OSVERSIONINFOEX);
    m_bIsExtendefOsVersionInfo = ::GetVersionEx((OSVERSIONINFO*)&m_osVerInfo) != FALSE;

    if ( !m_bIsExtendefOsVersionInfo )
    {
        m_osVerInfo.dwOSVersionInfoSize = sizeof(OSVERSIONINFO);

        if ( !GetVersionEx((OSVERSIONINFO*)&m_osVerInfo) )
            VRF_WIN_ERROR(::GetLastError()); // exception
    }
}

EOsType COsVerInfo::GetType()
{
    EOsType enOsType = enOsUnknown;
    
    switch(_GetPlatformID())
    {
        case VER_PLATFORM_WIN32s:
        {
            enOsType = enOsWin32s;
            break;
        }
        case VER_PLATFORM_WIN32_WINDOWS:
        {
            if( GetMajorVersion() == 4)
            {
                if (GetMinorVersion() == 0)
                    enOsType = enOsWin95;

                else if (GetMinorVersion() == 10)
                    enOsType = enOsWin98;

                else if (GetMinorVersion() == 90)
                    enOsType = enOsWinMe;
            }
            break;
        }
        case VER_PLATFORM_WIN32_NT:
        {
            if ( GetMajorVersion() <= 4 )
                enOsType = enOsNT4;

            else if ( GetMajorVersion() == 5 )
            {
                if (GetMinorVersion() == 0)
                    enOsType = enOsW2K;

                else if (GetMinorVersion() == 1)
                    enOsType = enOsXP;

                else if (GetMinorVersion() == 2)
                    enOsType = enOsDotNetServer;
            }
            break;
        }
        /*
        case VER_PLATFORM_WIN32_CE:
        {
            enOsType = enOsWinCE;
            break;
        }
        */
        default: enOsType = enOsUnknown;
    }
    
    return enOsType;
}


void COsVerInfo::GetDescription(CString* pstrOsDescr) // exception
{
    ASSERT_ADDRESS(pstrOsDescr, CString);

    TPGetOsInfo pfnGetInfo = NULL; // will point to appropriate OS info function

    switch ( GetType() )
    {
        case enOsWin95:        pfnGetInfo = &COsVerInfo::_GetWin95Info; break;
        case enOsWin98:        pfnGetInfo = &COsVerInfo::_GetWin98Info; break;
        case enOsWinMe:        pfnGetInfo = &COsVerInfo::_GetWinMeInfo; break;
        case enOsNT4:          pfnGetInfo = &COsVerInfo::_GetNT4Info; break;
        case enOsW2K:          pfnGetInfo = &COsVerInfo::_GetW2KInfo; break;
        case enOsXP:           pfnGetInfo = &COsVerInfo::_GetXPInfo; break;
        case enOsDotNetServer: pfnGetInfo = &COsVerInfo::_GetDotNetSInfo; break;
        case enOsWin32s:       pfnGetInfo = &COsVerInfo::_GetWin32SInfo; break;
        case enOsWinCE:        pfnGetInfo = &COsVerInfo::_GetWinCEInfo; break;
        default:               pfnGetInfo = &COsVerInfo::_GetDefaultInfo; break;
    }

    CString strOsName;
    CString strOsProductInfo;

    ASSERT(pfnGetInfo != NULL);
    (this->*pfnGetInfo)(&strOsName, &strOsProductInfo); // exception. Call the function

    pstrOsDescr->Format(
        _T("'%s%s' (%s), ver. %d.%d, build %d"),
        strOsName, 
        strOsProductInfo.IsEmpty()? _T(""): _T(" ") + strOsProductInfo,
        m_osVerInfo.szCSDVersion, 
        GetMajorVersion(), 
        GetMinorVersion(),
        GetBuildNumber()
        ); // exception
}

EOsProductType COsVerInfo::_GetProductType() const
{
    if (m_bIsExtendefOsVersionInfo)
    {
        if ( _GetPlatformID() == VER_NT_WORKSTATION )
            return enNtWorkstation;
        else if ( _GetPlatformID() == VER_NT_DOMAIN_CONTROLLER )
            return enNtDomainController;
        else if( _GetPlatformID() == VER_NT_SERVER )
            return enNtServer;
    }
    else
    {
        CRegKey RegKey;
        DWORD dwErr = RegKey.Open(
            HKEY_LOCAL_MACHINE, 
            _T("SYSTEM\\CurrentControlSet\\Control\\ProductOptions"),
            KEY_QUERY_VALUE
            );

        if (ERROR_SUCCESS == dwErr)
        {
            TCHAR szProductType[32];
            DWORD dwBufLen;
            
            dwBufLen = COUNTOF(szProductType) - 1;
            szProductType[COUNTOF(szProductType) - 1] = _T('\x0');

#if _MSC_VER < 1300
            // for Microsoft Visual C++ 6.0 and early
            dwErr = RegKey.QueryValue(_T("ProductType"), szProductType, &dwBufLen);
#else
            // for Microsoft Visual C++ .NET and later
            NOT_TESTED1(_PAVEL_); // never tested
            dwErr = RegKey.QueryValue(_T("ProductType"), NULL, szProductType, &dwBufLen);
#endif
            if (ERROR_SUCCESS == dwErr)
            {
                if( _tcsicmp( _T("WINNT"), szProductType) == 0 )
                    return enNtWorkstation;
                else if ( _tcsicmp(_T("SERVERNT"), szProductType) == 0 )
                    return enNtServer;
            }
        }
    }
    
    return enUnknownOsProductType;
}

// specific OS helpers
void COsVerInfo::_GetWin95Info(CString* pstrOsName, CString* pstrOsProductInfo) // exception
{
    ASSERT_ADDRESS(pstrOsName, CString);
    ASSERT_ADDRESS(pstrOsProductInfo, CString);

    *pstrOsName = _T("Microsoft Windows 95"); // exception
    pstrOsProductInfo->Empty();
}

void COsVerInfo::_GetWin98Info(CString* pstrOsName, CString* pstrOsProductInfo) // exception
{
    ASSERT_ADDRESS(pstrOsName, CString);
    ASSERT_ADDRESS(pstrOsProductInfo, CString);

    *pstrOsName = _T("Microsoft Windows 98"); // exception
    pstrOsProductInfo->Empty();
}

void COsVerInfo::_GetWinMeInfo(CString* pstrOsName, CString* pstrOsProductInfo) // exception
{
    ASSERT_ADDRESS(pstrOsName, CString);
    ASSERT_ADDRESS(pstrOsProductInfo, CString);

    *pstrOsName = _T("Microsoft Windows Me"); // exception
    pstrOsProductInfo->Empty();
}

void COsVerInfo::_GetNT4Info(CString* pstrOsName, CString* pstrOsProductInfo) // exception
{
    ASSERT_ADDRESS(pstrOsName, CString);
    ASSERT_ADDRESS(pstrOsProductInfo, CString);

    *pstrOsName = _T("Microsoft Windows NT"); // exception

    if ( _GetProductType() == enNtWorkstation )
        *pstrOsProductInfo = _T("Workstation"); // exception

    else if ( _GetProductType() == enNtServer )
        *pstrOsProductInfo = _T("Server"); // exception
}

void COsVerInfo::_GetW2KInfo(CString* pstrOsName, CString* pstrOsProductInfo) // exception
{
    ASSERT_ADDRESS(pstrOsName, CString);
    ASSERT_ADDRESS(pstrOsProductInfo, CString);

    *pstrOsName = _T("Microsoft Windows 2000"); // exception

    if ( _GetProductType() == enNtWorkstation )
        *pstrOsProductInfo = _T("Professional"); // exception

    else if ( _GetProductType() == enNtServer )
    {
        if ( m_bIsExtendefOsVersionInfo )
        {
            if ( _GetSuiteMask() & VER_SUITE_DATACENTER )
                *pstrOsProductInfo = _T("Datacenter"); // exception

            else if ( _GetSuiteMask() & VER_SUITE_ENTERPRISE )
                *pstrOsProductInfo = _T("Advanced"); // exception
            
            if ( _GetSuiteMask() & VER_SUITE_TERMINAL )
            {
                if ( !pstrOsProductInfo->IsEmpty() )
                    *pstrOsProductInfo += _T(" "); // exception

                *pstrOsProductInfo += _T("Terminal"); // exception
            }
        }

        if ( !pstrOsProductInfo->IsEmpty() )
            *pstrOsProductInfo += _T(" "); // exception

        *pstrOsProductInfo = _T("Server"); // exception
    }
}

void COsVerInfo::_GetXPInfo(CString* pstrOsName, CString* pstrOsProductInfo) // exception
{
    ASSERT_ADDRESS(pstrOsName, CString);
    ASSERT_ADDRESS(pstrOsProductInfo, CString);

    *pstrOsName = _T("Microsoft Windows XP"); // exception

    if ( _GetProductType() == enNtWorkstation )
    {
        if ( m_bIsExtendefOsVersionInfo && VER_SUITE_PERSONAL == _GetSuiteMask() )
            *pstrOsProductInfo = _T("Home Edition"); // exception

        else
            *pstrOsProductInfo = _T("Professional"); // exception
    }

    else if ( _GetProductType() == enNtServer )
        *pstrOsProductInfo = _T("Server"); // exception
}

void COsVerInfo::_GetDotNetSInfo(CString* pstrOsName, CString* pstrOsProductInfo) // exception
{
    ASSERT_ADDRESS(pstrOsName, CString);
    ASSERT_ADDRESS(pstrOsProductInfo, CString);

    *pstrOsName = _T("Microsoft Windows .Net"); // exception

    if ( m_bIsExtendefOsVersionInfo )
    {
        if ( _GetSuiteMask() & VER_SUITE_DATACENTER )
            *pstrOsProductInfo = _T("Datacenter"); // exception

        else if ( _GetSuiteMask() & VER_SUITE_ENTERPRISE )
            *pstrOsProductInfo = _T("Advanced"); // exception

        if ( _GetSuiteMask() & VER_SUITE_TERMINAL )
        {
            if ( !pstrOsProductInfo->IsEmpty() )
                *pstrOsProductInfo += _T(" "); // exception

            *pstrOsProductInfo += _T("Terminal"); // exception
        }
    }

    if ( !pstrOsProductInfo->IsEmpty() )
        *pstrOsProductInfo += _T(" "); // exception    

    *pstrOsProductInfo += _T("Server"); // exception
}

void COsVerInfo::_GetWin32SInfo(CString* pstrOsName, CString* pstrOsProductInfo) // exception
{
    ASSERT_ADDRESS(pstrOsName, CString);
    ASSERT_ADDRESS(pstrOsProductInfo, CString);

    *pstrOsName = _T("Microsoft Win32s"); // exception
    pstrOsProductInfo->Empty();
}

void COsVerInfo::_GetWinCEInfo(CString* pstrOsName, CString* pstrOsProductInfo) // exception
{
    ASSERT_ADDRESS(pstrOsName, CString);
    ASSERT_ADDRESS(pstrOsProductInfo, CString);

    *pstrOsName = _T("Microsoft Windows CE"); // exception
    pstrOsProductInfo->Empty();
}

void COsVerInfo::_GetDefaultInfo(CString* pstrOsName, CString* pstrOsProductInfo) // exception
{
    ASSERT_ADDRESS(pstrOsName, CString);
    ASSERT_ADDRESS(pstrOsProductInfo, CString);

    *pstrOsName = _T("Unknown OS"); // exception
    pstrOsProductInfo->Empty();
}
