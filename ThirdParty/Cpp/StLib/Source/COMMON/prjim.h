/////////////////////////////////////////////////////////////////////////////////////////
// prjim.h
//
// projection system interface implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __PRJIM_H_
#define __PRJIM_H_

#include "prji.h"
#include "prjref.h"
#include "prjzones.h"

//
// CUtmProjection class
//

class CUtmProjection: public CProjectionI, public CAutoDelImpl<CUtmProjection>
{
public:
    // constructor/destructor
    NOTW CUtmProjection(NUtmZones::Enum zone, UINT32 nRefSys = NEllRef::eWGS_84);
    NOTW ~CUtmProjection();

    // CProjectionI interface. WARNING: following functions work correctly only inside 
    // current utm zone. Projecting functions return coordinates according to central 
    // meridian of initial zone. X coordinate may be greater than real utm value if 
    // geographical coordinates are not fitted in our utm zone
    virtual NOTW bool Project(const CMapPoint& pntFrom, CMapPoint* pTo) const;
    virtual NOTW bool UnProject(const CMapPoint& pntFrom, CMapPoint* pTo) const;

    // distance function. Returns distance between two points in meters
    virtual NOTW bool Distance(const CMapPoint& pntFrom, const CMapPoint& pntTo, 
            FLOAT64* pfDist) const;

    virtual NOTW bool GetBoundBox(CRect* prcBounds) const;
        // restricted area is not supported by following projection. Returns always false

private:
    // helper function
    NOTW void _CalcConstants(); // calculates initial consts for projection

    NOTW bool _GetDist(FLOAT64 phi, FLOAT64 sphi, FLOAT64 cphi, FLOAT64* pDist) const;
    NOTW bool _GetInvDist(FLOAT64 arg, FLOAT64 es, FLOAT64* pDist) const;
        // meridinal distance for ellipsoid and inverse 8th degree - accurate to < 1e-5 meters
        // when used in conjunction with typical major axis values. Inverse determines phi to 
        // 1e-10 radians, about 1e-6 seconds.

private:
    UINT32 m_nZone; // utm zone
    EUtmZoneArea m_nZoneArea;

    FLOAT32 m_nCentralM; // central meridian

    FLOAT64 m_en[5];
    CEllParams m_params; // params of projecting ellipsoid
};

#endif // __PRJIM_H_
