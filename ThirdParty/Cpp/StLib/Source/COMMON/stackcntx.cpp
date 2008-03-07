/////////////////////////////////////////////////////////////////////////////////////////
// stackcntx.cpp
//
// stack tracer context implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "stackcntx.h"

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
// CTraceSTraceCntx class
//

CTraceSTraceCntx::CTraceSTraceCntx()
{
}

CTraceSTraceCntx::~CTraceSTraceCntx()
{
}

// CSTraceContextI implementation
bool CTraceSTraceCntx::Push(LPCTSTR lpcszDump)
{
    ASSERT_STRING(lpcszDump);
    lpcszDump; // avoid unused warning in release version

    TRACE(_T("%s"), lpcszDump);
    return true; // always returns true
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// COutputSTraceCntx class
//

COutputSTraceCntx::COutputSTraceCntx()
{
}

COutputSTraceCntx::~COutputSTraceCntx()
{
}

// CSTraceContextI implementation
bool COutputSTraceCntx::Push(LPCTSTR lpcszDump)
{
    ASSERT_STRING(lpcszDump);

    ::OutputDebugString(lpcszDump);
    return true; // always returns true
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CFileSTraceCntx class
//

CFileSTraceCntx::CFileSTraceCntx(LPCTSTR lpcszFileName)
{
    ASSERT_STRING(lpcszFileName);
    _tcsncpy(m_szFileName, lpcszFileName, COUNTOF(m_szFileName));
}

CFileSTraceCntx::~CFileSTraceCntx()
{
}

// CSTraceContextI implementation
bool CFileSTraceCntx::Push(LPCTSTR lpcszDump)
{
    ASSERT_STRING(lpcszDump);

    CFile file;
    bool bOpen = false;

    bool bRes = false;
TRY
{
    UINT32 nFlags = CFile::modeWrite | CFile::modeCreate | CFile::shareDenyWrite | 
                    CFile::modeNoTruncate;

    file.Open(m_szFileName, nFlags); // exception
    bOpen = true;

    file.SeekToEnd(); // exception
    file.Write(lpcszDump, lstrlen(lpcszDump) * sizeof(TCHAR)); // exception

    file.Flush(); // exception
    file.Close(); // exception

    bRes = true;
}
CATCH_ALL(e)
{
    if(bOpen)
    {
    TRY
    {
        file.Close(); // exception
    }
    CATCH_ALL(e)
    {
        file.Abort();
    }
    END_CATCH_ALL
    }
}
END_CATCH_ALL

    return bRes;
}

