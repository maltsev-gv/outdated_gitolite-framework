/////////////////////////////////////////////////////////////////////////////////////////
//
//	created:	24:3:2005   10:25
//	filename:	AclCopyRemoteHelper.cpp
//	
//	purpose:	CAclCopyRemoteHelper implementation
//
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "AclCopyRemoteHelper.h"
#include "errbufi.h"
#include "malloc.h"

#include "WinNetWk.h"
#pragma comment(lib, "Mpr.lib") // this is for WinNetWk.h

// construction/destruction
CAclCopyRemoteHelper::CAclCopyRemoteHelper()
{
	//
	// caution: this initialization is valid only 
	// if CAclCopyRemoteHelper does not have virtual table 
	// 
	ZeroMemory(this, sizeof(*this));
}

CAclCopyRemoteHelper::~CAclCopyRemoteHelper()
{
	_Cleanup();
}

PSID _inlMakeWellknownSid(
    SID_IDENTIFIER_AUTHORITY *pSidAuthority,
    BYTE  btnSubAuthorities,
    DWORD dwSubAuthority0 = 0,
    DWORD dwSubAuthority1 = 0,
    DWORD dwSubAuthority2 = 0,
    DWORD dwSubAuthority3 = 0,
    DWORD dwSubAuthority4 = 0,
    DWORD dwSubAuthority5 = 0,
    DWORD dwSubAuthority6 = 0,
    DWORD dwSubAuthority7 = 0)                          
{
    PSID pWellKnownSID = NULL;
    if(! ::AllocateAndInitializeSid(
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
        &pWellKnownSID) )
    {
        if( pWellKnownSID )
            ::FreeSid( pWellKnownSID );
        return NULL;
    }
    return pWellKnownSID;
}

PSID CAclCopyRemoteHelper::GetStdAccountSid(EStdAccount i_eStdAcc)
{
    PSID pSid = NULL;
    switch( i_eStdAcc ) 
    {
    case eStdAccEveryone:
        {
            // S-1-1-0
            SID_IDENTIFIER_AUTHORITY SIDAuthWorld = SECURITY_WORLD_SID_AUTHORITY;
            pSid = _inlMakeWellknownSid( &SIDAuthWorld, 1, SECURITY_WORLD_RID); 
        }
    	break;
        /*
    case eStdGuest:
        {
            // S-1-5-<domain>-1F5
            SID_IDENTIFIER_AUTHORITY SIDAuthWorld = SECURITY_NT_AUTHORITY;
            pSid = _inlMakeWellknownSid( 
                &SIDAuthWorld, 2, 
                SECURITY_BUILTIN_DOMAIN_RID,
                DOMAIN_USER_RID_GUEST); 
        }
    	break;
    case eStdAdministrator:
        {
            // S-1-5-<domain>-1F4
            // for example : "S-1-5-21-1801674531-602609370-839522115-500   (500=1F4)

            SID_IDENTIFIER_AUTHORITY SIDAuthWorld = SECURITY_NT_AUTHORITY;
            pSid = _inlMakeWellknownSid( 
                &SIDAuthWorld, 2, 
                SECURITY_BUILTIN_DOMAIN_RID,
                DOMAIN_USER_RID_ADMIN); 
        }
    	break;
        */
    case eStdAdministrators:
        {
            // S-1-5-20-220
            SID_IDENTIFIER_AUTHORITY SIDAuthWorld = SECURITY_NT_AUTHORITY;
            pSid = _inlMakeWellknownSid( 
                &SIDAuthWorld, 2, 
                SECURITY_BUILTIN_DOMAIN_RID, 
                DOMAIN_ALIAS_RID_ADMINS); 
        }
    	break;
    }

    return  pSid; 
}

bool CAclCopyRemoteHelper::GetStdUserName(EStdAccount i_eStdAcc, 
        LPCTSTR i_strSystemPath, LPTSTR o_strUser, DWORD i_dwUserBufLen)
{
    PSID pSid = GetStdAccountSid(i_eStdAcc);

    if( NULL == pSid )
        return FALSE;

    TCHAR strMachine[128];
    if( !DetermineTheMachine(i_strSystemPath, strMachine, 128) )
    {
        ::FreeSid(pSid);
        return false;
    }

	TCHAR strDomainName[128];
	DWORD dwTmp1 = 128;
	SID_NAME_USE eNameUse;

    BOOL bRetVal = ::LookupAccountSid(	
            strMachine[0] ? strMachine : NULL,
		    pSid,
		    o_strUser, &i_dwUserBufLen,
		    strDomainName, &dwTmp1,
		    &eNameUse);

    ::FreeSid(pSid);

    return bRetVal ? true : false;
}

