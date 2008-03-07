/////////////////////////////////////////////////////////////////////////////////////////
// prjim.cpp
//
// projection system interface implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "prjim.h"
#include "prjhelp.h"

#include <math.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

// consts
static const FLOAT64 s_nPI = 3.141592653589793;
static const FLOAT64 LIMT_EPSILON = 1e-10;

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CUtmProjection class
//

// static consts
static const FLOAT64 FC1 = 1.0;
static const FLOAT64 FC2 = 0.5;
static const FLOAT64 FC3 = 0.16666666666666666666;
static const FLOAT64 FC4 = 0.08333333333333333333;
static const FLOAT64 FC5 = 0.05;
static const FLOAT64 FC6 = 0.03333333333333333333;
static const FLOAT64 FC7 = 0.02380952380952380952;
static const FLOAT64 FC8 = 0.01785714285714285714;

static const FLOAT64 C00 = 1.0;
static const FLOAT64 C02 = 0.25;
static const FLOAT64 C04 = 0.046875;
static const FLOAT64 C06 = 0.01953125;
static const FLOAT64 C08 = 0.01068115234375;
static const FLOAT64 C22 = 0.75;
static const FLOAT64 C44 = 0.46875;
static const FLOAT64 C46 = 0.01302083333333333333;
static const FLOAT64 C48 = 0.00712076822916666666;
static const FLOAT64 C66 = 0.36458333333333333333;
static const FLOAT64 C68 = 0.00569661458333333333;
static const FLOAT64 C88 = 0.3076171875;

// constructor/destructor
#pragma warning(disable : 4355)
CUtmProjection::CUtmProjection(NUtmZones::Enum zone, UINT32 nRefSys/* = NEllRef::eWGS_84*/) :
    CAutoDelImpl<CUtmProjection>(this)
{
    UtmZone2UINT(zone, &m_nZone, &m_nZoneArea);
    m_nCentralM = (FLOAT32)((INT32)m_nZone - 31) * 6 + 3; // find central meridian

    VERIFY(GetEllParams(nRefSys, &m_params)); // wrong ref system must be found outside
    _CalcConstants();
}
#pragma warning(default : 4355)

CUtmProjection::~CUtmProjection()
{
}

