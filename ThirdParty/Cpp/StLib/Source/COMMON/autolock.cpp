/////////////////////////////////////////////////////////////////////////////////////////
// autolock.cpp
//
// auto critical section implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "autolock.h"
#include "mtobj.h"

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
// CAutoLock class
//

// constructor/destructor
CAutoLock::CAutoLock(CCriticalSection* pSection)
{
    ASSERT_ADDRESS(pSection, CCriticalSection);
    m_pSection = pSection;

    m_pSection->Lock(); // lock guard. WARNING: ignored result
}

CAutoLock::~CAutoLock()
{
    ASSERT_ADDRESS(m_pSection, CCriticalSection);
    m_pSection->Unlock(); // unlock guard. WARNING: ignored result

    m_pSection = 0;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CAutoLockEx class
//

// constructor/destructor
CAutoLockEx::CAutoLockEx(CCriticalSectionEx* pSection)
{
    ASSERT_ADDRESS(pSection, CCriticalSectionEx);
    m_pSection = pSection;

    _Lock(); // lock guard before
    m_pSection->Connect(this); // connect to our section
}

CAutoLockEx::~CAutoLockEx()
{
    if ( m_pSection )
    {
        m_pSection->Disconnect(this); // disconnect from our section
        _Unlock();
    }

    else
        NULL_OP(); // critical section was already disconnected nothing to unlock

    m_pSection = 0;
}

// helpers
void CAutoLockEx::_Lock()
{
    ASSERT_ADDRESS(m_pSection, CCriticalSectionEx); // something deleted our object
    m_pSection->Lock();
}

void CAutoLockEx::_Unlock()
{
    ASSERT_ADDRESS(m_pSection, CCriticalSectionEx); // something deleted our object
    m_pSection->Unlock();
}

// disconnect
void CAutoLockEx::_Disconnect(CCriticalSectionEx* pSection)
{
    ASSERT(m_pSection); // object has been already disconnected
    ASSERT_ADDRESS(pSection, CCriticalSectionEx);

    if ( m_pSection == pSection )
    {
        _Unlock();
        m_pSection = 0;
    }

    else
        NULL_OP(); // it's not our object
}
