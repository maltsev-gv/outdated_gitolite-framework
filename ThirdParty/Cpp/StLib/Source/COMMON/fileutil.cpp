/////////////////////////////////////////////////////////////////////////////////////////
// fileutil.cpp
//
// file utilities defenition
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "fileutil.h"
#include "strutil.h"
#include "boolhelp.h"
#include "errbufi.h"
#include "guidh.h"

// helper for function CopyPermissions 
#include "AclCopyRemoteHelper.h"

#include "./secure/sd.h"

// system
#include <aclapi.h.>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

// consts
static const TCHAR s_SLASH       = _T('\\'); // slash separator
static const TCHAR s_BACK_SLASH  = _T('/'); // back slash separator (UNIX notation)
static const TCHAR s_COLON       = _T(':'); // drive separator

static const TCHAR s_DOT[]       = _T(".\\"); // one dotted directory
static const TCHAR s_DOTs[]      = _T("..\\"); // two dotted directory
static const TCHAR s_SHARE[]     = _T("\\\\"); // share separator

static const TCHAR s_WILD_CARD[] = _T("*.*");

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// file helpers
//

bool FixSlash(LPCTSTR lpszDirPath, TCHAR* pBuf, size_t nBufSize, EFixSlash nSlash)
{
    ASSERT_STRING(lpszDirPath);
    ASSERT_ARRAY_ADDRESS(pBuf, TCHAR, nBufSize);

    size_t nLen = _tcslen(lpszDirPath);
    ASSERT(nLen >= 0); // incorrect string length

    if ( nLen == 0 )
        return true; // input string is empty so nothing to do

    if ( nBufSize < (UINT32)nLen + 1 )
        return false; // directory name can't be fitted in buffer

    _tcsncpy(pBuf, lpszDirPath, nLen + 1); // buffer size is greater or equal than input 
        // string length so strings copy always must be done correctly

    bool bRes;
    if ( nSlash == needSlash )
    {
        if ( pBuf[nLen - 1] == s_SLASH )
            bRes = true; // we have slash already so nothing to do

        else
        {
            if ( nBufSize < (UINT32)nLen + 2 )
                bRes = false; // we don't have enough space for slash

            else
            {
                ASSERT((UINT32)nLen + 1 <= nBufSize); // how if did work?
                pBuf[nLen] = s_SLASH; // set slash
                pBuf[nLen + 1] = 0; // set null terminator

                bRes = true;
            }
        }
    }
    else
    {
        ASSERT(nSlash == noSlash); // unknown qualifier

        if ( pBuf[nLen - 1] == s_SLASH )
            pBuf[nLen - 1] = 0; // set null terminator over slash

        else
            NULL_OP(); // we didn't have slash already so nothing to do

        bRes = true;
    }

    return bRes;
}

void FixSlash(LPCTSTR lpszDirPath, CString* pstrPath, EFixSlash nSlash) // exception
{
    ASSERT_STRING(lpszDirPath);
    ASSERT_ADDRESS(pstrPath, CString);

    size_t nLen = _tcslen(lpszDirPath) + 1; // extra byte for slash if it needs

    LPTSTR szBuffer = pstrPath->GetBuffer(static_cast<int>(nLen)); // exception. CString allocates extra byte
        // for null terminator so we don't have to append it directly

    VERIFY(FixSlash(lpszDirPath, szBuffer, nLen + 1, nSlash)); // must be true because size
        // of the buffer is correct. +1 for null terminator

    pstrPath->ReleaseBuffer(); // unlock the buffer
}

bool IsFileSeparator(TCHAR cSymbol)
{
    return (cSymbol == s_SLASH || cSymbol == s_BACK_SLASH);
}

bool IsDriveSeparator(TCHAR cSymbol)
{
    return (cSymbol == s_COLON);
}