bool CUtmProjection::Project(const CMapPoint& pntFrom, CMapPoint* pTo) const
{
    ASSERT(InDegrees(pntFrom)); // coordinates of point must be in degrees
    ASSERT_ADDRESS(pTo, CMapPoint);

    FLOAT64 nLong = pntFrom.GetX();
    FLOAT64 nLat = pntFrom.GetY();

/*    if ( nLat < 0.0 && m_nZoneArea == eNorth )
        return false; // it's South latitide but our zone is north

    if ( nLat >= 0.0 && m_nZoneArea == eSouth )
        return false; // it's North latitide but our zone is south

    INT32 nZone = nLong / 6;
    nZone += 31; // make zone positive. UTM projection specific

    if ( nLong < 0.0 )
    {
        nZone --; // zone numbers are from 0 till 30 for west longitude therefore we have 
                  // to subtract from zone if longitude is negative
    }

    if ( nZone != m_nZone )
        return false; // it's not our zone
*/
    FLOAT64 nDLong = nLong - m_nCentralM; // deflection from central meridian

    // conversion from degree to radian
    nDLong = nDLong * s_nPI / 180;
    FLOAT64 nDLat = nLat * s_nPI / 180;

    FLOAT64 nSinPHI = sin(nDLat); 
    FLOAT64 nCosPHI = cos(nDLat);

    FLOAT64 nTanPHI;
    if ( fabs(nCosPHI) > LIMT_EPSILON )
        nTanPHI = nSinPHI / nCosPHI;
    
    else
        nTanPHI = 0.0; // on south/north pole

    FLOAT64 nTanPHI2 = nTanPHI * nTanPHI;

    FLOAT64 al = nCosPHI * nDLong;
    FLOAT64 als = al * al;
    al /= sqrt(1.0 - m_params.m_nSqEs * nSinPHI * nSinPHI);

    FLOAT64 n2Es = m_params.m_nSqEs / (1. - m_params.m_nSqEs); // the second eccentricity
    FLOAT64 n = n2Es * nCosPHI * nCosPHI;

    FLOAT64 nX = al * (
        FC1 + 
        FC3 * als * (1.0 - nTanPHI2 + n +
        FC5 * als * (5.0 + nTanPHI2 * (nTanPHI2 - 18.0) + n * (14.0 - 58.0 * nTanPHI2) + 
        FC7 * als * (61.0 + nTanPHI2 * ( nTanPHI2 * (179.0 - nTanPHI2) - 479.0 ) ))));

    FLOAT64 nDist;
    bool bDist = _GetDist(nDLat, nSinPHI, nCosPHI, &nDist);

    if ( !bDist )
    {
        ASSERT(false); // never tested
        return false;
    }

    FLOAT64 nY = nDist + nSinPHI * al * nDLong * 
        FC2 * (1.0 +
        FC4 * als * (5.0 - nTanPHI2 + n * (9.0 + 4.0 * n) +
        FC6 * als * (61.0 + nTanPHI2 * (nTanPHI2 - 58.0) + n * (270.0 - 330.0 * nTanPHI2) +
        FC8 * als * (1385.0 + nTanPHI2 * ( nTanPHI2 * (543.0 - nTanPHI2) - 3111.0) ))));

    // conversion from Gauss-Kruger to UTM
    nX *= (0.9996 * m_params.m_nEqRadius);
    nY *= (0.9996 * m_params.m_nEqRadius);

    nX += 500000; // make x positive. UTM projection specific

    if ( m_nZoneArea == eSouth )
    {
        ASSERT(nY < 0.0); // must be south zone
        nY += 10000000; // make y positive. UTM projection specific
    }

//    ASSERT(nX >= 0.0 && nX < 850000.0); // incorrect projection
//    ASSERT(nY >= 0.0 && nY < 10000000.0); // incorrect projection

    pTo->Set(nX, nY);
    return true;
}

bool CUtmProjection::UnProject(const CMapPoint& pntFrom, CMapPoint* pTo) const
{
    ASSERT(pntFrom.IsEmpty() == false);
    ASSERT_ADDRESS(pTo, CMapPoint);

    FLOAT64 nX = pntFrom.GetX();
//    ASSERT(nX >= 0.0 && nX < 850000.0); // wrong X

    FLOAT64 nY = pntFrom.GetY();
//    ASSERT(nY >= 0.0 && nY < 10000000.0); // wrong Y

    nX -= 500000; // UTM specific

    if ( m_nZoneArea == eSouth )
    {
        nY -= 10000000; // UTM specific
        ASSERT(nY < 0.0);
    }

    // conversion from UTM to Gauss-Kruger
    nX /= (m_params.m_nEqRadius * 0.9996);
    nY /= (m_params.m_nEqRadius * 0.9996);

    FLOAT64 nPHI;
    bool bPhi = _GetInvDist(nY, m_params.m_nSqEs, &nPHI);

    if ( !bPhi || fabs(nPHI) > s_nPI / 2.0 )
    {
        ASSERT(false); // never tested
        return false;
    }

    FLOAT64 nSinPHI = sin(nPHI);
    FLOAT64 nCosPHI = cos(nPHI);

    FLOAT64 nTanPHI;
    if ( fabs(nCosPHI) > LIMT_EPSILON )
        nTanPHI = nSinPHI / nCosPHI;
    
    else
        nTanPHI = 0.0; // on south/north pole

    FLOAT64 n2Es = m_params.m_nSqEs / (1. - m_params.m_nSqEs); // the second eccentricity
    FLOAT64 n = n2Es * nCosPHI * nCosPHI;

    FLOAT64 con;
    FLOAT64 d = nX * sqrt(con = 1.0 - m_params.m_nSqEs * nSinPHI * nSinPHI);

    con *= nTanPHI;
    FLOAT64 nTanPHI2 = nTanPHI * nTanPHI;

    FLOAT64 ds = d * d;
    FLOAT64 nLat = nPHI - (con * ds / (1.0 - m_params.m_nSqEs)) * FC2 * (1.0 -
        FC4 * ds * (5.0 + nTanPHI2 * (3. - 9. *  n) + n * (1.0 - 4 * n) -
        FC6 * ds * (61.0 + nTanPHI2 * (90.0 - 252.0 * n + 45.0 * nTanPHI2) + 46.0 * n -
        FC8 * ds * (1385.0 + nTanPHI2 * (3633.0 + nTanPHI2 * (4095.0 + 1574.0 * nTanPHI2)) ))));

    FLOAT64 nLong = d * (
        FC1 -
        FC3 * ds * (1.0 + 2.0 * nTanPHI2 + n -
        FC5 * ds * (5.0 + nTanPHI2 * (28.0 + 24.0 * nTanPHI2 + 8.0 * n) + 6.0 * n - 
        FC7 * ds * (61.0 + nTanPHI2 * (662.0 + nTanPHI2 * (1320.0 + 720.0 * nTanPHI2)) )))) / nCosPHI;

    // conversion from radians to degrees
    nLat = nLat * 180.0 / s_nPI;
    nLong = m_nCentralM + nLong * 180.0 / s_nPI;

    pTo->Set(nLong, nLat);
    ASSERT(InDegrees(*pTo)); // incorrect projection

    return true;
}

