/////////////////////////////////////////////////////////////////////////////////////////
// logger.inl
//
// logger's inline functions definitions
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __LOGGER_INL_
#define __LOGGER_INL_

//
// Helper functions for logging
//

__inline NOTW bool Log( ELogLevel enLevel, LPCTSTR szInfo)
{
    return CLogger::Log(enLevel, szInfo);
}

__inline NOTW bool Log( ELogLevel enLevel, CTime Time)
{
    return CLogger::Log(enLevel, Time);
}

__inline NOTW bool Log( ELogLevel enLevel, const void *pvBuff, UINT32 dwsBuff)
{
    return CLogger::Log(enLevel, pvBuff, dwsBuff);
}

__inline NOTW bool LogPrint( ELogLevel enLevel, LPCTSTR szFormat, ...)
{
    va_list arglist;
    va_start( arglist, szFormat);
    return CLogger::LogPrint( enLevel, szFormat, arglist);
}

__inline NOTW bool LogTS( ELogLevel enLevel, LPCTSTR szInfo)
{
    return CLogger::LogTS(enLevel, szInfo);
}

__inline NOTW bool LogPrintTS( ELogLevel enLevel, LPCTSTR szFormat, ...)
{
    va_list arglist;
    va_start( arglist, szFormat);
    return CLogger::LogPrintTS( enLevel, szFormat, arglist);
}

#endif // __LOGGER_INL_

