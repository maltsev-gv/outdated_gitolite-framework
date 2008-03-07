/////////////////////////////////////////////////////////////////////////////////////////
// prjref.cpp
//
// geographic projection reference systems
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "prjref.h"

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
// types
//

namespace
{
struct SSphereParams
{
public:
    FLOAT64 m_nRadius;
    LPCTSTR m_lpcszName;
};

struct SEllParams
{
public:
    FLOAT64 m_nEqRadius;
    FLOAT64 m_nSqEs;
    LPCTSTR m_lpcszName;
};

} // namespace

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// GetSphereParams function
//

static const SSphereParams s_aSphereP[] =
{
    { 6378136.0, _T("Nul") }
};

bool GetSphereParams(UINT32 nRefSys, CSphereParams* pParams)
{
    ASSERT_ADDRESS(pParams, CSphereParams);

    if ( nRefSys >= COUNTOF(s_aSphereP) )
       return false;

    pParams->m_nRadius = s_aSphereP[nRefSys].m_nRadius;
    pParams->m_lpcszName = s_aSphereP[nRefSys].m_lpcszName;

    return true;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// GetEllParams function
//

static const SEllParams s_aEllipsP[] =
{
    { 6378245.0, 0.00669343, _T("SK42")},
    { 6378137.0, 0.00669438, _T("WGS84")},
    { 6378137.0, 0.003352813, _T("GRS80")}
};

bool GetRefSys(LPCTSTR lpcszRefName, UINT32* pnRefSys)
{
    ASSERT_ADDRESS(pnRefSys, UINT32);

    UINT32 nRefSysNum = COUNTOF(s_aEllipsP);
    for (UINT32 nRefSys = 0; nRefSys < nRefSysNum; nRefSys++)
    {
        if ( _tcsicmp(s_aEllipsP[nRefSys].m_lpcszName, lpcszRefName) == 0 )
        {
            *pnRefSys = nRefSys;
            return true;
        }

    }

    return false; // we dont't know refsys with such name
}

bool GetEllParams(UINT32 nRefSys, CEllParams* pParams)
{
    ASSERT_ADDRESS(pParams, CEllParams);

    if ( nRefSys >= COUNTOF(s_aEllipsP) )
       return false;

    pParams->m_nEqRadius = s_aEllipsP[nRefSys].m_nEqRadius;
    pParams->m_nSqEs = s_aEllipsP[nRefSys].m_nSqEs;
    pParams->m_lpcszName = s_aEllipsP[nRefSys].m_lpcszName;

    return true;
}
