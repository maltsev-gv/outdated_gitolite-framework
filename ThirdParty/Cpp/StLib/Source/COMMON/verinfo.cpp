/////////////////////////////////////////////////////////////////////////////////////////
// verinfo.h
//
// version info class implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "verinfo.h"
#include "StackMem.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif



/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CVerInfo class
//

// constructor
CVerInfo::CVerInfo()
#ifdef _DEBUG
    :   m_bIsInit(false)
#endif
{

}


/*
//
// LANGANDCODEPAGE structure used to store enumerated languages and code pages.
//

struct LANGANDCODEPAGE
{
	WORD wLanguage;
	WORD wCodePage;
};
*/

// second level initialization
void CVerInfo::Init(HMODULE hTargetModule) // exception
{
    DWORD dwHandle;
    TCHAR szModuleName[MAX_PATH + 1];    
    UINT  uLen = 0;
	
    
    if (!GetModuleFileName(hTargetModule, szModuleName, COUNTOF(szModuleName)))
		VRF_WIN_ERROR(::GetLastError()); // exception
            
	DWORD dwVerInfoSize = GetFileVersionInfoSize(szModuleName, &dwHandle);
    if (!dwVerInfoSize)
		VRF_WIN_ERROR(::GetLastError()); // exception
    
    CStackMemT<TCHAR, 8192> VerInfoBuff; // to avoid heap reallocation allocate 8K on stack
    LPTSTR pszVerInfoBuff = VerInfoBuff.Allocate(dwVerInfoSize); // exception

    if (!GetFileVersionInfo(szModuleName, dwHandle, dwVerInfoSize, pszVerInfoBuff))
	    VRF_WIN_ERROR(::GetLastError()); // exception
    
    void* pFixedVerInfo;
    if (!::VerQueryValue(pszVerInfoBuff, _T("\\"), &pFixedVerInfo, &uLen)) 
        VRF_WIN_ERROR(::GetLastError()); // exception            

    ::memcpy( &m_vsFixedFileInfo, pFixedVerInfo, sizeof(VS_FIXEDFILEINFO));
    
#ifdef _DEBUG
    m_bIsInit = true;
#endif
}

CTime CVerInfo::GetFileDate() const
{
    FILETIME FileTime;
    
    FileTime.dwLowDateTime = m_vsFixedFileInfo.dwFileDateLS;
    FileTime.dwHighDateTime = m_vsFixedFileInfo.dwFileDateMS;
    CTime Time(FileTime);
    
    return Time;
}


/*
    bool bRes = false;

	TCHAR szModulePath[MAX_PATH + 1];
	GetModuleFileName( hTargetModule, szModulePath, COUNTOF(szModulePath));

	DWORD dwHandle = 0;
    DWORD dwVersionInfoSize = ::GetFileVersionInfoSize( szModulePath, &dwHandle);
    
    if(!dwVersionInfoSize)
        VRF_WIN_ERROR(::GetLastError()); // exception

	UINT32 uLen = 0;
	
    CAutoAP<BYTE> apbtBuff(new BYTE[dwVersionInfoSize]);

    BOOL bRet = ::GetFileVersionInfo(
        szModulePath, 
        dwHandle, 
        dwVersionInfoSize, 
        apbtBuff.Get()
        ); 
	if(!bRet)
        VRF_WIN_ERROR(::GetLastError()); // exception
	
    
	// Structure used to store enumerated languages and code pages.
	struct LANGANDCODEPAGE* lpTranslate;

	// Read the list of languages and code pages.
	VerQueryValue(apbtBuff.Get(), TEXT("\\VarFileInfo\\Translation"),
		(LPVOID*)&lpTranslate, &uLen);

	CString strPath;
	strPath.Format(
        _T("\\StringFileInfo\\%04x%04x\\"),
		lpTranslate[0].wLanguage, 
        lpTranslate[0].wCodePage
        ); // exception

	LPTSTR szBuf;

	TCHAR szEntry[MAX_PATH + 1];

	// Retrieve file file version for language and code page 0. 
	lstrcpy(szEntry, strPath);
	lstrcat(szEntry, _T("FileVersion"));
	VerQueryValue(apbtBuff, szEntry, (void**)&szBuf, &uLen); 
	m_strFileVersion = szBuf;

	// Retrieve file copyright for language and code page 0. 
	lstrcpy(szEntry, strPath);
	lstrcat(szEntry, _T("LegalCopyright"));
	VerQueryValue(apbtBuff, szEntry, (void**)&szBuf, &uLen); 
	m_strLegalCopyright = szBuf;

	// Retrieve private build for language and code page 0. 
	lstrcpy(szEntry, strPath);
	lstrcat(szEntry, _T("PrivateBuild"));
	VerQueryValue(apbtBuff, szEntry, (void**)&szBuf, &uLen); 
	m_strPrivateBuild = szBuf;

	// Retrieve file description for language and code page 0. 
	lstrcpy(szEntry, strPath);
	lstrcat(szEntry, _T("FileDescription"));
	VerQueryValue(apbtBuff, szEntry, (void**)&szBuf, &uLen);
	m_strFileDescription = szBuf;

	
	return bRes;
    */

