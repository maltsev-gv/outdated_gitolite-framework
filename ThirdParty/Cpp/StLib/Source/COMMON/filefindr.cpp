/////////////////////////////////////////////////////////////////////////////////////////
// filefindr.cpp
//
// search of files by mask in directory and all subdirectories
/////////////////////////////////////////////////////////////////////////////////////////
#include "stdafx.h"

#include "filefindr.h"
#include "fileutil.h"
#include "strutil.h"
#include "stackmem.h"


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
// CFileFindCached class
//

// constructor/destructor
CFileFindCached::CFileFindCached() : m_bInited(false)
{
}

CFileFindCached::~CFileFindCached()
{
}

// second level initialization
void CFileFindCached::Init(LPCTSTR lpcszRootDir, LPCTSTR lpcszMask) // exception
{
    // Need a strong test
    ASSERT(!m_bInited); // init only once
    ASSERT_STRING(lpcszRootDir);
    ASSERT_STRING(lpcszMask);

    CString strFileMask;
    FixSlash(lpcszRootDir, &strFileMask, needSlash); // exception

    strFileMask += lpcszMask; // exception

    CFileFind finder;
    BOOL bFind = finder.FindFile(strFileMask);

    while ( bFind )
    {
        bFind = finder.FindNextFile();
        if ( !finder.IsDirectory() )
        {
            CString strFileName;
            FixSlash(lpcszRootDir, &strFileName, needSlash); // exception

            strFileName += finder.GetFileName(); // exception
            m_files.Add(strFileName); // exception
        }
    }

    m_bInited = true;
}

// implementation
UINT32 CFileFindCached::GetFilesNumber()
{
    ASSERT(m_bInited); // call init first
    return static_cast<UINT32>(m_files.GetSize());
}

LPCTSTR CFileFindCached::GetFileName(UINT32 nFilePos)
{
    ASSERT(m_bInited); // call init first
    return (LPCTSTR)m_files[nFilePos];
}

//diagnostic functions
#ifdef _DEBUG
void CFileFindCached::Dump()
{
    ASSERT(m_bInited); // call init first

    UINT32 nFiles = GetFilesNumber();
    for ( UINT32 nF = 0; nF < nFiles; nF++)
    {
        LPCTSTR lpcszFileName = GetFileName(nF);
        TRACE1("FileName %s\n", lpcszFileName);
    }
}
#endif

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CFileFinderBaseR class
//

// consts
const TCHAR CFileFinderBaseR::ms_szWILD_CARD[] = _T("*.*");

// constructor/destructor
CFileFinderBaseR::CFileFinderBaseR()
{
    DBG_CODE(m_bInited = false);
}

CFileFinderBaseR::~CFileFinderBaseR()
{
}

// initialization helper
void CFileFinderBaseR::_Init(LPCTSTR lpcszRootDir, LPCTSTR lpcszMask,
                             EWhereToFind direction) // exception
{
    ASSERT(!m_bInited); // init only once
    ASSERT_STRING(lpcszRootDir);
    ASSERT_STRING(lpcszMask);
    ASSERT(direction == everyWhere || direction == onlyInLeafs || direction == onlyRoot);

    m_direction = direction; // only for internal use, during the initialization
    m_lpcszMask = lpcszMask; // only for internal use, during the initialization

    _FindNext(lpcszRootDir); // exception

    DBG_CODE(m_bInited = true);
}

// local helper
static LPCTSTR __MakePath(LPCTSTR lpcszDir, LPCTSTR lpcszFileName, CStackMem& buf) // exception
{
    ASSERT_STRING(lpcszDir);
    ASSERT_STRING(lpcszFileName);

    size_t nLen = _tcslen(lpcszDir) + _tcslen(lpcszFileName) + 2; // +2 for terminator
        // and ending slash

    TCHAR* pPath = (TCHAR*)buf.Allocate(nLen); // exception, possibly memory isn't reallocated
    VRF_MEMORY(FixSlash(lpcszDir, pPath, nLen, needSlash)); // exception

    size_t nFull;
    TcsnCat(lpcszFileName, pPath, nLen, &nFull);

    ASSERT(nFull <= nLen); // invalid buffer length
    return pPath;
}

