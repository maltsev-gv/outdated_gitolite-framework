/////////////////////////////////////////////////////////////////////////////////////////
// logcntx.h
//
// CLogContextI and LogControl class definition
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __LOGCNTX_H_
#define __LOGCNTX_H_

//
// CLogContextI class
//

class CLogContextI
{
public:
    
    virtual NOTW bool Push(LPCTSTR lpcszInfo) = 0; // pushs into context a text info
    virtual NOTW bool Push(CTime tmStamp) = 0; // pushs into context a date text stamp
    virtual NOTW bool Push(const void* pBuf, UINT32 nBufLen) = 0;
    // pushs into context a bynary info
    virtual NOTW bool FormattedPush(LPCTSTR szFormat, ...) = 0;
    virtual NOTW bool FormattedPush(LPCTSTR szFormat, va_list arglist) = 0;
    // pushs into context a text info using format string
};

//
// CLogControl class
//

class CLogControl
{
public:
    // contructor/destructor
    NOTW CLogControl(CLogContextI* pCntx);
    NOTW ~CLogControl();

    // lock functions
    static NOTW bool Lock()
    {
        ASSERT(m_pOnly != 0); // there is not an instance of log control
        return m_pOnly->m_crtGuard.Lock() != FALSE;
    }

    static NOTW bool UnLock()
    {
        ASSERT(m_pOnly != 0); // there is not an instance of log control
        return m_pOnly->m_crtGuard.Unlock() != FALSE;
    }
    
    // access function
    static NOTW CLogContextI* GetContext() 
    { 
        ASSERT(m_pOnly != 0); // there is not an instance of log control
        return m_pOnly->m_pCntx; // access to the log context
    }
    
private:
    CLogContextI*        m_pCntx;
    CCriticalSection     m_crtGuard; // mt-safe

    static CLogControl*  m_pOnly; // only one instance of log control
};


#endif // __LOGCNTX_H_
