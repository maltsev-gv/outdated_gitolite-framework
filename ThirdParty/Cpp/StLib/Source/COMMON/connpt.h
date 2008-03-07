/////////////////////////////////////////////////////////////////////////////////////////
// connpt.h
//
// Connection point templates
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CONNPT_H_
#define __CONNPT_H_

//
// CConnectTargetV class
//

class CConnSrcVI;

class CConnectTargetV
{
public:
    // constructor/destructor
    NOTW CConnectTargetV(void* pHandler); // WARNING: pointer is kept
    NOTW ~CConnectTargetV(); // automatically disconnects from source

    // connection
    virtual NOTW void DisConnect(); // disconnect from current source

    // check if we are connected to source
    virtual NOTW bool IsConnected();

private:
    friend class CConnectSourceV;

    struct SLink
    {
        void* m_pHandler;
        CConnectTargetV* m_pPrev;
        CConnectTargetV* m_pNext;
        CConnSrcVI* m_pSource; // not null if connected
    };

    NOTW SLink& _GetLink() { return m_link; }

private:
    SLink m_link;
};

//
// CConnSrcVI class
//

class CConnSrcVI
{
public:
    virtual NOTW void DisConnect(CConnectTargetV* pTarget) = 0;
};

//
// CConnectSourceV class
//

class CConnectSourceV : public CConnSrcVI
{
public:
    // constructor/destructor
    NOTW CConnectSourceV();
    NOTW ~CConnectSourceV(); // disconnects all targets automatically
    
    // connection
    NOTW void Connect(CConnectTargetV* pTarget); // connected targets are browsed in 
        // the same order they were added.
    virtual NOTW void DisConnect(CConnectTargetV* pTarget);
    
    // browsing. 
    NOTW bool Start(); // fails if somebody already started browsing. Normally only source 
        // of messages can do it. It's safe for connecting/disconnecting targets, but you 
        // must keep source alive while the calls are in progress. If a target is connected 
        // while you are browsing, then it will be browsed (since it's added to the tail).
    NOTW bool GetNext(void** ppRes); // fails if not started or if all interfaces were 
        // browsed. As soon as GetNext returns false, browsing is stopped.
    NOTW void AbortBrowse(); // if you couldn't browse all, call it to not keep the source 
        // in browse state.

private:
    struct SBrowse
    {
        bool m_bInBrowse;
        CConnectTargetV* m_pTarget; // valid only in browse. Contains target that GetNext 
        // returns next time
    };

    CConnectTargetV* m_pHead; // null if none of targets are connected
    SBrowse m_browse;
};

//
// CConnectTarget class
//
// Class TInt must be a message handler interface
//

template<class T> class CConnectSource;

template<class TInt> class CConnectTarget : public CConnectTargetV
{
public:
    // constructor/destructor
    NOTW CConnectTarget(TInt* pHandler); // WARNING: pointer is kept
    NOTW ~CConnectTarget();
    
    // connection
    virtual NOTW void DisConnect();
    
    // check if we are connected to source
    virtual NOTW bool IsConnected();
};

// constructor/destructor
template<class TInt>
CConnectTarget<TInt>::CConnectTarget(TInt* pHandler) : CConnectTargetV(pHandler)
{
    ASSERT_ADDRESS(pHandler, TInt);
}

template<class TInt>
CConnectTarget<TInt>::~CConnectTarget()
{
}

// connection
template<class TInt>
void CConnectTarget<TInt>::DisConnect()
{
    CConnectTargetV::DisConnect();
}

template<class TInt>
bool CConnectTarget<TInt>::IsConnected()
{
    return CConnectTargetV::IsConnected();
}

//
// CConnectSource class
//

template<class TInt> 
class CConnectSource : private CConnectSourceV
{
public:
    // constructor/destructor
    NOTW CConnectSource();
    NOTW ~CConnectSource();
    
    // connection
    NOTW void Connect(CConnectTarget<TInt>* pTarget); // disconnects target from previous
        // connection.

    // browsing
    NOTW bool Start();
    NOTW bool GetNext(TInt** ppRes);
    NOTW void AbortBrowse();
};

// constructor/destructor
template<class TInt>
CConnectSource<TInt>::CConnectSource()
{
}

template<class TInt>
CConnectSource<TInt>::~CConnectSource()
{
}

// connection
template<class TInt>
void CConnectSource<TInt>::Connect(CConnectTarget<TInt>* pTarget)
{
    ASSERT_ADDRESS(pTarget, CConnectTarget<TInt>);

    CConnectTargetV* pTargetV = (CConnectTargetV*)pTarget;
    CConnectSourceV::Connect(pTargetV);
}

// browsing
template<class TInt>
bool CConnectSource<TInt>::Start()
{
    return CConnectSourceV::Start();
}

template<class TInt>
bool CConnectSource<TInt>::GetNext(TInt** ppRes)
{
    ASSERT_ADDRESS(ppRes, TInt*);
    
    void* pInt;
    if ( CConnectSourceV::GetNext(&pInt) )
    {
        ASSERT_ADDRESS(pInt, TInt);
        *ppRes = static_cast<TInt*>(pInt);
        return true;
    }
    else
        return false;
}

template<class TInt>
void CConnectSource<TInt>::AbortBrowse()
{
    CConnectSourceV::AbortBrowse();
}

#endif // __CONNPT_H_