// helper functions
void CFileFinderBaseR::_FindNext(LPCTSTR lpcszRootDir) // exception
{
    ASSERT_STRING(lpcszRootDir);

    bool bDirExist; // true if current directory has subfolders
    _FindDirectory(lpcszRootDir, &bDirExist); // exception. To start recursion

    // backward movement of the recursion. To check whether the current directory satisfies
    // search condition

    if ( bDirExist && m_direction == onlyInLeafs )
        return; // we are interested in leaf directories only, but it's not a leaf. So the
        // current directory doesn't satisfy the search condition, therefore just skip it

    // compound file mask
    CStackMemT<TCHAR, _MAX_PATH> buf; // avoid dynamical memory allocation
    LPCTSTR pMask = __MakePath(lpcszRootDir, m_lpcszMask, buf); // exception

    // find the files matched the mask
    CFileFind finder;
    BOOL bFind = finder.FindFile(pMask); // find all matched files in current directory

    while ( bFind )
    {
        bFind = finder.FindNextFile();
        if ( !finder.IsDirectory() )
        {
            // we've found a file satisfying our conditions (path and mask)
            CString strFileName = finder.GetFileName(); // exception
            _AddFile(lpcszRootDir, strFileName); // exception
        }
    }
}

void CFileFinderBaseR::_FindDirectory(LPCTSTR lpcszRootDir, bool* pbDirExist) // exception
{
    ASSERT_STRING(lpcszRootDir);
    ASSERT_ADDRESS(pbDirExist, bool);

    // "*.*" for get all subdirectories in directory
    CStackMemT<TCHAR, _MAX_PATH> buf; // avoid dynamical memory allocation
    LPCTSTR pMask = __MakePath(lpcszRootDir, ms_szWILD_CARD, buf); // exception

    // find all directories
    CFileFind finder;
    BOOL bFind = finder.FindFile(pMask);

    bool bDirExist = false; // false if there is not any subdirectory
    while ( bFind ) 
    {
        bFind = finder.FindNextFile();
        if ( finder.IsDirectory() && !finder.IsDots() && m_direction != onlyRoot )
        {
            // we 've found a subdirectory, and it's not the dots
            CString strFileName = finder.GetFileName(); // exception

            CStackMemT<TCHAR, _MAX_PATH> buf2; // avoid dynamical memory allocation
            LPCTSTR pNextFile = __MakePath(lpcszRootDir, strFileName, buf2); // exception

            _FindNext(pNextFile); // exception. Find files in the found subdirectory
            bDirExist = true;
        }
    }

    *pbDirExist = bDirExist;
}

