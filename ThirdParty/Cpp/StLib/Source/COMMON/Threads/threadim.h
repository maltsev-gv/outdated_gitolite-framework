/////////////////////////////////////////////////////////////////////////////////////////
// threadim.h
//
// thread interfacee implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __THREADIM_H_
#define __THREADIM_H_

#include "thread.h"
#include "threadi.h"

// forward declaration
class CRunnableI;
class CRunnableExI;

//
// CThreadIm class
//

class CThreadIm : public CThreadI
{
public:
    // contructor/destructor
    NOTW CThreadIm();
    NOTW ~CThreadIm();

    // CThreadI interface
    virtual NOTW bool Process(CRunnableI* pObject);

    // helpers. The following function can be called only for created thread. Asserts if
    // the thread is not created
    NOTW void Terminate(); // extreme termination, avoid calling this method
    NOTW operator HANDLE() const { ASSERT(m_pObject); return (HANDLE)m_thread; };

private:
    // thread's handler
    NOTW bool _Process(); // just redirect the execution to runnable inner object

private:
    DECLARE_THREAD_MEMBER(CThreadIm); // declare m_thread
    CRunnableI* m_pObject;
};

//
// CThreadExIm class
//

class CThreadExIm : public CThreadExI
{
public:
    // contructor/destructor
    NOTW CThreadExIm();
    NOTW ~CThreadExIm();

    // CThreadExI interface
    virtual NOTW bool Process(CRunnableExI* pObject);
    virtual NOTW bool Abort();

    // helpers. The following function can be called only for created thread. Asserts if
    // the thread is not created
    NOTW void Terminate(); // extreme termination, avoid calling this method
    NOTW operator HANDLE() const { ASSERT(m_pObject); return (HANDLE)m_impl; };

private:
    CThreadIm m_impl;
    CRunnableExI* m_pObject;
};

#endif // __THREADIM_H_



