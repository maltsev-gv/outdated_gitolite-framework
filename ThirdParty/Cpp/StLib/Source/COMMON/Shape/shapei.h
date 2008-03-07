//////////////////////////////////////////////////////////////////////////////////////////////
// shapei.h
//
// interface of non-projected shape
//////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __SHAPEI_H_
#define __SHAPEI_H_

//
// EShapeType enum
//

enum EShapeType
{
    ST_Unknown    = 0,
    ST_Point      = 1,
    ST_MultiPoint = 2,
    ST_Arc        = 3,
    ST_Polygon    = 4
};

//
// CShapeF64I class
//

class CShapeF64I
{
public:
    // shape bounding box. Returns bounding box of the entire record. Can be empty if shape
    // is null, in this case IsNull has to return true
    virtual NOTW void GetBoundingBox(CRectFloat64* pRect) const = 0;

    virtual NOTW bool IsNull() const = 0; // shape can be null, that means shape contains no 
        // points

    // shape type
    virtual NOTW EShapeType GetShapeType() const = 0;

    // object groups and points.
    virtual NOTW UINT32 GetGroupsNumber() const = 0; // this value must be >= 1 for non-null
        // shapes and 0 for null shapes
    virtual NOTW UINT32 GetGroupPoints(UINT32 nGroup) = 0; // This value must be >= 1. Asserts 
        // if nGroup is wrong. May not be called for null shapes
    virtual NOTW UINT32 GetTotalPointsNumber() const = 0; // this value must be >= 1 for
        // non-null shapes and 0 for null shapes

    // read data in chunks. Points in chunks go through all groups and in the order of groups
    // is specified by above functions.
    virtual NOTW UINT32 BestChunkSize() = 0; // returns best chunk that may be the same as
        // chunks used under the implementation. If chunk size doesn't really much affect speed,
        // supply some value > 0.
    virtual NOTW bool GetShapePoints(UINT32 nPtFrom, CPointFloat64* pPoints, 
                                                     UINT32 nPoints, UINT32* pnPoints) = 0;
        // returns points in the range [nPtFrom, nPtFrom + nPoints - 1]. If the range is 
        // greater then real points number then *pnPoints is filled with number of points
        // really read. WARNING: doesn't support reading of zero records number. May not 
        // be called for null shapes, asserts if shape is null. Returns false f some error 
        // occurs

    // fast shape data access
    virtual NOTW bool GetShapeData(const CPointFloat64** ppPoints) = 0;
        // returns array of all shape points. Number of points in the array is equal to 
        // total points number. Don't hold returned pointer after death of this object. 
        // May not be called for null shapes, asserts if shape is null
};

#endif // __SHAPEI_H_