void CFileFinderBaseR::_AddFile(LPCTSTR lpcszDir, LPCTSTR lpcszFileName) // exception
{
    ASSERT_STRING(lpcszDir);
    ASSERT_STRING(lpcszFileName);

    CStackMemT<TCHAR, _MAX_PATH> buf; // avoid dynamical memory allocation
    LPCTSTR pPath = __MakePath(lpcszDir, lpcszFileName, buf); // exception

    _Add(pPath); // exception. Add according to base class specific
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CFileFinderAR class
//

// constructor/destructor
CFileFinderAR::CFileFinderAR()
{
    DBG_CODE(m_bInited = false);

    m_nGrowBy = 1;
    m_files.SetSize(0, m_nGrowBy); // to avoid extra memory reallocation
}

CFileFinderAR::~CFileFinderAR()
{
}

// second level initialization
void CFileFinderAR::Init(LPCTSTR lpcszRootDir, LPCTSTR lpcszMask,
                         EWhereToFind direction) // exception
{
    ASSERT(!m_bInited); // init only once
    ASSERT_STRING(lpcszRootDir);
    ASSERT_STRING(lpcszMask);
    ASSERT(direction == everyWhere || direction == onlyInLeafs || direction == onlyRoot);

    _Init(lpcszRootDir, lpcszMask, direction); // exception
    DBG_CODE(m_bInited = true);
}

// implementation
UINT32 CFileFinderAR::GetFilesNum() const
{
    ASSERT(m_bInited); // call init first

    UINT32 nFilesNum = static_cast<UINT32>(m_files.GetSize());
    return nFilesNum;
}

LPCTSTR CFileFinderAR::GetFileName(UINT32 nFile) const
{
    ASSERT(m_bInited); // call init first
    ASSERT(nFile < GetFilesNum());

    return (LPCTSTR)m_files[nFile];
}

//diagnostic functions
#ifdef _DEBUG
void CFileFinderAR::Dump()
{
    ASSERT(m_bInited); // call init first

    UINT32 nFilesNum = GetFilesNum();
    for ( UINT32 nF = 0; nF < nFilesNum; nF++ )
    {
        LPCTSTR lpcszFileName = GetFileName(nF);
        TRACE1("Found file - %s\n", lpcszFileName);
    }
}
#endif

// helpers
bool CFileFinderAR::Copy(CArray<CString, const CString&>* pFiles) const
{
    ASSERT(m_bInited); // call init first
    ASSERT(pFiles != 0);

    bool bRes = false;
TRY
{
    pFiles->Copy(m_files); // exception
    bRes = true;
}
END_TRY

    return bRes;
}

// hooks of base class
void CFileFinderAR::_Add(LPCTSTR lpcszFileName) // exception
{
    ASSERT_STRING(lpcszFileName);

    m_files.Add(lpcszFileName); // exception
    ASSERT(m_files.GetSize() > 0); // int overflow

    if ( (UINT32)m_files.GetSize() >= m_nGrowBy )
    {
        ASSERT(m_nGrowBy < 2 * m_nGrowBy); // uint overflow
        VRF_MEMORY(m_nGrowBy < 2 * m_nGrowBy); // exception

        m_nGrowBy *= 2;
        m_files.SetSize(m_files.GetSize(), m_nGrowBy); // exception
    }
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CFileFinderLR class
//

// constructor/destructor
CFileFinderLR::CFileFinderLR() : m_cur(NULL)
{
    DBG_CODE(m_bInited = false);
}

CFileFinderLR::~CFileFinderLR()
{
}

// second level initialization
void CFileFinderLR::Init(LPCTSTR lpcszRootDir, LPCTSTR lpcszMask,
                         EWhereToFind direction) // exception
{
    ASSERT(!m_bInited); // init only once
    ASSERT_STRING(lpcszRootDir);
    ASSERT_STRING(lpcszMask);
    ASSERT(direction == everyWhere || direction == onlyInLeafs || direction == onlyRoot);

    _Init(lpcszRootDir, lpcszMask, direction); // exception
    DBG_CODE(m_bInited = true);
}

// implementation
void CFileFinderLR::GoTop()
{
    ASSERT(m_bInited); // call Init first
    m_cur = m_files.GetHeadPosition();
}

LPCTSTR CFileFinderLR::GetNext()
{
    ASSERT(m_bInited); // call Init first
    ASSERT(!IsEOF());

    if ( IsEOF() )
        return false;

    CString& strFile = m_files.GetNext(m_cur);
    LPCTSTR pFile = (LPCTSTR)strFile;

    ASSERT_STRING(pFile);
    return pFile;
}

bool CFileFinderLR::IsEOF()
{
    ASSERT(m_bInited); // call Init first
    return (NULL == m_cur);
}

// hooks of base class
void CFileFinderLR::_Add(LPCTSTR lpcszFileName) // exception
{
    ASSERT_STRING(lpcszFileName);
    m_files.AddTail(lpcszFileName); // exception
}
