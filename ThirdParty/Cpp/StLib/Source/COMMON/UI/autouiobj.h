/////////////////////////////////////////////////////////////////////////////////////////
// autouiobj.h
//
// auto UI objects destroyrs declaration
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __AUTOUIOBJ_H_
#define __AUTOUIOBJ_H_

namespace QUI
{

//
// QUI::CAutoIcon class
//

class CAutoIcon
{
public:
    // constructor/destructor
    NOTW CAutoIcon(HICON hIcon);
    NOTW ~CAutoIcon();

private:
    HICON m_hIcon;
};

//
// QUI::CAutoMenu class
//

class CAutoMenu
{
public:
    // constructor/destructor
    NOTW CAutoMenu(HMENU hMenu);
    NOTW ~CAutoMenu();

private:
    HMENU m_hMenu;
};

} // namespace QUI

#endif // __AUTOUIOBJ_H_
