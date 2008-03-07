/////////////////////////////////////////////////////////////////////////////////////////
// ctypes.h
//
// compatible simple data types
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CTYPES_H_
#define __CTYPES_H_

#include <limits.h>
#include <float.h>

//
// UINT64
//

#ifndef _BASETSD_H_ // UINT64 has been already defined
typedef unsigned __int64 UINT64;
#endif //_BASETSD_H_

//
// INT64
//

#ifndef _BASETSD_H_ // INT64 has been already defined
typedef __int64 INT64;
#endif //_BASETSD_H_

//
// INT32
//

#ifndef _BASETSD_H_ // INT32 has been already defined
typedef long INT32;
#endif //_BASETSD_H_

const INT32 INT32_MAX = LONG_MAX; // max positive int32 value
const INT32 INT32_MIN = LONG_MIN; // min negative int32 value
const unsigned MAX_INT32_LEN = 11; // max number len including a sign

//
// UINT32
//

#ifndef _BASETSD_H_ // UINT32 has been already defined
typedef unsigned long UINT32;
#endif //_BASETSD_H_

const UINT32 UINT32_MAX = ULONG_MAX; // max uint32 value
const UINT32 UINT32_MIN = 0; // min uint32 value
const unsigned MAX_UINT32_LEN = 10; // max number len

//
// UINT16
//

typedef unsigned short UINT16;
const UINT16 UINT16_MAX = USHRT_MAX;
const UINT16 UINT16_MIN = 0;

//
// INT16
//

typedef short INT16;
const INT16 INT16_MAX = SHRT_MAX;
const INT16 INT16_MIN = SHRT_MIN;

//
// FLOAT32 type
//

typedef float FLOAT32;
const FLOAT32 FLOAT32_MAX = FLT_MAX; // max positive float32 value
const unsigned MAX_FLOAT32_LEN = 32; // max number len. We hope it will be enough. TODO: test


//
// FLOAT64 type
//

typedef double FLOAT64;
const FLOAT64 FLOAT64_MAX = DBL_MAX; // max positive float64 value
const unsigned MAX_FLOAT64_LEN = 64; // max number len. We hope it will be enough. TODO: test

//
// GUID type
//

const unsigned MAX_GUID_LEN = 39; // max number len

//
// CPointFloat64 class
//

class CPointFloat64
{
public:
    FLOAT64 x;
    FLOAT64 y;

public:
    // constructors
    NOTW CPointFloat64(); // x,y are set to 0. Have to be assigned later
    NOTW CPointFloat64(const FLOAT64& px, const FLOAT64& py);
};

typedef CPointFloat64 CPointF64; // synonimous

//
// CRectFloat64 class
//

class CRectFloat64
{
public:
    FLOAT64 left, top, right, bottom;

public:
    // constructors
    NOTW CRectFloat64(); // all rectangle's components are set to 0. Has to be assigned later
    NOTW CRectFloat64(const FLOAT64& l, const FLOAT64& t, const FLOAT64& r, const FLOAT64& b);

    // main interface
    NOTW void Intersect(const CRectFloat64& rc); // asserts if rc is empty
    NOTW bool RectInRect(const CRectFloat64& rc) const; // returns true if rc is empty

    // modifiers
    NOTW void SetEmpty(); // sets all parts of the rectangle at 0.0
    NOTW void Normalize(); // sets top greater than bottom and right greater than ledt

    // selectors
    NOTW bool IsEmpty() const;
    NOTW bool IsOnePoint() const; // returns true if rectangle is a point

    NOTW FLOAT64 GetArea() const; // returns 0 if rect is empty
    NOTW CPointF64 GetCenter() const; // returns null-point if rect is empty

    NOTW FLOAT64 GetWidth() const; // returns 0 if rect is empty
    NOTW FLOAT64 GetHeight() const; // returns 0 if rect is empty

    // overload operators
    NOTW const CRectFloat64& operator=(const CRectFloat64& another);
    NOTW bool operator==(const CRectFloat64& another);
    // TODO: implement other operators

private:
    // helpers
    NOTW void _Swap(FLOAT64& dX, FLOAT64& dY);
    NOTW bool _IsNormalized() const; // returns true if we are normalized: top is greater 
    // than bottom and right is greater than left. WARNING: our normalization is different
    // than CRect normalization
};

typedef CRectFloat64 CRectF64; // synonimous

#include "ctypes.inl"

#endif // __CTYPES_H_

