/////////////////////////////////////////////////////////////////////////////////////////
// geometry.cpp
//
// geometrical helpers - intersections, shape orientations etc.
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "geometry.h"
#include "prjhelp.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// geometrical helpers
//

CRect GetBoundBox(const CPoint& pnt1, const CPoint& pnt2, const CPoint& pnt3, 
                  const CPoint& pnt4)
{
    LONG nLeft = min( min(pnt1.x, pnt2.x), min(pnt3.x, pnt4.x) );
    LONG nRight = max( max(pnt1.x, pnt2.x), max(pnt3.x, pnt4.x) );

    LONG nTop = min( min(pnt1.y, pnt2.y), min(pnt3.y, pnt4.y) );
    LONG nBottom = max( max(pnt1.y, pnt2.y), max(pnt3.y, pnt4.y) );

    ASSERT(nLeft <= nRight); // coordinates were found incorrectly
    ASSERT(nTop <= nBottom); // coordinates were found incorrectly

    CRect rcBoundBox(nLeft, nTop, nRight, nBottom);
    return rcBoundBox;
}

CMapRect GetBoundBox(const CMapPoint& pnt1, const CMapPoint& pnt2, const CMapPoint& pnt3,
                     const CMapPoint& pnt4)
{
    FLOAT64 nLeft = min( min(pnt1.GetX(), pnt2.GetX()), min(pnt3.GetX(), pnt4.GetX()) );
    FLOAT64 nRight = max( max(pnt1.GetX(), pnt2.GetX()), max(pnt3.GetX(), pnt4.GetX()) );

    FLOAT64 nTop = max( max(pnt1.GetY(), pnt2.GetY()), max(pnt3.GetY(), pnt4.GetY()) );
    FLOAT64 nBottom = min( min(pnt1.GetY(), pnt2.GetY()), min(pnt3.GetY(), pnt4.GetY()) );

    ASSERT(nLeft <= nRight); // coordinates were found incorrectly
    ASSERT(nBottom <= nTop); // coordinates were found incorrectly

    CMapRect rcBoundBox(nLeft, nTop, nRight, nBottom);
    return rcBoundBox;
}


// helpers fot normalization
CMapRect GetNormalizedRect(const CMapPoint& pnt1, const CMapPoint& pnt2)
{
    ASSERT(pnt1.IsEmpty() == false);
    ASSERT(pnt2.IsEmpty() == false);

    FLOAT64 nLeft = min(pnt1.GetX(), pnt2.GetX());
    FLOAT64 nRight = max(pnt1.GetX(), pnt2.GetX());

    FLOAT64 nTop = max(pnt1.GetY(), pnt2.GetY());
    FLOAT64 nBottom = min(pnt1.GetY(), pnt2.GetY());

    CMapRect rcRes(nLeft, nTop, nRight, nBottom);
    return rcRes;
}

// intersection
bool IsPointInPoly(const CPointF64& point, const CPointF64* pPoly,
                   UINT32 nPolyPoints)
{
    ASSERT(nPolyPoints >= 3); // at least a polygon has 3 points
    ASSERT_ARRAY_ADDRESS(pPoly, CPointF64, nPolyPoints);

    ASSERT(pPoly[0].x == pPoly[nPolyPoints - 1].x && pPoly[0].y == pPoly[nPolyPoints - 1].y);
        // polygon is not valid, the first point is not equal to the last

    if ( nPolyPoints < 3 )
        return false; // we don't process degenerate polygons

    const CPointF64 rayP1(point.x, point.y); // start edge of the ray
    const CPointF64 rayP2(FLOAT64_MAX, point.y); // end edge of the ray

    UINT32 nIntersects = 0; // number of intersections between the ray and given poly

    // through polygon's points
    for ( UINT32 nPP = 0; nPP < nPolyPoints - 1; nPP++ )
    {
        // WARNING: we can affort to assign const pointer to reference, because we guarantee
        // nobody change the object (all functions below have to get const reference only)
        // Just to avoid copying of the data
        CPointF64& pp1 = (CPointF64&)pPoly[nPP]; // start edge poly's point
        CPointF64& pp2 = (CPointF64&)pPoly[nPP + 1]; // end edge poly's point

        if ( IsIntersectedLines(rayP1, rayP2, pp1, pp2) )
             nIntersects++; // the ray intersects the poly
    }

    return nIntersects & (UINT32)1; // point lays inside of the polygon if ray intersects 
        // the poly odd number times
}

bool IsPolyIntersectedByLine(const CPointF64* pLine, UINT32 nLinePoints, 
                             const CPointF64* pPoly, UINT32 nPolyPoints)
{
    ASSERT(nLinePoints >= 2); // at least a polyline has 2 points
    ASSERT(nPolyPoints >= 3); // at least a polygon has 3 points
    ASSERT_ARRAY_ADDRESS(pLine, CPointF64, nLinePoints);
    ASSERT_ARRAY_ADDRESS(pPoly, CPointF64, nPolyPoints);

    ASSERT(pPoly[0].x == pPoly[nPolyPoints - 1].x && pPoly[0].y == pPoly[nPolyPoints - 1].y);
        // polygon is not valid, the first point is not equal to the last

    if ( nLinePoints < 2 )
        return false; // we don't process degenerate polyline

    if ( nPolyPoints < 3 )
        return false; // we don't process degenerate polygons

    // through line's points
    for ( UINT32 nLP = 0; nLP < nLinePoints - 1; nLP++ )
    {
        // WARNING: we can affort to assign const pointer to reference, because we guarantee
        // nobody change the object (all functions below have to get const reference only).
        // Just to avoid copying of the data
        CPointF64& lp1 = (CPointF64&)pLine[nLP]; // start edge line's point
        CPointF64& lp2 = (CPointF64&)pLine[nLP + 1]; // end edge line's point
        
        // through polygon's points
        for ( UINT32 nPP = 0; nPP < nPolyPoints - 1; nPP++ )
        {
            // WARNING: nobody must change following points
            CPointF64& pp1 = (CPointF64&)pPoly[nPP]; // start edge poly's point
            CPointF64& pp2 = (CPointF64&)pPoly[nPP + 1]; // end edge poly's point

            if ( IsIntersectedLines(lp1, lp2, pp1, pp2) )
                return true; // line intersects the poly
        }
    }

    // none of the line's segments intersects given polygon. Let's check may be the line lays
    // inside of the polygon. If the first line's point is inside then other segments are inside
    // too

    if ( IsPointInPoly(pLine[0], pPoly, nPolyPoints) )
        return true; // all line's segments inside of the polygon

    return false;
}

NOTW CPointF64 GetProportionalPoint(const CRectF64& rect1, const CPointF64& point1,
                                    const CRectF64& rect2)
{
    ASSERT(!rect1.IsEmpty());
    ASSERT(!rect2.IsEmpty());

    CRectF64 rc1 = rect1;
    rc1.Normalize();

    CRectF64 rc2 = rect2;
    rc2.Normalize();

    ASSERT(rc1.right >= rc1.left); // rect is not normilazed
    ASSERT(rc2.right >= rc2.left); // rect is not normilazed

    FLOAT64 dX = (rc2.right - rc2.left) / (rc1.right - rc1.left) * (point1.x - rc1.left) + 
                  rc2.left;

    ASSERT(rc1.top >= rc1.bottom); // rect is not normilazed
    ASSERT(rc2.top >= rc2.bottom); // rect is not normilazed

    FLOAT64 dY = (rc2.top - rc2.bottom) / (rc1.top - rc1.bottom) * (point1.y - rc1.bottom) + 
                  rc2.bottom;

    return CPointF64(dX, dY);
}
