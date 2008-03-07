/////////////////////////////////////////////////////////////////////////////////////////
// geometry.h
//
// geometrical helpers - intersections, shape orientations etc.
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __GEOMETRY_H_
#define __GEOMETRY_H_

// returns true if rectangles are intersected. WARNING: rectangles must be normalized!
inline NOTW bool IsIntersectedRects(const CRect& rect1, const CRect& rect2)
{
    ASSERT(rect1.left <= rect1.right); // rect1 must be normalized
    ASSERT(rect1.top <= rect1.bottom); // rect1 must be normalized
    ASSERT(rect2.left <= rect2.right); // rect2 must be normalized
    ASSERT(rect2.top <= rect2.bottom); // rect2 must be normalized

    if ( rect1.right < rect2.left )
        return false;

    else if ( rect1.bottom < rect2.top )
        return false;

    else if ( rect2.right < rect1.left )
        return false;

    else if ( rect2.bottom < rect1.top )
        return false;

    return true;
}

// returns null rect if given rects are not intersected
inline NOTW CRect GetIntersection(const CRect& rect1, const CRect& rect2)
{
    ASSERT(rect1.left <= rect1.right); // rect1 must be normalized
    ASSERT(rect1.top <= rect1.bottom); // rect1 must be normalized
    ASSERT(rect2.left <= rect2.right); // rect2 must be normalized
    ASSERT(rect2.top <= rect2.bottom); // rect2 must be normalized

    CRect rcRes;
    rcRes.left = max(rect1.left, rect2.left);
    rcRes.top = max(rect1.top, rect2.top);

    rcRes.right = min(rect1.right, rect2.right);
    rcRes.bottom = min(rect1.bottom, rect2.bottom);

    if ( rcRes.left > rcRes.right || rcRes.top > rcRes.bottom )
        rcRes.SetRectEmpty(); // rects are not intersected

    return rcRes;
}

inline NOTW bool PointInRect(const CPoint& point, const CRect& rect)
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT(rect.left <= rect.right); // rect must be normalized
    ASSERT(rect.top <= rect.bottom); // rect must be normalized

    return (point.x >= rect.left && point.x <= rect.right) &&
           (point.y >= rect.top && point.y <= rect.bottom);
}

// bound box calculation. TODO: must be removed later
NOTW CRect GetBoundBox(const CPoint& pnt1, const CPoint& pnt2, const CPoint& pnt3, 
                       const CPoint& pnt4);

NOTW CMapRect GetBoundBox(const CMapPoint& pnt1, const CMapPoint& pnt2, 
                          const CMapPoint& pnt3, const CMapPoint& pnt4);
    // return resulted, normalized bound box of given

// helpers fot normalization
NOTW CMapRect GetNormalizedRect(const CMapPoint& pnt1, const CMapPoint& pnt2);
    // returns normalized map rectangle: top bound is greater than bottom and right bound 
    // is greater than left. Asserts if given points are empty

// clockwise helper. Returns true if orientation of given points (pt1-> pt2-> pt3) is 
// clockwise, and false if anti-clockwise
inline NOTW bool IsClockwise(const CPointF64& pt1, const CPointF64& pt2,
                             const CPointF64& pt3)
{
    FLOAT64 val1 = (pt2.x - pt1.x) * (pt3.y - pt2.y); // WARNING: ignore overflow
    FLOAT64 val2 = (pt3.x - pt2.x) * (pt2.y - pt1.y); // WARNING: ignore overflow

    return val1 <= val2;
}

// intersection. Returns true if lines (pt1, pt2) and (pt3, pt4) are intersected
inline NOTW bool IsIntersectedLines(const CPointF64& pt1,const CPointF64& pt2, 
                                    const CPointF64& pt3,const CPointF64& pt4)
{
    return ( IsClockwise(pt1, pt2, pt4) != IsClockwise(pt1, pt2, pt3) ) && 
           ( IsClockwise(pt3, pt4, pt1) != IsClockwise(pt3, pt4, pt2) );
}

NOTW bool IsPointInPoly(const CPointF64& point, const CPointF64* pPoly,
                        UINT32 nPolyPoints);
    // returns true if point lays inside of given poly, false otherwise. Given polygon must 
    // be valid - the first point is equal to the last, asserts if it is not so

NOTW bool IsPolyIntersectedByLine(const CPointF64* pLine, UINT32 nLinePoints, 
                                  const CPointF64* pPoly, UINT32 nPolyPoints);
    // returns true if given polylin intersects polygon, false otherwise. WARNING: null 
    // polylines and polygons are not supported, asserts and returns false in this case. 
    // Polygon must be valid - the first point is equal to the last, asserts if is not so

NOTW CPointF64 GetProportionalPoint(const CRectF64& rect1, const CPointF64& point1,
                                    const CRectF64& rect2);
    // returns the point having the same relation to the sides of rect2 as point1 has the
    // relation to the sides of rect1

// Add here all geometrical functions you need

#endif // __GEOMETRY_H_
