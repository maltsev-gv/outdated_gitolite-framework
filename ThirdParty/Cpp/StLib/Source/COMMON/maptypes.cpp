/////////////////////////////////////////////////////////////////////////////////////////
// maptypes.cpp
//
// compatible map data types
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "maptypes.h"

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
// CMapPoint type
//

// constructor/destructor
CMapPoint::CMapPoint() : m_nX(FLOAT64_MAX), m_nY(FLOAT64_MAX), m_bEmpty(true)
{
}

CMapPoint::CMapPoint(FLOAT64 nX, FLOAT64 nY) : m_nX(nX), m_nY(nY), m_bEmpty(false)
{
}

CMapPoint::~CMapPoint()
{
}

// second level initialization
void CMapPoint::Set(FLOAT64 nX, FLOAT64 nY)
{
    m_nX = nX;
    m_nY = nY;

    m_bEmpty = false;
}

void CMapPoint::SetLatLon(double nLat, double nLon)
{
    Set ( nLon, nLat );
}

// implementation
FLOAT64 CMapPoint::GetX() const
{
    ASSERT(!m_bEmpty); // map point is empty
    return m_nX;
}

FLOAT64 CMapPoint::GetY() const
{
    ASSERT(!m_bEmpty); // map point is empty
    return m_nY;
}
double CMapPoint::GetLat() const
{
    return GetY();
}

double CMapPoint::GetLon() const
{
    return GetX();
}

bool CMapPoint::IsEmpty() const
{
    return m_bEmpty;
}

void CMapPoint::SetEmpty()
{
    m_nX = FLOAT64_MAX;
    m_nY = FLOAT64_MAX;
    m_bEmpty = true;
}

CRectF64 CMapPoint::GetBoundBox() const
{
    ASSERT(IsEmpty() == false);

    CRectF64 bound;
    bound.left = bound.right = m_nX;
    bound.top = bound.bottom = m_nY;

    return bound;
}

// point convertors
CPointF64 CMapPoint::ToPointF64() const
{
    ASSERT(IsEmpty() == false);

    CPointF64 pnt(m_nX, m_nY);
    return pnt;
}

CPoint CMapPoint::ToCPoint() const
{
    ASSERT(IsEmpty() == false);

    CPoint pnt((LONG)m_nX, (LONG)m_nY);
    return pnt;

}

// overload operators
const CMapPoint& CMapPoint::operator =(const CMapPoint& another)
{
    if(this != &another)
    {
        if ( another.IsEmpty() )
            SetEmpty();

        else
        {
            m_nX = another.m_nX;
            m_nY = another.m_nY;

            ASSERT(!another.m_bEmpty); // must not be true
            m_bEmpty = false;
        }
    }

    return *this;
}

// serialization
void CMapPoint::Load(CLoadArchiveI& ar) // exception
{
    FLOAT64 nX;
    ar >> nX; // exception

    FLOAT64 nY;
    ar >> nY; // exception

    Set(nX, nY);
}

void CMapPoint::Save(CSaveArchiveI& ar) const // exception
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT(!IsEmpty()); // try to serialize empty point

    FLOAT64 nX = GetX();
    ar << nX; // exception

    FLOAT64 nY = GetY();
    ar << nY; // exception
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CMapLine type
//

// constructor/destructor
CMapLine::CMapLine(): m_bEmpty(true)
{
}

CMapLine::CMapLine(const CMapPoint& pntStart, const CMapPoint& pntEnd)
{
    ASSERT(pntStart.IsEmpty() == false);
    m_pntStart = pntStart;

    ASSERT(pntEnd.IsEmpty() == false);
    m_pntEnd = pntEnd;

    m_bEmpty = false;
}

CMapLine::~CMapLine()
{
}

// second level initialization
void CMapLine::Set(const CMapPoint& pntStart, const CMapPoint& pntEnd)
{
    ASSERT(pntStart.IsEmpty() == false);
    m_pntStart = pntStart;

    ASSERT(pntEnd.IsEmpty() == false);
    m_pntEnd = pntEnd;

    m_bEmpty = false;
}

