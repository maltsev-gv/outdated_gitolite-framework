/////////////////////////////////////////////////////////////////////////////////////////
// shpdbh.h
//
// helpers for shape components access
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __SHPDBH_H_
#define __SHPDBH_H_

// forward declaration
class CLoadArchiveI;

//
// CShpFileHeader class. Loader of main file header
//
// is used to load header of .shx and .shp files. Better to use such helpers instead of 
// direct using of SShpFileHeader, because the loader normalizes loaded data

class CShpFileHeader
{
public:
    // constructor/destructor
    NOTW CShpFileHeader();
    NOTW ~CShpFileHeader();

    // header loading. Can be called several times.
    void Load(CLoadArchiveI& ar); // exception. Doesn't check header in any way

    // helpers
    NOTW bool IsLoaded() const { return m_bLoaded; }

    // static helpers
    static NOTW bool CheckShpHeader(const CShpFileHeader* pHeader);
    static NOTW bool CheckShxHeader(const CShpFileHeader* pHeader);

public:
    // file header data
    INT32 m_fileCode; // magic dword
    INT32 m_version;
    INT32 m_shapeType;

    INT32 m_fileLength; // length in bytes
    CRectFloat64 m_bndBox; // bounding box

private:
    bool m_bLoaded; // false if header wasn't yet loaded
};

//
// CShxRecordHeader class. Loader of record header of shx file
//
// is used to load header of .shx records. Better to use such helpers instead of direct 
// using of SShxRecordHeader, because the loader normalizes loaded data

class CShxRecordHeader
{
public:
    // constructor/destructor
    NOTW CShxRecordHeader();
    NOTW ~CShxRecordHeader();

    // header loading. Can be called several times.
    void Load(CLoadArchiveI& ar, UINT32 nRec); // exception. Don't check nRec, has to be 
        // checked before

    // helpers
    NOTW bool IsLoaded() const { return m_bLoaded; }

public:
    // record header data
    INT32 m_offset; // in bytes
    INT32 m_contentLength; // in bytes

private:
    bool m_bLoaded; // false if header wasn't yet loaded
};

//
// CShpRecordHeader class
//
// is used to load header of .shp records. Better to use such helpers instead of direct 
// using of SShxRecordHeader, because the loader normalizes loaded data

class CShpRecordHeader
{
public:
    // constructor/destructor
    NOTW CShpRecordHeader(INT32 shapeType); // shapeType is the type your shape file has, 
        // or you want to check if shape has it. Shape type filled in CShapeHeaderData will 
        // be equal to it or NULL shape.
    virtual NOTW ~CShpRecordHeader();

    // main interface
    void Load(CLoadArchiveI& ar, INT32 nOffset); // exception. Can be called several times.
        // Checks header components.

public:
    // shape record data
    INT32 m_nRecord; // 0 based record number
    INT32 m_nRecOffset; // offset of this record
    INT32 m_nLength; // length of whole shape record data excluding header and bounding box.
        // Can be 0 for null if null shape.
    INT32 m_nDataOffset; // offset of object numPart, numPoints or point. Points to next
        // shape record for null shapes

    CRectFloat64 m_bndBox; // must be empty for NULL shape.

    INT32 m_shapeType; // shape object type. WARNING: must be equal to file shape type, 
        // except that a record may be NULL shape.

protected:
    // hooks to derived classes
    virtual void _CheckAndAdjustContentsLen(INT32* pnContLen) = 0; // exception. Called to
       // adjust to get actual points length, not called for null shapes.
    virtual void _GetBoundingBox(CLoadArchiveI& ar, CRectFloat64* pRect) = 0; // exception.
       // pFile offset stays just after record header.

    // helpers to derived classes
    NOTW INT32 _GetAskedShapeType() { return m_shapeTypeAsked; }

private:
    bool m_bLoaded; // if false all the data is invalid
    INT32 m_shapeTypeAsked; // the shape type of the entire file
};

//
// CShapeHeaderPoint class
//
// is used for loading of shape point header

class CShapeHeaderPoint : public CShpRecordHeader
{
public:
    // constructor/destrcutor
    NOTW CShapeHeaderPoint(INT32 shapeType);
    virtual NOTW ~CShapeHeaderPoint() {}

protected:
    // hooks from base class
    virtual void _CheckAndAdjustContentsLen(INT32* pnContLen); // exception
    virtual void _GetBoundingBox(CLoadArchiveI& ar, CRectFloat64* pRect); // exception
};

//
// CShapeHeaderNotPoint class
//
// is used for loading of shape arc and polygon header

class CShapeHeaderNotPoint : public CShpRecordHeader
{
public:
    // constructor
    NOTW CShapeHeaderNotPoint(INT32 shapeType);

protected:
    // hooks from base class
    virtual void _CheckAndAdjustContentsLen(INT32* pnContLen); // exception
    virtual void _GetBoundingBox(CLoadArchiveI& ar, CRectFloat64* pRect); // exception
};

#endif __SHPDBH_H_
