/////////////////////////////////////////////////////////////////////////////////////////
// connpt.cpp
//
// Connection point templates
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "connpt.h"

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
// CConnectTargetV class
//

// constructor/destructor
CConnectTargetV::CConnectTargetV(void* pHandler)
{
    ASSERT_ADDRESS(pHandler, BYTE); // at least one byte
    
    m_link.m_pHandler = pHandler;
    m_link.m_pPrev = m_link.m_pNext = 0;
    m_link.m_pSource = 0;
}

CConnectTargetV::~CConnectTargetV()
{
    DisConnect();
}

// connection
void CConnectTargetV::DisConnect()
{
    if ( m_link.m_pSource )
        m_link.m_pSource->DisConnect(this);
}

// source access
bool CConnectTargetV::IsConnected()
{
    return ( m_link.m_pSource != 0 );
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CConnectSourceV class
//

// constructor/destructor
CConnectSourceV::CConnectSourceV()
{
    m_pHead = 0;
    
    m_browse.m_bInBrowse = false;
}

CConnectSourceV::~CConnectSourceV()
{
    ASSERT(!m_browse.m_bInBrowse); // you must keep source while sending messages

    // disconnect all still connected
    CConnSrcVI* pThis = static_cast<CConnSrcVI*>(this);
    CConnectTargetV* pCur = m_pHead;

    while(pCur)
    {
        ASSERT(pCur->m_link.m_pSource == pThis); // connected to us
        CConnectTargetV* pNext = pCur->m_link.m_pNext;

        pCur->DisConnect();
        pCur = pNext;
    }
}

// connection
void CConnectSourceV::Connect(CConnectTargetV* pTarget)
{
    ASSERT_ADDRESS(pTarget, CConnectTargetV);
    
    if ( pTarget->m_link.m_pSource != 0 )
        pTarget->DisConnect();

    // add to tail
    CConnectTargetV* pTail = m_pHead;
    while(pTail && pTail->m_link.m_pNext)
        pTail = pTail->m_link.m_pNext;

    // ASSERT: pTail is either 0 or tail.

    pTarget->m_link.m_pNext = 0;
    pTarget->m_link.m_pPrev = pTail;
    pTarget->m_link.m_pSource = this;
    
    if ( pTail )
        pTail->m_link.m_pNext = pTarget;
    
    else
        m_pHead = pTarget;
    
    if ( m_browse.m_bInBrowse && !m_browse.m_pTarget )
    {
        // there was not 
        NOT_TESTED1(_PAVEL_); // never tested
        m_browse.m_pTarget = pTarget; // new target will be returned when GetNext is called
    }
}

void CConnectSourceV::DisConnect(CConnectTargetV* pTarget)
{
    ASSERT_ADDRESS(pTarget, CConnectTargetV);
    ASSERT(pTarget->m_link.m_pSource != 0); // somebody has already disconnected us

    CConnSrcVI* pThis = static_cast<CConnSrcVI*>(this);
    ASSERT(pTarget->m_link.m_pSource == pThis); // check CConnectTargetV::DisConnect

    if ( m_browse.m_bInBrowse && m_browse.m_pTarget == pTarget )
    {
        NOT_TESTED1(_PAVEL_); // never tested
        m_browse.m_pTarget = pTarget->m_link.m_pNext; // next time return next target
    }

    if ( pTarget->m_link.m_pPrev )
        pTarget->m_link.m_pPrev->m_link.m_pNext = pTarget->m_link.m_pNext;

    if ( pTarget->m_link.m_pNext )
        pTarget->m_link.m_pNext->m_link.m_pPrev = pTarget->m_link.m_pPrev;

    if ( m_pHead == pTarget )
        m_pHead = pTarget->m_link.m_pNext;

    pTarget->m_link.m_pPrev = pTarget->m_link.m_pNext = 0;
    pTarget->m_link.m_pSource = 0;
}

// browsing
bool CConnectSourceV::Start()
{
    if ( m_browse.m_bInBrowse )
    {
        ASSERT(false); // you have to finish browsing first
        return false; 
    }

    else
    {
        m_browse.m_bInBrowse = true;
        m_browse.m_pTarget = m_pHead;

        return true;
    }
}

bool CConnectSourceV::GetNext(void** ppRes)
{
    ASSERT_ADDRESS(ppRes, void*);
    
    if ( !m_browse.m_bInBrowse )
        return false;

    if ( m_browse.m_pTarget == 0 )
    {
        m_browse.m_bInBrowse = false;
        return false;
    }

    else
    {
        *ppRes = m_browse.m_pTarget->m_link.m_pHandler;
        m_browse.m_pTarget = m_browse.m_pTarget->m_link.m_pNext;

        return true;
    }
}

void CConnectSourceV::AbortBrowse()
{
    m_browse.m_bInBrowse = false;
}

