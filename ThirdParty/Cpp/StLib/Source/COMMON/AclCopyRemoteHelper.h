////////////////////////////////////////////////////////////////////////////////////
//
//	created:	24:3:2005   10:21
//	filename:	AclCopyRemoteHelper.h
//	
//	purpose:	CAclCopyRemoteHelper declaration
//      currently this class has following restrictions :
//		    - it does not work if Trustee (type TRUSTEE) member in the 
//			    EXPLICIT_ACCESS struct has form different then TRUSTEE_IS_SID 
//			    (function _FillCopyPermissionsData)
//
////////////////////////////////////////////////////////////////////////////////////


#ifndef _CAclCopyRemoteHelper_h_included
#define _CAclCopyRemoteHelper_h_included

// declared PACL, EXPLICIT_ACCESS etc
#include "aclapi.h"

// forward declaration
class CErrorBufI;

class CAclCopyRemoteHelper
{
public:
	// construction / destruction
	CAclCopyRemoteHelper();
	~CAclCopyRemoteHelper();

	bool CopyPermissions(
        LPCTSTR i_lpcszSrc, 
        LPCTSTR i_lpcszDst,
        bool i_bCopyEveryone,
        CErrorBufI* i_pErr);

    bool SetPermissionsByName(
        LPCTSTR i_lpcszDst, 
        LPCTSTR i_strUser, 
        DWORD   i_dwPermissions,
        DWORD   i_dwInheritance,
        CErrorBufI* i_pErr);

    bool SetInheritance(
        LPCTSTR i_lpcszDst, 
        bool i_bSet,
        CErrorBufI* i_pErr);

	bool DetermineTheMachine(
        LPCTSTR i_strByPathName, 
		LPTSTR o_strMachineBuffer, 
        int i_nMachineBufferLen);

    enum EStdAccount
	{
		eStdAccEveryone		= 0,
		eStdAdministrators	= 1
	};

    PSID GetStdAccountSid(EStdAccount i_eStdAcc);
    bool GetStdUserName (EStdAccount i_eStdAcc, LPCTSTR i_strSystemPath,
        LPTSTR o_strUser, DWORD i_dwUserBufLen);

private:

	// second level initialization
	bool _InitForCopyPermissions
	(
		PSID i_psidSrcOwner,
		PSID i_psidSrcGroup,
		PACL i_paclSrcDacl, 
		PACL i_paclDrcDacl, 
		LPCTSTR i_lpcszSrc, 
		LPCTSTR i_lpcszDst,
        bool i_bCopyEveryone,
		CErrorBufI* i_pErr
	);

	bool _InitForSetByName
	(
        LPCTSTR i_strUser, 
        DWORD   i_dwPermissions,
        DWORD   i_dwInheritance,
		PACL i_paclDrcDacl, 
		LPCTSTR i_lpcszDst,
		CErrorBufI* i_pErr
	);

    bool _MergeCopyPermissionsData();
    bool _SetDataPermByName(
        LPCTSTR i_strUser, 
        DWORD   i_dwPermissions,
        DWORD   i_dwInheritance,
        CErrorBufI* i_pErr);

	bool _FillCopyPermissionsData(
        EXPLICIT_ACCESS*	i_pExplAccSrc, 
        ULONG i_ulSrcCount,
        EXPLICIT_ACCESS*	i_pExplAccDst, 
        ULONG i_ulDstCount,
        ULONG i_ulReserveCount,
		CErrorBufI* i_pErr); 

	bool _FillCopyPermissionsDataPart(
        EXPLICIT_ACCESS*	i_pExplAcc, 
        ULONG i_ulCount,
        ULONG i_ulPartStartIndex,
        bool    i_bSource,
		CErrorBufI* i_pErr); 

	bool _ConstructDstAcl();
	ULONG _EstimateDstAclSize();

	bool _FindShareNameByDriveLetter(
        TCHAR i_chDrive, 
		LPTSTR o_strShareName, 
        int i_nShareNameBufLen);

    void    _LogUserDoesNotExist(
        CErrorBufI* i_pErr,
        LPCTSTR i_strAccountName);

	bool _GetDstSid(
        PSID* o_ppDstSid, 
        PSID i_pSrcSid, 
		LPTSTR o_strAccBuffer, 
        int i_nAccBufferLen);

	bool _GetDstSid(
        PSID* o_ppDstSid, 
        LPCTSTR i_strUser,
		LPTSTR o_strAccBuffer, 
        int i_nAccBufferLen);

	PACL _GetDstDacl();
	PSID _GetDstOwnerSid();
	PSID _GetDstGroupSid();
	SECURITY_INFORMATION _GetDstSecInfo();
	LPCTSTR _GetSrcMachine();
	LPCTSTR _GetDstMachine();
    void _DisableAccount(LPCTSTR i_strAcc, bool i_bSource);

	void _Cleanup();

private:

	PACL	m_paclSrcDacl;
	PACL	m_paclDstDacl;
	PSID	m_psidSrcOwner;
	PSID	m_psidDstOwner;
	PSID	m_psidSrcGroup;
	PSID	m_psidDstGroup;

    ULONG   m_ulAceCount;

	TCHAR	m_strSrcMachine[MAX_PATH];
	TCHAR	m_strDstMachine[MAX_PATH];

	struct _SCopyPermissionsItem
	{
		TCHAR	m_strAccName[MAX_PATH];
		PSID	m_psidDst;
		DWORD	m_dwPermissions;
		bool	m_bGrantAccess;
		DWORD   m_dwInheritance;
        bool    m_bEnabled;
        bool    m_bSourceUser;
	};

	_SCopyPermissionsItem*	m_pCopyPermissions;
};

#endif // _CAclCopyRemoteHelper_h_included