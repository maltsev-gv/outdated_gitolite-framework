/////////////////////////////////////////////////////////////////////////////////////////
// cfilefind.h
//
// CFileFind. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CFILEFIND_H_
#define __CFILEFIND_H_

//
// CFileFind class
//

class CFileFind
{
public:
    // constructor/destructor
    CFileFind();
    ~CFileFind();

    // implementation
    NOTW void Close();
    BOOL FindFile(LPCTSTR pstrName = NULL, DWORD dwUnused = 0); // exception
    BOOL FindNextFile();

    // attribute functions
    CString GetFileURL() const; // exception
    CString GetRoot() const; // exception
    CString GetFilePath() const; // exception
    CString GetFileTitle() const; // exception
    CString GetFileName() const; // exception

    NOTW DWORD GetLength() const;
#if defined(_X86_) || defined(_ALPHA_)
    NOTW __int64 GetLength64() const;
#endif

    NOTW BOOL GetLastAccessTime(FILETIME* pTimeStamp) const;
    NOTW BOOL GetLastWriteTime(FILETIME* pTimeStamp) const;
    NOTW BOOL GetCreationTime(FILETIME* pTimeStamp) const;

    NOTW BOOL MatchesMask(DWORD dwMask) const;
    NOTW BOOL IsDots() const;
        // returns TRUE if the file name is "." or ".." and the file is a directory

    NOTW BOOL IsReadOnly() const;
    NOTW BOOL IsDirectory() const;
    NOTW BOOL IsCompressed() const;
    NOTW BOOL IsSystem() const;
    NOTW BOOL IsHidden() const;
    NOTW BOOL IsTemporary() const;
    NOTW BOOL IsNormal() const;
    NOTW BOOL IsArchived() const;

private:
    // helper function
    void _CloseContext() { ASSERT(m_hContext != NULL); ::FindClose(m_hContext); }

private:
    void* m_pFoundInfo;
    void* m_pNextInfo;
    HANDLE m_hContext;
    CString m_strRoot;
    TCHAR m_chDirSeparator; // not '\\' for Internet classes
};

#include "cfilefind.inl"

#endif // __CFILEFIND_H_
