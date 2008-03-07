/////////////////////////////////////////////////////////////////////////////////////////
// logcntxim.cpp
//
// log context interface implementations
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "logcntxim.h"
#include "strutil.h"

// system
#include <stdio.h>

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
// CBaseLogCntx class
//

// size of stack based buffer to make a formatted output
static const DWORD c_dwsInternalBuffToFormat = 4096; 

// constructor/destructor
CBaseLogCntx::CBaseLogCntx()
:   m_bShowTimeOnly(true)
{
}

CBaseLogCntx::~CBaseLogCntx()
{
}

// CLogContext interface
bool CBaseLogCntx::Push(CTime tmStamp)
{
    bool bRes = false;
TRY
{
    CString str;
    if (m_bShowTimeOnly)
        str = tmStamp.Format(_T("%X")); // exception
    else 
        str = tmStamp.Format(_T("%x %X")); // exception
    
    bRes = Push((LPCTSTR)str);
}
END_TRY

    return bRes;
}

bool CBaseLogCntx::FormattedPush(LPCTSTR szFormat, ...)
{
    ASSERT_STRING(szFormat);

    va_list arglist;
    va_start( arglist, szFormat);

    bool bRes = CBaseLogCntx::FormattedPush(szFormat, arglist);
    va_end( arglist);

    return bRes;
}