bool CAclCopyRemoteHelper::CopyPermissions(LPCTSTR i_lpcszSrc, LPCTSTR i_lpcszDst, 
	bool i_bCopyEveryone, CErrorBufI* i_pErr)
{
    PSID psidOwner;		    // owner SID
    PSID psidGroup;		    // primary group SID
    PACL pDaclSrc;			// DACL
    PACL pDaclDst;			// DACL
    PSECURITY_DESCRIPTOR pSecSrc = NULL;
    PSECURITY_DESCRIPTOR pSecDst = NULL;

	if ( 
		ERROR_SUCCESS != ::GetNamedSecurityInfo(
		    (LPTSTR)i_lpcszSrc, 
		    SE_FILE_OBJECT, 
            DACL_SECURITY_INFORMATION |
            GROUP_SECURITY_INFORMATION |
            OWNER_SECURITY_INFORMATION,    
            &psidOwner, &psidGroup,
		    &pDaclSrc, NULL, &pSecSrc)
	   ) 
        return false;

    // getting destination DACL to merge with source DACL
	if ( 
		ERROR_SUCCESS != ::GetNamedSecurityInfo(
		    (LPTSTR)i_lpcszDst, 
		    SE_FILE_OBJECT, 
            DACL_SECURITY_INFORMATION,    
            NULL, NULL,
		    &pDaclDst, NULL, &pSecDst)
	   ) 
    {
        if ( pSecSrc )
            LocalFree(pSecSrc);
        return false;
    }

    bool bRetVal = _InitForCopyPermissions(
		    psidOwner, 
		    psidGroup,
		    pDaclSrc,
            pDaclDst,
		    i_lpcszSrc, 
		    i_lpcszDst,
            i_bCopyEveryone,
		    i_pErr);

    if( bRetVal && _GetDstSecInfo())
    {
        if( ERROR_SUCCESS != ::SetNamedSecurityInfo(
            (LPTSTR)i_lpcszDst, 
            SE_FILE_OBJECT, 
            _GetDstSecInfo(),
            _GetDstOwnerSid(),
            _GetDstGroupSid(),
            _GetDstDacl(),
            NULL))
        {
            if(i_pErr)
            {
                TCHAR strBuf[1024];
                wsprintf(strBuf, _T("Failed ::SetNamedSecurityInfo with error %d"), 
                    GetLastError());
                i_pErr->AddError(strBuf);
            }
            bRetVal = false;
        }
    }

    // free resources
    if ( pSecSrc )
        LocalFree(pSecSrc);

    if ( pSecDst )
        LocalFree(pSecDst);

    return bRetVal; 
}

bool CAclCopyRemoteHelper::SetPermissionsByName(
        LPCTSTR i_lpcszDst, 
        LPCTSTR i_strUser, 
        DWORD   i_dwPermissions,
        DWORD   i_dwInheritance,
        CErrorBufI* i_pErr)
{
    PACL pDaclDst;			// DACL
    PSECURITY_DESCRIPTOR pSecDst = NULL;

	if ( 
		ERROR_SUCCESS != ::GetNamedSecurityInfo(
		    (LPTSTR)i_lpcszDst, 
		    SE_FILE_OBJECT, 
            DACL_SECURITY_INFORMATION,
            NULL, NULL,
		    &pDaclDst, NULL, &pSecDst)
	   ) 
        return false;

    bool bRetVal = _InitForSetByName(
            i_strUser,
            i_dwPermissions,
            i_dwInheritance,
            pDaclDst,
		    i_lpcszDst,
		    i_pErr);

    if( bRetVal && _GetDstSecInfo())
    {
        if( ERROR_SUCCESS != ::SetNamedSecurityInfo(
            (LPTSTR)i_lpcszDst, 
            SE_FILE_OBJECT, 
            DACL_SECURITY_INFORMATION,
            NULL,
            NULL,
            _GetDstDacl(),
            NULL))
        {
            if(i_pErr)
            {
                TCHAR strBuf[1024];
                wsprintf(strBuf, _T("Failed ::SetNamedSecurityInfo with error %d"), 
                    GetLastError());
                i_pErr->AddError(strBuf);
            }
            bRetVal = false;
        }
    }

    if ( pSecDst )
        LocalFree(pSecDst);

    return bRetVal; 
}

