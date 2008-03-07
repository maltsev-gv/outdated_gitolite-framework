/////////////////////////////////////////////////////////////////////////////////////////
// cfile.cpp
//
// CFile, CStdioFile implementation. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"

//#if _MSC_VER < 1300
            

#include "cfile.h"
#include "fileutil.h"

// definition of _O_RDONLY and other...
#include <fcntl.h>


#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif



void __stdcall GetRoot(LPCTSTR lpszPath, CString& strRoot)
{
    ASSERT(lpszPath != NULL);
    // determine the root name of the volume
    LPTSTR lpszRoot = strRoot.GetBuffer(_MAX_PATH);
    memset(lpszRoot, 0, _MAX_PATH);
    lstrcpyn(lpszRoot, lpszPath, _MAX_PATH);
	LPTSTR lpsz;
    for (lpsz = lpszRoot; *lpsz != '\0'; lpsz = _tcsinc(lpsz))
    {
        // find first double slash and stop
        if (IsFileSeparator(lpsz[0]) && IsFileSeparator(lpsz[1]))
            break;
    }
    if (*lpsz != '\0')
    {
        // it is a UNC name, find second slash past '\\'
        ASSERT(IsFileSeparator(lpsz[0]));
        ASSERT(IsFileSeparator(lpsz[1]));
        lpsz += 2;
        while (*lpsz != '\0' && (!IsFileSeparator(*lpsz)))
            lpsz = _tcsinc(lpsz);
        if (*lpsz != '\0')
            lpsz = _tcsinc(lpsz);
        while (*lpsz != '\0' && (!IsFileSeparator(*lpsz)))
            lpsz = _tcsinc(lpsz);
        // terminate it just after the UNC root (ie. '\\server\share\')
        if (*lpsz != '\0')
            lpsz[1] = '\0';
    }
    else
    {
        // not a UNC, look for just the first slash
        lpsz = lpszRoot;
        while (*lpsz != '\0' && (!IsFileSeparator(*lpsz)))
            lpsz = _tcsinc(lpsz);
        // terminate it just after root (ie. 'x:\')
        if (*lpsz != '\0')
            lpsz[1] = '\0';
    }
    strRoot.ReleaseBuffer();
}

// turn a file, relative path or other into an absolute path
BOOL __stdcall FullPath(LPTSTR lpszPathOut, LPCTSTR lpszFileIn)
    // lpszPathOut = buffer of _MAX_PATH
    // lpszFileIn = file, relative path or absolute path
    // (both in ANSI character set)
{
    ASSERT_ARRAY_ADDRESS(lpszPathOut, TCHAR, _MAX_PATH);

    // first, fully qualify the path name
    LPTSTR lpszFilePart;
    if (!GetFullPathName(lpszFileIn, _MAX_PATH, lpszPathOut, &lpszFilePart))
    {
#ifdef _DEBUG
        if (lpszFileIn[0] != '\0')
            TRACE1("Warning: could not parse the path '%s'.\n", lpszFileIn);
#endif
        lstrcpyn(lpszPathOut, lpszFileIn, _MAX_PATH); // take it literally
        return FALSE;
    }

    CString strRoot;
    // determine the root name of the volume
    GetRoot(lpszPathOut, strRoot);

    // get file system information for the volume
    DWORD dwFlags, dwDummy;
    if (!GetVolumeInformation(strRoot, NULL, 0, NULL, &dwDummy, &dwFlags,
        NULL, 0))
    {
        TRACE1("Warning: could not get volume information '%s'.\n",
            (LPCTSTR)strRoot);
        return FALSE;   // preserving case may not be correct
    }

    // not all characters have complete uppercase/lowercase
    if (!(dwFlags & FS_CASE_IS_PRESERVED))
        CharUpper(lpszPathOut);

    // assume non-UNICODE file systems, use OEM character set
    if (!(dwFlags & FS_UNICODE_STORED_ON_DISK))
    {
        WIN32_FIND_DATA data;
        HANDLE h = FindFirstFile(lpszFileIn, &data);
        if (h != INVALID_HANDLE_VALUE)
        {
            FindClose(h);
            lstrcpy(lpszFilePart, data.cFileName);
        }
    }
    return TRUE;
}

