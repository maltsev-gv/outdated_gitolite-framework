/////////////////////////////////////////////////////////////////////////////////////////
// shpdb.h
//
// shape file database access classes
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __SHPDB_H_
#define __SHPDB_H_

#include "shpdbh.h"

// forward declaration
class CShapeF64I;
class CFileArchiveIm;

//
// CShapeOffsetAndLength class
//

class CShapeOffsetAndLength
{
public:
    INT32 m_nOffset;
    INT32 m_nLength; // this length doesn't include record header
};

//
// CIndexDatabase class
//
// implementation reader of .shx index file

class CIndexDatabase
{
public:
    // constructor/destructor
    NOTW CIndexDatabase();
    NOTW ~CIndexDatabase(); // calls Close inside

    // second level initialization. Current version supports read only. Don't call at the second 
    // time if the first calling was successful. If open didn't work object gets in uninitialized 
    // state
    void Open(LPCTSTR lpszFileName); // exception

    // main interface
    void GetShapeInfo(UINT32 nRec, CShapeOffsetAndLength* pShape); // exception. Asserts if nRec 
        // is incorrect

    NOTW UINT32 GetRecordsNumber() const;
    NOTW void Close(); // nothing happens if file wasn't opened

private:
    // helpers
    NOTW bool _IsOpen() const { return m_pShxFile != 0; }

private:
    CFileArchiveIm* m_pShxFile;
    UINT32 m_nRecords;
};

//
// CShapeDatabase class
//
// implementation of reader of .shp main file, using of reader of .shx files. WARNING: reading
// of multi-points is not supported. Now just implemented reading of point, arcs and polygons

class CShapeDatabase
{
    // consts
    static const TCHAR m_szSHP_EXT[]; // main file extension ".shp"
    static const TCHAR m_szSHX_EXT[]; // index file extension ".shx"

public:
    // constrcutor/destructor
    NOTW CShapeDatabase();
    NOTW ~CShapeDatabase();

    // second level initialization. Current version supports only read-only. If open didn't 
    // work object gets in in uninitialized state. lpcszFileName defines the name of main file.
    // May not be called several times
    void Open(LPCTSTR lpcszFileName); // exception

    // object type
    NOTW UINT32 GetShapeType() const; // returns the same type as in the header, const values 
        // are in shptypes.h file. We don't support different record shape types in a file, 
        // all records have the same type as in header. TODO: to return enumerator of shape 
        // type instead of UINT32

    // map extent
    NOTW void GetBoundBox(CRectFloat64* pRect) const; // if file is empty then pRectwill be 
        // empty rect. pRect is returned as it's in shp file.

    // record functions
    NOTW UINT32 GetRecordsNumber() const; // may not change dynamically
    //CRectFloat64 GetRecordBound(UINT32 nRec); // exception. Fast access to the bounding box 
        // of the record without shape data loading. This function is more light than the 
        // function below, and better to use if you need a bound box only and don't need 
        // shape
    CP<CShapeF64I> GetRecord(UINT32 nRec); // exception. Allocates and fills record handle 
       // with data from nRec record of shape file.  You can allocate as many records as you 
       // need, but free the record as soon as you don't need by making control pointer NULL. 

private:
    // helpers
    NOTW void _CloseFiles(); // closes all open files
    NOTW bool _IsOpen() const { return m_pShpFile != 0; }

private:
    // shx file
    CIndexDatabase m_shxDB;

    // shp file
    CFileArchiveIm* m_pShpFile;

    CShpFileHeader m_shpHeader;
};

#endif // __SHPDB_H_