bool CAclCopyRemoteHelper::SetInheritance(
        LPCTSTR i_lpcszDst, 
        bool i_bSet,
        CErrorBufI* i_pErr)
{
    i_lpcszDst;
    i_bSet;
    i_pErr;

    /*
    PACL pDaclDst;			// DACL
    PSECURITY_DESCRIPTOR pSecDst = NULL;

	if ( 
		ERROR_SUCCESS != ::GetNamedSecurityInfo(
		    (LPTSTR)i_lpcszDst, 
		    SE_FILE_OBJECT, 
            DACL_SECURITY_INFORMATION,
            NULL, NULL,
		    &pDaclDst, NULL, &pSecDst)
	   ) 
        return false;

    SECURITY_INFORMATION oSecInfo = DACL_SECURITY_INFORMATION;
    if( i_bSet )
        oSecInfo |= UNPROTECTED_DACL_SECURITY_INFORMATION;
    else
        oSecInfo |= PROTECTED_DACL_SECURITY_INFORMATION;

    bool bRetVal = true;
    if( ERROR_SUCCESS != ::SetNamedSecurityInfo(
            (LPTSTR)i_lpcszDst, 
            SE_FILE_OBJECT, 
            oSecInfo,
            NULL,
            NULL,
            pDaclDst,
            NULL))
        {
            if(i_pErr)
            {
                TCHAR strBuf[1024];
                wsprintf(strBuf, _T("Failed ::SetNamedSecurityInfo with error %d"), 
                    GetLastError());
                i_pErr->AddError(strBuf);
            }
            bRetVal = false;
        }

    if ( pSecDst )
        LocalFree(pSecDst);

    return bRetVal; 
    */

    // not implemented yet
    return false;
}

// assume that input string io_strUNCPath has following form:
// '\\someserver\somedir\somefile.ext'
// 
bool inlCutOffTheRootServer(LPTSTR io_strUNCPath)
{
	int nLen = lstrlen(io_strUNCPath);
	if(	nLen <= 2 || 
		io_strUNCPath[0] != _T('\\') || 
		io_strUNCPath[1] != _T('\\'))
		return false;

	for(io_strUNCPath += 2; *io_strUNCPath; io_strUNCPath++)
		if(*io_strUNCPath == _T('\\'))
		{
			*io_strUNCPath = _T('\0');
			break;
		}

	return true;		
}

bool CAclCopyRemoteHelper::DetermineTheMachine(LPCTSTR i_strByPathName, 
		LPTSTR o_strMachineBuffer, int i_nMachineBufferLen)
{
	o_strMachineBuffer[0] = _T('\0');

	// process invalid pathname len separately

	// assume that this is like that 'c:\somedir\somefile.ext'
	// here could be mapped network drive
	if(i_strByPathName[1] == _T(':'))
	{
		if(!_FindShareNameByDriveLetter(i_strByPathName[0], 
			o_strMachineBuffer, i_nMachineBufferLen))
			return false;
	}
	else
	// assume that this is like that '\\someserver\somedir\somefile.ext'
		lstrcpyn(o_strMachineBuffer, i_strByPathName, i_nMachineBufferLen);

	if(o_strMachineBuffer[0] && 
		!inlCutOffTheRootServer(o_strMachineBuffer))
		return false;

	return true;
}

PACL CAclCopyRemoteHelper::_GetDstDacl()
{
	return m_paclDstDacl;
}

PSID CAclCopyRemoteHelper::_GetDstOwnerSid()
{
	return m_psidDstOwner;
}

PSID CAclCopyRemoteHelper::_GetDstGroupSid()
{
	return m_psidDstGroup;
}

SECURITY_INFORMATION CAclCopyRemoteHelper::_GetDstSecInfo()
{
    SECURITY_INFORMATION nSecInfo = 0;

	if(_GetDstDacl())
		nSecInfo |= DACL_SECURITY_INFORMATION;

	if(_GetDstOwnerSid())
		nSecInfo |=   OWNER_SECURITY_INFORMATION;

	if(_GetDstGroupSid())
		nSecInfo |=   GROUP_SECURITY_INFORMATION;

	return nSecInfo;
}

// second level initialization
bool CAclCopyRemoteHelper::_InitForCopyPermissions(
		PSID i_psidSrcOwner,
		PSID i_psidSrcGroup,
		PACL i_paclSrcDacl, 
		PACL i_paclDstDacl, 
		LPCTSTR i_lpcszSrc, 
		LPCTSTR i_lpcszDst,
        bool i_bCopyEveryone,
		CErrorBufI* i_pErr)
{
	_Cleanup();

	// first of all we need to determine 
	// source and target machines 
	if(!DetermineTheMachine(i_lpcszSrc, m_strSrcMachine, MAX_PATH))
		return false;	
	if(!DetermineTheMachine(i_lpcszDst, m_strDstMachine, MAX_PATH))
		return false;	

	// save source pointers
	m_paclSrcDacl =  i_paclSrcDacl;
	m_psidSrcOwner = i_psidSrcOwner;
	m_psidSrcGroup = i_psidSrcGroup;

	EXPLICIT_ACCESS* pExplAccSrc;
	EXPLICIT_ACCESS* pExplAccDst;
    ULONG ulSrcCount;
    ULONG ulDstCount;

	// get explicit entries list from the ACL
	if( ERROR_SUCCESS != 
		::GetExplicitEntriesFromAcl(i_paclSrcDacl, &ulSrcCount, &pExplAccSrc))
		return false;

	if( ERROR_SUCCESS != 
		::GetExplicitEntriesFromAcl(i_paclDstDacl, &ulDstCount, &pExplAccDst))
    {
        if( pExplAccSrc )
		    LocalFree(pExplAccSrc);
		return false;
    }

    bool bRetVal = true;

	if( pExplAccSrc || pExplAccDst )
	{
        bRetVal = _FillCopyPermissionsData(pExplAccSrc, ulSrcCount, 
            pExplAccDst, ulDstCount, 0, i_pErr);

        if ( bRetVal )
        if ( _MergeCopyPermissionsData() )
        {
            //
            //  skip everyone if desired
            //
            
            if( !i_bCopyEveryone )
            {
                CString strEveryone;
                if( !GetStdUserName(eStdAccEveryone, i_lpcszDst, 
                    strEveryone.GetBufferSetLength(128), 128 ) )
                    bRetVal = false;
                strEveryone.ReleaseBuffer();
                
                if( bRetVal )
                    _DisableAccount(strEveryone, true);
            }
            
            if( bRetVal ) 
                bRetVal = _ConstructDstAcl();
        }
    }

	// owner SID
	if(	bRetVal && m_psidSrcOwner )
		bRetVal = _GetDstSid(&m_psidDstOwner, m_psidSrcOwner, NULL, 0);

	// group SID
	if(	bRetVal && m_psidSrcGroup )
		bRetVal = _GetDstSid(&m_psidDstGroup, m_psidSrcGroup, NULL, 0);

    if ( pExplAccSrc ) 
        LocalFree(pExplAccSrc);
    if ( pExplAccDst ) 
        LocalFree(pExplAccDst);

	return bRetVal;
}

