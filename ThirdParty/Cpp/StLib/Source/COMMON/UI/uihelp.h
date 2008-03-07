/////////////////////////////////////////////////////////////////////////////////////////
// uihelp.h
//
// user interface helpers
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __UIHELP_H_
#define __UIHELP_H_

namespace QUI
{

//
// CDisabledWnd class
//

class CDisabledWnd
{
public:
    // constructor/destructor
    NOTW CDisabledWnd(HWND hCtrl); // disable given window
    NOTW ~CDisabledWnd(); // enable the window

private:
    HWND m_hCtrl;
};

//
// CWaitCursor class
//

class CWaitCursor
{
public:
    // constructor/destructor
    NOTW CWaitCursor();
    NOTW ~CWaitCursor();

private:
    HCURSOR m_hPrevCursor; // previous cursor
};

} // namespace QUI

#endif // __UIHELP_H_
