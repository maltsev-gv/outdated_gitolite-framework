/////////////////////////////////////////////////////////////////////////////////////////
// mathex.h
//
// mathematical functions
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __MATHEX_H_
#define __MATHEX_H_

#include "mtqueue.h"
#include "threads/thrdpool.h"
#include "threads/thrdisp.h"

// integer helpers
NOTW UINT32 MulDivU32(UINT32 nMultiplicand, UINT32 nMultiplier, UINT32 nDivisor);
    // returns the result of nMultiplicand * nMultiplier / nDivisor. Asserts if nDivisor
    // is zero

template <class T>
NOTW void Swap(T* pFirst, T* pSecond)
{
    ASSERT_ADDRESS(pFirst, T);
    ASSERT_ADDRESS(pSecond, T);

    T tmp = *pFirst;
    *pFirst = *pSecond;
    *pSecond = tmp;
}

#endif // __MATHEX_H_
