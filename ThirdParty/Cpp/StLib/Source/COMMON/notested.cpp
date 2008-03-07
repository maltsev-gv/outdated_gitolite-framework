/////////////////////////////////////////////////////////////////////////////////////////
// notested.cpp
//
// classes for controlling not tested control parts
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "notested.h"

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
// CNotTestControl class
//

// static
LPCTSTR CNotTestControl::m_lpcszUser = 0;

// constructor/destructor
CNotTestControl::CNotTestControl(LPCTSTR lpcszUserName)
{
    ASSERT_STRING(lpcszUserName);
    m_lpcszUser = lpcszUserName; // WARNING: ignore exception
}

CNotTestControl::~CNotTestControl()
{
    m_lpcszUser = 0;
}

// implementation. TODO: need to implement mt-safe version
/*static*/ bool CNotTestControl::DoStop(LPCTSTR lpcszUserName)
{
    ASSERT_STRING(lpcszUserName);

    if ( m_lpcszUser != 0 && _tcsicmp(m_lpcszUser, lpcszUserName) == 0 )
        return true;

    return false;
}
