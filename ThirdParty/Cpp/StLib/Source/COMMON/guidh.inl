/////////////////////////////////////////////////////////////////////////////////////////
// guidh.inl
//
// guid inline helpers
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __GUID_INL_
#define __GUID_INL_

#include "strutil.h"

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// the following helpers depend on version of the compiler and SDK you use
//

inline BOOL MyInlineIsEqualGUID(REFGUID rguid1, REFGUID rguid2)
{
#if _MSC_VER < 1300
    // for Microsoft Visual C++ 6.0 and early
    return ::ATL::InlineIsEqualGUID(rguid1, rguid2);

#else
    // for Microsoft Visual C++ .NET and later
    NOT_TESTED1(_PAVEL_); // never tested
    return ::InlineIsEqualGUID(rguid1, rguid2);
#endif
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// common helpers
//

inline CString CreateStrGuid() // exception
{
    GUID guid;
    VERIFY(::CoCreateGuid(&guid) == S_OK); // can't be failed if COM has been initialized

    return Guid2Str(guid); // exception
}

inline CString Guid2Str(REFGUID guid) // exception
{
    size_t nNeeded;
    TCHAR szGUID[MAX_GUID_LEN + 1];

    VERIFY(Guid2Str(guid, szGUID, COUNTOF(szGUID), &nNeeded)); // invalid buffer
    ASSERT(nNeeded <= COUNTOF(szGUID)); // invalide MAX_GUID_LEN const

    return CString(szGUID); // exception
}

inline bool Guid2Str(REFGUID guid, LPTSTR pBuf, UINT32 nSize, size_t* pnSize)
{
    ASSERT_ARRAY_ADDRESS(pBuf, TCHAR, nSize);
    ASSERT_ADDRESS_OR_NULL(pnSize, size_t);

    USES_CONVERSION;

    WCHAR szGUID[MAX_GUID_LEN + 1];
    VERIFY(::StringFromGUID2(guid, szGUID, COUNTOF(szGUID))); // it seems COM isn't inited

    TCHAR* pID = W2T(szGUID);

    size_t nNeeded;
    TcsnCpy1(pID, pBuf, nSize, &nNeeded);

    if ( pnSize )
        *pnSize = nNeeded;

    return (nNeeded <= nSize); // true if guid was fitted successfully
}

#endif // __GUID_INL_
