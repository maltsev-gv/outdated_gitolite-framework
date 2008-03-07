/////////////////////////////////////////////////////////////////////////////////////////
// shpdbh.cpp
//
// helpers for shape components access
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "shpdbh.h"
#include "shpdbll.h"
#include "shptypes.h"
#include "arcim.h"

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
// helpers
//

static void _Convert(const SBoundBox& rcIn, CRectFloat64* prcOut)
{
    ASSERT_ADDRESS(prcOut, CRectFloat64);

    prcOut->left = rcIn.m_Xmin;
    prcOut->right = rcIn.m_Xmax;
    prcOut->top = rcIn.m_Ymax;
    prcOut->bottom = rcIn.m_Ymin;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CShpFileHeader class
//

// constructor
CShpFileHeader::CShpFileHeader() : m_bLoaded(false)
{
}

// destructor
CShpFileHeader::~CShpFileHeader()
{
}

// header loading
void CShpFileHeader::Load(CLoadArchiveI& ar) // exception
{
    m_bLoaded = false;

    // to move file pointer on the begging
    INT32 nNewPos;
    ar.Seek(INT32(0), QArcOffset::begin, &nNewPos); // exception
    VRF_FORMAT(nNewPos == 0); // exception. We didn't move the pointer to the begging

    SShpFileHeader header;
    header.m_boundingBox.SetEmpty();

    UINT32 nRead;
    ar.Load(&header, sizeof(header), &nRead); // exception
    VRF_FORMAT(nRead == sizeof(header)); // exception

    header.NormalizeStruct(); // normalize byte order of the structure

    m_fileCode = header.m_fileCode;
    m_version = header.m_version;
    m_shapeType = header.m_shapeType;

    m_fileLength = header.m_fileLength * 2; // header.m_fileLength in 16-bit words

    if ( m_fileLength == sizeof(SShpFileHeader) )
    {
       NOT_TESTED1(_PAVEL_); // never tested
       m_bndBox.SetEmpty(); // empty file, fix bounding box
    }

    else
       _Convert(header.m_boundingBox, &m_bndBox);

    m_bLoaded = true;
}

// helpers for header validation
static bool _CheckShapeType(INT32 shType)
{
    return (shType == SH_POINT || shType == SH_ARC || 
            shType == SH_POLYGON || shType == SH_MULTIPOINT);
}

/*static*/ bool CShpFileHeader::CheckShpHeader(const CShpFileHeader* pHeader)
{
    ASSERT_ADDRESS(pHeader, CShpFileHeader);
    ASSERT(pHeader->IsLoaded());
    
    if ( pHeader->m_fileCode != SH_MAGICDWORD )
        return false;

    if ( pHeader->m_version != SH_VERSION )
       return false;

    if ( pHeader->m_fileLength < sizeof(SShpFileHeader) )
       return false;

    if ( !_CheckShapeType(pHeader->m_shapeType) )
       return false;

    return true;
}

/*static*/ bool CShpFileHeader::CheckShxHeader(const CShpFileHeader* pHeader)
{
    return CheckShpHeader(pHeader); // the same header format for .shp and .shx
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CShxRecordHeader class
//

// constructor/destructor
CShxRecordHeader::CShxRecordHeader() : m_bLoaded(false)
{
}

CShxRecordHeader::~CShxRecordHeader()
{
}

// header loading. Can be called several times.
void CShxRecordHeader::Load(CLoadArchiveI& ar, UINT32 nRec) // exception
{
    m_bLoaded = false;

    UINT32 nPos = sizeof(SShpFileHeader) + nRec * sizeof(SShxRecordHeader);
    VRF_FORMAT(nPos <= INT32_MAX); // exception. Limitation of seek function

    // to move the file pointer on required record
    INT32 nNewPos;
    ar.Seek(INT32(nPos), QArcOffset::begin, &nNewPos); // exception
    VRF_FORMAT(nNewPos == INT32(nPos)); // exception. We didn't move file pointer

    UINT32 nRead;
    SShxRecordHeader recH;

     // read record header
    ar.Load(&recH, sizeof(recH), &nRead); // exception
    VRF_FORMAT(nRead == sizeof(recH)); // exception

    recH.NormalizeStruct(); // normalize byte order of the structure

    INT32 nOffset = recH.m_offset; // in 16-bit words
    INT32 nLength = recH.m_contentLength; // in 16-bit words

    VRF_FORMAT(nOffset >= (sizeof(SShpFileHeader) / 2) && nLength >= 0); // exception
    VRF_FORMAT(nOffset <= (INT32_MAX / 2) && nLength <= (INT32_MAX / 2)); // exception

    m_offset = nOffset * 2; // in bytes
    m_contentLength = nLength * 2; // in bytes

    m_bLoaded = true;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CShpRecordHeader class
//

// constructor/destrcutor
CShpRecordHeader::CShpRecordHeader(INT32 shapeType) : m_bLoaded(false), 
                                                      m_shapeTypeAsked(shapeType)
{
}

CShpRecordHeader::~CShpRecordHeader()
{
}

// main interface
void CShpRecordHeader::Load(CLoadArchiveI& ar, INT32 nOffset) // exception
{
    m_bLoaded = false;

    VRF_FORMAT(nOffset >= sizeof(SShpFileHeader) && nOffset <= INT32_MAX); // exception

    // to move the file pointer on required offset
    INT32 nNewPos;
    ar.Seek(nOffset, QArcOffset::begin, &nNewPos); // exception
    VRF_FORMAT(nNewPos == nOffset); // exception. We didn't move file pointer

    UINT32 nRead; // number of read bytes
    SShpRecordHeader recH;

    ar.Load(&recH, sizeof(recH), &nRead); // exception
    VRF_FORMAT(nRead == sizeof(recH)); // exception. We couldn't read entire record header

    recH.NormalizeStruct(); // normalize byte order in the structure
    INT32 nRec = recH.m_recordNumber - 1;

    VRF_FORMAT(nRec >= 0); // exception
    m_nRecord = nRec;

    VRF_FORMAT(recH.m_shapeType == m_shapeTypeAsked || recH.m_shapeType == SH_NULL); // exception
    m_shapeType = recH.m_shapeType;

    VRF_FORMAT(recH.m_contentLength >= 0); // exception
    INT32 nContLen = recH.m_contentLength; // length of whole record in 16-bit words

    VRF_FORMAT(nContLen > 0 && nContLen <= (INT32_MAX / 2)); // exception
    nContLen *= 2; // record length in bytes

    VRF_FORMAT(nContLen >= sizeof(recH.m_shapeType)); // exception
    nContLen -= sizeof(recH.m_shapeType); // gets length of pure data

    if ( m_shapeType == SH_NULL )
    {
        // null shape record always has 0 points length
        m_nLength = 0;
        m_nDataOffset = nOffset + sizeof(recH);

        m_bndBox.SetEmpty();
    }
    else
    {
        INT32 nOurContLen = nContLen;
        _CheckAndAdjustContentsLen(&nContLen); // exception

        ASSERT(nOurContLen >= nContLen); // derived class must subtract
        ASSERT(nContLen > 0); // check derived class

        m_nLength = nContLen; // pure data length without header and bounding box

        INT32 nDiff = nOurContLen - nContLen; // offset of numPart, numPoints or point
        m_nDataOffset = nOffset + sizeof(recH) + nDiff;

        _GetBoundingBox(ar, &m_bndBox); // exception
    }

    m_nRecOffset = nOffset;
    m_bLoaded = true;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CShapeHeaderPoint class
//

// constructor
CShapeHeaderPoint::CShapeHeaderPoint(INT32 shapeType) : CShpRecordHeader(shapeType)
{
    ASSERT(shapeType == SH_POINT); // is used only for point
}

// hooks from base class
void CShapeHeaderPoint::_CheckAndAdjustContentsLen(INT32* pnContLen) // exception
{
    ASSERT_ADDRESS(pnContLen, INT32);

    VRF_FORMAT(*pnContLen == sizeof(SShapePoint)); // exception. We only have point in contents
}

void CShapeHeaderPoint::_GetBoundingBox(CLoadArchiveI& ar, CRectFloat64* pRect) // exception
{
    ASSERT_ADDRESS(pRect, CRectFloat64);

    UINT32 nRead; // number of read bytes
    SShapePoint pt;

    ar.Load(&pt, sizeof(pt), &nRead); // exception
    VRF_FORMAT(nRead == sizeof(pt)); // exception. We couldn't read entire point

    pt.NormalizeStruct(); // normalize byte order in the structure

    pRect->left = pRect->right = pt.x;
    pRect->top = pRect->bottom = pt.y;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CShapeHeaderNotPoint class
//

// constructor
CShapeHeaderNotPoint::CShapeHeaderNotPoint(INT32 shapeType) : CShpRecordHeader(shapeType)
{
    ASSERT(shapeType == SH_POLYGON || shapeType == SH_ARC); // is used only for such types
}

// hooks from base class
void CShapeHeaderNotPoint::_CheckAndAdjustContentsLen(INT32* pnContLen) // exception
{
    ASSERT_ADDRESS(pnContLen, INT32);

    VRF_FORMAT(*pnContLen >= sizeof(SBoundBox) + 2 * sizeof(SShapePoint)); // exception. 
       // at least two points in contents

    *pnContLen -= sizeof(SBoundBox);
}

void CShapeHeaderNotPoint::_GetBoundingBox(CLoadArchiveI& ar, CRectFloat64* pRect) // exception
{
    ASSERT_ADDRESS(pRect, CRectFloat64);

    UINT32 nRead; // number of read bytes
    SBoundBox bb;

    ar.Load(&bb, sizeof(bb), &nRead); // exception
    VRF_FORMAT(nRead == sizeof(bb)); // exception. We couldn't read entire bounding box

    bb.NormalizeStruct(); // normalize byte order in the structure
    _Convert(bb, pRect);
}
