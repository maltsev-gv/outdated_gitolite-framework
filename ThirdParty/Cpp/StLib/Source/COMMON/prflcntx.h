/////////////////////////////////////////////////////////////////////////////////////////
// prflcntx.h
//
// prifiler context implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __PRFLCNTX_H_
#define __PRFLCNTX_H_

//
// CProfileContextI class
//

class CProfileContextI
{
public:
    // lock functions
    NOTW bool Lock();
    NOTW bool UnLock();

    virtual NOTW bool Push(LPCTSTR lpcszClassName, LPCTSTR lpcszFunctionName,
            UINT32 nDuration) = 0;
        // pushs into context a class name, function name and time of function duration
        // returns false on any error

private:
	::CCriticalSection m_guard;
};

//
// CTraceProfileContext class
//

class CTraceProfileContext : public CProfileContextI
{
public:
    // constructor/destructor
    NOTW CTraceProfileContext();
    virtual NOTW ~CTraceProfileContext();

    // CProfileContextI implementation
    virtual NOTW bool Push(LPCTSTR lpcszClassName, LPCTSTR lpcszFunctionName, UINT32 nDuration);
};

//
// CMBoxProfileContext class
//

class CMBoxProfileContext : public CProfileContextI
{
public:
    // constructor/destructor
    NOTW CMBoxProfileContext();
    virtual NOTW ~CMBoxProfileContext();

    // CProfileContextI implementation
    virtual NOTW bool Push(LPCTSTR lpcszClassName, LPCTSTR lpcszFunctionName, UINT32 nDuration);
};

//
// CFileProfileContext class
//

class CFileProfileContext : public CProfileContextI
{
public:
    // constructor/destructor
    NOTW CFileProfileContext(LPCTSTR lpcszFileName);
    virtual NOTW ~CFileProfileContext();

    // CProfileContextI implementation
    virtual NOTW bool Push(LPCTSTR lpcszClassName, LPCTSTR lpcszFunctionName, UINT32 nDuration);

private:
    CFile m_file;
    bool m_bOpened;
};

#endif //__PRFLCNTX_H_