// second level initialization
bool CAclCopyRemoteHelper::_InitForSetByName(
        LPCTSTR i_strUser, 
        DWORD   i_dwPermissions,
        DWORD   i_dwInheritance,
		PACL i_paclDstDacl, 
		LPCTSTR i_lpcszDst,
		CErrorBufI* i_pErr)
{
	_Cleanup();

	// first of all we need to determine 
	// source and target machines 
	if(!DetermineTheMachine(i_lpcszDst, m_strDstMachine, MAX_PATH))
		return false;	

	// save source pointers
	m_paclSrcDacl =  NULL;
	m_psidSrcOwner = NULL;
	m_psidSrcGroup = NULL;

	EXPLICIT_ACCESS* pExplAccDst;
    ULONG ulDstCount;

	// get explicit entries list from the ACL
	if( ERROR_SUCCESS != 
		::GetExplicitEntriesFromAcl(i_paclDstDacl, &ulDstCount, &pExplAccDst))
		return false;

    bool bRetVal = true;
        // reserve 1 entry
        _FillCopyPermissionsData(NULL, 0, pExplAccDst, ulDstCount, 1, i_pErr);

    if ( bRetVal )
    {
        bRetVal = 
            _SetDataPermByName(i_strUser, i_dwPermissions, i_dwInheritance, i_pErr);
            if( bRetVal )
                bRetVal = _ConstructDstAcl();
    }
        
    if ( pExplAccDst ) 
        LocalFree(pExplAccDst);

	return bRetVal;
}

void CAclCopyRemoteHelper::_Cleanup()
{
	// release all allocated memory
	// m_pCopyPermissions
	if(m_pCopyPermissions)
	{
		for(ULONG i=0; i<m_ulAceCount; i++ )
		{
			if(m_pCopyPermissions[i].m_psidDst)
				HeapFree(GetProcessHeap(), 0, m_pCopyPermissions[i].m_psidDst);
		}

		HeapFree(GetProcessHeap(), 0, m_pCopyPermissions);
	}

	// and allocated SIDs and DACL
	if(m_paclDstDacl && m_paclDstDacl != m_paclSrcDacl)
		HeapFree(GetProcessHeap(), 0, m_paclDstDacl);

	if(m_psidDstOwner && m_psidDstOwner != m_psidSrcOwner)
		HeapFree(GetProcessHeap(), 0, m_psidDstOwner);

	if(m_psidDstGroup && m_psidDstGroup != m_psidSrcGroup)
		HeapFree(GetProcessHeap(), 0, m_psidDstGroup);
	
	//
	// caution: this initialization is valid only 
	// if CAclCopyRemoteHelper does not have virtual table 
	// 
	ZeroMemory(this, sizeof(*this));
}

LPCTSTR CAclCopyRemoteHelper::_GetSrcMachine()
{
	return m_strSrcMachine[0] ? m_strSrcMachine : NULL;
}

LPCTSTR CAclCopyRemoteHelper::_GetDstMachine()
{
	return m_strDstMachine[0] ? m_strDstMachine : NULL;
}

