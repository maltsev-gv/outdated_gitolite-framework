/////////////////////////////////////////////////////////////////////////////////////////
// filelog.cpp
//
// CFileLog class implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "filelog.h"
#include "fileutil.h"
#include "fileh.h"
#include "seh.h"

#include <stdio.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

static const DWORD c_dwnNumberOfSupportedLogInstances = 128;

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// helpers
//

void __ResetStackOverflow(void)
{
    LPBYTE pStack, pGuard, pStackBase, pCommitBase;
    MEMORY_BASIC_INFORMATION mbi;
    SYSTEM_INFO si;
    DWORD PageSize;

    // Use alloca() to get the current stack pointer
    pStack = (LPBYTE)_alloca(1);

    // Find the base of the stack.
    VirtualQuery(pStack, &mbi, sizeof mbi);
    pStackBase = (LPBYTE)mbi.AllocationBase;

    VirtualQuery(pStackBase, &mbi, sizeof mbi);

    if (mbi.State &MEM_RESERVE )
    {
       pCommitBase = (LPBYTE)mbi.AllocationBase + mbi.RegionSize;
       VirtualQuery(pCommitBase, &mbi, sizeof mbi);
    }
    else
    {
        pCommitBase = pStackBase;
    }


    // Find the page just below where stack pointer currently points.
    GetSystemInfo(&si);
    PageSize = si.dwPageSize;

    pGuard = (LPBYTE) (((UINT_PTR)pStack & ~(UINT_PTR)(PageSize -1)) - PageSize);

    if ( pGuard < pStackBase)
    // We can't save this
        return;

    if (pGuard > pStackBase) {
        VirtualFree(pStackBase, pGuard -pStackBase, MEM_DECOMMIT);
    }

    VirtualAlloc(pGuard, PageSize, MEM_COMMIT, PAGE_READWRITE);
    VirtualProtect(pGuard, PageSize, PAGE_READWRITE | PAGE_GUARD, &PageSize);
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CFileLog class
//

// constructor/destructor
CFileLog::CFileLog()
:   m_bShowTimeOnly(true)
{
}

CFileLog::~CFileLog()
{
    Uninit();
}

//second level initialization
void CFileLog::Init(LPCTSTR szFullFileName, DWORD dwFileCreationMask/*=0*/) // exception
{
    ASSERT_STRING(szFullFileName);

    if ( 0 == dwFileCreationMask )
    {
		dwFileCreationMask = CFile::modeWrite |
                             CFile::shareDenyWrite |
                             CFile::modeCreate |
                             CFile::modeNoTruncate; // default mask
    }

    // Returns file path with slash at the end
    CString strPath = GetFilePath(szFullFileName); // exception
    DirectoryCreater(strPath); // WARNING: result is ignored

    BOOL bRet = m_objFile.Open(szFullFileName, dwFileCreationMask);
    if ( !bRet )
    {
        DWORD dwErr = ::GetLastError();
        bool bIsDone = false;
        if (ERROR_SHARING_VIOLATION == dwErr || ERROR_ACCESS_DENIED == dwErr)
        {
            // existion log file is being used by another process
            // it causes ERROR_SHARING_VIOLATION or if we have different accounts
            // then it causes ERROR_ACCESS_DENIED
            // split log file to support logging for another instance
            
            TCHAR szFileTitle[_MAX_FNAME];
            TCHAR szFileExt[_MAX_EXT];
            CString strNewFileName; 
            CString strFullFileName;
            
            _tsplitpath( szFullFileName, NULL, NULL, szFileTitle, szFileExt);

            int i = 1; // log instance index, begins with '1'
            // try to open new log file...
            while (i < c_dwnNumberOfSupportedLogInstances)
            {
                strNewFileName.Format(_T("%s#%d%s"), szFileTitle, i, szFileExt); // exception
                strFullFileName = ChangeFileTitle( szFullFileName, strNewFileName); // exception
                bRet = m_objFile.Open(strFullFileName, dwFileCreationMask);
                if (bRet)
                {
                    // success
                    bIsDone = true;
                    break;
                }
                i++;
            }
            
        }
        
        if (!bIsDone)
            VRF_OS_ERROR(HRESULT_FROM_WIN32(dwErr)); // exception
    }

    if ( dwFileCreationMask | CFile::modeNoTruncate )
    {
        // Seek to end of file
        m_objFile.Seek( 0, CFile::end); // exception
    }
}

void CFileLog::Uninit()
{
    TRY
    {
        if ( !IsFileNull(m_objFile) )
            m_objFile.Close(); // exception

        else
            NULL_OP(); // file has not been opened yet
    }
    CATCH_ALL(e)
    {
        m_objFile.Abort();
    }
    END_CATCH_ALL
}

// operations
bool CFileLog::Log( const void *pvBuff, UINT32 dwsBuff)
{
    ASSERT(!IsFileNull(m_objFile)); // call Init the first
    ASSERT_ARRAY_ADDRESS(pvBuff, BYTE, dwsBuff);

    bool bIsDone = false;
    TRY
    {
        m_objFile.Write( pvBuff, dwsBuff);
        bIsDone = true;
    }
    END_TRY
    return bIsDone;
}

bool CFileLog::Log(LPCTSTR szInfo)
{
    ASSERT(!IsFileNull(m_objFile)); // call Init the first
    ASSERT_STRING(szInfo);

    bool bIsDone = false;
    TRY
    {
        CSehFrame frame;
        frame.MapSe2Ce();

        // TODO: must be created as separated helper
        LPSTR lpszInfo = NULL;
        try
        {
            USES_CONVERSION;
            lpszInfo = T2A((LPTSTR)szInfo); // a stack overflow exception is generated if 
                // the space cannot be allocated
        }
        catch(CStackOverflow& ex)
        {
            ex; // to avoid unused warning
            __ResetStackOverflow(); // make rollback of the stack

            frame.UnmapSe2Ce(); // unmap SE before
            VRF_MEMORY(false); // exception
        }
        catch(CSEx& ex)
        {
            ex; // to avoid unused warning
            ASSERT(false); // we don't support any type of exception except stack overflow

            frame.UnmapSe2Ce(); // unmap SE before
            VRF_NOT_SUPPORTED(false); // exception
        }

        frame.UnmapSe2Ce(); // we must unmap se from ce because m_file has its own handler
            // of structured exceptions

        m_objFile.Write(lpszInfo, static_cast<UINT32>(strlen(lpszInfo) * sizeof(char)));
        bIsDone = true;
    }
    END_TRY

    return bIsDone;
}

bool CFileLog::LogPrint(LPCTSTR szFormat, ...)
{
    ASSERT(!IsFileNull(m_objFile)); // call Init the first
    ASSERT_STRING(szFormat);

    va_list arglist;
    va_start( arglist, szFormat);

    TCHAR szBuff[4096];
    _vsntprintf(szBuff, COUNTOF(szBuff) - 1, szFormat, arglist);

    szBuff[COUNTOF(szBuff) - 1] = '\x0';
    va_end( arglist);

    return Log(szBuff);
}

bool CFileLog::Log(CTime Time)
{
    ASSERT(!IsFileNull(m_objFile)); // call Init the first

    bool bIsDone = false;
    TRY
    {
        CString str;
        if (m_bShowTimeOnly)
            str = Time.Format(_T("%X")); // exception
        else 
            str = Time.Format(_T("%x %X")); // exception
        
        bIsDone = Log((LPCTSTR)str);
    }
    END_TRY

    return bIsDone;
}

bool CFileLog::Flush()
{
    ASSERT(!IsFileNull(m_objFile)); // call Init the first

    bool bIsDone = false;
    TRY
    {
        m_objFile.Flush(); // exception
        bIsDone = true;
    }
    END_TRY

    return bIsDone;
    
}


// returns full path mane of the file
void CFileLog::GetFileName(CString* pstrFileName) // exception
{
    ASSERT_ADDRESS(pstrFileName, CString);

    m_objFile.GetFileName(pstrFileName); // exception    
}
