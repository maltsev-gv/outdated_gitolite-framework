/////////////////////////////////////////////////////////////////////////////////////////
// WndIter.cpp
//
// Window iterator for top level window
/////////////////////////////////////////////////////////////////////////////////////////

#include "StdAfx.h"
#include "WndIter.h"

#include "AutoPtr.h"

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CWndIter class
//

// second level initialization
void CWndIter::Init(DWORD dwnPreAllocated/*=1024*/) // exception
{
    ASSERT( dwnPreAllocated > 0);
	m_nCurPos = 0;
    m_vecthWnds.reserve(dwnPreAllocated); // exception
    m_dwnPreAllocated = dwnPreAllocated;
}

// Move to first top-level window.
// Stuff entire array and return the first HWND.
HWND CWndIter::First()
{
    m_nCurPos = 0;
	BOOL bRet = ::EnumWindows( _EnumProc, (LPARAM)this);
    
    return (bRet)? Next() : NULL;
}


// Virtual enumerator proc: add HWND to array if OnWindow is TRUE.
bool CWndIter::_OnEnumProc(HWND hwnd)
{
    if (_OnWindow(hwnd))
    {
        TRY
        {
            m_vecthWnds.push_back(hwnd); // exception	
        }
        END_TRY // NOTE: ignore memory exception!
	}
    return TRUE; // keep looking
}

// Static enumerator passes to virtual fn.
BOOL CALLBACK CWndIter::_EnumProc(HWND hwnd, LPARAM lp)
{
    CWndIter* pWndIter = reinterpret_cast<CWndIter *>(lp);
    return pWndIter->_OnEnumProc(hwnd);
}


/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CProcWndIter class
//


// virtual override: is this window a main window of my process
bool CProcWndIter::_OnWindow(HWND hwnd)
{
    if (::GetWindowLong( hwnd, GWL_STYLE)&WS_VISIBLE) 
    {
		DWORD dwPID;
        ::GetWindowThreadProcessId(hwnd, &dwPID);
		if (dwPID == m_dwPID)
			return true;
	}
	
    return false;
}
