/////////////////////////////////////////////////////////////////////////////////////////
// fileutil.h
//
// file utilities defenition
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __FILEUTIL_H_
#define __FILEUTIL_H_

// forward declaration
class CErrorBufI;

//
// EFixSlash enum
//

enum EFixSlash
{
    needSlash,  // need to set the last slash in directory name
    noSlash     // need to remove the last slash in directory name
};

// file helpers
bool NOTW FixSlash(LPCTSTR lpszDirPath, TCHAR* pBuf, size_t nBufSize, EFixSlash nSlash);
    // fixes the last slash in directory name according to requirement. Resulted directory
    // name is putted into pBuf. Returns false if directory name is not fitted to resulted
    // buffer. Nothing happens and returns true if input string is empty

void FixSlash(LPCTSTR lpszDirPath, CString* pstrPath, EFixSlash nSlash); // exception
    // see comments above

NOTW bool IsFileSeparator(TCHAR cSymbol); // returns true if given symbol is file separator
NOTW bool IsDriveSeparator(TCHAR cSymbol); // returns true if given symbol is drive separator

// name splitting. WARNING: the following functions are based on _tsplitpath and _tmakepath,
// so they are not too fast. TODO: implement lite name splitting based on simple strings
// parsing
CString GetFilePath(LPCTSTR lpcszFullName); // exception. Returns file path with slash at the
    // end (file title and extension are removed). An empty string is returned if given full
    // file name has neither drive nor directory (in this case lpcszFileName contains title
    // only)
CString GetFileName(LPCTSTR lpcszFullName); // exception. Exludes the file title and file
    // extension from the full file name. An empty string is returned if given full file
    // name doesn't contain required information (in this case lpcszFileName is directory)

CString GetFileTitle(LPCTSTR lpcszFullName); // exception. Exludes the title from the full
    // file name and returns it. An empty string is returned if given full file name doesn't
    // contain the title (in this case lpcszFileName is directory)

CString ChangeFileTitle(LPCTSTR lpcszFileName, LPCTSTR lpcszTitle); // exception. Changes
    // title of the given file. Extension must be in form "xxx.xxx"
CString ChangeFileExt(LPCTSTR lpcszFileName, LPCTSTR lpcszExt); // exception. Changes extension
    // of the given file. Extension must be in form "*.xxx"

NOTW bool ExcludeDir(LPCTSTR lpcszDir, LPCTSTR lpcszFileName, TCHAR* pBuf, size_t nBufLen,
        size_t* pnFullSize); // excludes given directory from the full file name. Copies the
    // excluded path into pBuf and fills pnFullSize with the actual buffer size necessary
    // to copy whole excluded path into resulting buffer. If file name doesn't contain the
    // directory as subfolder then the given file name returned as is. If root directory is
    // excluded then resulting string will be in form ".\rest_of_path\file_name.ext". Returns
    // false if any error occurs

NOTW DWORD DirectoryCreater(LPCTSTR szFolderName);

void CreateSysTempDir( CString* pstrDir, LPCTSTR p_strSubFolder = 0 );// exception 
    //Creates an unique temp directory in the system tmp dir, returns
    // the name of the directory with ending slash

void CreateTempDir(CString* pstrDir); // exception. Creates an unique temp directory, returns
    // the name of the directory with ending slash

NOTW bool CopyFile(LPCTSTR lpcszFrom, LPCTSTR lpcszTo); // overwrites an existing file

NOTW bool CopyPermissions(LPCTSTR lpcszFrom, LPCTSTR lpcszTo, bool bCopyEveryone, CErrorBufI* pErr = NULL);
    // copy NTFS permissions, fills pErr with error description

NOTW bool RemoveReadonly(LPCTSTR lpcszFileName); // remove read only attributes of file
    // or directory. Returns false in case of error

NOTW bool RemoveDirectoryEx(LPCTSTR lpcszDirName); // removes all files and folders in
    // given directory recursively, remove read only flag before. Returns false in case
    // if any file or folder can't be removed

// network helpers
NOTW bool IsLocalPath(LPCTSTR lpcszPath); // returns true if given path is a local path
NOTW bool IsUncPath(LPCTSTR lpcszPath); // returns true if given path is a UNC path
NOTW bool IsPath(LPCTSTR lpcszPath); // returns true if given path is either local or UNC

NOTW void GetShare(LPCTSTR lpcszPath, TCHAR* pBuf, size_t nBufLen); // excludes share
    // name from given path. Returns empty string if it's not an UNC file name. WARNING:
    // back slash ((UNIX notation) is not supported in given path name

#endif // __FILEUTIL_H_