bool CAclCopyRemoteHelper::_FillCopyPermissionsData(
    EXPLICIT_ACCESS* i_pExplAccSrc, 
    ULONG i_ulSrcCount,
    EXPLICIT_ACCESS* i_pExplAccDst, 
    ULONG i_ulDstCount,
    ULONG i_ulReserveCount,
	CErrorBufI* i_pErr)
{
	// ASSERT (NULL == m_pCopyPermissions);

    //------------------------------------------------------------
    // get total ACL entries count
    if ( NULL == i_pExplAccSrc )
        i_ulSrcCount = 0;
    if ( NULL == i_pExplAccDst )
        i_ulDstCount = 0;

    m_ulAceCount =  i_ulSrcCount + i_ulDstCount + i_ulReserveCount;

    //------------------------------------------------------------
	// allocate buffer for data needed to transfer permissions
	m_pCopyPermissions = 
		(_SCopyPermissionsItem*) HeapAlloc(GetProcessHeap(), 0, 
			m_ulAceCount * sizeof(_SCopyPermissionsItem));
	if( NULL == m_pCopyPermissions )
		return false;

    // by default all entries disabled :
	ZeroMemory(m_pCopyPermissions, m_ulAceCount * sizeof(_SCopyPermissionsItem));

    //------------------------------------------------------------
    // collect all entries
    if ( i_ulSrcCount )
    {
        if( !_FillCopyPermissionsDataPart(i_pExplAccSrc, i_ulSrcCount, 
            0, true, i_pErr) )
            return false;
    }

    if ( i_ulDstCount )
    {
        if( !_FillCopyPermissionsDataPart(i_pExplAccDst, i_ulDstCount, 
            i_ulSrcCount, false, i_pErr) )
            return false;
    }

	return true;
}

bool CAclCopyRemoteHelper::_FillCopyPermissionsDataPart(
    EXPLICIT_ACCESS* i_pExplAcc, 
    ULONG i_ulCount,
    ULONG i_ulPartStartIndex,
    bool    i_bSource,
	CErrorBufI* i_pErr)
{
    //------------------------------------------------------------
	// go thru all the explicit entries and put data into the 
	// m_pCopyPermissions array

    int j;
	for(ULONG i=0; i<i_ulCount; i++) 	
	{
		EXPLICIT_ACCESS* pExplAcc = i_pExplAcc+i;

		// currently ignore other then TRUSTEE_IS_SID kinds of TrusteeForm
		if(TRUSTEE_IS_SID != pExplAcc->Trustee.TrusteeForm)
		{
			if(i_pErr)
				i_pErr->AddError(_T("Trustee different form"));
			continue;
		}

		PSID pSid = (PSID) pExplAcc->Trustee.ptstrName;

        j = i + i_ulPartStartIndex;

		if(! _GetDstSid(
                &m_pCopyPermissions[j].m_psidDst, 
                pSid,
			    m_pCopyPermissions[j].m_strAccName, MAX_PATH) 
           )
			return false;

		if(NULL == m_pCopyPermissions[j].m_psidDst)
		{
            _LogUserDoesNotExist(i_pErr, m_pCopyPermissions[j].m_strAccName);
			continue;
		}

		m_pCopyPermissions[j].m_dwPermissions = 
			pExplAcc->grfAccessPermissions;
		m_pCopyPermissions[j].m_bGrantAccess =
			pExplAcc->grfAccessMode == GRANT_ACCESS;
		m_pCopyPermissions[j].m_dwInheritance =
			pExplAcc->grfInheritance;

        m_pCopyPermissions[j].m_bSourceUser = i_bSource;
	}

	return true;
}

// ACHTUNG -  this function returns not error but:
// true     : if data for destination DACL is available
// false    : there is no data for destination DACL
bool CAclCopyRemoteHelper::_MergeCopyPermissionsData()
{
	ULONG i;
    for(i = 0; i < m_ulAceCount; i++ )
    {
        // disabled without SID
	    if(NULL == m_pCopyPermissions[i].m_psidDst)
            continue;

        // reserved but not used entries
        if( _T('\0') == m_pCopyPermissions[i].m_strAccName[0] )
            continue;

        // by default enabled
        m_pCopyPermissions[i].m_bEnabled = true;

        // check only all destination users
        if ( m_pCopyPermissions[i].m_bSourceUser )
            continue;

        // disable current destination user
        // if there is source user with the same account name
        // see only source users
        for ( ULONG j = 0; j<m_ulAceCount; j++ )
        {
            // skip destination users
            if ( !m_pCopyPermissions[j].m_bSourceUser )
                continue;

            // i - destination user
            // j - source user

            if ( 0 == _tcscmp(m_pCopyPermissions[i].m_strAccName, 
                m_pCopyPermissions[j].m_strAccName) )
            {
                m_pCopyPermissions[i].m_bEnabled = false;
                break;        
            }
        }    
    }
    
    // check if there are enabled users at all
    for(i=0; i<m_ulAceCount; i++ )
	    if(m_pCopyPermissions[i].m_bEnabled)
            return true;

    return false;
}

