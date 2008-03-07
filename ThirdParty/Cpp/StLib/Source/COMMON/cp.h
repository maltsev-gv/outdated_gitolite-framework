/////////////////////////////////////////////////////////////////////////////////////////
// cp.h
//
// control pointer implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CP_H_
#define __CP_H_

#include "autodel.h"

// forward declaration
template<class T> class CP;

//
// CCpBase class
//

class CCpBase
{
protected:
    // special helper for friend classes
    virtual NOTW CAutoDelI* _GetAutoDel() const = 0;

    // friends
    template<class T1, class T2> friend NOTW CP<T1> smart_cast(const CP<T2>& cp);
};

//
// CP class
//

template<class T>
class CP : public CCpBase
{
public:
    // constructors/desructor
    NOTW CP();
    NOTW CP(const CP<T>& another);
    NOTW CP(T* pObject, CAutoDelI* pRef); // can wrap void object
    template<class U> explicit NOTW CP(U* pObject) // object has to support CAutoDelI interface
    {
        ASSERT_ADDRESS(pObject, U);
        m_pObj = static_cast<T*>(pObject);

        ASSERT_ADDRESS(pObject, CAutoDelI);
        m_pRef = static_cast<CAutoDelI*>(pObject);
        m_pRef->AddRef();
    }
    NOTW ~CP();

    // implementation
    NOTW void SetNull();
    NOTW bool IsNull() const;

    // overload operators
    NOTW T* operator->() const { return Get(); }
    NOTW const CP<T>& operator=(const CP<T>& another);

    NOTW T* Get() const { ASSERT(!IsNull()); return m_pObj; }

protected:
    // CCpBase interface
    virtual NOTW CAutoDelI* _GetAutoDel() const { ASSERT(!IsNull()); return m_pRef; }

private:
    T* m_pObj;
    CAutoDelI* m_pRef;
};

// constructors/destructor
template<class T>
CP<T>::CP()
{
    m_pObj = 0;
    m_pRef = 0;
}

template<class T>
CP<T>::CP(T* pObject, CAutoDelI* pRef)
{
    ASSERT_ADDRESS(pRef, CAutoDelI);
    m_pObj = pObject; // could be void type
    m_pRef = pRef;
    m_pRef->AddRef();
}

template<class T>
CP<T>::CP(const CP<T>& another)
{
    ASSERT_CP(another); // WARNING: control pointer is empty, looks like a bug
    m_pObj = another.m_pObj;
    m_pRef = another.m_pRef;

    m_pRef->AddRef();
}

template<class T>
CP<T>::~CP()
{
    SetNull();
}

// implementation
template<class T>
void CP<T>::SetNull()
{
    if(m_pObj)
    {
        ASSERT(m_pRef);
        m_pRef->Release();
    }

    else
        ASSERT(!m_pRef); // must be null

    m_pObj = 0;
    m_pRef = 0;
}

template<class T>
bool CP<T>::IsNull() const
{
    ASSERT((m_pObj != NULL ) == (m_pRef != NULL));
    return m_pObj == 0;
}

// overload operators
template<class T>
const CP<T>& CP<T>::operator =(const CP<T>& another)
{
    ASSERT_CP(another); // attemp to assign not initialized object

    if ( this != &another )
    {
        SetNull();

        m_pObj = another.m_pObj;
        m_pRef = another.m_pRef;
        m_pRef->AddRef();
    }

    return *this;
}

// friend functions
template<class T1, class T2> 
inline NOTW CP<T1> smart_cast(const CP<T2>& cp)
{
    ASSERT_CP(cp); // attemp to assign not initialized object

    if ( cp.IsNull() )
    {
        CP<T1> cpNull; // resulted control pointer is empty
        return cpNull;
    }

    else
    {
        const CCpBase& cpBase = static_cast<const CCpBase&>(cp); // safe type casting
        CAutoDelI* pRef = cpBase._GetAutoDel(); // can get this inside this function only

        CP<T1> cpRes(static_cast<T1*>(cp.Get()), pRef);
        return cpRes;
    }
}

// proxy helpers
template<class T> CP<T> CreateCP(T* pObj) // exception
{
    ASSERT_ADDRESS(pObj, T);

    CAutoDelProxy<T>* pProxy = new CAutoDelProxy<T>(pObj, NAutoDelProxy::delObject |
                                                          NAutoDelProxy::delProxy); // exception
        // if T object has already autodel info then it will be replaced with autodel info 
        // of the proxy. TODO: must be tested strongly

    return CP<T>(pObj, pProxy);
}

template<class TInterface, class TImpl> CP<TInterface> CreateCP(TImpl* pObj) // exception
{
    ASSERT_ADDRESS(pObj, TImpl);

    CAutoDelProxy<TImpl>* pProxy = new CAutoDelProxy<TImpl>(pObj, NAutoDelProxy::delObject |
                                                            NAutoDelProxy::delProxy); // exception
        // if T object has already autodel info then it will be replaced with autodel info 
        // of the proxy. TODO: must be tested strongly

    return CP<TInterface>(static_cast<TInterface*>(pObj), pProxy);
}

#endif // __CP_H_
