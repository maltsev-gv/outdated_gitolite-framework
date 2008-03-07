/////////////////////////////////////////////////////////////////////////////////////////
// SID.h
//
// Implementation of Sequrity Identifier class
/////////////////////////////////////////////////////////////////////////////////////////
#include "StdAfx.h"

#include "SID.h"


//StLib
#include <AutoPtr.h>
#include <MemEx.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// local helper classes definition
//

//
// CHandleCloser
//
class CHandleCloser
{
public:
    // constructor/destructor
    NOTW CHandleCloser(HANDLE hHandle)
        :   m_hHandle(hHandle)
    {
    }
    
    NOTW ~CHandleCloser()
    {
        if (m_hHandle)
        {
            ::CloseHandle(m_hHandle);
            m_hHandle = NULL;
        }
    }

private:
    
    HANDLE m_hHandle;
};



/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CSID class
//

// second level initialization
void CSID::Init(PSID pSid) // exception
{
    ASSERT_ADDRESS(pSid, PSID);
    _Unint();
    DWORD dwsSID = ::GetLengthSid(pSid);
    if (!dwsSID)
        VRF_OS_ERROR(E_INVALIDARG); // exception
    CAutoAP <BYTE> apSID (new BYTE [dwsSID]); // exception
    VRF_MEMORY(MemCpy( apSID.Get(), pSid, dwsSID)); // exception
    _SetSid((PSID)apSID.Release());
}

void CSID::GetCurrentUserSID (CSID *pSID) // exception
{
    TOKEN_USER  *tokenUser = NULL;
    HANDLE      tokenHandle = NULL;
    DWORD       tokenSize;


    BOOL bRet = OpenProcessToken (GetCurrentProcess(), TOKEN_QUERY, &tokenHandle);
    if (!bRet)
    {
        VRF_OS_ERROR(HRESULT_FROM_WIN32(::GetLastError())); // exception
    }
    tokenSize = 0;
    CHandleCloser TokenCloser(tokenHandle);

    GetTokenInformation (tokenHandle,
                         TokenUser,
                         tokenUser,
                         0,
                         &tokenSize);
    if (tokenSize == 0)        
        VRF_OS_ERROR(E_FAIL); // exception
    
    CAutoAP <BYTE> apTokenUser(new BYTE [tokenSize]); // exception
    
    tokenUser = (TOKEN_USER *)apTokenUser.Get(); 
    
    bRet = GetTokenInformation (
        tokenHandle,
        TokenUser,
        tokenUser,
        tokenSize,
        &tokenSize
        );
    
    if (!bRet)
    {
        VRF_OS_ERROR(HRESULT_FROM_WIN32(::GetLastError())); // exception
    }
    
    
    pSID->Init(tokenUser->User.Sid); // exception
}


void CSID::GetPrincipalSID( CSID *pSid, LPCTSTR szPrincipalName, LPCTSTR szSystemName/*NULL*/) // exception
{
    SID_NAME_USE eUse;
    TCHAR        szDomain [_MAX_PATH];
    DWORD        dwsSID = 0;
    
    DWORD        dwsDomain = sizeof(szDomain);
    ASSERT_ADDRESS(pSid, CSID);
    ASSERT_STRING(szPrincipalName);
#ifdef _DEBUG
    if (szSystemName)
    {
        ASSERT_STRING(szSystemName);
    }
#endif
    
#ifdef _DEBUG
    TRY
    {
#endif

    if (!pSid)
        VRF_OS_ERROR(E_INVALIDARG);// exception

    ::LookupAccountName(
        szSystemName,
        szPrincipalName,
        NULL,
        &dwsSID,
        szDomain,
        &dwsDomain,
        &eUse
        );

    DWORD dwErr = GetLastError();
    if (ERROR_INSUFFICIENT_BUFFER != dwErr)
        VRF_OS_ERROR(HRESULT_FROM_WIN32(dwErr));// exception

    CAutoAP<BYTE> apSid(new BYTE [dwsSID]);// exception
    
    dwsDomain = sizeof(szDomain);
    BOOL bRet = ::LookupAccountName(
        szSystemName,
        szPrincipalName,
        (PSID)apSid.Get(),
        &dwsSID,
        szDomain,
        &dwsDomain,
        &eUse
        );
    if (!bRet)
        VRF_OS_ERROR(HRESULT_FROM_WIN32(::GetLastError()));// exception
    pSid->_SetSid(apSid.Release());

#ifdef _DEBUG
    }
    CATCH_ALL(e)
    {
        CString str;
        // TODO: bad style, extract exception code!
        str.Format(_T("CSID::GetPrincipalSID: Exception CATCHED! <%d>"), ::GetLastError());
        ::OutputDebugString( str);
        THROW_LAST();
    }
    END_CATCH_ALL
#endif
}

