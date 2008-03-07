/////////////////////////////////////////////////////////////////////////////////////////
// testex.cpp
//
// Exception test helpers
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "testex.h"

// system
#include <time.h>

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
// CTestExControl class
//

CTestExControl* CTestExControl::m_pOnly = 0;

// constructor/destructor
CTestExControl::CTestExControl(CTestExceptionI* pEx)
{
    ASSERT_ADDRESS(pEx, CTestExceptionI);
    ASSERT(m_pOnly == 0); // must be only a instance of the test exception control

    m_pEx = pEx;
    m_pOnly = this;
}

CTestExControl::~CTestExControl()
{
    ASSERT(m_pOnly != 0); // constructor had to work
    m_pOnly = 0;
    m_pEx = 0;
}

/*static*/ void CTestExControl::TryToThrow() // exception
{
    ASSERT(m_pOnly); // WARNING: instance of test control was not created

    CAutoLock lock(&(m_pOnly->m_guard));
    m_pOnly->m_pEx->Throw(); // test exception doesn't have to be thrown. It will be thrown
        // only in case of full conditions accomplishment
}

// lock functions
/*static*/ bool CTestExControl::Lock()
{
    ASSERT(m_pOnly != 0); // there is not an instance of the test exception control
    return m_pOnly->m_guard.Lock() != FALSE;
}

/*static*/ bool CTestExControl::UnLock()
{
    ASSERT(m_pOnly != 0); // there is not an instance of the test exception control
    return m_pOnly->m_guard.Unlock() != FALSE;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CSmplTestException class
//

int CSmplTestException::m_nEx = 0;
int CSmplTestException::m_nExStart = 0;

// CTestExceptionI interface
void CSmplTestException::Throw() // exception
{
    if ( m_nEx == 0 )
    {
        m_nEx = m_nExStart;
        ThrowMemoryException(); // throw test exception
    }

    m_nEx--;
    ASSERT(m_nEx >= 0); // in case of negative exception never be thrown
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// COrderExceptCheck class
//

int COrderTestException::m_nEx = 0;
int COrderTestException::m_nExLimit = 0;

// CTestExceptionI interface
void COrderTestException::Throw() // exception
{
    if ( m_nEx == 0 )
    {
        m_nExLimit++; // increase limit by 1, in order to reach the next test instruction
        m_nEx = m_nExLimit;

        ThrowMemoryException(); // exception
    }

    m_nEx--;
    ASSERT(m_nEx >= 0); // in case of negative exception never be thrown
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CRndTestException class
//

int CRndTestException::m_nEx = 0;
int CRndTestException::m_nMaxExLimit = 0;

// constructor/destructor
CRndTestException::CRndTestException(int nMaxExLimit)
{
    srand( (unsigned)time( NULL ) );

    ASSERT(nMaxExLimit >= 0); // negative value isn't supported
    m_nMaxExLimit = nMaxExLimit;
    m_nEx = rand() % m_nMaxExLimit;
}

CRndTestException::~CRndTestException()
{
}

void CRndTestException::Throw() // exception
{
    if ( m_nEx == 0 )
    {
        m_nEx = rand() % m_nMaxExLimit;
        ThrowMemoryException(); // exception
    }

    m_nEx--;
    ASSERT(m_nEx >= 0); // in case of negative exception never be thrown
}
