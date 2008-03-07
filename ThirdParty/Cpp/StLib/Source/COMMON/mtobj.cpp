/////////////////////////////////////////////////////////////////////////////////////////
// mtobj.cpp
//
// mt-safe synchronization objects definition
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "mtobj.h"
#include "autolock.h"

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
// CCriticalSectionEx class
//

// constructor/destructor
CCriticalSectionEx::CCriticalSectionEx()
{
    m_pParent = 0;
}

CCriticalSectionEx::~CCriticalSectionEx()
{
    if ( m_pParent )
        m_pParent->_Disconnect(this); // we have to disconnect from auto locker because
        // it crashes the system when tries to disconnect from already deleted object

    m_pParent = 0;
}

// main interface
void CCriticalSectionEx::Lock()
{
    m_guard.Lock();
}

void CCriticalSectionEx::Unlock()
{
    m_guard.Unlock();
}

// connect/disconect to auto locker
void CCriticalSectionEx::Connect(CAutoLockEx* pParent)
{
    ASSERT(!m_pParent); // some auto locker was already connected
    ASSERT_ADDRESS(pParent, CAutoLockEx);
    m_pParent = pParent;
}

void CCriticalSectionEx::Disconnect(CAutoLockEx* pParent)
{
    ASSERT(m_pParent != 0); // auto locker was not connected
    ASSERT_ADDRESS(pParent, CAutoLockEx);

    if ( m_pParent == pParent )
        m_pParent = 0;

    else
        ASSERT(FALSE); // how it could happen?
}
