/////////////////////////////////////////////////////////////////////////////////////////
// ctypes.inl
//
// defines serialization and other helpers for compatible types
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CTYPES_INL_
#define __CTYPES_INL_

#include "arci.h"
#include "safearray.h"

// system
#include <float.h>
#include <math.h>
#include <oaidl.h>

// atl, to use CComBSTR
#include <atlbase.h> // just temporary decision must be removed in the future

// simple type serialization. WARNING: these operators can serialize absolutely any data
// types. But be carefull because result of serialization is unexpected in case you try
// to serialize the following data types: pointers or structures containing the pointers.
// It's better to implement special operators for saving or loading none standard data
// types (see helpers below or maptypes.inl as example of such implementation)

// Load implementation
template<class T>
inline CLoadArchiveI& operator>> (CLoadArchiveI& ar, T& t) // exception
{
    UINT32 nRead;
    ar.Load(&t, sizeof(T), &nRead); // exception

    VRF_FORMAT(nRead == sizeof(T)); // exception
    return ar;
}

// Save implementation
template<class T>
inline CSaveArchiveI& operator<< (CSaveArchiveI& ar, const T& t) // exception
{
    ar.Save(&t, sizeof(T)); // exception
    return ar;
}

// special implementation for CString
template<>
inline CLoadArchiveI& operator>>(CLoadArchiveI& ar, CString& str) // exception
{
    UINT32 nSize;
    ar >> nSize; // exception
    VRF_FORMAT(nSize <= INT_MAX); // exception. Must fit in max str len

    if ( nSize != 0 )
    {
        CString strTemp;
        LPTSTR pBuffer = strTemp.GetBuffer((int)nSize); // exception

        UINT32 nRead;
        ar.Load(pBuffer, nSize, &nRead); // exception

        if ( nRead != nSize )
            VRF_FORMAT(false); // exception

        pBuffer[nSize] = 0;
        strTemp.ReleaseBuffer();
        str = strTemp; // exception
    }

    else
    {
        NOT_TESTED1(_PAVEL_); // never tested
        str.Empty();
    }

    return ar;
}

template<>
inline CSaveArchiveI& operator<<(CSaveArchiveI& ar, const CString& str) // exception
{
    UINT32 nSize = (UINT32)str.GetLength();
    ar << nSize; // exception

    if ( nSize > 0 )
        ar.Save((LPCTSTR)str, nSize); // exception

    else
        NULL_OP(); // string is empty

    return ar;
}

// special implementation for BSTR. Caller must destroy the bstr when it doesn't need
// anymore
template<>
inline CLoadArchiveI& operator>>(CLoadArchiveI& ar, BSTR& bstr) // exception
{
    ASSERT(bstr == NULL); // must be empty

    UINT32 nSize;
    ar >> nSize; // exception
    VRF_FORMAT(nSize <= INT_MAX); // exception. Must fit in max str len

    if ( nSize != 0 )
    {
        #if _MSC_VER >= 1300
        ATL::
        #endif
        CComBSTR bstrT; // must be changed in the future on our BSTR holder

        bstrT.m_str = SysAllocStringByteLen(NULL, nSize - sizeof(OLECHAR));
        VRF_MEMORY(bstrT.m_str != NULL); // exception

        UINT32 nRead;
        ar.Load(bstrT.m_str, nSize, &nRead); // exception
        VRF_FORMAT(nRead == nSize); // exception, invalid archive

        bstr = bstrT.Detach();
    }

    else
    {
        NOT_TESTED1(_PAVEL_); // exception
        bstr = NULL; // empty string
    }

    return ar;
}

template<>
inline CSaveArchiveI& operator<<(CSaveArchiveI& ar, const BSTR& bstr) // exception
{
    UINT32 nSize = bstr ? SysStringByteLen(bstr) + sizeof(OLECHAR) : 0;
    ar << nSize; // exception

    if ( nSize > 0 )
        ar.Save(bstr, nSize); // exception

    else
        NULL_OP(); // string is empty

    return ar;
}

// special implementation for VARIANT
template<>
inline CLoadArchiveI& operator>>(CLoadArchiveI& ar, VARIANT& var) // exception
{
    HRESULT hRes = VariantClear(&var);
    VRF_OS_ERROR(hRes); // exception

    VARTYPE vt;
    ar >> vt; // exception

    if ( vt == VT_EMPTY )
    {
        var.vt = vt;
        return ar; // nothing to load if variant is empty
    }

    UINT32 nSize = 0; // size of the type containing in the variant
    switch ( vt )
    {
    case VT_UI1:
    case VT_I1:
        nSize = sizeof(BYTE);
        break;
    case VT_I2:
    case VT_UI2:
    case VT_BOOL:
        nSize = sizeof(short);
        break;
    case VT_I4:
    case VT_UI4:
    case VT_R4:
    case VT_INT:
    case VT_UINT:
    case VT_ERROR:
        nSize = sizeof(long);
        break;
    case VT_R8:
    case VT_CY:
    case VT_DATE:
        nSize = sizeof(double);
        break;
    default:
        break; // non fixed type, must be loaded by special
    }

    if ( nSize != 0 )
    {
        // we are reading fixed data type, nSize contains size of the variant type
        UINT32 nRead;
        ar.Load(&var.bVal, nSize, &nRead); // exception
        VRF_FORMAT(nRead == nSize); // exception

        var.vt = vt;
        return ar;
    }

    // loading of special types
    if ( vt == VT_BSTR )
    {
        // load the variant containing BSTR type
        var.bstrVal = NULL;
        ar >> var.bstrVal; // exception

        var.vt = vt;
        return ar;
    }

    else if ( vt & VT_ARRAY )
    {
        // load the variant containing array
        CSafeArray array;
        array.Load(ar); // exception

        var = array.Detach(); // exception
        return ar;
    }

    ASSERT(false); // such variant type is not supported
    VRF_NOT_SUPPORTED(false); // exception

    return ar; // dummy code to dupe the compiler
}

