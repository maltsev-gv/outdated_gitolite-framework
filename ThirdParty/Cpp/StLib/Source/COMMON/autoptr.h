//////////////////////////////////////////////////////////////////////////////////////////////
// autoptr.h
//
// Auto pointers for single object and array of objects
//////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __AUTOPTR_H_
#define __AUTOPTR_H_

//
// CAutoP class
//
// WARNING: this auto pointer works correctly only with single object

template<class T>
class CAutoP
{
public:
    // constructor/destructor
    NOTW CAutoP() { m_bOwns = false; m_pData = 0; }
    NOTW explicit CAutoP(T* p) { ASSERT(p != 0); m_bOwns = true; m_pData = p; }
    NOTW CAutoP(const CAutoP<T>& ap) { m_bOwns = ap.m_bOwns; m_pData = ap.Release(); }
    NOTW ~CAutoP() { if ( m_bOwns ) _DeleteData( Release() ); ASSERT(!m_bOwns); }

    // operators
    NOTW CAutoP<T>& operator=(const CAutoP<T>& ap);
    NOTW T& operator*() const { return *Get(); }
    NOTW T* operator->() const { return Get(); }

    // main functions
    NOTW T* Get() const { ASSERT(m_pData); return m_pData; }
    NOTW T* Release() const { m_bOwns = false; return Get(); }
    NOTW bool Owns() const { return m_bOwns; }

protected:
    // helper function for derived classes
    virtual NOTW void _DeleteData(T* pData);

private:
    mutable bool m_bOwns;
    T* m_pData;
};

// implementation
template<class T>
CAutoP<T>& CAutoP<T>::operator=(const CAutoP<T>& ap)
{
    if ( this != &ap )
    {
        if ( m_pData != ap.Get() )
        {
            // the different block is being assigned
            if ( Owns() )
            {
                T* pData = Release();
                _DeleteData(pData); // we are owner and have to delete our data
            }

            m_bOwns = ap.Owns();
        }

        else
        {
            // the same block is being assigned
            if ( ap.Owns() )
            m_bOwns = true;
        }

        m_pData = ap.Release();
    }

    return (*this);
}

// helper function for derived classes
template<class T>
void CAutoP<T>::_DeleteData(T* pData)
{
    ASSERT_ADDRESS_OR_NULL(pData, T);
    delete pData;
}

//
// CAutoAP class
//
// this auto pointer can work correctly with arrays

template<class T>
class CAutoAP : public CAutoP<T>
{
public:
    // constructor/destructor
    NOTW CAutoAP() : CAutoP<T>() {}
    NOTW explicit CAutoAP(T* p) : CAutoP<T>(p) {}
    NOTW ~CAutoAP() 
    { 
        if ( Owns() ) _DeleteData( Release() ); ASSERT(!Owns()); 
    }
    // WARNING: we can't delete data in the destructor of the base class because when
    // we fall into the base destructor then our virtual table is already removed and
    // call of virtual function in ~CAutoP simply calls function of the base class but
    // not our

    // operators
    NOTW CAutoAP<T>& operator=(const CAutoAP<T>& ap);

protected:
    // helper function
    virtual NOTW void _DeleteData(T* m_pData);

private:
    // hidden constructor. We can be constructed from CAutoP
    NOTW CAutoAP(const CAutoP<T>& ap) : CAutoP<T>(ap) {}
};

// implementation
template<class T>
CAutoAP<T>& CAutoAP<T>::operator=(const CAutoAP<T>& ap)
{
    CAutoP<T>::operator=(/*(CAutoP<T>&)*/ ap);
    return *this; 
}

// helper function
template<class T>
void CAutoAP<T>::_DeleteData(T* pData)
{
    ASSERT_ADDRESS_OR_NULL(pData, T); // at least an element must be present
    delete [] pData;
}

#endif //__AUTOPTR_H_