void CAclCopyRemoteHelper::_DisableAccount(LPCTSTR i_strAcc, bool i_bSource)
{
    CString strAcc(i_strAcc);
    strAcc.MakeUpper();

    for(ULONG i=0; i<m_ulAceCount; i++ )
    {
        if( !m_pCopyPermissions[i].m_bEnabled )
            continue;

        if( m_pCopyPermissions[i].m_bSourceUser == i_bSource &&
            strAcc == m_pCopyPermissions[i].m_strAccName )
            m_pCopyPermissions[i].m_bEnabled = false;
    }
}

bool CAclCopyRemoteHelper::_SetDataPermByName(
        LPCTSTR i_strUser, 
        DWORD   i_dwPermissions,
        DWORD   i_dwInheritance,
        CErrorBufI* i_pErr)
{
    LPTSTR strUser = (LPTSTR) _alloca(lstrlen(i_strUser)+sizeof(TCHAR));
    lstrcpy(strUser, i_strUser);
    _tcsupr(strUser);

    _SCopyPermissionsItem* pUserItem = NULL;
    _SCopyPermissionsItem* pItemReserved = NULL;

    // find reserved and first user entry
    // and disable second user entry if any
    for(ULONG i=0; i<m_ulAceCount; i++ )
    {
        // reserved but not used entries
        if( _T('\0') == m_pCopyPermissions[i].m_strAccName[0] )
        {
            pItemReserved = &m_pCopyPermissions[i];
            continue;
        }

        // disabled without SID
        if(NULL == m_pCopyPermissions[i].m_psidDst)
            continue;
        
        // by default enabled
        m_pCopyPermissions[i].m_bEnabled = true;
        
        if( 0 == _tcscmp(m_pCopyPermissions[i].m_strAccName, strUser) )
        {
            if( NULL == pUserItem )
                pUserItem = &m_pCopyPermissions[i];
            else
                m_pCopyPermissions[i].m_bEnabled = false;
        }
    }

    // if deny all - simply disable all users entries if any
    if( 0 == i_dwPermissions )
    {
        if( pUserItem )
            pUserItem->m_bEnabled = false;
        return true;
    }

    //
    // here is adding permission 
    //
    // first check  if we already have user sid, 
    // if not, then use reserved entry ...
    //

    if ( NULL == pUserItem ) 
    {
		if(! _GetDstSid(
                &pItemReserved->m_psidDst, 
                i_strUser,
			    pItemReserved->m_strAccName, MAX_PATH) 
           )
			return false;

        if( NULL == pItemReserved->m_psidDst )
        {
            _LogUserDoesNotExist(i_pErr, pItemReserved->m_strAccName);
            return false;
        }

        pUserItem = pItemReserved;
    }

    // set permissions for this user
    pUserItem->m_bEnabled       = true;
    pUserItem->m_bGrantAccess   = true;
    pUserItem->m_bSourceUser    = false;
    pUserItem->m_dwPermissions  = i_dwPermissions;
    pUserItem->m_dwInheritance  = i_dwInheritance;

    return true;
}

void CAclCopyRemoteHelper::_LogUserDoesNotExist(
        CErrorBufI* i_pErr,
        LPCTSTR i_strAccountName)
{
    if ( NULL == i_pErr )
        return;

    TCHAR strBuf[1024];
    TCHAR strComputerName[128];

    // if local machine - then get it's network name
    if ( NULL == _GetDstMachine() ) 
    {
        DWORD dwLen = 128;
        ::GetComputerName(strComputerName, &dwLen);
    }
    else
        lstrcpyn(strComputerName, _GetDstMachine(), 128);
        
	wsprintf(strBuf, _T("Account '%s' does not exist in the '%s' machine"),
        i_strAccountName, strComputerName);

	i_pErr->AddError(strBuf);
}

