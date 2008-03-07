/////////////////////////////////////////////////////////////////////////////////////////
// stassert.h
//
// stlib assert and trace implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "stassert.h"

// system
#include <stdio.h>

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
// StLib trace
//

#ifdef _DEBUG
void _cdecl StLibTrace(LPCTSTR lpszFormat, ...)
{
    va_list args;
    va_start(args, lpszFormat);

    TCHAR szBuffer[4096];
    // BUGFIX: 
    // old code:
    // int nBuf = _vsntprintf(szBuffer, sizeof(szBuffer), lpszFormat, args);
    // ASSERT(nBuf < sizeof(szBuffer)); // output truncated as it was > sizeof(szBuffer)
    // 
    // done: sizeof -> COUNTOF
    int nBuf = _vsntprintf(szBuffer, COUNTOF(szBuffer), lpszFormat, args);

    ASSERT(nBuf < COUNTOF(szBuffer)); // output truncated as it was > sizeof(szBuffer)
    ::OutputDebugString(szBuffer);

    //_RPT0(_CRT_WARN, szBuffer); WARNING: following trace macroes doesn't work correctly in 
    // unicode (because it's based on _CrtDbgReport but this function doesn't support unicode 
    // messages). TODO: think about how we can use CRT macroes in unicode correctly

    va_end(args);
}
#endif // _DEBUG