bool CBaseLogCntx::FormattedPush(LPCTSTR szFormat, va_list arglist)
{
    ASSERT_STRING(szFormat);

    // WARNING: HARDCODE below, must be removed in the future
    TCHAR szBuf[c_dwsInternalBuffToFormat];

    szBuf[COUNTOF(szBuf) - 1] = _T('\x0');
    _vsntprintf(szBuf, COUNTOF(szBuf), szFormat, arglist);

    if ( _T('\x0') != szBuf[COUNTOF(szBuf) - 1] )
        return false; // buffer overflow...

    return Push(szBuf);
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CTraceLogCntx class
//

// constructor/destructor
CTraceLogCntx::CTraceLogCntx()
{
}

CTraceLogCntx::~CTraceLogCntx()
{
}

// CLogContext interface
bool CTraceLogCntx::Push(LPCTSTR lpcszInfo)
{
    ASSERT_STRING(lpcszInfo);
    lpcszInfo; // avoid unused warning

    TRACE1("%s", lpcszInfo);
    return true;
}

bool CTraceLogCntx::Push(CTime tmStamp)
{
    return CBaseLogCntx::Push(tmStamp);
}

bool CTraceLogCntx::Push(const void *pBuf, UINT32 nBufLen)
{
    ASSERT_ARRAY_ADDRESS(pBuf, BYTE, nBufLen);
    pBuf; // avoid unused warning

    // TODO: need to create a helper to have common behaviour for all log context impl
    for ( UINT32 nI = 0; nI < nBufLen; nI++ )
    {
        TRACE1("%d", ((const BYTE*)pBuf)[nI]);
    }

    return true;
}

bool CTraceLogCntx::FormattedPush(LPCTSTR szFormat, ...)
{
    ASSERT_STRING(szFormat);

    va_list arglist;
    va_start(arglist, szFormat);

    return CBaseLogCntx::FormattedPush(szFormat, arglist);
    // va_end( arglist); may be skipped...
}

bool CTraceLogCntx::FormattedPush(LPCTSTR szFormat, va_list arglist)
{
    ASSERT_STRING(szFormat);
    return CBaseLogCntx::FormattedPush(szFormat, arglist);
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CFileLogCntx class
//

// constructor/destructor
CFileLogCntx::CFileLogCntx(LPCTSTR szFullFileName, UINT32 dwFileCreationMask/* = 0*/)
{
    ASSERT_STRING(szFullFileName);

    size_t nFullSize;
    TcsnCpy1(szFullFileName, m_szFileName, COUNTOF(m_szFileName), &nFullSize);

    ASSERT(nFullSize < COUNTOF(m_szFileName)); // path is not fitted in our buffer

    m_nMask = dwFileCreationMask;
    m_bInit = false;
}

CFileLogCntx::~CFileLogCntx()
{
    m_bInit = false;
}

// CLogContext interface
bool CFileLogCntx::Push(LPCTSTR lpcszInfo)
{
    ASSERT_STRING(lpcszInfo);

    if ( !_Init() )
        return false; // initialization failed, nothing to log

    return m_log.Log(lpcszInfo);
}

bool CFileLogCntx::Push(CTime tmStamp)
{
    if ( !_Init() )
        return false; // initialization failed, nothing to log

    return CBaseLogCntx::Push(tmStamp);
}

bool CFileLogCntx::Push(const void *pBuf, UINT32 nBufLen)
{
    ASSERT_ARRAY_ADDRESS(pBuf, BYTE, nBufLen);

    if ( !_Init() )
        return false; // initialization failed, nothing to log

    // TODO: need to create a helper to have common behaviour for all log context impl
    return m_log.Log(pBuf, nBufLen);
}

bool CFileLogCntx::FormattedPush( LPCTSTR szFormat, ...)
{
    ASSERT_STRING(szFormat);

    if ( !_Init() )
        return false; // initialization failed, nothing to log

    va_list arglist;
    va_start(arglist, szFormat);

    return CBaseLogCntx::FormattedPush(szFormat, arglist);
    // va_end( arglist); may be skipped...
}

bool CFileLogCntx::FormattedPush( LPCTSTR szFormat, va_list arglist)
{
    ASSERT_STRING(szFormat);

    if ( !_Init() )
        return false; // initialization failed, nothing to log

    return CBaseLogCntx::FormattedPush(szFormat, arglist);
}

// second level initialization
bool CFileLogCntx::_Init()
{
    if ( m_bInit )
        return true; // initiliazation has already passed

TRY
{
    ASSERT(!m_bInit); // error in synchronization

    m_log.Init(m_szFileName, m_nMask); // exception
    m_bInit = true;
}
END_TRY

    return m_bInit;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CChainLogCntx class
//

// constructor/destructor
CChainLogCntx::CChainLogCntx(CLogContextI* pCntx, CChainLogCntx* pNext /*= NULL*/) : 
    m_pCntx(pCntx), m_pNext(pNext)
{
    ASSERT_ADDRESS(pCntx, CLogContextI);
    ASSERT_ADDRESS_OR_NULL(pNext, CChainLogCntx);
}

CChainLogCntx::~CChainLogCntx()
{
}

// CLogContext interface
bool CChainLogCntx::Push(LPCTSTR lpcszInfo)
{
    ASSERT_ADDRESS(m_pCntx, CLogContextI);
    ASSERT_ADDRESS_OR_NULL(m_pNext, CChainLogCntx);

    bool bRes = m_pCntx->Push(lpcszInfo);

    if ( m_pNext )
        return bRes && m_pNext->Push(lpcszInfo);

    else
        return bRes; // it's terminated cntx
}

bool CChainLogCntx::Push(CTime tmStamp)
{
    ASSERT_ADDRESS(m_pCntx, CLogContextI);
    ASSERT_ADDRESS_OR_NULL(m_pNext, CChainLogCntx);

    bool bRes = m_pCntx->Push(tmStamp);

    if ( m_pNext )
        return bRes && m_pNext->Push(tmStamp);

    else
        return bRes; // it's terminated cntx
}

bool CChainLogCntx::Push(const void* pBuf, UINT32 nBufLen)
{
    ASSERT_ADDRESS(m_pCntx, CLogContextI);
    ASSERT_ADDRESS_OR_NULL(m_pNext, CChainLogCntx);

    bool bRes = m_pCntx->Push(pBuf, nBufLen);

    if ( m_pNext )
        return bRes && m_pNext->Push(pBuf, nBufLen);

    else
        return bRes; // it's terminated cntx
}

bool CChainLogCntx::FormattedPush(LPCTSTR szFormat, ...)
{
    ASSERT_ADDRESS(m_pCntx, CLogContextI);
    ASSERT_ADDRESS_OR_NULL(m_pNext, CChainLogCntx);

    va_list arglist;
    va_start( arglist, szFormat);

    bool bRes = m_pCntx->FormattedPush(szFormat, arglist);

    if ( m_pNext )
        return bRes && m_pNext->FormattedPush(szFormat, arglist);

    else
        return bRes; // it's terminated cntx
}

bool CChainLogCntx::FormattedPush(LPCTSTR szFormat, va_list arglist)
{
    ASSERT_ADDRESS(m_pCntx, CLogContextI);
    ASSERT_ADDRESS_OR_NULL(m_pNext, CChainLogCntx);

    bool bRes = m_pCntx->FormattedPush(szFormat, arglist);

    if ( m_pNext )
        return bRes && m_pNext->FormattedPush(szFormat, arglist);

    else
        return bRes; // it's terminated cntx
}