// file name splitting
CString GetFilePath(LPCTSTR lpcszFullName) // exception
{
    ASSERT_STRING(lpcszFullName);

    TCHAR szDrive[_MAX_DRIVE + 1];
    TCHAR szDir[_MAX_DIR + 1];
    _tsplitpath(lpcszFullName, szDrive, szDir, NULL, NULL); // break the file into components
    // we don't need title and extension, therefore they are NULL

    TCHAR szPath[_MAX_PATH + 1];
    _tmakepath(szPath, szDrive, szDir, NULL, NULL); // paste together drive and dir

    if ( _tcslen(szPath) == 0 )
        return _T(""); // exception. Given file name has neither drive nor dir, maybe it's
        // title only

    return szPath; // exception
}

CString GetFileName(LPCTSTR lpcszFullName) // exception
{
    ASSERT_STRING(lpcszFullName);

    TCHAR szName[_MAX_FNAME + 1];
    TCHAR szExt[_MAX_EXT + 1];
    _tsplitpath(lpcszFullName, NULL, NULL, szName, szExt); // break the file into components
    // we don't need drive and dir, therefore they are NULL

    TCHAR szFileName[_MAX_PATH + 1];
    _tmakepath(szFileName, NULL, NULL, szName, szExt); // paste together drive and dir

    if ( _tcslen(szFileName) == 0 )
        return _T(""); // exception. Given path has neither name nor extension, maybe it's
        // dir only

    return szFileName; // exception
}

CString GetFileTitle(LPCTSTR lpcszFullName) // exception
{
    ASSERT_STRING(lpcszFullName);

    TCHAR szName[_MAX_FNAME + 1];
    _tsplitpath(lpcszFullName, NULL, NULL, szName, NULL); // break the file into components
    // we don't need drive, dir or extension, therefore they are NULL

    if ( _tcslen(szName) == 0 )
        return _T(""); // exception. Given file name hasn't got title, perhaps it's directory

    return szName; // exception
}

//
//  this function replace name & extension of the file on new  {lpcszTitle}
//
CString ChangeFileTitle(LPCTSTR lpcszFileName, LPCTSTR lpcszTitle) // exception
{
    ASSERT_STRING(lpcszFileName);
    ASSERT_STRING(lpcszTitle);

    TCHAR szDrive[_MAX_DRIVE + 1];
    TCHAR szDir[_MAX_DIR + 1];
    _tsplitpath(lpcszFileName, szDrive, szDir, NULL, NULL);

    TCHAR szResPath[_MAX_PATH + 1]; // resulting file name
    _tmakepath(szResPath, szDrive, szDir, NULL, NULL); // just exclude title

    CString strRes = szResPath; // exception
    strRes += lpcszTitle; // exception
    
    // Resulting full file name should be less or eq. MAX_PATH. It's OS limitation.
    ASSERT((strRes.GetLength() <= _MAX_PATH ) || 
        _T("Stlib::common::fileutil.cpp::ChangeFileTitle()::Too long file name!")); 
    VRF_USER((strRes.GetLength() <= _MAX_PATH ) ); // exception

    return strRes; // exception
}

CString ChangeFileExt(LPCTSTR lpcszFileName, LPCTSTR lpcszExt) // exception
{
    ASSERT_STRING(lpcszFileName);
    ASSERT_STRING(lpcszExt);

    TCHAR szDrive[_MAX_DRIVE + 1];
    TCHAR szDir[_MAX_DIR + 1];
    TCHAR szName[_MAX_FNAME + 1];
    _tsplitpath(lpcszFileName, szDrive, szDir, szName, NULL);

    TCHAR szResPath[_MAX_PATH + 1]; // resulting file name
    _tmakepath(szResPath, szDrive, szDir, szName, lpcszExt); // just change the exception

    return szResPath; // exception
}

