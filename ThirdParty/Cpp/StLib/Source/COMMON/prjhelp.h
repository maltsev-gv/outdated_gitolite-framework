/////////////////////////////////////////////////////////////////////////////////////////
// prjhelp.h
//
// projection helpers
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __PRJHELP_H_
#define __PRJHELP_H_

#include "prjref.h"

// forward declaration
class CProjectionI;

//
// projection helpers
//

NOTW bool InDegrees(const CMapPoint& point); // checkes if point is in standard degrees:
    // -180 <= x <= 180 && -90 <= y && <= 90

NOTW FLOAT64 GetDistance(const CSphereParams& params, const CMapPoint& pnt1, const CMapPoint& pnt2);
    // returns distance between two geographicals points by given spheroid. Result is in
    // the same units as radiuos of earth in params. Asserts if some of the input points
    // are invalid, in this case the result of the function is unexpected

NOTW FLOAT64 GetDistance(const CEllParams& params, const CMapPoint& pnt1, const CMapPoint& pnt2);
    // returns distance between two geographicals points by given ellipsosid based on algorithm
    // H. Andoyer: [Annuaire du Bureau des Longitudes, 1950, Paris, p. 145]. Result is in
    // the same units as radiuos of earth in params

// helpers for projection map types
NOTW bool Project(const CP<CProjectionI>& cpPrj, const CMapPoint& point, CMapPoint* pRes);
NOTW bool Project(const CP<CProjectionI>& cpPrj, const CMapLine& line, CMapLine* pRes);
NOTW bool Project(const CP<CProjectionI>& cpPrj, const CMapRect& rect, CMapRect* pRes);
NOTW bool Project(const CP<CProjectionI>& cpPrj, const CMapCircle& circle, CMapCircle* pRes);
NOTW bool Project(const CP<CProjectionI>& cpPrj, const CMapRing& ring, CMapRing* pRes);
NOTW bool Project(const CP<CProjectionI>& cpPrj, const CMapPie& pie, CMapPie* pRes);
    // returns false if some error occurs. Asserts if input map type is empty

// helpers for unprojection map types
NOTW bool Unproject(const CP<CProjectionI>& cpPrj, const CMapPoint& point, CMapPoint* pRes);
NOTW bool Unproject(const CP<CProjectionI>& cpPrj, const CMapRect& rect, CMapRect* pRes);

#endif // __PRJHELP_H_
