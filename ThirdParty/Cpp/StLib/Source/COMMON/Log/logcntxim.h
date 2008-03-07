/////////////////////////////////////////////////////////////////////////////////////////
// logcntxim.h
//
// log context interface implementations
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __LOGCNTXIM_H_
#define __LOGCNTXIM_H_

#include "logcntx.h"
#include "filelog.h"

//
// CBaseLogCntx class
//

class CBaseLogCntx : public CLogContextI
{
public:
    // constructor/destructor
    NOTW CBaseLogCntx();
    NOTW ~CBaseLogCntx();

    // CLogContext interface
    virtual NOTW bool Push(LPCTSTR lpcszInfo) = 0; // implemented in concrete context
    virtual NOTW bool Push(CTime tmStamp);
    virtual NOTW bool Push(const void* pBuf, UINT32 nBufLen) = 0; // TODO: need common helper
    virtual NOTW bool FormattedPush(LPCTSTR szFormat, ...);
    virtual NOTW bool FormattedPush(LPCTSTR szFormat, va_list arglist);

private:

    bool m_bShowTimeOnly;
};

//
// CTraceLogCntx class
//

class CTraceLogCntx : public CBaseLogCntx
{
public:
    // constructor/destructor
    NOTW CTraceLogCntx();
    NOTW ~CTraceLogCntx();

    // CLogContext interface
    virtual NOTW bool Push(LPCTSTR lpcszInfo);
    virtual NOTW bool Push(CTime tmStamp);
    virtual NOTW bool Push(const void* pBuf, UINT32 nBufLen);
    virtual NOTW bool FormattedPush(LPCTSTR szFormat, ...);
    virtual NOTW bool FormattedPush(LPCTSTR szFormat, va_list arglist);
};

//
// CFileLogCntx class
//

class CFileLogCntx : public CBaseLogCntx
{
public:
    // constructor/destructor
    NOTW CFileLogCntx(LPCTSTR szFullFileName, UINT32 dwFileCreationMask = 0);
    NOTW ~CFileLogCntx();

    // CLogContext interface
    virtual NOTW bool Push(LPCTSTR lpcszInfo);
    virtual NOTW bool Push(CTime tmStamp);
    virtual NOTW bool Push(const void* pBuf, UINT32 nBufLen); 
    // WARNING: USE formated output function with attention!!!
    // Keep in mind this methods have restriction on a size of printing data
    virtual NOTW bool FormattedPush(LPCTSTR szFormat, ...);
    virtual NOTW bool FormattedPush(LPCTSTR szFormat, va_list arglist);

    // accessor
    CFileLog& GetFileLog() { /*WARNING: just for debug ASSERT(m_bInit);*/ return m_log; }

protected:
    // second level initialization
    NOTW bool _Init(); // nothing happens if the log context has already been inited

private:
    TCHAR    m_szFileName[_MAX_PATH]; // full file name
    UINT32   m_nMask; // mask of file’s sharing and access mode, 0 if mask is undfined

    CFileLog m_log;
    bool     m_bInit; // false if initialization is not called
};

//
// CChainLogCntx class
//

class CChainLogCntx : public CLogContextI
{
public:
    // constructor/destructor
    NOTW CChainLogCntx(CLogContextI* pCntx, CChainLogCntx* pNext = NULL);
    NOTW ~CChainLogCntx();

    // CLogContext interface
    virtual NOTW bool Push(LPCTSTR lpcszInfo);
    virtual NOTW bool Push(CTime tmStamp);
    virtual NOTW bool Push(const void* pBuf, UINT32 nBufLen); 
    virtual NOTW bool FormattedPush(LPCTSTR szFormat, ...);
    virtual NOTW bool FormattedPush(LPCTSTR szFormat, va_list arglist);

private:
    CLogContextI* m_pCntx;
    CChainLogCntx* m_pNext;
};

#endif // __LOGCNTXIM_H_
