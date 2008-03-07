/////////////////////////////////////////////////////////////////////////////////////////
// prjzones.cpp
//
// projection zones definition
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "prjzones.h"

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
// utm helpers
//

void UtmZone2UINT(NUtmZones::Enum zone, UINT32* pnZone)
{
    ASSERT_ADDRESS(pnZone, UINT32);
    *pnZone = static_cast<UINT32>(zone);
}

void UINT2UtmZone(UINT32 nZone, NUtmZones::Enum* pnZone)
{
    ASSERT_ADDRESS(pnZone, NUtmZones::Enum);
    ASSERT(nZone >= (UINT32)NUtmZones::eUTM_1N);
    ASSERT(nZone <= (UINT32)NUtmZones::eUTM_60S);

    *pnZone = static_cast<NUtmZones::Enum>(nZone);
}

void UtmZone2UINT(NUtmZones::Enum zone, UINT32* pnZone, EUtmZoneArea* pArea)
{
    UINT32 nZone;
    UtmZone2UINT(zone, &nZone);

    UINT32 nZone1S;
    UtmZone2UINT(NUtmZones::eUTM_1S, &nZone1S);

    if ( nZone < nZone1S )
    {
        *pArea = eNorth;
        *pnZone = nZone;
    }

    else
    {
        *pArea = eSouth;
        *pnZone = nZone - nZone1S + 1;
    }
}
