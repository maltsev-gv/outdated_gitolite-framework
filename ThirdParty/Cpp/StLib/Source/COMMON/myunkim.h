////////////////////////////////////////////////////////////////////////////////////////////
// myunkim.h
//
// macros for my unknown interface connection
////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __MYUNKIM_H_
#define __MYUNKIM_H_

#include "myunki.h"

//
// Declares GetTypeID function for interfaces.
//

#define DECLARE_UNK_TYPE_ID(TYPE) static NOTW LPCTSTR GetTypeID() { return _T(#TYPE); }

//
// Implement unknown interface
//
//

#define IMPLEMENT_QINT()\
protected:\
    virtual NOTW bool _QueryInterface(LPCTSTR lpszIntName, CP<void>* pcpObject);\
public:

//
// Declare QueryInt function
//
// Call the function to dispatch QueryInterface call to specific interface access function
//

#define DECLARE_QINT_FUNC(FUNC) NOTW bool FUNC(CP<void>* pcpObject);\

//
// Implement QueryInt function
//

#define BEGIN_IMPLEMENT_QINT(CLASS)\
bool CLASS::_QueryInterface(LPCTSTR lpszIntName, CP<void>* pcpObject)\
{

#define IMPLEMENT_QINT_ENTRY(TYPE, FUNC)\
    if ( _tcsicmp(lpszIntName, TYPE::GetTypeID()) == 0 )\
        return FUNC(pcpObject);

#define DELEGATE_QINT_ENTRY(DELEGATE_OBJ)\
    if ( _DelegateInterface(DELEGATE_OBJ, lpszIntName, pcpObject) )\
        return true;

#define END_IMPLEMENT_QINT()\
    return false;\
}

#endif //__MYUNKIM_H_