template<>
inline CSaveArchiveI& operator<<(CSaveArchiveI& ar, const VARIANT& var) // exception
{
    VARTYPE vt = var.vt;
    ar << vt; // exception

    if ( vt == VT_EMPTY )
        return ar; // nothing to save if variant is empty

    UINT32 nSize = 0; // size of the type containing in the variant
    switch ( vt )
    {
    case VT_UI1:
    case VT_I1:
        nSize = sizeof(BYTE);
        break;
    case VT_I2:
    case VT_UI2:
    case VT_BOOL:
        nSize = sizeof(short);
        break;
    case VT_I4:
    case VT_UI4:
    case VT_R4:
    case VT_INT:
    case VT_UINT:
    case VT_ERROR:
        nSize = sizeof(long);
        break;
    case VT_R8:
    case VT_CY:
    case VT_DATE:
        nSize = sizeof(double);
        break;
    default:
        break;
    }

    if ( nSize != 0 )
    {
        // we are writing fixed data type, nSize contains size of the variant type
        ar.Save(&var.bVal, nSize); // exception
        return ar;
    }

    // saving of special types
    if ( vt == VT_BSTR )
    {
        // save the variant containing BSTR type
        ar << var.bstrVal; // exception
        return ar;
    }

    else if ( vt & VT_ARRAY )
    {
        // save the variant containing array
        VARIANT varT = var; // make writable copy of variant

        CSafeArray array;
        array.Attach(varT); // avoid data coping, we work with the variant only in read
            // mode so we can do it

        TRY
        {
            array.Save(ar); // exception
        }
        CATCH_ALL(e)
        {
            array.Detach(); // detach from variant otherwise the array deletes it
            THROW_LAST();
        }
        END_CATCH_ALL

        array.Detach(); // ignore resulting variant, because var already holds the data
        return ar;
    }

    ASSERT(false); // such variant type is not supported
    VRF_NOT_SUPPORTED(false); // exception

    return ar; // dummy code to dupe the compiler
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CPointFloat64 class
//

// constructors
inline CPointFloat64::CPointFloat64() : x(0), y(0)
{
}

inline CPointFloat64::CPointFloat64(const FLOAT64& px, const FLOAT64& py) : x(px), y(py)
{
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CRectFloat64 class
//

// constructors
inline CRectFloat64::CRectFloat64()
{
    SetEmpty();
}

inline CRectFloat64::CRectFloat64(const FLOAT64& l, const FLOAT64& t,  const FLOAT64& r, 
                                  const FLOAT64& b) : left(l), right(r), top(t), bottom(b)
{
}

// main interface
inline void CRectFloat64::Intersect(const CRectFloat64& rc)
{
    NOT_TESTED1(_PAVEL_); // never tested
    left = max(left, rc.left);
    top = min(top, rc.top);

    right = min(right, rc.right);
    bottom = max(bottom, rc.bottom);

    if ( left > right || bottom > top )
        SetEmpty(); // rects are not intersected
}

inline bool CRectFloat64::RectInRect(const CRectFloat64& rc) const
{
    if ( rc.IsEmpty() )
        return true;

    return (left <= rc.left && right >= rc.right && top >= rc.top && bottom <= rc.bottom);
}

// modifiers
inline void CRectFloat64::SetEmpty()
{
    left = bottom = right = top = 0.0;
}

inline void CRectFloat64::Normalize()
{
    // WARNING: our normalization is different than CRect normalization

    if ( left > right )
        _Swap(left, right); // change to satisfy the normalization condition

    if ( bottom > top )
        _Swap(bottom, top); // change
}

// selectors
inline bool CRectFloat64::IsEmpty() const
{
    return (left == 0.0 && right == 0.0 && top == 0.0 && bottom == 0.0);
}

inline bool CRectFloat64::IsOnePoint() const
{
    return (left == right && top == bottom);
}

inline FLOAT64 CRectFloat64::GetArea() const
{
    ASSERT(_IsNormalized());
    return (right - left) * (top - bottom);
}

inline CPointF64 CRectFloat64::GetCenter() const
{
    ASSERT(_IsNormalized()); // rect is not normalized
    return CPointF64(left + (right - left) / 2.0, bottom + (top - bottom) / 2.0);
}

inline FLOAT64 CRectFloat64::GetWidth() const
{
    ASSERT(left <= right);
    return (right - left);
}

inline FLOAT64 CRectFloat64::GetHeight() const
{
    ASSERT(bottom <= top);
    return (top - bottom);
}

// overload operators
inline const CRectFloat64& CRectFloat64::operator=(const CRectFloat64& another)
{
    if ( this != &another )
    {
        left = another.left;
        top = another.top;
        right = another.right;
        bottom = another.bottom;
    }

    return *this;
}

inline bool CRectFloat64::operator==(const CRectFloat64& another)
{
    if ( 
        fabs(left - another.left)  < DBL_EPSILON &&
        fabs(top - another.top)  < DBL_EPSILON &&
        fabs(right - another.right)  < DBL_EPSILON &&
        fabs(bottom - another.bottom)  < DBL_EPSILON
       )
    {
        return true;
    }

    return false;
}

// helpers
inline bool CRectFloat64::_IsNormalized() const
{
    return (left <= right) && (bottom <= top);
}

inline void CRectFloat64::_Swap(FLOAT64& dX, FLOAT64& dY)
{
    FLOAT64 tmp = dX;
    dX = dY;
    dY = tmp;
}

#endif // __CTYPES_INL_
