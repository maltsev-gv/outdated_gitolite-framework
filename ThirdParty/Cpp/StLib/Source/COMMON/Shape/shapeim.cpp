/////////////////////////////////////////////////////////////////////////////////////////
// shapeim.cpp
//
// shape file record implemenation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "shapeim.h"
#include "arci.h"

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
// CShapeRecordCommon class
//

// constructor/destructor
CShapeRecordCommon::CShapeRecordCommon()
{
    m_bInited = false;
}

CShapeRecordCommon::~CShapeRecordCommon()
{
}

// second level Init
void CShapeRecordCommon::Init(CLoadArchiveI& ar, INT32 nOffset) // exception
{
    m_bInited = false;

    // read shape header first
    CShpRecordHeader* pHeader = _GetHeaderReader();
    pHeader->Load(ar, nOffset); // exception

    m_nRecord = pHeader->m_nRecord;
    m_nLength = pHeader->m_nLength; // record data length excluding header and bounding box
    m_nDataOffset = pHeader->m_nDataOffset; // offset of numPart, numPoints and data

    m_bndBox = pHeader->m_bndBox;
    m_shpType = pHeader->m_shapeType;

    VRF_FORMAT(!m_bndBox.IsEmpty() || m_shpType == SH_NULL); // exception. Record can be 
        // empty now only for null shapes

    VRF_FORMAT(_CheckShapeType(pHeader->m_shapeType)); // exception. All record in a file 
        // must have the same shape type or null shape

    m_bInited = true;
}

