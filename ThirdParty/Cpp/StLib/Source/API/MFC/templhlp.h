/////////////////////////////////////////////////////////////////////////////////////////
// templhlp.h
//
// helpers for templates
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __TEMPLHLP_H_
#define __TEMPLHLP_H_

#if _MSC_VER < 1300

//
// helpers
//

template<class TYPE>
inline void _stdcall ConstructElements(TYPE* pElements, int nCount)
{
    ASSERT_ARRAY_ADDRESS(pElements, TYPE, nCount);

    // first do bit-wise zero initialization
    memset((void*)pElements, 0, nCount * sizeof(TYPE));

    // then call the constructor(s)
    for (; nCount--; pElements++)
        ::new((void*)pElements) TYPE;
}

template<class TYPE>
inline void _stdcall DestructElements(TYPE* pElements, int nCount)
{
    ASSERT_ARRAY_ADDRESS_OR_NULL(pElements, TYPE, nCount);

    // call the destructor(s)
    for (; nCount--; pElements++)
        pElements->~TYPE();
}

template<class TYPE>
inline void _stdcall CopyElements(TYPE* pDest, const TYPE* pSrc, int nCount)
{
    ASSERT_ARRAY_ADDRESS(pDest, TYPE, nCount);
    ASSERT_ARRAY_ADDRESS(pSrc, TYPE, nCount);

    // default is element-copy using assignment
    while (nCount--)
        *pDest++ = *pSrc++;
}

template<class TYPE, class ARG_TYPE>
inline bool _stdcall CompareElements(const TYPE* pElement1, const ARG_TYPE* pElement2)
{
    ASSERT_ADDRESS(pElement1, TYPE);
    ASSERT_ADDRESS(pElement2, ARG_TYPE);

    return *pElement1 == *pElement2;
}

template<class ARG_KEY>
inline UINT32 _stdcall HashKey(ARG_KEY key)
{
    // default identity hash - works for most primitive values
    return ((DWORD)key) >> 4;
}


// special versions for CString
template<> void _stdcall ConstructElements<CString> (CString* pElements, int nCount);
template<> void _stdcall DestructElements<CString> (CString* pElements, int nCount);
template<> void _stdcall CopyElements<CString> (CString* pDest, const CString* pSrc, int nCount);

#endif // _MSC_VER < 1300

#endif // __TEMPLHLP_H_

