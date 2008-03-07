/////////////////////////////////////////////////////////////////////////////////////////
// logger.h
//
// logger's classes definitions
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __LOGGER_H_
#define __LOGGER_H_

#include "loglvli.h"

//
// CLogger class
//

class CLogger
{
public:
    // constructor/destructor
    NOTW CLogger(); // writes any information without any filtration, ignores log level
    NOTW CLogger(CLogLevelI* pLevel); // filters the information using log level
    NOTW ~CLogger();

    // function to produce a logging...
    static NOTW bool Log( ELogLevel enLevel, LPCTSTR szInfo);
    static NOTW bool Log( ELogLevel enLevel, CTime Time);    
    static NOTW bool Log( ELogLevel enLevel, const void *pvBuff, UINT32 dwsBuff);
    static NOTW bool LogTS( ELogLevel enLevel, LPCTSTR szInfo);
    // WARNING: USE formated output function with attention!!!
    // Keep in mind this methods have restriction on a size of printing data
    // See your log context (CFileLogCntx, CTraceLogCntx and other) implementation 
    // to get size of internal buffer used in the formated output and control ret 
    // code to sure the log is printed correctly
    static NOTW bool LogPrint( ELogLevel enLevel, LPCTSTR szFormat, ...);
    static NOTW bool LogPrintTS( ELogLevel enLevel, LPCTSTR szFormat, ...);
    static NOTW bool LogPrint( ELogLevel enLevel, LPCTSTR szFormat, va_list arglist);
    static NOTW bool LogPrintTS( ELogLevel enLevel, LPCTSTR szFormat, va_list arglist);

private:
    // helpers
    static NOTW bool _CanBeLogged(ELogLevel enLevel);
    static NOTW bool _IsLevelSupported(ELogLevel enLevel);

private:
    static CLogger* ms_pOnly;
    CLogLevelI*     m_pLevel; // NULL if any filtration is not needed
};

//
// specific logger declaration
//
// WARNING: you must define one and only one of these macroes before use of the logger

// full filename and pointer to a CLogLevelI object
#define DECLARE_FILE_LOG(FILE_NAME, LOG_LEVEL_IM)\
    static CFileLogCntx logCntx(FILE_NAME);\
    CLogControl logCtrl(&logCntx);\
    CLogger logger(LOG_LEVEL_IM)

#include "logger.inl"

#endif //  __LOGGER_H_
