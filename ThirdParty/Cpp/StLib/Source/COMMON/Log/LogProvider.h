/////////////////////////////////////////////////////////////////////////////////////////
// LogProvider.h
// 
// Declaration of the CLogProvider class
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef LOGPROVIDER_H__
#define LOGPROVIDER_H__

// stlib
#include "logger.h"
#include "logcntxim.h"
#include "LogNmChng.h"

#include "threads/thread.h"


//
// CLogProvider class
// 
class CLogProvider: private CThread
{
public:
    // constuctor/destructor
    NOTW CLogProvider( CFileLogCntx& rCntx, CLogNameBuilderI* pBuilder);
    NOTW CLogProvider( CFileLog& rLog, CLogNameBuilderI* pBuilder);
    NOTW ~CLogProvider();
    
    // operations
    NOTW bool IsInit() const 
    {
        return (m_hevtStopProcessing != NULL)&&((HANDLE)*this != NULL);
    }
    NOTW void  Uninit() 
    {
        _Uninit();
    }
    
protected:
    
    // CThread interface implementation
    virtual NOTW unsigned _Run();
    
    //second level initialization
    void _Init(); // exception
    NOTW void _Uninit();    
    
    void _ChangeLog(LPCTSTR szNewLogFileName);
    NOTW bool _StopProcessing() const 
    {
        return ::SetEvent(m_hevtStopProcessing) != FALSE;
    }
    
private:
    
    CFileLog*           m_pFileLog;
    DWORD               m_dwIntervalInMS;
    HANDLE              m_hevtStopProcessing;
    CLogNameBuilderI*   m_pBuilderI;
};


//
// CLogFileNameAdjuster class
//
class CLogFileNameAdjuster
{
public:
    
    // static operation
    static CString GetLogNameByDate(CTime DateTime, LPCTSTR szSuffix = NULL);
};


#endif // LOGPROVIDER_H__
