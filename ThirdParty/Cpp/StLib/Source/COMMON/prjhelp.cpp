/////////////////////////////////////////////////////////////////////////////////////////
// prjhelp.cpp
//
// projection helpers
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "prjhelp.h"
#include "prji.h"
#include "geometry.h"

// system
#include <math.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

// static const
const FLOAT64 gs_fPI = 3.141592653589793;

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// helpers
//

// converts from latitude/longitude to 3D coordinates
static void _Convert(FLOAT64 fLong, FLOAT64 fLat, FLOAT64 fRadius, FLOAT64* pfX, 
                     FLOAT64* pfY, FLOAT64* pfZ)
{
    ASSERT_ADDRESS(pfX, FLOAT32);
    ASSERT_ADDRESS(pfY, FLOAT32);
    ASSERT_ADDRESS(pfZ, FLOAT32);

    FLOAT64 fDegreeLat = fLat * gs_fPI / 180;
    FLOAT64 fDegreeLong = fLong * gs_fPI / 180;

    *pfX = fRadius * cos(fDegreeLat) * cos(fDegreeLong);
    *pfY = fRadius * cos(fDegreeLat) * sin(fDegreeLong);
    *pfZ = fRadius * sin(fDegreeLat);
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// projection helpers
//

bool InDegrees(const CMapPoint& point)
{
    ASSERT(point.IsEmpty() == false);

    FLOAT64 x = point.GetX();
    FLOAT64 y = point.GetY();

    return (x >= -180.0 && x <= 180.0) && (y >= -90.0 && y <= 90.0);
}

FLOAT64 GetDistance(const CSphereParams& params, const CMapPoint& pnt1, 
                    const CMapPoint& pnt2)
{
    ASSERT(InDegrees(pnt1));
    ASSERT(InDegrees(pnt2));

    // converts coordinates
    FLOAT64 fX1, fY1, fZ1;
    _Convert(pnt1.GetX(), pnt1.GetY(), params.m_nRadius, &fX1, &fY1, &fZ1);

    ASSERT(fX1 != 0.0 || fY1 != 0.0 || fZ1 != 0.0); // incorrect 3-D coordinates, seems
        // the input points are incorrect. WARNING: very weak condition because we cannot
        // compare two float numbers directly (take into account float inaccuracy). TODO
        // need to create a float helper to compare two float values

    FLOAT64 fX2, fY2, fZ2;
    _Convert(pnt2.GetX(), pnt2.GetY(), params.m_nRadius, &fX2, &fY2, &fZ2);
    ASSERT(fX2 != 0.0 || fY2 != 0.0 || fZ2 != 0.0); // see comments above

    // calculate direct distance between two given points
    FLOAT64 fDist = sqrt(pow(fX1 - fX2, 2) + pow(fY1 - fY2, 2) + pow(fZ1 - fZ2, 2));

    // calcuate distance from each given points to world origin
    FLOAT64 fDist1 = sqrt(fX1 * fX1 + fY1 * fY1 + fZ1 * fZ1); // point
    FLOAT64 fDist2 = sqrt(fX2 * fX2 + fY2 * fY2 + fZ2 * fZ2);

    ASSERT(fDist1 != 0.0); // fDist1 or fDist2 is 0 only in case of invalid input params
    ASSERT(fDist2 != 0.0);

    // calcuate an angel between two points and world origin by using theorem of cosines
    FLOAT64 fCosA = (pow(fDist1, 2) + pow(fDist2, 2) - pow(fDist, 2)) / (2 * fDist1 * fDist2);
    ASSERT(fCosA >= -1.0 && fCosA <= 1); // arccosine was calculated incorrectly

    FLOAT64 fAlpha = acos(fCosA); // angel in radians
    FLOAT64 fResDist = fabs(fAlpha * params.m_nRadius); // spheroid distance
    return fResDist;
}

// Convert from radians to degrees and back
#define RAD2DEG(r) ((r)*57.2957795131)
#define DEG2RAD(d) ((d)/57.2957795131)

FLOAT64 GetDistance(const CEllParams& params, const CMapPoint& pnt1, const CMapPoint& pnt2)
{
    ASSERT(InDegrees(pnt1)); // given point is not in degree
    ASSERT(InDegrees(pnt2)); // given point is not in degree

    // H. Andoyer: [Annuaire du Bureau des Longitudes, 1950, Paris, p. 145] 
    FLOAT64 x1 = pnt1.GetX();
    FLOAT64 y1 = pnt1.GetY();

    FLOAT64 x2 = pnt2.GetX();
    FLOAT64 y2 = pnt2.GetY();

    if (x1 == x2 && y1 == y2)
        return 0;

    FLOAT64 a = params.m_nEqRadius;
    FLOAT64 f = params.m_nSqEs;

    FLOAT64 F = (DEG2RAD(y1) + DEG2RAD(y2)) / 2.0;
    FLOAT64 G = (DEG2RAD(y1) - DEG2RAD(y2)) / 2.0;
    FLOAT64 l = (DEG2RAD(x1) - DEG2RAD(x2)) / 2.0;

    FLOAT64 sF2 = pow(sin(F),2);
    FLOAT64 cF2 = pow(cos(F),2);
    FLOAT64 sG2 = pow(sin(G),2);
    FLOAT64 cG2 = pow(cos(G),2);
    FLOAT64 sL2 = pow(sin(l),2);
    FLOAT64 cL2 = pow(cos(l),2);

    FLOAT64 S = sG2 * cL2 + cF2 * sL2;
    FLOAT64 C = cG2 * cL2 + sF2 * sL2;

    FLOAT64 omega = atan(sqrt(S/C));
    FLOAT64 rho = sqrt(S * C) / omega;

    FLOAT64 D = 2 * a * omega;

    FLOAT64 H1 = (3 * rho - 1) / (2 * C);
    FLOAT64 H2 = (3 * rho + 1) / (2 * S);

    FLOAT64 m = D * (1 + f * (H1 * sF2 * cG2 - H2 * cF2 * sG2));
    return m;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// helpers for projection map types
//

bool Project(const CP<CProjectionI>& cpPrj, const CMapPoint& point, CMapPoint* pRes)
{
    ASSERT_CP(cpPrj);
    ASSERT(point.IsEmpty() == false);
    ASSERT_ADDRESS(pRes, CMapPoint);

    if ( !cpPrj->Project(point, pRes) )
        return false; // we can't project the point

    return true;
}

bool Project(const CP<CProjectionI>& cpPrj, const CMapLine& line, CMapLine* pRes)
{
    ASSERT_CP(cpPrj);
    ASSERT(line.IsEmpty() == false);
    ASSERT_ADDRESS(pRes, CMapLine);

    CMapPoint pntUnprjStart = line.GetStart();
    CMapPoint pntUnprjEnd = line.GetEnd();

    CMapPoint pntPrjStart;
    if ( !cpPrj->Project(pntUnprjStart, &pntPrjStart) )
        return false; // we can't project the start point

    CMapPoint pntPrjEnd;
    if ( !cpPrj->Project(pntUnprjEnd, &pntPrjEnd) )
        return false; // we can't project the end point

    pRes->Set(pntPrjStart, pntPrjEnd);
    return true;
}

bool Project(const CP<CProjectionI>& cpPrj, const CMapRect& rect, CMapRect* pRes)
{
    ASSERT_CP(cpPrj);
    ASSERT(rect.IsEmpty() == false);
    ASSERT_ADDRESS(pRes, CMapRect);

    CMapPoint pntUnprjTopLeft = rect.GetLeftTop();
    CMapPoint pntUnprjRightBottom = rect.GetRightBottom();

    CMapPoint pntPrjTopLeft;
    if ( !cpPrj->Project(pntUnprjTopLeft, &pntPrjTopLeft) )
        return false; // we can't project the top left point

    CMapPoint pntPrjRightBottom;
    if ( !cpPrj->Project(pntUnprjRightBottom, &pntPrjRightBottom) )
        return false; // we can't project the right bottom point

    *pRes = GetNormalizedRect(pntPrjTopLeft, pntPrjRightBottom);
    return true;
}

bool Project(const CP<CProjectionI>& cpPrj, const CMapCircle& circle, CMapCircle* pRes)
{
    ASSERT_CP(cpPrj);
    ASSERT(circle.IsEmpty() == false);
    ASSERT_ADDRESS(pRes, CMapCircle);

    CMapRect rcUnprj = circle.GetBound();
    ASSERT(rcUnprj.IsEmpty() == false); // circle bound must not be empty

    CMapRect rcPrj;
    if ( !Project(cpPrj, rcUnprj, &rcPrj) )
        return false; // we can't project the top left point

    // fill the bound
    pRes->Set(rcPrj);
    return true;
}

bool Project(const CP<CProjectionI>& cpPrj, const CMapRing& ring, CMapRing* pRes)
{
    ASSERT_CP(cpPrj);
    ASSERT(ring.IsEmpty() == false);
    ASSERT_ADDRESS(pRes, CMapRing);

    CMapCircle innerUnprj = ring.GetInner();
    CMapCircle outerUnprj = ring.GetOuter();

    CMapCircle innerPrj;
    if ( !Project(cpPrj, innerUnprj, &innerPrj) )
        return false; // we can't project the inner circle

    CMapCircle outerPrj;
    if ( !Project(cpPrj, outerUnprj, &outerPrj) )
        return false; // we can't project the outer circle

    pRes->Set(innerPrj, outerPrj);
    return true;
}

bool Project(const CP<CProjectionI>& cpPrj, const CMapPie& pie, CMapPie* pRes)
{
    ASSERT_CP(cpPrj);
    ASSERT(pie.IsEmpty() == false);
    ASSERT_ADDRESS(pRes, CMapPie);

    CMapCircle innerUnprj = pie.GetInner();
    CMapCircle outerUnprj = pie.GetOuter();

    CMapCircle innerPrj;
    if ( !Project(cpPrj, innerUnprj, &innerPrj) )
        return false; // we can't project the inner circle

    CMapCircle outerPrj;
    if ( !Project(cpPrj, outerUnprj, &outerPrj) )
        return false; // we can't project the outer circle

    pRes->Set(innerPrj, outerPrj, pie.GetStartAngle(), pie.GetStopAngle());
    return true;
}

// helpers for unprojection map types
bool Unproject(const CP<CProjectionI>& cpPrj, const CMapPoint& point, CMapPoint* pRes)
{
    ASSERT_CP(cpPrj);
    ASSERT(point.IsEmpty() == false);
    ASSERT_ADDRESS(pRes, CMapRect);

    if ( !cpPrj->UnProject(point, pRes) )
        return false; // we can't unproject the point

    return true;
}

bool Unproject(const CP<CProjectionI>& cpPrj, const CMapRect& rect, CMapRect* pRes)
{
    ASSERT_CP(cpPrj);
    ASSERT(rect.IsEmpty() == false);
    ASSERT_ADDRESS(pRes, CMapRect);

    CMapPoint pntPrjTopLeft = rect.GetLeftTop();
    CMapPoint pntPrjRightBottom = rect.GetRightBottom();

    CMapPoint pntUnPrjTopLeft;
    if ( !cpPrj->UnProject(pntPrjTopLeft, &pntUnPrjTopLeft) )
        return false; // we can't unproject the top left point

    CMapPoint pntUnPrjRightBottom;
    if ( !cpPrj->UnProject(pntPrjRightBottom, &pntUnPrjRightBottom) )
        return false; // we can't unproject the right bottom point

    *pRes = GetNormalizedRect(pntUnPrjTopLeft, pntUnPrjRightBottom);
    return true;
}
