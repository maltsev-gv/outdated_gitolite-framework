/////////////////////////////////////////////////////////////////////////////////////////////
// maptypes.inl
//
// defines serialization helpers for map types
/////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __MAPTYPES_INL_
#define __MAPTYPES_INL_

#include "arci.h"

// complex types serialization. We must not use standard operators of serialization

// MapPoint serialization
template<>
inline CLoadArchiveI& operator>> (CLoadArchiveI& ar, CMapPoint& point) // exception
{
    point.Load(ar); // exception
    return ar;
}

template<>
inline CSaveArchiveI& operator<< (CSaveArchiveI& ar, const CMapPoint& point) // exception
{
    point.Save(ar); // exception
    return ar;
}

// complex types serialization. MapLine serialization
template<>
inline CLoadArchiveI& operator>> (CLoadArchiveI& ar, CMapLine& line) // exception
{
    line.Load(ar); // exception
    return ar;
}

template<>
inline CSaveArchiveI& operator<< (CSaveArchiveI& ar, const CMapLine& line) // exception
{
    line.Save(ar); // exception
    return ar;
}

// complex types serialization. MapRect serialization
template<>
inline CLoadArchiveI& operator>> (CLoadArchiveI& ar, CMapRect& rect) // exception
{
    rect.Load(ar); // exception
    return ar;
}

template<>
inline CSaveArchiveI& operator<< (CSaveArchiveI& ar, const CMapRect& rect) // exception
{
    rect.Save(ar); // exception
    return ar;
}

// MapCircle serialization
template<>
inline CLoadArchiveI& operator>> (CLoadArchiveI& ar, CMapCircle& circle) // exception
{
    circle.Load(ar); // exception
    return ar;
}

template<>
inline CSaveArchiveI& operator<< (CSaveArchiveI& ar, const CMapCircle& circle) // exception
{
    circle.Save(ar); // exception
    return ar;
}

// MapRing serialization
template<>
inline CLoadArchiveI& operator>> (CLoadArchiveI& ar, CMapRing& ring) // exception
{
    ring.Load(ar); // exception
    return ar;
}

template<>
inline CSaveArchiveI& operator<< (CSaveArchiveI& ar, const CMapRing& ring) // exception
{
    ring.Save(ar); // exception
    return ar;
}

// MapPie serialization
template<>
inline CLoadArchiveI& operator>> (CLoadArchiveI& ar, CMapPie& pie) // exception
{
    pie.Load(ar); // exception
    return ar;
}

template<>
inline CSaveArchiveI& operator<< (CSaveArchiveI& ar, const CMapPie& pie) // exception
{
    pie.Save(ar); // exception
    return ar;
}

// TODO: implement serialization for other map types

#endif // __MAPTYPES_INL_
