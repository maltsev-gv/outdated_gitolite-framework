/////////////////////////////////////////////////////////////////////////////////////////
// urlim.h
//
// url implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __URLIM_H_
#define __URLIM_H_

#include "urli.h"

//
// CUrlImpl class
//
// WARNING_MT: not mt-safe. If want to get mt-safe url you need to implement  mechanism of
// syncronisation for all set/get methods

template<class T>
class CUrlImpl : public CUrlI<T>
{
public:
    // constructor/destructor
    NOTW CUrlImpl();
    NOTW ~CUrlImpl();

    // implementation
    virtual void SetPart(const CUrlPartID& nPartID, const CP<T>& cpData); // exception

    // CUrlI<T> interface
    virtual NOTW bool GetPart(const CUrlPartID& nPartID, CP<T>* pcpData) const;
    virtual NOTW bool Lookup(const CUrlPartID& nPartID) const;

    void Clear();
    void Copy(CUrlImpl<T>* pUrl) const; // exception. Fills given url

private:
    // helpers
    void _InitMap(); // exception. If map is inited nothing happens

private:
    class CMyMap : public CMap< CUrlPartID, CUrlPartID, CP<T>, CP<T> > {};
    CMyMap* m_pParts; // if 0 then no parts have been set yet

    // WARNING: mt-safe isn't nesseccary now because url isn't shared between threads. But 
    // if you need to share it you have to implement critical section and add her into all 
    // set/get methods
};

// constructor/destructor
template<class T>
CUrlImpl<T>::CUrlImpl()
{
    m_pParts = 0;
}

template<class T>
CUrlImpl<T>::~CUrlImpl()
{
    Clear();
}

// implementation
template<class T>
void CUrlImpl<T>::SetPart(const CUrlPartID& nPartID, const CP<T>& cpData) // exception
{
    ASSERT_CP(cpData);

    _InitMap(); // exception
    (*m_pParts)[nPartID] = cpData; // exception
}

// CUrlI<T> interface
template<class T>
bool CUrlImpl<T>::GetPart(const CUrlPartID& nPartID, CP<T>* pcpData)  const
{
    ASSERT_ADDRESS(pcpData, CP<T>);

    if ( m_pParts )
        return m_pParts->Lookup(nPartID, *pcpData) ? true : false;

    else
       return false; // map is empty
}

template<class T>
bool CUrlImpl<T>::Lookup(const CUrlPartID& nPartID) const
{
    CP<T> cpTemp;
    return GetPart(nPartID, &cpTemp);
}

template<class T>
void CUrlImpl<T>::Clear()
{
    if ( m_pParts )
    {
        delete m_pParts; // delete map
        m_pParts = 0;
    }
}

template<class T>
void CUrlImpl<T>::Copy(CUrlImpl<T>* pUrl) const // exception
{
    ASSERT(m_pParts); // attempt to copy not initialed url
    ASSERT_ADDRESS(pUrl, CUrlImpl<T>);

    pUrl->Clear();

    POSITION pos = m_pParts->GetStartPosition();
    ASSERT(pos); // map mustn't be empty

    while(pos)
    {
        CP<T> cpData;
        CUrlPartID nPartID;

        m_pParts->GetNextAssoc(pos, nPartID, cpData);
        pUrl->SetPart(nPartID, cpData); // exception
    }
}

// helpers
template<class T>
void CUrlImpl<T>::_InitMap() // exception
{
    if ( m_pParts == 0 )
       m_pParts = new CMyMap(); // exception
}

#endif // __URLIM_H_

