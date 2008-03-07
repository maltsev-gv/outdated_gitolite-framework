//////////////////////////////////////////////////////////////////////////////////////////////
// ServiceEvt.h
//
// helper for install/uninstall message .dll to write message in the EventVwr.exe
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __SERVICEEVT_H_
#define __SERVICEEVT_H_

//
// class ÑEventDllInstaller
//

class CEventDllInstaller
{
public:
    // constructor
    NOTW CEventDllInstaller();

    // second level initialization
    void Init(
        LPCTSTR szServiceDisplayName,
        DWORD dwTypesMask,
        LPCTSTR szEventMsgFileName,
        LPCTSTR szParameterMsgFileName,
        LPCTSTR szCategoryMsgFileName,
        UINT32 unCategories); // exception

    // operation
    void Install(); // exception
    void Uninstall(); // exception
    
    // Add
private:
    CString     m_strServiceDisplayName; // display name of service 
    DWORD       m_dwTypesMask; // supported types bit mask
    CString     m_strEventMsgFileName; // Dll path name to store event message table
    CString     m_strParameterMsgFileName; // Dll path name to store parameter message table
    CString     m_strCategoryMsgFileName; // Dll path name to store category message table
    UINT32      m_unCategories; // number of message categories
};

#endif // __SERVICEEVT_H_