// object bounding box
void CShapeRecordCommon::_GetBoundingBox(CRectFloat64* pRect) const
{
    ASSERT(m_bInited);
    ASSERT_ADDRESS(pRect, CRectFloat64);

    ASSERT(!_IsNull()); // never tested
    *pRect = m_bndBox;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CShapeRecordPoint class
//
// Reads shape points from a shape file
//

// constructor/destructor
#pragma warning(disable : 4355)
CShapeRecordPoint::CShapeRecordPoint() : CAutoDelImpl<CShapeRecordPoint>(this),
                                         m_header(SH_POINT)
{
    m_bInited = false;

    m_nGroups = 0;
    m_nPoints = 0;
}
#pragma warning(default : 4355)

CShapeRecordPoint::~CShapeRecordPoint()
{
}

// second level Init
void CShapeRecordPoint::Init(CLoadArchiveI& ar, INT32 nOffset) // exception
{
    m_bInited = false;

    CShapeRecordCommon::Init(ar, nOffset); // exception

    if ( _IsNull() )
    {
        // we have null shape
        m_nGroups = 0;
        m_nPoints = 0;
    }

    else
    {
        m_nGroups = 1;
        m_nPoints = 1;
    }

    m_bInited = true;
}

// hooks for base class
bool CShapeRecordPoint::_CheckShapeType(INT32 shpType)
{
    return (shpType == SH_POINT || shpType == SH_NULL);
}

// CShapeF64I interface
void CShapeRecordPoint::GetBoundingBox(CRectFloat64* pRect) const
{
    ASSERT(m_bInited); // init first
    _GetBoundingBox(pRect);
}

bool CShapeRecordPoint::IsNull() const
{
    ASSERT(m_bInited); // init first
    return _IsNull();
}

// object groups and points
UINT32 CShapeRecordPoint::GetGroupsNumber() const
{
    ASSERT(m_bInited); // init first
    return m_nGroups;
}

UINT32 CShapeRecordPoint::GetGroupPoints(UINT32 nGroup)
{
    ASSERT(nGroup < m_nGroups); // group is incorrect
    NOT_USED(nGroup); // to avoid warning of unused variable

    return 1;
}

UINT32 CShapeRecordPoint::GetTotalPointsNumber() const
{
    ASSERT(m_bInited); // init first
    return m_nPoints;
}

// read data in chunks
UINT32 CShapeRecordPoint::BestChunkSize()
{
    ASSERT(m_bInited); // init first
    return 1; // only a point in chunk
}

bool CShapeRecordPoint::GetShapePoints(UINT32 nPtFrom, CPointFloat64* pPoints, 
                                       UINT32 nPoints, UINT32* pnPoints)
{
    ASSERT(m_bInited); // init first
    ASSERT(nPtFrom < GetTotalPointsNumber());
    ASSERT_ARRAY_ADDRESS(pPoints, CPointFloat64, nPoints);
    ASSERT_ADDRESS(pnPoints, UINT32);

    NOT_USED(nPoints); // to avoid warning of unused variable
    NOT_USED(nPtFrom); // to avoid warning of unused variable

    ASSERT(!_IsNull()); // is not supported for null shapes
    ASSERT(nPoints > 0); // doesn't support reading of zero records number

    // our base class already read bounding box, use it to determine point position
    CRectFloat64 rect;
    _GetBoundingBox(&rect);

    pPoints->x = rect.left;
    pPoints->y = rect.top;

    *pnPoints = 1;
    return true;
}

// fast shape data access
bool CShapeRecordPoint::GetShapeData(const CPointFloat64** ppPoints)
{
    ASSERT(m_bInited); // init first
    ASSERT_ADDRESS(ppPoints, CPointFloat64*);

    ASSERT(!_IsNull()); // is not supported for null shapes

    // our base class already read bounding box, use it to determine point position
    CRectFloat64 rect;
    _GetBoundingBox(&rect);

    m_point.x = rect.left;
    m_point.y = rect.top;

    *ppPoints = &m_point;
    return true;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CShapeRecordArcPoly class
//
// Reads shape arcs and polygons from a shape file
//

// hooks for base class
bool CShapeRecordArcPoly::_CheckShapeType(INT32 shpType)
{
    return (shpType == m_shpType || shpType == SH_NULL);
}

// constructor/destructor
#pragma warning(disable : 4355)
CShapeRecordArcPoly::CShapeRecordArcPoly(INT32 shpType) : m_header(shpType),
                                         CAutoDelImpl<CShapeRecordArcPoly>(this)
{
    m_shpType = shpType;
    ASSERT(m_shpType == SH_ARC || m_shpType == SH_POLYGON);

    m_bInited = false;
}
#pragma warning(default : 4355)

CShapeRecordArcPoly::~CShapeRecordArcPoly()
{
}

// second level Init
void CShapeRecordArcPoly::Init(CLoadArchiveI& ar, INT32 nOffset) // exception
{
    m_bInited = false;

    CShapeRecordCommon::Init(ar, nOffset); // exception

    if ( _IsNull() )
    {
        NOT_TESTED1(_PAVEL_); // never tested
        m_nParts = 0;
        m_nPoints = 0;
    }

    else
    {
        // read arc/polygon data
        INT32 nDataOffset = _GetDataOffset();
        VRF_FORMAT(nDataOffset >= 0 && nDataOffset <= INT32_MAX); // exception. Limitation 
            // of seek function

        // to move the file pointer on required shape object
        INT32 nNewPos;
        ar.Seek(nDataOffset, QArcOffset::begin, &nNewPos); // exception
        VRF_FORMAT(nNewPos == nDataOffset); // exception. Pointer was not moved

        // WARNING: following data is stored in Little Endian format so we can afford to read
        // them directly. But it's not good and better to implement a data loader (and to use 
        // it, instead of direct access to the data)

        UINT32 nRead; // number of read bytes from archive

        ar.Load(&m_nParts, sizeof(m_nParts), &nRead); // exception
        VRF_FORMAT(nRead == sizeof(m_nParts)); // exception. We couldn't read data completely
        VRF_FORMAT(m_nParts > 0); // exception. Zero parts number is not allowed. According to
            // shape format specification

        ar.Load(&m_nPoints, sizeof(m_nPoints), &nRead); // exception
        VRF_FORMAT(nRead == sizeof(m_nPoints)); // exception. We couldn't read data completely
        VRF_FORMAT(m_nPoints > 0); // exception. Zero length parts are not allowed. According to
            // shape format specification

        // allocate space under parts and points
        m_parts.SetSize(m_nParts); // exception
        m_points.SetSize(m_nPoints); // exception

        ar.Load(m_parts.GetData(), sizeof(UINT32) * m_nParts, &nRead); // exception
        VRF_FORMAT(nRead == sizeof(UINT32) * m_nParts); // exception

        ar.Load(m_points.GetData(), sizeof(CPointFloat64) * m_nPoints, &nRead); // exception
        VRF_FORMAT(nRead == sizeof(CPointFloat64) * m_nPoints); // exception
    }

    m_bInited = true;
}

// CShapeF64I interface
void CShapeRecordArcPoly::GetBoundingBox(CRectFloat64* pRect) const
{
    ASSERT(m_bInited);
    _GetBoundingBox(pRect);
}

bool CShapeRecordArcPoly::IsNull() const
{
    ASSERT(m_bInited);
    return _IsNull();
}

// object groups and points
UINT32 CShapeRecordArcPoly::GetGroupsNumber() const
{
    ASSERT(m_bInited);
    return m_nParts;
}

UINT32 CShapeRecordArcPoly::GetGroupPoints(UINT32 nGroup)
{
    ASSERT(m_bInited);
    ASSERT(nGroup < GetGroupsNumber());

    ASSERT(m_nParts > 0); // is not supported for null shapes

    if ( nGroup == (UINT32)m_nParts - 1 )
        return m_nPoints - m_parts[m_nParts - 1]; // the last group

    ASSERT(m_parts[nGroup + 1] > m_parts[nGroup]);
    return m_parts[nGroup + 1] - m_parts[nGroup];
}

UINT32 CShapeRecordArcPoly::GetTotalPointsNumber() const
{
    ASSERT(m_bInited);
    return m_nPoints;
}

// read data in chunks
UINT32 CShapeRecordArcPoly::BestChunkSize()
{
    ASSERT(m_bInited);
    return 256; // we have not got a chunk, just supply some suitable value
}

bool CShapeRecordArcPoly::GetShapePoints(UINT32 nPtFrom, CPointFloat64* pPoints, 
                                         UINT32 nPoints, UINT32* pnPoints)
{
    ASSERT(m_bInited); // init first
    ASSERT(nPtFrom < GetTotalPointsNumber());
    ASSERT_ARRAY_ADDRESS(pPoints, CPointFloat64, nPoints);
    ASSERT_ADDRESS(pnPoints, UINT32);

    ASSERT(nPoints > 0); // zero records number is not supported
    ASSERT(!_IsNull()); // is not supported for null shapes

    UINT32 nPtTo = (UINT32)-1; // to avoid warning of uninitialized parameters

    if ( nPtFrom + nPoints <= (UINT32)m_nPoints )
        nPtTo = nPoints; // range is valid, to permit reading of required records

    else
        nPtTo = m_nPoints; // range is not valid, to limit the number of required records

    for ( UINT32 nI = nPtFrom; nI < nPtTo; nI++ )
        pPoints[nI] = m_points[nI]; // copy the data

    ASSERT(nPtFrom <= nPtTo);
    *pnPoints = nPtTo - nPtFrom;

    return true;
}

// fast shape data access
bool CShapeRecordArcPoly::GetShapeData(const CPointFloat64** ppPoints)
{
    ASSERT(m_bInited); // init first
    ASSERT_ADDRESS(ppPoints, CPointFloat64*);

    ASSERT(!_IsNull()); // is not supported for null shapes

    *ppPoints = m_points.GetData();
    return true;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CShapeRecordFactory class
//

// constructor
CShapeRecordFactory::CShapeRecordFactory()
{
}

// creation can be done many times
CP<CShapeF64I> CShapeRecordFactory::CreateRecord(INT32 shapeType, 
                                                 CLoadArchiveI& ar,
                                                 INT32 nOffset) // exception
{
    CP<CShapeF64I> cpRec; // resulting record

    switch(shapeType)
    {
    case SH_POINT:
        {
        CP<CShapeRecordPoint> cpR(new CShapeRecordPoint); // exception
        cpR->Init(ar, nOffset); // exception

        cpRec = smart_cast<CShapeF64I>(cpR);
        break;
        }

    case SH_ARC:
    case SH_POLYGON:
        {
        CP<CShapeRecordArcPoly> cpR(new CShapeRecordArcPoly(shapeType)); // exception
        cpR->Init(ar, nOffset); // exception

        cpRec = smart_cast<CShapeF64I>(cpR);
        break;
        }

    default:
        ASSERT(false); // unknown shape type
        VRF_NOT_SUPPORTED(false);
    }

    return cpRec;
}

