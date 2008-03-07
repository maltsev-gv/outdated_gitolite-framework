/////////////////////////////////////////////////////////////////////////////////////////
// autodel.h
//
// auto destroyer implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __AUTODEL_H_
#define __AUTODEL_H_

#include "autolock.h"
#include "mtobj.h"

//
// CAutoDelI class
//

class CAutoDelI
{
public:
    // main interface
    virtual NOTW void AddRef() = 0; // adds reference to the object
    virtual NOTW void Release() = 0; // releases reference to the object
};

//
// CReference class
//

class CReference
{
public:
    // constructor/destructor
    NOTW CReference();
    NOTW ~CReference();

    // implementation
    NOTW UINT32 GetRefCount();
    NOTW UINT32 AddRef();
    NOTW UINT32 Release();

private:
    UINT32 m_count;
};

//
// CAutoDelImpl class
//

template<class T>
class CAutoDelImpl : public CAutoDelI, private CReference
{
public:
    // constructor/destructor
    NOTW CAutoDelImpl(T* obj, BOOL bAutoDel = TRUE); // if autodel is TRUE then given class 
        // is deleted when reference count equals to 0
    NOTW ~CAutoDelImpl(); // autodel class can't die early than T object because it must 
        // control lifetime of T object. Asserts if autodel dies early, it's possible only if 
        // there are control pointers that keep references to T object (in this case the system
        // crashes when some control pointer tries to call any operation of already deleted 
        // T object)

    // implementation
    virtual NOTW void AddRef();
    virtual NOTW void Release(); // destroys inner object if there are not any references on
        // this one

protected:
    // just for derived classes
    NOTW UINT32 _GetRefCount() { return GetRefCount(); } // returns number of references

private:
    // hidden constructor
    NOTW CAutoDelImpl() {}

private:
    T* m_obj;
    BOOL m_bAutoDel;
};

// constructor/destructor
template<class T>
CAutoDelImpl<T>::CAutoDelImpl(T* obj, BOOL bAutoDel/* = TRUE*/)
{
    ASSERT_ADDRESS(obj, T);
    m_obj = obj;
    m_bAutoDel = bAutoDel;
}

template<class T>
CAutoDelImpl<T>::~CAutoDelImpl()
{
#ifdef _DEBUG
    UINT32 nCount = CReference::GetRefCount();
    ASSERT(nCount == 0); // there are objects that keep references to this class. Read comment
        // about destruction
#endif // _DEBUG
}

// implementation
template<class T>
void CAutoDelImpl<T>::AddRef()
{
    UINT32 nCount = CReference::AddRef();
    nCount; // avoid unused warning in release version
    ASSERT(nCount != 0); // there was overflow
}

template<class T>
void CAutoDelImpl<T>::Release()
{
    UINT32 nCount = CReference::Release();
    if(nCount == 0 && m_bAutoDel)
    {
        T* obj = m_obj;
        m_obj = 0;
        delete obj; // we can delete itself
    }
}

//
// CMtAutoDelImpl class. Mt safe version of autodel implementation
//

template<class T>
class CMtAutoDelImpl : public CAutoDelImpl<T>
{
public:
    // constructor/destructor
    NOTW CMtAutoDelImpl(T* obj, BOOL bAutoDel = TRUE);
    NOTW ~CMtAutoDelImpl();

    // overload functions
    virtual NOTW void AddRef();
    virtual NOTW void Release();

private:
    // hidden constructor
    NOTW CMtAutoDelImpl() {}

private:
    CCriticalSectionEx m_guard; // MT-safe
};

// constructor/destructor
template<class T>
CMtAutoDelImpl<T>::CMtAutoDelImpl(T* obj, BOOL bAutoDel) : CAutoDelImpl<T>(obj, bAutoDel)
{
}

template<class T>
CMtAutoDelImpl<T>::~CMtAutoDelImpl()
{
}

// implementation
template<class T>
void CMtAutoDelImpl<T>::AddRef()
{
    CAutoLockEx lock(&m_guard);
    CAutoDelImpl<T>::AddRef();
}

template<class T>
void CMtAutoDelImpl<T>::Release()
{
    CAutoLockEx lock(&m_guard); // we can delete itself read auto lock comments
    CAutoDelImpl<T>::Release();
}

//
// CAutoDelProxy class
//
// The template for dynamic implementation of CAutoDelI. It can be useful if you have inited 
// objected and want to wrap it into control pointer (but object has not autodel info)
// In this case you should create such proxy class dynamically, and init it with the object.
// see proxy helpers in cp.h

namespace NAutoDelProxy
{
    const UINT32 delObject = 0x0001; // if proxy must delete T object then set this flag
    const UINT32 delProxy  = 0x0002; // if you proxy is created dynamically then set this
};

template<class T>
class CAutoDelProxy : public CAutoDelImpl<T>
{
public:
    // constructor/destructor
    NOTW CAutoDelProxy(T* pObj, UINT32 nDelFlags);
    NOTW ~CAutoDelProxy() {}

    // overload functions
    virtual NOTW void Release(); // here we delete proxy if it's necessary

private:
    // hidden constructor
    NOTW CAutoDelProxy() {}

    // helper function. Return true if T object or proxy must be removed, false otherwise
    NOTW BOOL _IsObjDel(UINT32 nDelFlags) { return nDelFlags & NAutoDelProxy::delObject; }
    NOTW BOOL _IsProxyDel(UINT32 nDelFlags) { return nDelFlags & NAutoDelProxy::delProxy; }

private:
    UINT32 m_nDelFlags;
};

template<class T>
CAutoDelProxy<T>::CAutoDelProxy(T* pObj, UINT32 nDelFlags) : 
                  CAutoDelImpl<T>(pObj, _IsObjDel(nDelFlags)), m_nDelFlags(nDelFlags)
{
}

template<class T> 
void CAutoDelProxy<T>::Release()
{
    CAutoDelImpl<T>::Release(); // will delete object if it's necessary
    ASSERT_ADDRESS(this, CAutoDelProxy<T>); // must be still valid and not died with object

    if ( _IsProxyDel(m_nDelFlags) && _GetRefCount() == 0 )
       delete this; // destructor will be called, but T object must be already deleted
}

//
// CAutoDelWrap class
//
// You should use this wrapper if you need to add autodel information to a class during the 
// object construction. CAutoDelWrap can be used for wrapping of non autodel classes into 
// control pointer. Don't wrap the classes with autodel implementation (never tested, TODO:).
// WARNING_MT: wrapped classes are not mt-safe

#pragma warning(disable : 4355)
template<class T>
class CAutoDelWrap : public T, public CAutoDelImpl<CAutoDelWrap<T> >
{
public:
    // constructor/destructor
    NOTW CAutoDelWrap(BOOL bAutoDel = TRUE) : CAutoDelImpl<CAutoDelWrap>(this, bAutoDel) {}
    NOTW ~CAutoDelWrap() {}

    // constructor templates
    template<class P1> NOTW CAutoDelWrap(P1 pm, BOOL bAutoDel = TRUE) :
        T(pm), CAutoDelImpl<CAutoDelWrap>(this, bAutoDel)
    {}

    template<class P1, class P2> NOTW CAutoDelWrap(P1 pm1, P2 pm2, BOOL bAutoDel = TRUE) :
        T(pm1, pm2), CAutoDelImpl<CAutoDelWrap>(this, bAutoDel)
    {}
};
#pragma warning(default : 4355)

#endif //__AUTODEL_H_
