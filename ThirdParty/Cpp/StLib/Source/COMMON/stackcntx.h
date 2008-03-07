/////////////////////////////////////////////////////////////////////////////////////////
// stackcntx.h
//
// stack tracer context implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __STACKCNTX_H_
#define __STACKCNTX_H_

//
// CSTraceContextI class
//

class CSTraceContextI
{
public:
    virtual NOTW bool Push(LPCTSTR lpcszDump) = 0; // pushs into context a dump of stack
};

//
// CTraceSTraceCntx class
//

class CTraceSTraceCntx : public CSTraceContextI
{
public:
    // constructor/destructor
    NOTW CTraceSTraceCntx();
    NOTW ~CTraceSTraceCntx();

    // CSTraceContextI implementation
    virtual NOTW bool Push(LPCTSTR lpcszDump);
};

//
// COutputSTraceCntx class
//

class COutputSTraceCntx : public CSTraceContextI
{
public:
    // constructor/destructor
    NOTW COutputSTraceCntx();
    NOTW ~COutputSTraceCntx();

    // CSTraceContextI implementation
    virtual NOTW bool Push(LPCTSTR lpcszDump);
};

//
// CFileSTraceCntx class
//

class CFileSTraceCntx : public CSTraceContextI
{
public:
    // constructor/destructor
    NOTW CFileSTraceCntx(LPCTSTR lpcszFileName);
    NOTW ~CFileSTraceCntx();

    // CSTraceContextI implementation
    virtual NOTW bool Push(LPCTSTR lpcszDump);

private:
    TCHAR m_szFileName[_MAX_PATH];
};

#endif //__STACKCNTX_H_