// implementation
CMapPoint CMapLine::GetStart() const
{
    ASSERT(!m_bEmpty); // map line is empty
    ASSERT(m_pntStart.IsEmpty() == false);
    return m_pntStart;
}

CMapPoint CMapLine::GetEnd() const
{
    ASSERT(!m_bEmpty); // map line is empty
    ASSERT(m_pntEnd.IsEmpty() == false);
    return m_pntEnd;
}

bool CMapLine::IsEmpty() const
{
    return m_bEmpty;
}

void CMapLine::SetEmpty()
{
    m_pntStart.SetEmpty();
    m_pntEnd.SetEmpty();
    m_bEmpty = true;
}

CRectF64 CMapLine::GetBoundBox() const
{
    ASSERT(IsEmpty() == false);

    CRectF64 bound;
    bound.left = m_pntStart.GetX();
    bound.right = m_pntEnd.GetX();

    bound.top = m_pntStart.GetY();
    bound.bottom = m_pntEnd.GetY();

    return bound;
}

// overload operators
const CMapLine& CMapLine::operator =(const CMapLine& another)
{
    if(this != &another)
    {
        if ( another.IsEmpty() )
            SetEmpty();

        else
        {
            m_pntStart = another.m_pntStart;
            m_pntEnd = another.m_pntEnd;

            ASSERT(!another.m_bEmpty); // must not be true
            m_bEmpty = false;
        }
    }

    return *this;
}

// serialization
void CMapLine::Load(CLoadArchiveI& ar) // exception
{
    CMapPoint pntStart;
    ar >> pntStart; // exception

    CMapPoint pntEnd;
    ar >> pntEnd; // exception

    Set(pntStart, pntEnd);
}

