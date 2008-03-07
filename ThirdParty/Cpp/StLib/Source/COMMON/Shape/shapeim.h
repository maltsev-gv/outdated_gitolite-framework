/////////////////////////////////////////////////////////////////////////////////////////
// shapeim.h
//
// shape file record implemenation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __SHAPEIM_H_
#define __SHAPEIM_H_

#include "shapei.h"
#include "shpdbh.h"
#include "shptypes.h"

// forward declaration
class CLoadArchiveI;

//
// CShapeRecordCommon class
//
// Common part of shape records

class CShapeRecordCommon : public CShapeF64I
{ 
public:
    // constructor/destructor
    NOTW CShapeRecordCommon();
    NOTW ~CShapeRecordCommon();

    // second level Init. Can be called again even if exception occured. Shape in the file
    // must be either the same as in the main file or null.
    void Init(CLoadArchiveI& ar, INT32 nOffset); // exception

protected:
    // helpers and hooks for derived classes
    virtual NOTW CShpRecordHeader* _GetHeaderReader() = 0; // returns specific header reader.
    virtual NOTW bool _CheckShapeType(INT32 shpType) = 0; 

    // helpers for derived classes
    NOTW void _GetBoundingBox(CRectFloat64* pRect) const;
    NOTW bool _IsNull() const { ASSERT(m_bInited); return (m_shpType == SH_NULL); }

    NOTW INT32 _GetRecLength() const { ASSERT(m_bInited); return m_nLength; }
    NOTW INT32 _GetDataOffset() const { ASSERT(m_bInited); return m_nDataOffset; }
    NOTW INT32 _GetActualShapeType() const { return m_shpType; }

private:
    bool m_bInited; // if false all members below are not initted

    INT32 m_nRecord; // 0 based record number
    INT32 m_nLength; // length of whole shape record excluding CShapeHeader
    INT32 m_nDataOffset; // offset of object numPart, numPoints or point.

    CRectFloat64 m_bndBox; // bounding box of the record

    INT32 m_shpType; // actual shape type loaded from record contents, has to be converted to
        // EShapeType
};

//
// CShapeRecordPoint class
//
// Reads shape points from a shape file
//

class CShapeRecordPoint : public CShapeRecordCommon, public CAutoDelImpl<CShapeRecordPoint>
{ 
public:
    // constructor/destructor
    NOTW CShapeRecordPoint();
    NOTW ~CShapeRecordPoint();

    // second level Init. Can be called again even if exception occured
    void Init(CLoadArchiveI& ar, INT32 nOffset); // exception

    // CShapeF64I interface
    virtual NOTW void GetBoundingBox(CRectFloat64* pRect) const;
    virtual NOTW bool IsNull() const;

    // shape type. WARNING: not implemented yet
    virtual NOTW EShapeType GetShapeType() const { ASSERT(false); return ST_Unknown; }

    // object groups and points
    virtual NOTW UINT32 GetGroupsNumber() const;
    virtual NOTW UINT32 GetGroupPoints(UINT32 nGroup);
    virtual NOTW UINT32 GetTotalPointsNumber() const;

    // read data in chunks
    virtual NOTW UINT32 BestChunkSize();
    virtual NOTW bool GetShapePoints(UINT32 nPtFrom, CPointFloat64* pPoints, 
                                                     UINT32 nPoints, UINT32* pnPoints);

    // fast shape data access
    virtual NOTW bool GetShapeData(const CPointFloat64** ppPoints);

protected:
    // hooks for base class
    virtual NOTW CShpRecordHeader* _GetHeaderReader() { return &m_header; }
    virtual NOTW bool _CheckShapeType(INT32 shpType); 

private:
    CPointFloat64 m_point; // this is our data buffer for fast access
    CShapeHeaderPoint m_header;

    bool m_bInited; // true if Init was called successfully

    UINT32 m_nGroups;
    UINT32 m_nPoints;
};

//
// CShapeRecordArcPoly class
//
// reads shape arcs and polygons from a shape file. Don't use chunk mechanism, just loads 
// all points from file into memory

class CShapeRecordArcPoly : public CShapeRecordCommon, public CAutoDelImpl<CShapeRecordArcPoly>
{
public:
    // constructor/destructor
    NOTW CShapeRecordArcPoly(INT32 shpType);
    NOTW ~CShapeRecordArcPoly();

    // second level Init. Can be called again even if exception occured
    void Init(CLoadArchiveI& ar, INT32 nOffset); // exception

    // CShapeF64I interface
    virtual NOTW void GetBoundingBox(CRectFloat64* pRect) const;
    virtual NOTW bool IsNull() const;

    // shape type. WARNING: not implemented yet
    virtual NOTW EShapeType GetShapeType() const { ASSERT(false); return ST_Unknown; }

    // object groups and points
    virtual NOTW UINT32 GetGroupsNumber() const;
    virtual NOTW UINT32 GetGroupPoints(UINT32 nGroup);
    virtual NOTW UINT32 GetTotalPointsNumber() const;

    // read data in chunks
    virtual NOTW UINT32 BestChunkSize();
    virtual NOTW bool GetShapePoints(UINT32 nPtFrom, CPointFloat64* pPoints, 
                                                     UINT32 nPoints, UINT32* pnPoints);

    // fast shape data access
    virtual NOTW bool GetShapeData(const CPointFloat64** ppPoints);

protected:
    // hooks for base class
    virtual NOTW CShpRecordHeader* _GetHeaderReader() { return &m_header; }
    virtual NOTW bool _CheckShapeType(INT32 shpType);

private:
    INT32 m_shpType; // file shape type used to create this object (may be different from
       // actual if actual is null).

    CShapeHeaderNotPoint m_header;

    // buffers
    CArray<INT32, INT32> m_parts; // buffer with parts points numbers
    CArray<CPointFloat64, CPointFloat64&> m_points;

    bool m_bInited; // true if second level Init worked

    INT32 m_nParts; // number of parts in the record
    INT32 m_nPoints; // total number of points in the record
};

//
// CShapeRecordFactory class
//

class CShapeRecordFactory
{
public:
    // constructor
    NOTW CShapeRecordFactory();
    
    // creation of record. Null shapes are not supported as shapeType. Creation can be done 
    // many times
    CP<CShapeF64I> CreateRecord(INT32 shapeType, CLoadArchiveI& ar, INT32 nOffset); // exception
};

#endif // __SHAPEIM_H_