bool ExcludeDir(LPCTSTR lpcszDir, LPCTSTR lpcszFileName, TCHAR* pBuf, size_t nBufLen,
                size_t* pnFullSize)
{
    ASSERT_STRING(lpcszDir);
    ASSERT_STRING(lpcszFileName);
    ASSERT_ARRAY_ADDRESS(pBuf, TCHAR, nBufLen);
    ASSERT_ADDRESS(pnFullSize, size_t);

    TCHAR szDir[_MAX_PATH + 1]; // inner buffer
    TCHAR szRes[_MAX_PATH + 1]; // buffer for resulting string

    if ( !FixSlash(lpcszDir, szDir, COUNTOF(szDir), needSlash) )
        return false; // the inner buffer cannot fit fixed directory (the dirname is too big)

    LPCTSTR pFind = _tcsstr(lpcszFileName, szDir); // find the directory in the file name
    ASSERT(pFind == NULL || pFind >= lpcszFileName); // invalid found pointer

    if ( pFind == NULL )
    {
        // the file name doesn't contain the directory as a subfolder, just return the file
        // name as is
        TcsnCpy1(lpcszFileName, pBuf, nBufLen, pnFullSize);
        return true;
    }

    else if ( pFind == lpcszFileName )
        _tcscpy(szRes, s_DOT); // the root directory is excluded, just copy the dots, other
        // parts will be copied below

    else
    {
        NOT_TESTED1(_PAVEL_); // never tested

        // subfolders is excluded
        size_t nSize = size_t(pFind - lpcszFileName); // size of the path before the dir
            // that need to be ecluded

        if ( COUNTOF(szRes) < nSize + 1 )
            return false; // cannot fit

        _tcsncpy(szRes, lpcszFileName, nSize); // copy the part of the path located before
            // the dir that needed to be excluded

        szRes[nSize] = 0; // set terminator explicitly
    }

    LPCTSTR lpszRest = lpcszFileName + _tcslen(szDir); // rest of the file path located 
        // behind the dir that needed to be excluded

    ASSERT(lpszRest[0] != s_SLASH); // the slash must be excluded

    if ( COUNTOF(szRes) < _tcslen(lpszRest) + _tcslen(szRes) + 1/*terminator*/ )
        return false; // the inner buffer cannot fit the resulting string

    _tcscat(szRes, lpszRest); // copy the rest part of the file path
    TcsnCpy1(szRes, pBuf, nBufLen, pnFullSize);

    return true;
}

DWORD DirectoryCreater( LPCTSTR szFolderName) 
{
    TCHAR *szTmp = (TCHAR *)szFolderName;
    DWORD dwErr;
    
    szTmp = _tcschr( szTmp, ':');
    if (szTmp == NULL) return NO_ERROR;
    szTmp = _tcschr( szTmp, '\\');
    if (szTmp == NULL) return NO_ERROR;
    szTmp++;

    while(1) {
        
        szTmp = _tcschr( szTmp, '\\');
            
        if (szTmp == NULL) {
        
            break;
        }
        
        *szTmp = '\x0';
        
        if (::CreateDirectory( szFolderName, NULL) != TRUE) {
            dwErr = ::GetLastError(); 
            if ( dwErr != ERROR_ALREADY_EXISTS) return dwErr;
        }
    

        *szTmp = '\\';
        szTmp++;
    }
    
    if (::CreateDirectory( szFolderName, NULL) != TRUE) {
        dwErr = ::GetLastError(); 
        if ( dwErr != ERROR_ALREADY_EXISTS) return dwErr;
    }
    
    return NO_ERROR;
}