bool CAclCopyRemoteHelper::_GetDstSid(PSID* o_ppRemoteSid, PSID i_pLocalSid, 
	LPTSTR o_strAccBuffer, int i_nAccBufferLen) 
{
	// temporary variables
	const int cnAccBufSize = 1024;
	TCHAR strAccName[cnAccBufSize];
	TCHAR strDomainName[cnAccBufSize];
	DWORD dwTmp1;
	DWORD dwTmp2;
	SID_NAME_USE eNameUse;

	// first get account name at the source machine
	// if this call fails - then return false

	dwTmp1 = cnAccBufSize;
	dwTmp2 = cnAccBufSize;
	if(!::LookupAccountSid(	
		_GetSrcMachine(),
		i_pLocalSid,
		strAccName, &dwTmp1,
		strDomainName, &dwTmp2,
		&eNameUse))
		return false;

	// if account name is empty than skip current ACE
	if(0 == dwTmp1)
		return true;

	if(o_strAccBuffer)
    {
		lstrcpyn(o_strAccBuffer, strAccName, i_nAccBufferLen);
        _tcsupr(o_strAccBuffer);
    }

	// then try to get corresponding SID from the target machine
	// if this call fails, than examine error code
	// to determine if this is account absence
	// in this case simply skip current ACE 
	dwTmp1 = 0;
	dwTmp2 = 0;
	if( !LookupAccountName(
			_GetDstMachine(),
			strAccName,
			NULL,	&dwTmp1,
			NULL,	&dwTmp2, &eNameUse))
	{
		DWORD dwErr = GetLastError(); 

		// ERROR_INSUFFICIENT_BUFFER - it's not error
		if( ERROR_INSUFFICIENT_BUFFER != dwErr )
		{
			// no such account at the destination machine
			if(ERROR_NONE_MAPPED == dwErr)
				return true;
			return false;
		}
	}

	// now we can allocate buffer for SID
	*o_ppRemoteSid = HeapAlloc( GetProcessHeap(), 0, dwTmp1);
	if( NULL == *o_ppRemoteSid )
		return false;

	// and get remote SID
	// here error will lead to the false-return
	if( !LookupAccountName(
			_GetDstMachine(),
			strAccName,
			*o_ppRemoteSid,	&dwTmp1,
			strDomainName,	&dwTmp2, &eNameUse))
		return false;

#ifdef _DEBUG
		// check yourself
		dwTmp1 = cnAccBufSize;
		dwTmp2 = cnAccBufSize;
		strAccName[0] = 0;
		strDomainName[0] = 0;
		LookupAccountSid(
			_GetDstMachine(),
			*o_ppRemoteSid,
			strAccName, &dwTmp1,
			strDomainName, &dwTmp2,
			&eNameUse);
#endif
	return true;
}

bool CAclCopyRemoteHelper::_GetDstSid(PSID* o_ppRemoteSid, LPCTSTR i_strUser, 
	LPTSTR o_strAccBuffer, int i_nAccBufferLen) 
{
	// temporary variables
	const int cnAccBufSize = 1024;
    TCHAR strAccName[cnAccBufSize] = { _T('\0') };
	TCHAR strDomainName[cnAccBufSize] = { _T('\0') };
	DWORD dwTmp1;
	DWORD dwTmp2;
	SID_NAME_USE eNameUse;

    lstrcpyn(strAccName, i_strUser, sizeof(strAccName) / sizeof(strAccName[0]));

	// first get account name at the source machine
	// if this call fails - then return false

	if(o_strAccBuffer)
    {
		lstrcpyn(o_strAccBuffer, i_strUser, i_nAccBufferLen);
        _tcsupr(o_strAccBuffer);
    }

	// then try to get corresponding SID from the target machine
	// if this call fails, than examine error code
	// to determine if this is account absence
	// in this case simply skip current ACE 
	dwTmp1 = 0;
	dwTmp2 = 0;
	if( !LookupAccountName(
			_GetDstMachine(),
			strAccName,
			NULL,	&dwTmp1,
			NULL,	&dwTmp2, &eNameUse))
	{
		DWORD dwErr = GetLastError(); 

		// ERROR_INSUFFICIENT_BUFFER - it's not error
		if( ERROR_INSUFFICIENT_BUFFER != dwErr )
		{
			// no such account at the destination machine
			if(ERROR_NONE_MAPPED == dwErr)
				return true;
			return false;
		}
	}

	// now we can allocate buffer for SID
	*o_ppRemoteSid = HeapAlloc( GetProcessHeap(), 0, dwTmp1);
	if( NULL == *o_ppRemoteSid )
		return false;

	// and get remote SID
	// here error will lead to the false-return
	if( !LookupAccountName(
			_GetDstMachine(),
			strAccName,
			*o_ppRemoteSid,	&dwTmp1,
			strDomainName,	&dwTmp2, &eNameUse))
		return false;

#ifdef _DEBUG
		// check yourself
		dwTmp1 = cnAccBufSize;
		dwTmp2 = cnAccBufSize;
		strAccName[0] = 0;
		strDomainName[0] = 0;
		LookupAccountSid(
			_GetDstMachine(),
			*o_ppRemoteSid,
			strAccName, &dwTmp1,
			strDomainName, &dwTmp2,
			&eNameUse);
#endif
	return true;
}

