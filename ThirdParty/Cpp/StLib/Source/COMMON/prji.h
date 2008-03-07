/////////////////////////////////////////////////////////////////////////////////////////
// prji.h
//
// projection system interface
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __PRJI_H_
#define __PRJI_H_

// stlib
#include "myunkim.h"

//
// CProjectionI class
//

class CProjectionI
{
public:
    // unknown type ID
    DECLARE_UNK_TYPE_ID(CProjectionI);

    // projecting functions
    virtual NOTW bool Project(const CMapPoint& pntFrom, CMapPoint* pTo) const = 0;
    virtual NOTW bool UnProject(const CMapPoint& pntFrom, CMapPoint* pTo) const = 0;

    // distance function
    virtual NOTW bool Distance(const CMapPoint& pntFrom, const CMapPoint& pntTo, 
            FLOAT64* pfDist) const = 0;
        // gets nodes in projected coordinates and puts the distance in projected units

    // TODO: must return float rect
    virtual NOTW bool GetBoundBox(CRect* prcBounds) const = 0;
        // Retrieves bound of restricted area. Bound are returned in projected coordinates
        // Returns false if there is not restricted area
};

#endif // __PRJI_H_