void CMapLine::Save(CSaveArchiveI& ar) const // exception
{
    ASSERT(!IsEmpty()); // try to serialize empty line

    CMapPoint pntStart = GetStart();
    ar << pntStart; // exception

    CMapPoint pntEnd = GetEnd();
    ar << pntEnd; // exception
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CMapRect type
//

// constructor/destructor
CMapRect::CMapRect(): m_nLeft(FLOAT64_MAX), m_nTop(FLOAT64_MAX), m_nRight(FLOAT64_MAX), 
                      m_nBottom(FLOAT64_MAX), m_bEmpty(true)
{
}

CMapRect::CMapRect(const CRectF64& rect)
{
    ASSERT(!rect.IsEmpty());
    Set(rect.left, rect.top, rect.right, rect.bottom);
    ASSERT(!IsEmpty()); // Set() has to initialize us
}

CMapRect::CMapRect(FLOAT64 nLeft, FLOAT64 nTop, FLOAT64 nRight, FLOAT64 nBottom)
{
    ASSERT(nLeft <= nRight); // rect must be normalized
    ASSERT(nBottom <= nTop); // rect must be normalized

    Set(nLeft, nTop, nRight, nBottom);
    ASSERT(!IsEmpty()); // Set() has to initialize us
}

CMapRect::CMapRect(const CMapPoint& pntLT, const CMapPoint& pntRB)
{
    ASSERT(pntLT.GetX() <= pntRB.GetX()); // rect must be normalized
    ASSERT(pntRB.GetY() <= pntLT.GetY()); // rect must be normalized

    ASSERT(pntLT.IsEmpty() == false);
    ASSERT(pntRB.IsEmpty() == false);

    Set(pntLT.GetX(), pntLT.GetY(), pntRB.GetX(), pntRB.GetY());
    ASSERT(!IsEmpty()); // Set() has to initialize us
}

CMapRect::~CMapRect()
{
}

// second level initialization
void CMapRect::Set(FLOAT64 nLeft, FLOAT64 nTop, FLOAT64 nRight, FLOAT64 nBottom)
{
    ASSERT(nLeft <= nRight); // rect must be normalized
    ASSERT(nBottom <= nTop); // rect must be normalized

    m_nLeft = nLeft;
    m_nTop = nTop;
    m_nRight = nRight;
    m_nBottom = nBottom;

    m_bEmpty = false;
}

void CMapRect::Set(const CMapPoint& pntLT, const CMapPoint& pntRB)
{
    ASSERT(pntLT.GetX() <= pntRB.GetX()); // rect must be normalized
    ASSERT(pntRB.GetY() <= pntLT.GetY()); // rect must be normalized

    ASSERT(pntLT.IsEmpty() == false);
    ASSERT(pntRB.IsEmpty() == false);

    Set(pntLT.GetX(), pntLT.GetY(), pntRB.GetX(), pntRB.GetY());
    ASSERT(!IsEmpty()); // Set() has to initialize us
}

// implementation
bool CMapRect::IsEmpty() const
{
    return m_bEmpty;
}

void CMapRect::SetEmpty()
{
    m_nLeft = FLOAT64_MAX;
    m_nTop = FLOAT64_MAX;
    m_nRight = FLOAT64_MAX;
    m_nBottom = FLOAT64_MAX;

    m_bEmpty = true;
}

CRectF64 CMapRect::GetBoundBox() const
{
    ASSERT(IsEmpty() == false);

    CRectF64 bound;
    bound.left = m_nLeft;
    bound.right = m_nRight;

    bound.top = m_nTop;
    bound.bottom = m_nBottom;

    return bound;
}

FLOAT64 CMapRect::GetWidth() const
{
    ASSERT(IsEmpty() == false);
    ASSERT(m_nLeft <= m_nRight);
    return m_nRight - m_nLeft;
}

FLOAT64 CMapRect::GetHeight() const
{
    ASSERT(IsEmpty() == false);
    ASSERT(m_nBottom <= m_nTop);
    return m_nTop - m_nBottom;
}

// points retrieval
CMapPoint CMapRect::GetLeftTop() const
{
    ASSERT(!m_bEmpty); // map rect is empty
    CMapPoint pntLeftTop(m_nLeft, m_nTop);
    return pntLeftTop;
}

CMapPoint CMapRect::GetRightTop() const
{
    ASSERT(!m_bEmpty); // map rect is empty
    CMapPoint pntRightTop(m_nRight, m_nTop);
    return pntRightTop;
}

CMapPoint CMapRect::GetRightBottom() const
{
    ASSERT(!m_bEmpty); // map rect is empty
    CMapPoint pntRightBottom(m_nRight, m_nBottom);
    return pntRightBottom;
}

CMapPoint CMapRect::GetLeftBottom() const
{
    ASSERT(!m_bEmpty); // map rect is empty
    CMapPoint pntLeftBottom(m_nLeft, m_nBottom);
    return pntLeftBottom;
}

// overload operators
const CMapRect& CMapRect::operator =(const CMapRect& another)
{
    if(this != &another)
    {
        if ( another.IsEmpty() )
            SetEmpty();

        else
        {
            m_nLeft = another.m_nLeft;
            m_nTop = another.m_nTop;
            m_nRight = another.m_nRight;
            m_nBottom = another.m_nBottom;

            ASSERT(!another.m_bEmpty); // must not be true
            m_bEmpty = false;
        }
    }

    return *this;
}

// serialization
void CMapRect::Load(CLoadArchiveI& ar) // exception
{
    FLOAT64 nLeft;
    ar >> nLeft; // exception

    FLOAT64 nTop;
    ar >> nTop; // exception

    FLOAT64 nRight;
    ar >> nRight; // exception

    FLOAT64 nBottom;
    ar >> nBottom; // exception

    Set(nLeft, nTop, nRight, nBottom);
}

void CMapRect::Save(CSaveArchiveI& ar) const // exception
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT(!IsEmpty()); // try to serialize empty rect

    ar << m_nLeft; // exception
    ar << m_nTop; // exception
    ar << m_nRight; // exception
    ar << m_nBottom; // exception
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CMapCircle type
//

// constructor/destructor
CMapCircle::CMapCircle(): m_bEmpty(true)
{
}

CMapCircle::CMapCircle(const CRectF64& rect) : m_rcBound(rect)
{
    ASSERT(!rect.IsEmpty());
    m_bEmpty = false;
}

CMapCircle::CMapCircle(const CMapRect& rcBound)
{
    ASSERT(rcBound.IsEmpty() == false);
    m_rcBound = rcBound;
    m_bEmpty = false;
}

CMapCircle::~CMapCircle()
{
}

// second level initialization
void CMapCircle::Set(const CMapRect& rcBound)
{
    ASSERT(rcBound.IsEmpty() == false);
    m_rcBound = rcBound;
    m_bEmpty = false;
}

// implementation
CMapRect CMapCircle::GetBound() const
{
    ASSERT(!m_bEmpty); // map rect is empty
    ASSERT(m_rcBound.IsEmpty() == false);
    return m_rcBound;
}

bool CMapCircle::IsEmpty() const
{
    return m_bEmpty;
}

void CMapCircle::SetEmpty()
{
    m_rcBound.SetEmpty();
    m_bEmpty = true;
}

CRectF64 CMapCircle::GetBoundBox() const
{
    ASSERT(IsEmpty() == false);

    CRectF64 bound;
    bound.left = m_rcBound.GetLeftTop().GetX();
    bound.right = m_rcBound.GetRightBottom().GetX();

    bound.top = m_rcBound.GetLeftTop().GetY();
    bound.bottom = m_rcBound.GetRightBottom().GetY();

    return bound;
}

// overload operators
const CMapCircle& CMapCircle::operator =(const CMapCircle& another)
{
    if(this != &another)
    {
        if ( another.IsEmpty() )
            SetEmpty();

        else
        {
            m_rcBound = another.m_rcBound;

            ASSERT(!another.m_bEmpty); // must not be true
            m_bEmpty = false;
        }
    }

    return *this;
}

// serialization
void CMapCircle::Load(CLoadArchiveI& ar) // exception
{
    CMapRect rcBound;
    ar >> rcBound; // exception
    Set(rcBound);
}

void CMapCircle::Save(CSaveArchiveI& ar) const // exception
{
    ASSERT(!IsEmpty()); // try to serialize empty point

    ar << m_rcBound; // exception
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CMapRing type
//

// constructor/destructor
CMapRing::CMapRing(): m_bEmpty(true)
{
}

CMapRing::CMapRing(const CMapCircle& inner, const CMapCircle& outer)
{
    Set(inner, outer);
    ASSERT(!IsEmpty()); // must be already initialized
}

CMapRing::~CMapRing()
{
}

// second level initialization
void CMapRing::Set(const CMapCircle& inner, const CMapCircle& outer)
{
    ASSERT(inner.IsEmpty() == false);
    m_inner = inner;

    ASSERT(outer.IsEmpty() == false);
    m_outer = outer;

    m_bEmpty = false;
}

// implementation
CMapCircle CMapRing::GetInner() const
{
    ASSERT(!m_bEmpty); // map ring is empty
    ASSERT(m_inner.IsEmpty() == false); // inner circle is empty
    return m_inner;
}

CMapCircle CMapRing::GetOuter() const
{
    ASSERT(!m_bEmpty); // map ring is empty
    ASSERT(m_outer.IsEmpty() == false); // outer circle is empty
    return m_outer;
}

bool CMapRing::IsEmpty() const
{
    return m_bEmpty;
}

void CMapRing::SetEmpty()
{
    m_inner.SetEmpty();
    m_outer.SetEmpty();
    m_bEmpty = true;
}

CRectF64 CMapRing::GetBoundBox() const
{
    ASSERT(IsEmpty() == false);

    CRectF64 bound;
    bound = m_outer.GetBoundBox();
    return bound;
}

// overload operators
const CMapRing& CMapRing::operator =(const CMapRing& another)
{
    if(this != &another)
    {
        if ( another.IsEmpty() )
            SetEmpty();

        else
        {
            m_inner = another.m_inner;
            m_outer = another.m_outer;

            ASSERT(!another.m_bEmpty); // must not be true
            m_bEmpty = false;
        }
    }

    return *this;
}

// serialization
void CMapRing::Load(CLoadArchiveI& ar) // exception
{
    CMapCircle inner;
    ar >> inner; // exception

    CMapCircle outer;
    ar >> outer; // exception

    Set(inner, outer);
}

void CMapRing::Save(CSaveArchiveI& ar) const // exception
{
    ASSERT(!IsEmpty()); // try to serialize empty point

    ar << m_inner; // exception
    ar << m_outer; // exception
}


/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CMapPie type
//

// constructor/destructor
CMapPie::CMapPie(): m_bEmpty(true), m_nStartAngle(UINT16_MAX), m_nStopAngle(UINT16_MAX)
{
}

CMapPie::CMapPie(const CMapCircle& inner, const CMapCircle& outer,
                 UINT16 nStart, UINT16 nStop)
{
    Set(inner, outer, nStart, nStop);
    ASSERT(!IsEmpty()); // must be already initialized
}

CMapPie::~CMapPie()
{
}

// second level initialization
void CMapPie::Set(const CMapCircle& inner, const CMapCircle& outer, 
                  UINT16 nStart, UINT16 nStop)
{
    ASSERT(inner.IsEmpty() == false);
    m_inner = inner;

    ASSERT(outer.IsEmpty() == false);
    m_outer = outer;

    ASSERT(nStart != UINT16_MAX); // incorrect angle
    m_nStartAngle = nStart;

    ASSERT(nStop != UINT16_MAX); // incorrect value
    m_nStopAngle = nStop;

    m_bEmpty = false;
}

// implementation
CMapCircle CMapPie::GetInner() const
{
    ASSERT(!IsEmpty()); // map pie is empty
    ASSERT(m_inner.IsEmpty() == false); // inner circle is empty
    return m_inner;
}

CMapCircle CMapPie::GetOuter() const
{
    ASSERT(!IsEmpty()); // map pie is empty
    ASSERT(m_outer.IsEmpty() == false); // outer circle is empty
    return m_outer;
}

UINT16 CMapPie::GetStartAngle() const
{
    ASSERT(!IsEmpty()); // map pie is empty
    ASSERT(m_nStartAngle != UINT16_MAX); // angle is invalid
    return m_nStartAngle;
}

UINT16 CMapPie::GetStopAngle() const
{
    ASSERT(!IsEmpty()); // map pie is empty
    ASSERT(m_nStopAngle != UINT16_MAX); // angle is invalid
    return m_nStopAngle;
}

bool CMapPie::IsEmpty() const
{
    return m_bEmpty;
}

void CMapPie::SetEmpty()
{
    m_inner.SetEmpty();
    m_outer.SetEmpty();

    m_nStartAngle = UINT16_MAX; // make invalid
    m_nStopAngle = UINT16_MAX;

    m_bEmpty = true;
}

CRectF64 CMapPie::GetBoundBox() const
{
    ASSERT(IsEmpty() == false);

    CRectF64 bound;
    bound = m_outer.GetBoundBox();
    return bound;
}

// overload operators
const CMapPie& CMapPie::operator =(const CMapPie& another)
{
    if ( this != &another )
    {
        if ( another.IsEmpty() )
            SetEmpty();

        else
        {
            m_inner = another.m_inner;
            m_outer = another.m_outer;

            m_nStartAngle = another.m_nStartAngle;
            m_nStopAngle = another.m_nStopAngle;

            ASSERT(!another.m_bEmpty); // must not be true
            m_bEmpty = false;
        }
    }

    return *this;
}

// serialization
void CMapPie::Load(CLoadArchiveI& ar) // exception
{
    CMapCircle inner;
    ar >> inner; // exception

    CMapCircle outer;
    ar >> outer; // exception

    UINT16 nStartAngle;
    ar >> nStartAngle; // exception

    UINT16 nStopAngle;
    ar >> nStopAngle; // exception

    Set(inner, outer, nStartAngle, nStopAngle);
}

void CMapPie::Save(CSaveArchiveI& ar) const // exception
{
    ASSERT(!IsEmpty()); // try to serialize empty point

    ar << m_inner; // exception
    ar << m_outer; // exception

    ar << m_nStartAngle; // exception
    ar << m_nStopAngle; // exception
}