void CreateSysTempDir( CString* pstrDir, LPCTSTR p_strSubFolder )// exception
{
    ASSERT_ADDRESS(pstrDir, CString);

    // get temp directory
    TCHAR szShortPath[_MAX_PATH];
    VERIFY(GetWindowsDirectory(szShortPath, COUNTOF(szShortPath) ));

    TCHAR szLongPath[_MAX_PATH];
    VERIFY(GetLongPathName(szShortPath, szLongPath, COUNTOF(szLongPath)));

    CString strTempPath;
    FixSlash(szLongPath, &strTempPath, needSlash); // exception

    strTempPath +=_T("Temp\\"); // exception
    if( p_strSubFolder )
    {
        while( '\\' == *p_strSubFolder )
        {
            ++p_strSubFolder;
        }
        strTempPath += p_strSubFolder;
        if( '\\' != strTempPath[ strTempPath.GetLength()-1 ] )
        {
            strTempPath += _T("\\");
        }
    }
    CString strGuid = CreateStrGuid(); // exception
    strTempPath += strGuid; // exception
    strTempPath += s_SLASH; // exception

    DirectoryCreater(strTempPath); // WARNING: ignore result
    *pstrDir = strTempPath; // exception
}

void CreateTempDir(CString* pstrDir) // exception
{
    ASSERT_ADDRESS(pstrDir, CString);

    // get temp directory
    TCHAR szShortPath[_MAX_PATH];
    VERIFY(GetTempPath(COUNTOF(szShortPath), szShortPath));

    TCHAR szLongPath[_MAX_PATH];
    VERIFY(GetLongPathName(szShortPath, szLongPath, COUNTOF(szLongPath)));

    CString strTempPath;
    FixSlash(szLongPath, &strTempPath, needSlash); // exception

    CString strGuid = CreateStrGuid(); // exception
    strTempPath += strGuid; // exception
    strTempPath += s_SLASH; // exception

    DirectoryCreater(strTempPath); // WARNING: ignore result
    *pstrDir = strTempPath; // exception
}

bool CopyFile(LPCTSTR lpcszFrom, LPCTSTR lpcszTo)
{
    ASSERT_STRING(lpcszFrom);
    ASSERT_STRING(lpcszTo);

    BOOL bRes = CopyFile(lpcszFrom, lpcszTo, FALSE);
    return bRes ? true : false;
}

bool CopyPermissions(LPCTSTR lpcszFrom, LPCTSTR lpcszTo, bool bCopyEveryone, CErrorBufI* pErr /*= NULL*/)
{
    ASSERT_STRING(lpcszFrom);
    ASSERT_STRING(lpcszTo);
    ASSERT_ADDRESS_OR_NULL(pErr, CErrorBufI);

    static LPCTSTR s_szRestorePrivilege = _T("SeRestorePrivilege");
    HRESULT hRes = CSecurityDesc::SetPrivilege(s_szRestorePrivilege, TRUE);

    if ( FAILED(hRes) )
        return false; // can't set SE_RESTORE_NAME privilege

    CAclCopyRemoteHelper oRemoteAclHelper;
    bool bRetVal = 
        oRemoteAclHelper.CopyPermissions(lpcszFrom, lpcszTo, bCopyEveryone, pErr);

    hRes = CSecurityDesc::SetPrivilege(s_szRestorePrivilege, FALSE);

    if ( FAILED(hRes) )
        return false; // can't remove SE_RESTORE_NAME privilege

    return bRetVal; // everything is OK
}

bool RemoveReadonly(LPCTSTR lpcszFileName)
{
    ASSERT_STRING(lpcszFileName);
    DWORD dwAttr = GetFileAttributes(lpcszFileName);

    if ( (DWORD)-1L == dwAttr )
        return false; // can't get attributes

    if ( (dwAttr & (DWORD)FILE_ATTRIBUTE_READONLY) == 0 )
        return true; // readonly attribute is not set

    // remove readonly attribute
    dwAttr &= DWORD(~((DWORD)FILE_ATTRIBUTE_READONLY));

    BOOL bRes = ::SetFileAttributes(lpcszFileName, dwAttr); // set new attributes
    return BOOL2bool(bRes);
}

