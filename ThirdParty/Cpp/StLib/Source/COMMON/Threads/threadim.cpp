/////////////////////////////////////////////////////////////////////////////////////////
// threadim.h
//
// thread interfacee implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "threadim.h"
#include "runnablei.h"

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
// CThreadIm class
//

// constructor/destructor
#pragma warning(disable : 4355)
CThreadIm::CThreadIm() : m_thread(this, &CThreadIm::_Process), m_pObject(NULL)
{
}
#pragma warning(default : 4355)

CThreadIm::~CThreadIm()
{
}

// CThreadI interface
bool CThreadIm::Process(CRunnableI* pObject)
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT(NULL == m_pObject); // repeated processing has never been tested

    ASSERT_ADDRESS(pObject, CRunnableI);
    m_pObject = pObject;

    bool bCreated = m_thread.Create(CThread::eRunning); // start immediately
    return bCreated;
}

// helpers
void CThreadIm::Terminate()
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT(m_pObject); // process was not called, the thread was not created
    m_thread.Terminate(); // WARNING: the thread is terminated extremely
}

// thread's handler
bool CThreadIm::_Process()
{
    ASSERT_ADDRESS(m_pObject, CRunnableI);
    return m_pObject->Run();
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CThreadExIm class
//

// constructor/destructor
#pragma warning(disable : 4355)
CThreadExIm::CThreadExIm() : m_pObject(NULL)
{
}
#pragma warning(default : 4355)

CThreadExIm::~CThreadExIm()
{
}

// CThreadExI interface
bool CThreadExIm::Process(CRunnableExI* pObject)
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT(NULL == m_pObject); // repeated processing has never been tested

    ASSERT_ADDRESS(pObject, CRunnableExI);
    m_pObject = pObject;

    return m_impl.Process(static_cast<CRunnableI*>(m_pObject));
}

bool CThreadExIm::Abort()
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT(m_pObject); // process was not called, the thread was not created
    ASSERT_ADDRESS(m_pObject, CRunnableExI);

    m_pObject->Abort();
    return true; // always OK
}

// helpers
void CThreadExIm::Terminate()
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT(m_pObject); // process was not called, the thread was not created
    m_impl.Terminate(); // WARNING: the thread is terminated extremely
}