bool CUtmProjection::Distance(const CMapPoint& pntFrom, const CMapPoint& pntTo, 
                              FLOAT64* pfDist) const
{
    ASSERT_ADDRESS(pfDist, FLOAT64);

    *pfDist = _hypot(pntTo.GetX() - pntFrom.GetX(), pntTo.GetY() - pntFrom.GetY());
    return true;
}

bool CUtmProjection::GetBoundBox(CRect* /*prcBounds*/) const
{
    return false; // there is not restricted area
}

// helper function
void CUtmProjection::_CalcConstants()
{
    FLOAT64 es = m_params.m_nSqEs;

    m_en[0] = C00 - es * (C02 + es * (C04 + es * (C06 + es * C08)));
    m_en[1] = es * (C22 - es * (C04 + es * (C06 + es * C08)));
    m_en[2] = es * es * (C44 - es * (C46 + es * C48));
    m_en[3] = es * es * es * (C66 - es * C68);
    m_en[4] = es * es * es * es * C88;
}

bool CUtmProjection::_GetDist(FLOAT64 phi, FLOAT64 sphi, FLOAT64 cphi, FLOAT64* pDist) const
{
    ASSERT_ADDRESS(pDist, FLOAT64);

    cphi *= sphi;
    sphi *= sphi;

    *pDist = m_en[0] * phi - cphi * (m_en[1] + sphi * (m_en[2] + sphi * (m_en[3] + sphi * m_en[4])));
    return true;
}

bool CUtmProjection::_GetInvDist(FLOAT64 arg, FLOAT64 es, FLOAT64* pDist) const
{
    ASSERT_ADDRESS(pDist, FLOAT64);

    FLOAT64 PHI = arg;
    FLOAT64 es2 = 1.0 / (1.0 - es);

    for (INT32 nI = 10; nI ; --nI)
    { 
        // rarely goes over 2 iterations
        FLOAT64 nSinPHI = sin(PHI);
        FLOAT64 nCosPHI = cos(PHI);

        FLOAT64 t = 1.0 - es * nSinPHI * nSinPHI;

        FLOAT64 nDist;
        if ( !_GetDist(PHI, nSinPHI, nCosPHI, &nDist))
            return false;

        t = (nDist - arg) * (t * sqrt(t)) * es2;
        PHI -= t;

        if (fabs(t) < LIMT_EPSILON)
        {
            *pDist = PHI;
            return true;
        }
    }

    return false; // non-convergent inverse meridinal dist
}
