/////////////////////////////////////////////////////////////////////////////////////////
// appsingle.h
//
// helper class for rerun defintion of an application
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __APPSINGLE_H_
#define __APPSINGLE_H_

//
// CAppSingleton class
//

class CAppSingleton
{
public:
    // constructor/destructor
    NOTW CAppSingleton(LPCTSTR lpcszMutexName);
    NOTW ~CAppSingleton();

    // implementation
    BOOL IsAlreadyRunning(); // returns true if another instance of the application is
        // already running

private:
    DWORD  m_dwError;
    HANDLE m_hMutex;
};

/*
Example how to use:

// for checking another instance
CAppSingleton g_onlyOne(_T("{3DEB74E4-A100-11d4-896D-008048E52B38}"));

CTestApp theApp; // once instance

BOOL CTestApp ::InitInstance()
{
    // checking about another instance
    if ( g_onlyOne.IsAlreadyRunning() )
       return FALSE; // there is another running application
*/

#endif // __APPSINGLE_H_