bool CAclCopyRemoteHelper::_ConstructDstAcl()
{
	UINT nLen = _EstimateDstAclSize();
	if(0 == nLen)
		return false;

	// allocate new ACL buffer
	PACL pDacl = (PACL) HeapAlloc(GetProcessHeap(), 0, nLen);
	if( NULL == pDacl )
		return false;

	// Initialize the ACL
	if (!::InitializeAcl(pDacl, nLen, ACL_REVISION))
	{
		HeapFree(GetProcessHeap(), 0, pDacl);
		return false;
	}

    // two times go thru data
	ULONG i = 0;
	for(i = 0; i<m_ulAceCount; i++) 	
	{
		if( false == m_pCopyPermissions[i].m_bEnabled )
			continue;

		if(false == m_pCopyPermissions[i].m_bGrantAccess)
		{
			if( !::AddAccessDeniedAceEx(pDacl, ACL_REVISION, 
					m_pCopyPermissions[i].m_dwInheritance,
					m_pCopyPermissions[i].m_dwPermissions,
					m_pCopyPermissions[i].m_psidDst))
            {
    			HeapFree(GetProcessHeap(), 0, pDacl);
   	    		return false;
            }
		}
	}			  

	for(i=0; i<m_ulAceCount; i++) 	
	{
		if( false == m_pCopyPermissions[i].m_bEnabled )
			continue;

		if(m_pCopyPermissions[i].m_bGrantAccess)
		{
			if( !::AddAccessAllowedAceEx(pDacl, ACL_REVISION, 
					m_pCopyPermissions[i].m_dwInheritance,
					m_pCopyPermissions[i].m_dwPermissions,
					m_pCopyPermissions[i].m_psidDst))
            {
    			HeapFree(GetProcessHeap(), 0, pDacl);
   	    		return false;
            }
        }
	}			  

	m_paclDstDacl = pDacl;

	return true;
}

ULONG CAclCopyRemoteHelper::_EstimateDstAclSize()
{
    // To calculate the size of an ACL, 
    // add sizeof(ACL) to the size of all the ACEs to be stored in the ACL. 
    // To calculate the size of an ACE, 
    // add the size of the ACE structure, such as sizeof(ACCESS_ALLOWED_ACE), 
    // to the length of the SID associated with the ACE, 
    // and then subtract the size of the SidStart member 
    // (which is part of both the ACE structure and the SID). 
    // Use the GetSidLength function to get the length of a specified SID

	ULONG lAclSize = sizeof(ACL);
	
	// Step through each SID
	for ( UINT i=0; i<m_ulAceCount; i++ )
	{
		// null values here acceptable, just skip them
        if (false == m_pCopyPermissions[i].m_bEnabled)
			continue;
			
		// If a SID isn't valid, then we bail
		if(!IsValidSid(m_pCopyPermissions[i].m_psidDst))
			return 0;
	
        ULONG lAceSize;
        
        if( m_pCopyPermissions[i].m_bGrantAccess )
            lAceSize = sizeof(ACCESS_ALLOWED_ACE);
        else
            lAceSize = sizeof(ACCESS_DENIED_ACE);

		// Get the SID's length
		lAceSize += ::GetLengthSid(m_pCopyPermissions[i].m_psidDst);
        lAceSize -= sizeof(DWORD);    		

        lAclSize += lAceSize;
	}      
	
	// Add in the ACL structure itself
	
	return lAclSize;
}

bool CAclCopyRemoteHelper::_FindShareNameByDriveLetter(TCHAR i_chDrive, 
	LPTSTR o_strShareName, int i_nShareNameBufLen)
{ 
	HANDLE hEnum;
	if(NO_ERROR != WNetOpenEnum(RESOURCE_CONNECTED, RESOURCETYPE_DISK,  
		0, NULL, &hEnum)) 
		return false;

	static const int cdwBufferSize = 16384;  // 16K is a good size
	
	// allocate buffer to enumerated structures
	LPNETRESOURCE lpnrLocal = 
		(LPNETRESOURCE) HeapAlloc(GetProcessHeap(), 0, cdwBufferSize);
	
	if(NULL == lpnrLocal)
	{
		WNetCloseEnum(hEnum);
		return false;
	}

	// drive letter in upper case
	TCHAR szDrive[2] = { i_chDrive, _T('\0') };
	_tcsupr(szDrive);

	DWORD dwResult = NO_ERROR;
	while ( NO_ERROR == dwResult ||
			ERROR_MORE_DATA == dwResult )
	{  
		// Initialize the buffer.
		ZeroMemory(lpnrLocal, cdwBufferSize);

		DWORD cEntries = DWORD(-1);        // entries number
		DWORD cbBuffer = cdwBufferSize;     

		// Call the WNetEnumResource function to continue
		//  the enumeration.
		dwResult = WNetEnumResource(hEnum,
			&cEntries,  // defined locally as -1
			lpnrLocal,  // LPNETRESOURCE
			&cbBuffer); // buffer size

		if( NO_ERROR == dwResult )
		for(DWORD i = 0; i < cEntries; i++)
			if( lpnrLocal[i].lpLocalName && 
				szDrive[0] == *_tcsupr(lpnrLocal[i].lpLocalName))
			{
				// emulate enumartion finishing
				dwResult = ERROR_NO_MORE_ITEMS; 
				// copy share name to the buffer o_strShareName
				lstrcpyn(o_strShareName, lpnrLocal[i].lpRemoteName, i_nShareNameBufLen);
			}
	}

	// release all allocated resources
	HeapFree(GetProcessHeap(), 0, lpnrLocal);
	WNetCloseEnum(hEnum);
	
	// return false if error occured
	return ( ERROR_NO_MORE_ITEMS == dwResult || NO_ERROR == dwResult) ? 
		true : false;
}

