/////////////////////////////////////////////////////////////////////////////////////////
// prjref.h
//
// geographic projection reference systems
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __PRJREF_H_
#define __PRJREF_H_

//
// NSphRef constants
//

namespace NSphRef
{
    const UINT32 eNullSph = 0; // null spheroid
    // add here all spheroid you need
} // namespace NSphRef

//
// CSphereParams class
//

class CSphereParams
{
public:
    FLOAT64 m_nRadius; // meters
    LPCTSTR m_lpcszName; // name of spheroid
    // add here all parameters you need
};

//
// NEllRef constants
//

namespace NEllRef
{
    const UINT32 eSK_42 = 0; // SK-42 ellipsoid
    const UINT32 eWGS_84 = 1; // WGS-1984 ellipsoid
    const UINT32 eGRS_80 = 2; // GRS-1980 ellipsoid
    // add here all ellipsoid you need
} // namespace NEllRef

//
// CEllParams class
//

class CEllParams
{
public:
    FLOAT64 m_nEqRadius; // equatorial radius in meters
    FLOAT64 m_nSqEs; // square of eccentricity
    LPCTSTR m_lpcszName; // name of ellipsoid
};

//
// GetSphereParams function
//

NOTW bool GetSphereParams(UINT32 nRefSys, CSphereParams* pParams); // false if nRefSys is
   // not supported. nRefSys is a constant from NSphRef.

//
// GetEllParams function
//

NOTW bool GetRefSys(LPCTSTR lpcszRefName, UINT32* pnRefSys); // false if there is not RefSys 
    // with such name. nRefSys is a constant from NEllRef
NOTW bool GetEllParams(UINT32 nRefSys, CEllParams* pParams); // false if nRefSys is not 
    // supported. nRefSys is a constant from NEllRef.


#endif // __PRJREF_H_
