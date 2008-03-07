/////////////////////////////////////////////////////////////////////////////////////////
// guidh.h
//
// guid helpers
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __GUIDH_H_
#define __GUIDH_H_

//
// the following helpers depend on version of the compiler and SDK you use
//

inline BOOL MyInlineIsEqualGUID(REFGUID rguid1, REFGUID rguid2);

//
// common helpers, WARNING: the following functions are in need of initialized COM, therefore
// you should call ::CoInitialize before use of them

// creation helpers
inline CString CreateStrGuid(); // exception, creates a string formed guid

// conversion helpers
inline CString Guid2Str(REFGUID guid); // exception, converts given guid to string form
inline NOTW bool Guid2Str(REFGUID guid, LPTSTR pBuf, UINT32 nSize, size_t* pnSize);
    // as the function above but fills buffer with resulting string-formed guid. Returs
    // false only if given buffer is not enough to fit the result, in this case pnSize is
    // filled with real size needed to fit entire guid

#include "guidh.inl"

#endif // __GUIDH_H_
