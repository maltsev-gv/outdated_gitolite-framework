/////////////////////////////////////////////////////////////////////////////////////////
// memex.h
//
// helpers for memory functions
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef _MEMEX_H__
#define _MEMEX_H__

#include "cspecs.h"

// system
#include <limits.h>

//
// memory helpers
//

inline NOTW bool MemCpy( void *pvDest, const void *pvSrc, size_t count )
{
    ASSERT_ARRAY_ADDRESS( pvDest, BYTE, count);
    ASSERT_ARRAY_ADDRESS_RONLY( pvSrc, BYTE, count);

#if _MSC_VER >= 1300
    memcpy( pvDest, pvSrc, count);
    return true;
#else
    bool bRes = true;
    try
    {
        memcpy( pvDest, pvSrc, count);
    }
    catch(...)
    {
        ASSERT(false); // lengths of buffers are incorrect
        bRes = false;
    }

    return bRes;
#endif
}

inline NOTW bool MemSet( void *pvDest, int c, size_t count )
{
    ASSERT(c <= UCHAR_MAX); // never tested. Possible char overflow
    ASSERT_ARRAY_ADDRESS( pvDest, BYTE, count); // according to memset specification
#if _MSC_VER >= 1300
    memset( pvDest, c, count);
    return true;
#else

    bool bRes = true;
    try
    {
        memset( pvDest, c, count);
    }
    catch(...)
    {
        ASSERT(false); // lengths of buffers are incorrect
        bRes = false;
    }

    return bRes;
#endif
}

#endif // _MEMEX_H__
