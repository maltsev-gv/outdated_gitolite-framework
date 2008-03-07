/////////////////////////////////////////////////////////////////////////////////////////
// cfilefind.ino
//
// CFileFind inline. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CFILEFIND_INL_
#define __CFILEFIND_INL_

#include "fileutil.h"

//
// inline functions
//

inline BOOL CFileFind::IsReadOnly() const
{
    return MatchesMask(FILE_ATTRIBUTE_READONLY);
}

inline BOOL CFileFind::IsDirectory() const
{
    return MatchesMask(FILE_ATTRIBUTE_DIRECTORY);
}

inline BOOL CFileFind::IsCompressed() const
{
    return MatchesMask(FILE_ATTRIBUTE_COMPRESSED);
}

inline BOOL CFileFind::IsSystem() const
{
    return MatchesMask(FILE_ATTRIBUTE_SYSTEM);
}

inline BOOL CFileFind::IsHidden() const
{
    return MatchesMask(FILE_ATTRIBUTE_HIDDEN);
}

inline BOOL CFileFind::IsTemporary() const
{
    return MatchesMask(FILE_ATTRIBUTE_TEMPORARY);
}

inline BOOL CFileFind::IsNormal() const
{
    return MatchesMask(FILE_ATTRIBUTE_NORMAL);
}

inline BOOL CFileFind::IsArchived() const
{
    return MatchesMask(FILE_ATTRIBUTE_ARCHIVE);
}

// attribute functions
inline CString CFileFind::GetFileURL() const // exception
{
    ASSERT(m_hContext != NULL);

    CString strResult;
    strResult = ("file://"); // exception
    strResult += GetFilePath(); // exception
    return strResult; // exception. Need extra memory allocation for temp string
}

inline CString CFileFind::GetRoot() const // exception
{
    ASSERT(m_hContext != NULL);
    return m_strRoot; // exception. Need extra memory allocation for temp string
}

inline CString CFileFind::GetFilePath() const // exception
{
    ASSERT(m_hContext != NULL);

    CString strResult;
    strResult = m_strRoot; // exception

    if ( !IsFileSeparator(strResult[strResult.GetLength() - 1]) )
        strResult += m_chDirSeparator; // exception

    strResult += GetFileName(); // exception
    return strResult; // exception. Need extra memory allocation for temp string
}

inline CString CFileFind::GetFileTitle() const // exception
{
    ASSERT(m_hContext != NULL);

    CString strFullName;
    strFullName = GetFileName(); // exception

    CString strResult;
    
#if _MSC_VER < 1400
    _tsplitpath(strFullName, NULL, NULL, strResult.GetBuffer(_MAX_PATH), NULL); // exception
#else
	_tsplitpath_s(
		strFullName, 
		NULL, 
		0,
		NULL, 
		0,
		strResult.GetBuffer(_MAX_PATH), 
		_MAX_PATH,
		NULL,
		0
		); // exception
#endif

    strResult.ReleaseBuffer();
    return strResult; // exception. Need extra memory allocation for temp string
}

inline CString CFileFind::GetFileName() const
{
    ASSERT(m_hContext != NULL);

    CString ret;
    if (m_pFoundInfo != NULL)
        ret = ((LPWIN32_FIND_DATA) m_pFoundInfo)->cFileName; // exception

    return ret; // exception. Need extra memory allocation for temp string
}


#endif // __CFILEFIND_INL_