void __cdecl TimeToFileTime(const CTime& time, LPFILETIME pFileTime)
{
    SYSTEMTIME sysTime;
    sysTime.wYear = (WORD)time.GetYear();
    sysTime.wMonth = (WORD)time.GetMonth();
    sysTime.wDay = (WORD)time.GetDay();
    sysTime.wHour = (WORD)time.GetHour();
    sysTime.wMinute = (WORD)time.GetMinute();
    sysTime.wSecond = (WORD)time.GetSecond();
    sysTime.wMilliseconds = 0;

    // convert system time to local file time
    FILETIME localTime;
    if (!SystemTimeToFileTime((LPSYSTEMTIME)&sysTime, &localTime))
        ThrowFileExceptionOS(); // exception

    // convert local file time to UTC file time
    if (!LocalFileTimeToFileTime(&localTime, pFileTime))
        ThrowFileExceptionOS(); // exception
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CFile class
//

CFile::CFile()
{
    m_hFile = hFileNull;
    m_bCloseOnDelete = FALSE;
}

CFile::~CFile()
{
    if (m_hFile != hFileNull && m_bCloseOnDelete)
    {
TRY
{
        Close(); // exception
}
CATCH_ALL(e)
{
        Abort();
}
END_CATCH_ALL
    }
}

BOOL CFile::Open(LPCTSTR lpszFileName, UINT nOpenFlags)
{
    ASSERT_STRING(lpszFileName);
    //ASSERT((nOpenFlags & typeText) == 0); // typeText is used in derived classes only.
    
    // CFile objects are always binary and CreateFile does not need flag
    nOpenFlags &= ~(UINT)typeBinary;

    m_bCloseOnDelete = FALSE;
    m_hFile = hFileNull;
    m_strFileName.Empty();

    TCHAR szTemp[_MAX_PATH];
    FullPath(szTemp, lpszFileName);
    m_strFileName = szTemp;

    ASSERT(sizeof(HANDLE) == sizeof(UINT)); // types don't match each other
    ASSERT(shareCompat == 0);

    // map read/write mode
    ASSERT((modeRead | modeWrite | modeReadWrite) == 3);
    DWORD dwAccess = 0;

    switch (nOpenFlags & 3)
    {
    case modeRead:
        dwAccess = GENERIC_READ;
        break;
    case modeWrite:
        dwAccess = GENERIC_WRITE;
        break;
    case modeReadWrite:
        dwAccess = GENERIC_READ | GENERIC_WRITE;
        break;
    default:
        ASSERT(FALSE);  // invalid share mode
    }

    // map share mode
    DWORD dwShareMode = 0;
    switch (nOpenFlags & 0x70)    // map compatibility mode to exclusive
    {
    case shareCompat:
    case shareExclusive:
        dwShareMode = 0;
        break;
    case shareDenyWrite:
        dwShareMode = FILE_SHARE_READ;
        break;
    case shareDenyRead:
        dwShareMode = FILE_SHARE_WRITE;
        break;
    case shareDenyNone:
        dwShareMode = FILE_SHARE_WRITE | FILE_SHARE_READ;
        break;
    default:
        ASSERT(FALSE);  // invalid share mode?
    }

    // map modeNoInherit flag
    SECURITY_ATTRIBUTES sa;
    sa.nLength = sizeof(sa);
    sa.lpSecurityDescriptor = NULL;
    sa.bInheritHandle = (nOpenFlags & modeNoInherit) == 0;

    // map creation flags
    DWORD dwCreateFlag;
    if (nOpenFlags & modeCreate)
    {
        if (nOpenFlags & modeNoTruncate)
            dwCreateFlag = OPEN_ALWAYS;
        else
            dwCreateFlag = CREATE_ALWAYS;
    }
    else
        dwCreateFlag = OPEN_EXISTING;

    // attempt file creation
    HANDLE hFile = ::CreateFile(lpszFileName, dwAccess, dwShareMode, &sa, dwCreateFlag, 
            FILE_ATTRIBUTE_NORMAL, NULL);

    if ( hFile == INVALID_HANDLE_VALUE )
    {
        return FALSE;
    }

    m_hFile = hFile;
    m_bCloseOnDelete = TRUE;
    return TRUE;
}

UINT CFile::Read(void* lpBuf, UINT nCount) // exception
{
    ASSERT(m_hFile != hFileNull); // call open first
    ASSERT_ARRAY_ADDRESS_OR_NULL(lpBuf, BYTE, nCount);

    if ( nCount == 0 )
        return 0;   // avoid Win32 "null-read"

    DWORD dwRead;
    if (!::ReadFile((HANDLE)m_hFile, lpBuf, nCount, &dwRead, NULL))
    {
        ThrowFileExceptionOS ( m_strFileName ); // exception
    }

    return (UINT)dwRead;
}

void CFile::Write(const void* lpBuf, UINT nCount) // exception
{
    ASSERT(m_hFile != hFileNull); // call open first
    ASSERT_ARRAY_ADDRESS_OR_NULL_RONLY(lpBuf, BYTE, nCount);

    if (nCount == 0)
        return; // avoid Win32 "null-write" option

    DWORD nWritten;
    if ( !::WriteFile((HANDLE)m_hFile, lpBuf, nCount, &nWritten, NULL) )
    {
        ThrowFileExceptionOS ( m_strFileName ); // exception
    }

    // Win32s will not return an error all the time (usually DISK_FULL)
    if ( nWritten != nCount )
    {
        ThrowFileExceptionOS(); // exception
    }
}

LONG CFile::Seek(LONG lOff, UINT nFrom) // exception
{
    ASSERT(m_hFile != hFileNull);
    ASSERT(nFrom == begin || nFrom == end || nFrom == current);
    ASSERT(begin == FILE_BEGIN && end == FILE_END && current == FILE_CURRENT);

    DWORD dwNew = ::SetFilePointer((HANDLE)m_hFile, lOff, NULL, (DWORD)nFrom);
    if ( dwNew  == (DWORD)-1 )
    {
        ThrowFileExceptionOS ( m_strFileName ); // exception
    }

    return dwNew;
}

LONG CFile::GetPosition() const // exception
{
    ASSERT(m_hFile != hFileNull); // call open first

    DWORD dwPos = ::SetFilePointer((HANDLE)m_hFile, 0, NULL, FILE_CURRENT);
    if ( dwPos  == (DWORD)-1 )
    {
        ThrowFileExceptionOS ( m_strFileName ); // exception
    }

    return dwPos;
}

void CFile::Flush() // exception
{
    if (m_hFile == hFileNull)
        return;

    if ( !::FlushFileBuffers((HANDLE)m_hFile) )
    {
        ThrowFileExceptionOS ( m_strFileName ); // exception
    }
}

void CFile::Close() // exception
{
    ASSERT(m_hFile != hFileNull); // call open first

    BOOL bError = FALSE;
    if (m_hFile != hFileNull)
        bError = !::CloseHandle((HANDLE)m_hFile);

    m_hFile = hFileNull;
    m_bCloseOnDelete = FALSE;
    m_strFileName.Empty();

    if (bError)
        ThrowFileExceptionOS(); // exception
}

void CFile::Abort()
{
    if ( m_hFile != hFileNull )
    {
        // close but ignore errors
        ::CloseHandle((HANDLE)m_hFile);
        m_hFile = hFileNull;
    }

    m_strFileName.Empty();
}

// helpers
void CFile::SetLength(DWORD dwNewLen) // exception
{
    ASSERT(m_hFile != hFileNull); // call open first

    Seek((LONG)dwNewLen, (UINT)begin); // exception

    if ( !::SetEndOfFile((HANDLE)m_hFile) )
        ThrowFileExceptionOS ( m_strFileName ); // exception
}

DWORD CFile::GetLength() const // exception
{
    DWORD dwLen, dwCur;

    // Seek is a non const operation
    CFile* pFile = (CFile*)this;
    dwCur = pFile->Seek(0L, current); // exception
    dwLen = pFile->SeekToEnd(); // exception

    VERIFY(dwCur == (DWORD)pFile->Seek(dwCur, begin));
    return dwLen;
}

// lock/unlock region
void CFile::LockRange(DWORD dwPos, DWORD dwCount)
{
    ASSERT(m_hFile != hFileNull);

    if (!::LockFile((HANDLE)m_hFile, dwPos, 0, dwCount, 0))
        ThrowFileExceptionOS ( m_strFileName ); // exception
}

void CFile::UnlockRange(DWORD dwPos, DWORD dwCount) // exception
{
    ASSERT(m_hFile != hFileNull); // call open first

    if (!::UnlockFile((HANDLE)m_hFile, dwPos, 0, dwCount, 0))
        ThrowFileExceptionOS ( m_strFileName ); // exception
}

// static helpers
void CFile::Rename(LPCTSTR lpszOldName, LPCTSTR lpszNewName) // exception
{
    if (!::MoveFile((LPTSTR)lpszOldName, (LPTSTR)lpszNewName))
        ThrowFileExceptionOS(); // exception
}

void CFile::Remove(LPCTSTR lpszFileName) // exception
{
    if (!::DeleteFile((LPTSTR)lpszFileName))
        ThrowFileExceptionOS(); // exception
}

BOOL PASCAL CFile::GetStatus(LPCTSTR lpszFileName, CFileStatus& status)
{
    // attempt to fully qualify path first
    if ( !FullPath(status.m_szFullName, lpszFileName) )
    {
        status.m_szFullName[0] = '\0';
        return FALSE;
    }

    WIN32_FIND_DATA findFileData;
    HANDLE hFind = FindFirstFile((LPTSTR)lpszFileName, &findFileData);

    if ( hFind == INVALID_HANDLE_VALUE )
        return FALSE;

    VERIFY(FindClose(hFind));

    // strip attribute of NORMAL bit, our API doesn't have a "normal" bit.
    status.m_attribute = (BYTE) (findFileData.dwFileAttributes & ~FILE_ATTRIBUTE_NORMAL);

    // get just the low DWORD of the file size
    ASSERT(findFileData.nFileSizeHigh == 0);
    status.m_size = (LONG)findFileData.nFileSizeLow;

    // convert times as appropriate
    status.m_ctime = CTime(findFileData.ftCreationTime);
    status.m_atime = CTime(findFileData.ftLastAccessTime);
    status.m_mtime = CTime(findFileData.ftLastWriteTime);

    if ( status.m_ctime.GetTime() == 0 )
        status.m_ctime = status.m_mtime;

    if ( status.m_atime.GetTime() == 0 )
        status.m_atime = status.m_mtime;

    return TRUE;
}

void PASCAL CFile::SetStatus(LPCTSTR lpszFileName, const CFileStatus& status) // exception
{
    DWORD wAttr;
    FILETIME creationTime;
    FILETIME lastAccessTime;
    FILETIME lastWriteTime;
    LPFILETIME lpCreationTime = NULL;
    LPFILETIME lpLastAccessTime = NULL;
    LPFILETIME lpLastWriteTime = NULL;

    if ((wAttr = GetFileAttributes((LPTSTR)lpszFileName)) == (DWORD)-1L)
            ThrowFileExceptionOS(); // exception

    if ((DWORD)status.m_attribute != wAttr && (wAttr & readOnly))
    {
        // Set file attribute, only if currently readonly.
        // This way we will be able to modify the time assuming the
        // caller changed the file from readonly.

        if (!SetFileAttributes((LPTSTR)lpszFileName, (DWORD)status.m_attribute))
            ThrowFileExceptionOS(); // exception
    }

    // last modification time
    if (status.m_mtime.GetTime() != 0)
    {
        TimeToFileTime(status.m_mtime, &lastWriteTime);
        lpLastWriteTime = &lastWriteTime;

        // last access time
        if (status.m_atime.GetTime() != 0)
        {
            TimeToFileTime(status.m_atime, &lastAccessTime);
            lpLastAccessTime = &lastAccessTime;
        }

        // create time
        if (status.m_ctime.GetTime() != 0)
        {
            TimeToFileTime(status.m_ctime, &creationTime);
            lpCreationTime = &creationTime;
        }

        HANDLE hFile = ::CreateFile(lpszFileName, GENERIC_READ|GENERIC_WRITE,
            FILE_SHARE_READ, NULL, OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL,
            NULL);

        if (hFile == INVALID_HANDLE_VALUE)
            ThrowFileExceptionOS(); // exception

        if (!SetFileTime((HANDLE)hFile, lpCreationTime, lpLastAccessTime, lpLastWriteTime))
            ThrowFileExceptionOS(); // exception

        if (!::CloseHandle(hFile))
            ThrowFileExceptionOS(); // exception
    }

    if ((DWORD)status.m_attribute != wAttr && !(wAttr & readOnly))
    {
        if (!SetFileAttributes((LPTSTR)lpszFileName, (DWORD)status.m_attribute))
            ThrowFileExceptionOS(); // exception
    }
}



////////////////////////////////////////////////////////////////////////////
// CStdioFile implementation

CStdioFile::CStdioFile()
{
	m_pStream = NULL;
}

CStdioFile::~CStdioFile()
{
	ASSERT_ADDRESS(this, CStdioFile);

	if (m_pStream != NULL && m_bCloseOnDelete)
		Close();
}

BOOL CStdioFile::Open(LPCTSTR lpszFileName, UINT nOpenFlags)
{
	ASSERT_STRING(lpszFileName);

	m_pStream = NULL;
	if (!CFile::Open(lpszFileName, (nOpenFlags & ~typeText)))
		return FALSE;

	ASSERT(m_hFile != hFileNull);
	ASSERT(m_bCloseOnDelete);

	char szMode[4]; // C-runtime open string
	int nMode = 0;

	// determine read/write mode depending on CFile mode
	if (nOpenFlags & modeCreate)
	{
		if (nOpenFlags & modeNoTruncate)
			szMode[nMode++] = 'a';
		else
			szMode[nMode++] = 'w';
	}
	else if (nOpenFlags & modeWrite)
		szMode[nMode++] = 'a';
	else
		szMode[nMode++] = 'r';

	// add '+' if necessary (when read/write modes mismatched)
	if (szMode[0] == 'r' && (nOpenFlags & modeReadWrite) ||
		szMode[0] != 'r' && !(nOpenFlags & modeWrite))
	{
		// current szMode mismatched, need to add '+' to fix
		szMode[nMode++] = '+';
	}

	// will be inverted if not necessary
	int nFlags = _O_RDONLY|_O_TEXT;
	if (nOpenFlags & (modeWrite|modeReadWrite))
		nFlags ^= _O_RDONLY;

	if (nOpenFlags & typeBinary)
		szMode[nMode++] = 'b', nFlags ^= _O_TEXT;
	else
		szMode[nMode++] = 't';
	szMode[nMode++] = '\0';

	// open a C-runtime low-level file handle
	int nHandle = _open_osfhandle((HFILE)m_hFile, nFlags);

	// open a C-runtime stream from that handle
	if (nHandle != -1)
		m_pStream = _fdopen(nHandle, szMode);

	if (m_pStream == NULL)
	{
		CFile::Abort(); // close m_hFile
		return FALSE;
	}

	return TRUE;
}

UINT CStdioFile::Read(void* lpBuf, UINT nCount) // exception
{
    ASSERT_ARRAY_ADDRESS(m_pStream, BYTE, nCount);
	ASSERT(m_pStream != NULL);

	if (nCount == 0)
		return 0;   // avoid Win32 "null-read"

	UINT nRead = 0;

	if ((nRead = (UINT)fread(lpBuf, sizeof(BYTE), nCount, m_pStream)) == 0 && !feof(m_pStream))
		ThrowFileExceptionOS(); // exception
	if (ferror(m_pStream))
	{
		clearerr(m_pStream);
		ThrowFileExceptionOS(); // exception
	}
	return nRead;
}

void CStdioFile::Write(const void* lpBuf, UINT nCount) // exception
{
	ASSERT_ARRAY_ADDRESS_RONLY(lpBuf, BYTE, nCount);
	ASSERT(m_pStream != NULL);
	
	if (fwrite(lpBuf, sizeof(BYTE), nCount, m_pStream) != nCount)
		ThrowFileExceptionOS(); // exception
}

void CStdioFile::WriteString(LPCTSTR lpsz) // exception
{
	ASSERT_STRING(lpsz);
	ASSERT(m_pStream != NULL);

	if (_fputts(lpsz, m_pStream) == _TEOF)
		ThrowFileExceptionOS(); // exception
}

LPTSTR CStdioFile::ReadString(LPTSTR lpsz, UINT nMax) // exception
{
	ASSERT_ARRAY_ADDRESS(lpsz, TCHAR, nMax);
	ASSERT(m_pStream != NULL);

	LPTSTR lpszResult = _fgetts(lpsz, nMax, m_pStream);
	if (lpszResult == NULL && !feof(m_pStream))
	{
		clearerr(m_pStream);
		ThrowFileExceptionOS(); // exception
	}
	return lpszResult;
}

BOOL CStdioFile::ReadString(CString& rString) // exception
{
	//rString = &afxChNil;    // empty string without deallocating
	const int nMaxSize = 128;
	LPTSTR lpsz = rString.GetBuffer(nMaxSize);
	LPTSTR lpszResult;
	int nLen = 0;
	for (;;)
	{
		lpszResult = _fgetts(lpsz, nMaxSize+1, m_pStream);
		rString.ReleaseBuffer();

		// handle error/eof case
		if (lpszResult == NULL && !feof(m_pStream))
		{
			clearerr(m_pStream);
			ThrowFileExceptionOS(); // exception
		}

		// if string is read completely or EOF
		if (lpszResult == NULL ||
			(nLen = lstrlen(lpsz)) < nMaxSize ||
			lpsz[nLen-1] == '\n')
			break;

		nLen = rString.GetLength();
		lpsz = rString.GetBuffer(nMaxSize + nLen) + nLen;
	}

	// remove '\n' from end of string if present
	lpsz = rString.GetBuffer(0);
	nLen = rString.GetLength();
	if (nLen != 0 && lpsz[nLen-1] == '\n')
		rString.GetBufferSetLength(nLen-1);

	return lpszResult != NULL;
}

LONG CStdioFile::Seek(LONG lOff, UINT nFrom) // excepion
{
	ASSERT(nFrom == begin || nFrom == end || nFrom == current);
	ASSERT(m_pStream != NULL);

	if (fseek(m_pStream, lOff, nFrom) != 0)
		ThrowFileExceptionOS(); // exception

	long pos = ftell(m_pStream);
	return pos;
}

DWORD CStdioFile::GetPosition() const // exception
{
	ASSERT(m_pStream != NULL);

	long pos = ftell(m_pStream);
	if (pos == -1)
		ThrowFileExceptionOS(); // exception
	return pos;
}

void CStdioFile::Flush() // exception
{
	if (m_pStream != NULL && fflush(m_pStream) != 0)
		ThrowFileExceptionOS(); // exception
}

void CStdioFile::Close() // exception
{
	ASSERT(m_pStream != NULL);

	int nErr = 0;

	if (m_pStream != NULL)
		nErr = fclose(m_pStream);

	m_hFile = hFileNull;
	m_bCloseOnDelete = FALSE;
	m_pStream = NULL;

	if (nErr != 0)
		ThrowFileExceptionOS(); // exception
}

void CStdioFile::Abort()
{
	if (m_pStream != NULL && m_bCloseOnDelete)
		fclose(m_pStream);  // close but ignore errors
	m_hFile = hFileNull;
	m_pStream = NULL;
	m_bCloseOnDelete = FALSE;
}

//#endif // #if _MSC_VER < 1300