void CSID::_MakeWellKnownSID(
    CSID *pSid,
    SID_IDENTIFIER_AUTHORITY *pSidAuthority,
    BYTE btnSubAuthorities,
    DWORD dwSubAuthority0/* = 0*/,
    DWORD dwSubAuthority1/* = 0*/,
    DWORD dwSubAuthority2/* = 0*/,
    DWORD dwSubAuthority3/* = 0*/,
    DWORD dwSubAuthority4/* = 0*/,
    DWORD dwSubAuthority5/* = 0*/,
    DWORD dwSubAuthority6/* = 0*/,
    DWORD dwSubAuthority7/* = 0*/) // exception
{
    PSID pWellKnownSID;
    BOOL bRet = ::AllocateAndInitializeSid(
        pSidAuthority, 
        btnSubAuthorities,
        dwSubAuthority0,
        dwSubAuthority1,
        dwSubAuthority2,
        dwSubAuthority3,
        dwSubAuthority4,
        dwSubAuthority5,
        dwSubAuthority6,
        dwSubAuthority7,
        &pWellKnownSID 
        );
    if (!bRet)
        VRF_OS_ERROR(HRESULT_FROM_WIN32(::GetLastError())); // exception
    
    TRY
    {
        pSid->Init(pWellKnownSID); // exception
    }
    CATCH_ALL(e)
    {    
        FreeSid(pWellKnownSID); // free pEveryoneSID...
        THROW_LAST(); // exception
    }
    END_CATCH_ALL

        ::FreeSid(pWellKnownSID);
}

void CSID::GetEveryoneWellKnownSID(CSID *pSid) // exception
{
    SID_IDENTIFIER_AUTHORITY SIDAuthWorld = SECURITY_WORLD_SID_AUTHORITY;
    _MakeWellKnownSID( pSid, &SIDAuthWorld, 1, SECURITY_WORLD_RID); // exception
}


void CSID::GetSystemWellKnownSID(CSID *pSid) // exception
{
    SID_IDENTIFIER_AUTHORITY SIDAuthWorld = SECURITY_NT_AUTHORITY;
    _MakeWellKnownSID( pSid, &SIDAuthWorld, 1, SECURITY_LOCAL_SYSTEM_RID); // exception
}

void CSID::GetInteractiveWellKnownSID(CSID *pSid) // exception
{
    SID_IDENTIFIER_AUTHORITY SIDAuthWorld = SECURITY_NT_AUTHORITY;
    _MakeWellKnownSID( pSid, &SIDAuthWorld, 1, SECURITY_INTERACTIVE_RID); // exception
}

void CSID::GetAdminsGroupWellKnownSID(CSID *pSid) // exception
{
    SID_IDENTIFIER_AUTHORITY SIDAuthWorld = SECURITY_NT_AUTHORITY;
    _MakeWellKnownSID( 
		pSid, 
		&SIDAuthWorld, 2, 
		SECURITY_BUILTIN_DOMAIN_RID, 
		DOMAIN_ALIAS_RID_ADMINS
		); // exception
}

