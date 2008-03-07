/////////////////////////////////////////////////////////////////////////////////////////
// byteorder.h
//
// byte order helpers for data conversion
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __BYTEORDER_H_
#define __BYTEORDER_H_

#include "byteswap.h"

//
// helpers for Little Endian conversion
//
// nothing change on PC or Intel platforms when data is converted from little endian format

inline NOTW INT16 Little2Struct(INT16 nVal) { return nVal; }
inline NOTW UINT16 Little2Struct(UINT16 nVal) { return nVal; }
inline NOTW INT32 Little2Struct(INT32 nVal) { return nVal; }
inline NOTW UINT32 Little2Struct(UINT32 nVal) { return nVal; }
inline NOTW FLOAT32 Little2Struct(FLOAT32 nVal) { return nVal; }
inline NOTW FLOAT64 Little2Struct(FLOAT64 nVal) { return nVal; }

//
// helpers for Big Endian conversion
//
// big endian format has to be swapped on PC or Intel platforms. TODO implement more helpers
// for data format conversions

inline NOTW INT32 Big2Struct(INT32 nVal) { return (INT32)Swap32Bytes((UINT32)nVal); }
inline NOTW UINT32 Big2Struct(UINT32 nVal) { return (UINT32)Swap32Bytes((UINT32)nVal); }

inline NOTW FLOAT64 Big2Struct(FLOAT32 nVal)
{
    NOT_TESTED1(_PAVEL_); // never tested
    UINT32 nSwap = Swap32Bytes(*(UINT32*)&nVal); // to avoid signs truncating
    return *(FLOAT32*)&nSwap;
}

inline NOTW FLOAT64 Big2Struct(FLOAT64 nVal)
{
    NOT_TESTED1(_PAVEL_); // never tested
    UINT64 nSwap = Swap64Bytes(*(UINT64*)&nVal); // to avoid signs truncating
    return *(FLOAT64*)&nSwap;
}

#endif // __BYTEORDER_H_


