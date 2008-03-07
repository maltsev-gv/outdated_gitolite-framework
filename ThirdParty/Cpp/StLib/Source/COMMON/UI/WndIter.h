/////////////////////////////////////////////////////////////////////////////////////////
// WndIter.h
//
// Window iterator for top level window
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __WNDITER_H_
#define __WNDITER_H_

// STL
#pragma warning(push,3)
#include <memory>
#include <vector>
#pragma warning(pop)


//
// CWndIterator class
// Iterate the top-level windows. Encapsulates ::EnumWindows.

static const DWORD c_dwnMaxOfElements = 1024; 

class CWndIter 
{
public:
    // constructor/destructor
	CWndIter();
	~CWndIter();
    
    // second level initialization
    void Init(DWORD dwnPreAllocated = c_dwnMaxOfElements); // exception

    // operation
    NOTW UINT_PTR GetCount();
	NOTW HWND First();
	NOTW HWND Next();

protected:

	static BOOL CALLBACK _EnumProc(HWND hwnd, LPARAM lp);

	// virtual enumerator
	virtual bool _OnEnumProc(HWND hwnd);

	// override to filter different kinds of windows
	virtual bool _OnWindow(HWND hwnd);
    
private:
    
    std::vector<HWND> m_vecthWnds;
	DWORD             m_dwnPreAllocated; // number of allocated elements
    DWORD             m_nCurPos; // current HWND index
    //HWND*	m_phWnds; // array of hwnds
	//DWORD   m_nCount; // number of HWNDs found
};

//
// CProcWndIter class
// Iterate the top-level windows in a process.

class CProcWndIter: public CWndIter
{
public:
    // constructor/destructor
	CProcWndIter(DWORD dwPID);
	~CProcWndIter();

    // second level initialization
    void Init(DWORD nAlloc = 1024); // exception
    
protected:
    // override CWndIter's virtual method to filter process windows
    virtual bool _OnWindow(HWND hwnd);

protected:

	DWORD m_dwPID; // process ID
};


// inline methods
#include "WndIter.inl"

#endif // __WNDITER_H_