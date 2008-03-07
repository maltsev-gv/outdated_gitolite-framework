/////////////////////////////////////////////////////////////////////////////////////////
// cfilefind.cpp
//
// CFileFind. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "cfilefind.h"
#include "fileutil.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CFileFind class
//

// constructor/destructor
CFileFind::CFileFind() : m_pFoundInfo(NULL), m_pNextInfo(NULL), m_hContext(NULL), 
                         m_chDirSeparator('\\')
{
}

CFileFind::~CFileFind()
{
    Close();
}

// implementation
void CFileFind::Close()
{
    if ( m_pFoundInfo != NULL )
    {
        delete m_pFoundInfo;
        m_pFoundInfo = NULL;
    }

    if ( m_pNextInfo != NULL )
    {
        delete m_pNextInfo;
        m_pNextInfo = NULL;
    }

    if ( m_hContext != NULL && m_hContext != INVALID_HANDLE_VALUE )
    {
        _CloseContext();
        m_hContext = NULL;
    }
}

BOOL CFileFind::FindFile(LPCTSTR pstrName /* = NULL */, DWORD /*dwUnused = 0 */)
{
    ASSERT_STRING(pstrName);

    Close();
    m_pNextInfo = new WIN32_FIND_DATA; // WARNING: ignore exception

    if (pstrName == NULL)
        pstrName = _T("*.*");

    lstrcpy(((WIN32_FIND_DATA*) m_pNextInfo)->cFileName, pstrName);
    m_hContext = ::FindFirstFile(pstrName, (WIN32_FIND_DATA*) m_pNextInfo);

    if (m_hContext == INVALID_HANDLE_VALUE)
    {
        DWORD dwTemp = ::GetLastError();
        Close();
        ::SetLastError(dwTemp);
        return FALSE;
    }

    LPTSTR pstrRoot = m_strRoot.GetBufferSetLength(_MAX_PATH); // WARNING: ignore exception
    LPCTSTR pstr = _tfullpath(pstrRoot, pstrName, _MAX_PATH);
    ASSERT(pstr != NULL); // passed name isn't a valid path but was found by the API

    if (pstr == NULL)
    {
        m_strRoot.ReleaseBuffer(-1);
        Close();

        ::SetLastError(ERROR_INVALID_NAME);
        return FALSE;
    }

    else
    {
        // find the last forward or backward whack
        LPTSTR pstrBack  = _tcsrchr(pstrRoot, '\\');
        LPTSTR pstrFront = _tcsrchr(pstrRoot, '/');

        if (pstrFront != NULL || pstrBack != NULL)
        {
            if (pstrFront == NULL)
                pstrFront = pstrRoot; // WARNING: ignore exception

            if (pstrBack == NULL)
                pstrBack = pstrRoot; // WARNING: ignore exception

            // from the start to the last whack is the root
            if (pstrFront >= pstrBack)
                *pstrFront = '\0'; // WARNING: ignore exception
            else
                *pstrBack = '\0'; // WARNING: ignore exception
        }

        m_strRoot.ReleaseBuffer(-1);
    }

    return TRUE;
}

BOOL CFileFind::FindNextFile()
{
    ASSERT(m_hContext != NULL);

    if (m_hContext == NULL)
        return FALSE;

    if (m_pFoundInfo == NULL)
        m_pFoundInfo = new WIN32_FIND_DATA; // WARNING: ignore exception

    void* pTemp = m_pFoundInfo;
    m_pFoundInfo = m_pNextInfo;
    m_pNextInfo = pTemp;

    return ::FindNextFile(m_hContext, (LPWIN32_FIND_DATA) m_pNextInfo);
}



DWORD CFileFind::GetLength() const
{
    ASSERT(m_hContext != NULL);

    if (m_pFoundInfo != NULL)
        return ((LPWIN32_FIND_DATA) m_pFoundInfo)->nFileSizeLow;

    else
        return 0;
}

#if defined(_X86_) || defined(_ALPHA_)
__int64 CFileFind::GetLength64() const
{
    ASSERT(m_hContext != NULL);

    if (m_pFoundInfo != NULL)
        return ((LPWIN32_FIND_DATA) m_pFoundInfo)->nFileSizeLow +
                (static_cast<__int64>(((LPWIN32_FIND_DATA) m_pFoundInfo)->nFileSizeHigh) << 32);

    else
        return 0;
}
#endif

BOOL CFileFind::GetLastAccessTime(FILETIME* pTimeStamp) const
{
    ASSERT(m_hContext != NULL);
    ASSERT(pTimeStamp != NULL);

    if (m_pFoundInfo != NULL && pTimeStamp != NULL)
    {
        *pTimeStamp = ((LPWIN32_FIND_DATA) m_pFoundInfo)->ftLastAccessTime;
        return TRUE;
    }

    else
        return FALSE;
}

BOOL CFileFind::GetLastWriteTime(FILETIME* pTimeStamp) const
{
    ASSERT(m_hContext != NULL);
    ASSERT(pTimeStamp != NULL);

    if (m_pFoundInfo != NULL && pTimeStamp != NULL)
    {
        *pTimeStamp = ((LPWIN32_FIND_DATA) m_pFoundInfo)->ftLastWriteTime;
        return TRUE;
    }

    else
        return FALSE;
}

BOOL CFileFind::GetCreationTime(FILETIME* pTimeStamp) const
{
    ASSERT(m_hContext != NULL);

    if (m_pFoundInfo != NULL && pTimeStamp != NULL)
    {
        *pTimeStamp = ((LPWIN32_FIND_DATA) m_pFoundInfo)->ftCreationTime;
        return TRUE;
    }

    else
        return FALSE;
}

BOOL CFileFind::MatchesMask(DWORD dwMask) const
{
    ASSERT(m_hContext != NULL);

    if (m_pFoundInfo != NULL)
        return (!!(((LPWIN32_FIND_DATA) m_pFoundInfo)->dwFileAttributes & dwMask));

    else
        return FALSE;
}

BOOL CFileFind::IsDots() const
{
    ASSERT(m_hContext != NULL);

    BOOL bResult = FALSE;
    if (m_pFoundInfo != NULL && IsDirectory())
    {
        LPWIN32_FIND_DATA pFindData = (LPWIN32_FIND_DATA) m_pFoundInfo;
        if (pFindData->cFileName[0] == '.')
        {
            if (pFindData->cFileName[1] == '\0' ||
                (pFindData->cFileName[1] == '.' && pFindData->cFileName[2] == '\0'))
            {
                bResult = TRUE;
            }
        }
    }

    return bResult;
}
