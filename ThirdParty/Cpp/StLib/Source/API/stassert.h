/////////////////////////////////////////////////////////////////////////////////////////
// stassert.h
//
// stlib assert and trace implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __STASSERT_H_
#define __STASSERT_H_

// system
#include <crtdbg.h>

// assert macroes
#ifdef _DEBUG
#define ASSERT(f) _ASSERTE(f)
#define VERIFY(f) ASSERT(f)

void _cdecl StLibTrace(LPCTSTR lpszFormat, ...);
#define TRACE                  StLibTrace

#define TRACE0(sz)             StLibTrace(_T("%s"), _T(sz));
#define TRACE1(sz, p1)         StLibTrace(_T(sz), p1);
#define TRACE2(sz, p1, p2)     StLibTrace(_T(sz), p1, p2);
#define TRACE3(sz, p1, p2, p3) StLibTrace(_T(sz), p1, p2, p3);

#else // _DEBUG

#define ASSERT(f) ((void)0)
#define VERIFY(f) ((void)(f))

inline void _cdecl StLibTrace(LPCTSTR /*lpszFormat*/, ...) {}
#define TRACE                  1 ? (void)0 : StLibTrace

#define TRACE0(sz)             ((void)0)
#define TRACE1(sz, p1)         ((void)0)
#define TRACE2(sz, p1, p2)     ((void)0)
#define TRACE3(sz, p1, p2, p3) ((void)0)

#endif // _DEBUG

#endif // __STASSERT_H_