bool RemoveDirectoryEx(LPCTSTR lpcszPath)
{
    ASSERT_STRING(lpcszPath);
    ASSERT(_tcslen(lpcszPath) > 0); // it seems it can remove whole system disk

    if ( _tcslen(lpcszPath) == 0 )
        return false; // to prevent deletion of entire system disk

    bool bRes = true;
TRY
{
    CString strMask;
    FixSlash(lpcszPath, &strMask, needSlash); // exception
    strMask += s_WILD_CARD; // exception, find all files and directory

    CFileFind finder;
    BOOL bFound = finder.FindFile(strMask); // exception

    while ( bFound )
    {
        bFound = finder.FindNextFile(); // get current file or folder

        if ( finder.IsDirectory() )
        {
            if ( !finder.IsDots() )
            {
                CString strSubDir = finder.GetFilePath(); // exception, it's a directory
                ASSERT(strSubDir.GetLength() > (int)_tcslen(lpcszPath)); // never tested

                if ( !RemoveReadonly(strSubDir) || !RemoveDirectoryEx(strSubDir) )
                    bRes = false; // it's seems the direcotry contains blocked files
            }
            else
                NULL_OP(); // skip dots
        }
        else
        {
            CString strFileName = finder.GetFilePath(); // exception, it's a file

            if ( !RemoveReadonly(strFileName) || !::DeleteFile(strFileName) )
               bRes = false; // it's seems the file is blocked
        }
    }

    finder.Close();

    if ( !::RemoveDirectory(lpcszPath) )
        bRes = false;
}
CATCH_ALL(e)
{
    bRes = false; // some fatal error occured, can't continue further
}
END_CATCH_ALL

    return bRes;
}

bool IsLocalPath(LPCTSTR lpcszPath)
{
    ASSERT_STRING(lpcszPath);

    CString strPath = lpcszPath; // WARNING: exception is ignoried
    strPath.TrimLeft();

    if ( strPath.GetLength() < 3 )
        return false;

    if ( _istalpha(strPath[0]) && IsDriveSeparator(strPath[1]) && IsFileSeparator(strPath[2]) )
        return true;

    return false;
}

bool IsUncPath(LPCTSTR lpcszPath)
{
    ASSERT_STRING(lpcszPath);

    CString strPath = lpcszPath; // WARNING: exception is ignoried
    strPath.TrimLeft();

    if ( strPath.GetLength() < 3 )
        return false;

    if ( IsFileSeparator(strPath[0]) && IsFileSeparator(strPath[1]) && _istalpha(strPath[2]) )
        return true;

    return false;
}

bool IsPath(LPCTSTR lpcszPath)
{
    ASSERT_STRING(lpcszPath);
    return IsLocalPath(lpcszPath) || IsUncPath(lpcszPath);
}

void GetShare(LPCTSTR lpcszPath, TCHAR* pBuf, size_t nBufLen)
{
    ASSERT_STRING(lpcszPath);
    ASSERT_ARRAY_ADDRESS(pBuf, TCHAR, nBufLen);

    pBuf[0] = 0;

    if ( !IsUncPath(lpcszPath) )
        return; // it's not an UNC path

    ASSERT(_tcslen(s_SHARE) <= _tcslen(lpcszPath)); // invalid IsUncPath
    LPCTSTR pPC = _tcschr(lpcszPath + _tcslen(s_SHARE), s_SLASH); // over share delimiter

    if ( NULL == pPC )
        NULL_OP(); // only pc name but not share folder

    else
    {
        LPCTSTR pFolder = _tcschr(pPC + 1, s_SLASH); // over folder delimiter

        if ( NULL == pFolder )
            TcsnCpy1(lpcszPath, pBuf, nBufLen, 0); // only pc+share folder

        else // \\PCName\Share\Something else...
        {
            size_t nLen = pFolder - lpcszPath + 1; // full share len
            TcsnCpy1(lpcszPath, pBuf, (nLen < nBufLen ? nLen: nBufLen), 0);
        }
    }
}
