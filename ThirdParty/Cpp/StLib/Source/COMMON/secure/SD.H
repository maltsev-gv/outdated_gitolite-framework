/////////////////////////////////////////////////////////////////////////////////////////
// SD.h
//
// Security descriptor class definition
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef _SD_H__
#define _SD_H__


//
// CSecurityDesc class
//
class CSecurityDesc
{
public:
    // constructor/destructor
	NOTW CSecurityDesc();
	NOTW ~CSecurityDesc();
    
    // operations
	NOTW HRESULT Attach(PSECURITY_DESCRIPTOR pSelfRelativeSD);
	NOTW HRESULT AttachObject(HANDLE hObject);
	NOTW HRESULT Initialize();
	NOTW HRESULT InitializeFromProcessToken(BOOL bDefaulted = FALSE);
	NOTW HRESULT InitializeFromThreadToken(BOOL bDefaulted = FALSE, BOOL bRevertToProcessToken = TRUE);
	NOTW HRESULT SetOwner(PSID pOwnerSid, BOOL bDefaulted = FALSE);
	NOTW HRESULT SetGroup(PSID pGroupSid, BOOL bDefaulted = FALSE);
	NOTW HRESULT Allow(LPCTSTR pszPrincipal, DWORD dwAccessMask);
    NOTW HRESULT Allow(PSID pPrincipalSID, DWORD dwAccessMask);
	NOTW HRESULT Deny(LPCTSTR pszPrincipal, DWORD dwAccessMask);
	NOTW HRESULT Revoke(LPCTSTR pszPrincipal);
    
	// utility functions
	// Any PSID you get from these functions should be free()ed
	static NOTW HRESULT SetPrivilege(LPCTSTR Privilege, BOOL bEnable = TRUE, HANDLE hToken = NULL);
	static NOTW HRESULT GetTokenSids(HANDLE hToken, PSID* ppUserSid, PSID* ppGroupSid);
	static NOTW HRESULT GetProcessSids(PSID* ppUserSid, PSID* ppGroupSid = NULL);
	static NOTW HRESULT GetThreadSids(PSID* ppUserSid, PSID* ppGroupSid = NULL, BOOL bOpenAsSelf = FALSE);
	static NOTW HRESULT CopyACL(PACL pDest, PACL pSrc);
	static NOTW HRESULT GetCurrentUserSID(PSID *ppSid);
	static NOTW HRESULT GetPrincipalSID(LPCTSTR pszPrincipal, PSID *ppSid);
	static NOTW HRESULT AddAccessAllowedACEToACL(PACL *Acl, LPCTSTR pszPrincipal, DWORD dwAccessMask);
    static NOTW HRESULT AddAccessAllowedACEToACL(PACL *ppAcl, PSID pPrincipalSID, DWORD dwAccessMask);
	static NOTW HRESULT AddAccessDeniedACEToACL(PACL *Acl, LPCTSTR pszPrincipal, DWORD dwAccessMask);
	static NOTW HRESULT RemovePrincipalFromACL(PACL Acl, LPCTSTR pszPrincipal);
    
	NOTW operator PSECURITY_DESCRIPTOR() 
    {
		return m_pSD;
	}
    
public:
    
	PSECURITY_DESCRIPTOR m_pSD;
	PSID m_pOwner;
	PSID m_pGroup;
	PACL m_pDACL;
	PACL m_pSACL;
};

#endif // #define _SD_H__