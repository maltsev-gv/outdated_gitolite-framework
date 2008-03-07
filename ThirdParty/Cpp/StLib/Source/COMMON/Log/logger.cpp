/////////////////////////////////////////////////////////////////////////////////////////
// logger.cpp
//
// logger class implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "logger.h"
#include "logcntx.h"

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
// CLogLocker class. Helper class to lock/unlock log context
//

class CLogLocker
{
public:
    // constructor/destructor
    NOTW CLogLocker();
    NOTW ~CLogLocker();
};

// constructor/destructor
CLogLocker::CLogLocker()
{
    CLogControl::Lock();
}

CLogLocker::~CLogLocker()
{
    CLogControl::UnLock();
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CLogger class
//

/*static*/ CLogger* CLogger::ms_pOnly = NULL;

// cosntructor/destructor
CLogger::CLogger() : m_pLevel(NULL)
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT(ms_pOnly == NULL); // only one object
    ms_pOnly = this;
}

CLogger::CLogger(CLogLevelI* pLevel) : m_pLevel(pLevel)
{
    ASSERT(ms_pOnly == NULL); // only one object
    ASSERT_ADDRESS(pLevel, CLogLevelI);
    ms_pOnly = this;
}

CLogger::~CLogger()
{
    ASSERT(ms_pOnly != NULL); // must be inited in the constructor
    ms_pOnly = NULL;
}

// function to produce a logging
/*static*/bool CLogger::Log(ELogLevel enLevel, LPCTSTR szInfo)
{
    ASSERT_STRING(szInfo);

    if ( !_CanBeLogged(enLevel) )
        return false; // the information can be logged, because of log level

    CLogContextI* pCntx = CLogControl::GetContext();
    ASSERT_ADDRESS(pCntx, CLogContextI);

    CLogLocker locker; // a mt-safe support
    return pCntx->Push(szInfo);
}

/*static*/bool CLogger::Log(ELogLevel enLevel, CTime Time)
{
    if ( !_CanBeLogged(enLevel) )
        return false; // the information can be logged, because of log level

    CLogContextI* pCntx = CLogControl::GetContext();
    ASSERT_ADDRESS(pCntx, CLogContextI);

    CLogLocker locker; // a mt-safe support
    return pCntx->Push( Time);
}

/*static*/bool CLogger::Log(ELogLevel enLevel, const void *pvBuff, UINT32 dwsBuff)
{
    ASSERT_ARRAY_ADDRESS(pvBuff, BYTE, dwsBuff);

    if ( !_CanBeLogged(enLevel) )
        return false; // the information can be logged, because of log level

    CLogContextI* pCntx = CLogControl::GetContext();
    ASSERT_ADDRESS(pCntx, CLogContextI);

    CLogLocker locker; // a mt-safe support
    return pCntx->Push( pvBuff, dwsBuff);
}

/*static*/bool CLogger::LogTS(ELogLevel enLevel, LPCTSTR szInfo)
{
    ASSERT_STRING(szInfo);

    if ( !_CanBeLogged(enLevel) )
        return false; // the information can be logged, because of log level

    CLogContextI* pCntx = CLogControl::GetContext();
    ASSERT_ADDRESS(pCntx, CLogContextI);
    
    CLogLocker locker; // a mt-safe support
    if ( (!pCntx->Push( CTime::GetCurrentTime() )) || (!pCntx->Push(_T("  "))) )
        return false;
    
    return pCntx->Push(szInfo);
}

/*static*/bool CLogger::LogPrint(ELogLevel enLevel, LPCTSTR szFormat, ...)
{
    ASSERT_STRING(szFormat);

    va_list arglist;
    va_start( arglist, szFormat);

    return LogPrint(enLevel, szFormat, arglist);
}

/*static*/bool CLogger::LogPrintTS(ELogLevel enLevel, LPCTSTR szFormat, ...)
{
    ASSERT_STRING(szFormat);

    va_list arglist;
    va_start( arglist, szFormat);

    return LogPrintTS(enLevel, szFormat, arglist);
}

/*static*/bool CLogger::LogPrint(ELogLevel enLevel, LPCTSTR szFormat, va_list arglist)
{
    ASSERT_STRING(szFormat);

    if ( !_CanBeLogged(enLevel) )
        return false; // the information can be logged, because of log level

    CLogContextI* pCntx = CLogControl::GetContext();
    ASSERT_ADDRESS(pCntx, CLogContextI);

    CLogLocker locker; // a mt-safe support
    return pCntx->FormattedPush(szFormat, arglist);
}

/*static*/bool CLogger::LogPrintTS(ELogLevel enLevel, LPCTSTR szFormat, va_list arglist)
{
    ASSERT_STRING(szFormat);

    if ( !_CanBeLogged(enLevel) )
        return false; // the information can be logged, because of log level

    CLogContextI* pCntx = CLogControl::GetContext();
    ASSERT_ADDRESS(pCntx, CLogContextI);

    CLogLocker locker; // a mt-safe support
    if ( (!pCntx->Push( CTime::GetCurrentTime())) || (!pCntx->Push(_T("  "))) )
        return false;
    
    return pCntx->FormattedPush( szFormat, arglist);
}

// helpers
/*static*/ bool CLogger::_CanBeLogged(ELogLevel enLevel)
{
    if ( NULL == ms_pOnly )
        return false; // any instance of the logger is not defined

    if ( !_IsLevelSupported(enLevel) )
        return false; // such log level is not supported

    if ( NULL == CLogControl::GetContext() )
        return false; // log context doesn't exist

    return true;
}

/*static*/ bool CLogger::_IsLevelSupported(ELogLevel enLevel)
{
    ASSERT(ms_pOnly != NULL);
    ASSERT_ADDRESS_OR_NULL(ms_pOnly->m_pLevel, CLogLevelI);

    if ( NULL == ms_pOnly->m_pLevel )
        return true; // log level is not needed at all

    ASSERT(ms_pOnly->m_pLevel != NULL);
    ASSERT_ADDRESS(ms_pOnly->m_pLevel, CLogLevelI);

    if ( ms_pOnly->m_pLevel->GetLogLevel() < enLevel )
        return false; // given level is not supported

    return true; // it's OK
}
