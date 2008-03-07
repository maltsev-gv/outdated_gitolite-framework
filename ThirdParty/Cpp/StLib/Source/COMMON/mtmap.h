/////////////////////////////////////////////////////////////////////////////////////////
// mtmap.h
//
// implementation of mt-safe map of template objects, based on CMap
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __MTMAP_H_
#define __MTMAP_H_

//
// CMtMap class
//

template<class TKey, class TArg>
class CMtMap
{
public:
    // constructor/destructor
    NOTW CMtMap();
    NOTW ~CMtMap(); // deletes inner map

    // implementation
    virtual void SetPart(const TKey& key, const TArg& data); // exception
    virtual NOTW bool GetPart(const TKey& key, TArg* pData) const;

    // iterating all (key, value) pairs
    POSITION GetStartPosition() const;
    void GetNextAssoc(POSITION& rNextPosition, TKey& rKey, TArg& rValue) const;

    // removing existing (key, ?) pair
    BOOL RemoveKey(TKey key);

    // NOTE: implement clear and copy methods if you need in them

private:
    // helpers
    void _InitMap(); // exception. If map is inited nothing happens

private:
    class CMyMap : public CMap< TKey, TKey, TArg, TArg > {};
    CMyMap* m_pParts; // if 0 then no parts have been set yet

    mutable CCriticalSection m_guard; // mt-safe
};

// constructor/destructor
template<class TKey, class TArg>
CMtMap<TKey, TArg>::CMtMap() : m_pParts(0)
{
}

template<class TKey, class TArg>
CMtMap<TKey, TArg>::~CMtMap()
{
    CAutoLock lock(&m_guard);

    if ( m_pParts )
    {
        ASSERT(m_pParts); // incorrect sync
        delete m_pParts; // delete map
        m_pParts = 0;
    }
}

// implementation
template<class TKey, class TArg>
void CMtMap<TKey, TArg>::SetPart(const TKey& key, const TArg& data) // exception
{
    if ( m_pParts == 0 )
        _InitMap(); // exception

    CAutoLock lock(&m_guard);
    ASSERT(m_pParts); // WARNING: incorrect sync. somebody deleted the map while we were
        // trying to lock the critical section

    (*m_pParts)[key] = data; // exception
}

template<class TKey, class TArg>
bool CMtMap<TKey, TArg>::GetPart(const TKey& key, TArg* pData) const
{
    ASSERT_ADDRESS(pData, TArg);

    if ( m_pParts != 0 )
    {
        CAutoLock lock(&m_guard);
        ASSERT(m_pParts); // WARNING: incorrect sync. somebody deleted the map while we
            // were trying to lock the critical section

        return (m_pParts->Lookup(key, *pData) ? true : false);
    }

    else
        return false; // map is still empty, we don't care if some thread creates the
        // inner map at this moment
}

template<class TKey, class TArg>
POSITION CMtMap<TKey, TArg>::GetStartPosition() const
{
    if ( m_pParts != 0 )
    {
        CAutoLock lock(&m_guard);
        return m_pParts->GetStartPosition();
    }
    else
        return NULL;
}

template<class TKey, class TArg>
void CMtMap<TKey, TArg>::GetNextAssoc(POSITION& rNextPosition, TKey& rKey, TArg& rValue) const
{
    CAutoLock lock(&m_guard);
    m_pParts->GetNextAssoc(rNextPosition, rKey, rValue);
}

template<class TKey, class TArg>
BOOL CMtMap<TKey, TArg>::RemoveKey(TKey key)
{
    CAutoLock lock(&m_guard);
    if (m_pParts)
        return m_pParts->RemoveKey(key);
    
    return FALSE;
}

// helpers
template<class TKey, class TArg>
void CMtMap<TKey, TArg>::_InitMap() // exception
{
    CAutoLock lock(&m_guard);

    if ( m_pParts != 0 )
        return; // double check, the thread before us has already created the m_pParts

    if ( m_pParts == 0 )
       m_pParts = new CMyMap(); // exception
}

#endif // __MTMAP_H_



