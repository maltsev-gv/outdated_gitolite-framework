/////////////////////////////////////////////////////////////////////////////////////////
// tmrange.cpp
//
// time range implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "tmrange.h"
#include "boolhelp.h"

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
// CTimeRange class
//

// constructor/destructor
CTimeRange::CTimeRange() : m_bTimeFrom(false), m_bTimeTo(false)
{
}

CTimeRange::~CTimeRange()
{
}

// third level initialization
void CTimeRange::SetFrom(const CTime& tmFrom)
{
    m_tmFrom = tmFrom;
    m_bTimeFrom = true;
}

void CTimeRange::SetTo(const CTime& tmTo)
{
    m_tmTo = tmTo;
    m_bTimeTo = true;
}

// selectors
bool CTimeRange::GetFrom(CTime* pFrom) const
{
    ASSERT_ADDRESS(pFrom, CTime);

    if ( !m_bTimeFrom )
        return false;

    *pFrom = m_tmFrom;
    return true;
}

bool CTimeRange::GetTo(CTime* pTo) const
{
    ASSERT_ADDRESS(pTo, CTime);

    if ( !m_bTimeTo )
        return false;

    *pTo = m_tmTo;
    return true;
}

// implementation
bool CTimeRange::IsEmpty() const
{
    return !m_bTimeFrom && !m_bTimeTo; // true if both masks are empty
}

bool CTimeRange::IsInRange(const CTime& tmTime) const
{
    if ( IsEmpty() )
        return false;

    BOOL bRes;
    ASSERT(m_bTimeFrom || m_bTimeTo); // one of the masks must be defined

    if ( m_bTimeFrom && m_bTimeTo )
        bRes = m_tmFrom <= tmTime && tmTime <= m_tmTo;

    else if ( m_bTimeFrom )
        bRes = m_tmFrom <= tmTime;

    else if ( m_bTimeTo )
        bRes = tmTime <= m_tmTo;

    else
    {
        ASSERT(false); // one of the masks must be defined, check IsEmpty()
        bRes = FALSE;
    }

    return BOOL2bool(bRes);
}

