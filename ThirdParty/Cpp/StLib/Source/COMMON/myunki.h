////////////////////////////////////////////////////////////////////////////////////////////
// myunki.h
//
// our own unknown interface definition
////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __MYUNKI_H_
#define __MYUNKI_H_

//
// CMyUnknownI class
//

class CMyUnknownI
{
public:
    // query interface specific functions
    template<class T> NOTW bool QueryInterface(CP<T>* pcpObject)
    {
        ASSERT_ADDRESS(pcpObject, CP<T>);
        CP<void> cpObj;

        if ( _QueryInterface(T::GetTypeID(), &cpObj) )
        {
            *pcpObject = smart_cast<T>(cpObj);
            return true;
        }

        else
           return false; // object has not required interface
    }

protected:
    // helper function
    virtual NOTW bool _DelegateInterface(CMyUnknownI* pDelegate, LPCTSTR lpszIntName,
                                         CP<void>* pcpObject)
    {
        return pDelegate->_QueryInterface(lpszIntName, pcpObject);
    }

    // hooks for derived classes
    virtual NOTW bool _QueryInterface(LPCTSTR lpszIntName, CP<void>* pcpObject) = 0;
};

#endif //__MYUNKI_H_
