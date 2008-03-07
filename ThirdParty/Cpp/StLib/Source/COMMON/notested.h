/////////////////////////////////////////////////////////////////////////////////////////////
// notested.h
//
// classes for controlling not tested control parts
/////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __NOTESTED_H_
#define __NOTESTED_H_

#include "dbghelp.h"

//
// CNotTestControl class
//
// WARNING: you must define one and only one instance of this class and init it before use
// of CNotTestControl

class CNotTestControl
{
public:
    // constructor/destructor
    NOTW CNotTestControl(LPCTSTR lpcszUserName); // WARNING: pointer is just stored not copied
        // so you can't allocate instance on the stack
    NOTW ~CNotTestControl();

    // implementation. TODO: need to implement mt-safe version
    static NOTW bool DoStop(LPCTSTR lpcszUserName); // stops if current context is from the user

private:
    static LPCTSTR m_lpcszUser;
};

//
// Declare helper macroes
//

#ifdef _DEBUG
#define NOT_TESTED() FallIntoDebug()
#define NOT_TESTED1(NAME) \
    do\
    {\
        if ( CNotTestControl::DoStop(_TEXT(#NAME)) )\
            FallIntoDebug();\
    }\
    while(0)

#else
#define NOT_TESTED()
#define NOT_TESTED1(NAME)
#endif //_DEBUG

#endif // __NOTESTED_H_
