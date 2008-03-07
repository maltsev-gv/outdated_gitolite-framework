/////////////////////////////////////////////////////////////////////////////////////////
// shpdbll.h
//
// the file contains the low level format structures, functions
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __SHPDBLL_H_
#define __SHPDBLL_H_

#pragma pack(push)
#pragma pack(1)

//
// SBoundBox structure
//

struct SShapePoint
{
    FLOAT64 x; // Little Endian
    FLOAT64 y; // Little Endian
    
    // bytes order normalization of struct members
    NOTW void NormalizeStruct();
};

//
// SBoundBox structure
//

struct SBoundBox
{   
    // bounding box coordinates
    FLOAT64 m_Xmin; // Little Endian
    FLOAT64 m_Ymin; // Little Endian
    FLOAT64 m_Xmax; // Little Endian
    FLOAT64 m_Ymax; // Little Endian

    // methods
    bool NOTW IsEmpty() const;
    void NOTW SetEmpty();

    // bytes order normalization of struct members
    NOTW void NormalizeStruct();
};

//
// SShpFileHeader structure
//
// main file header for .shp and .shx files (.shp and .shx files has the same header formats)
//
// WARNING: We don't support latest 3D shape except null shapes. It just reserves space under 
// Measured or Z type. Bounding box maybe wrong if shape file is empty

struct SShpFileHeader
{
    INT32 m_fileCode;   // WARNING: Big Endian. Magic word
    INT32 m_unused1[5]; // WARNING: Big Endian
    INT32 m_fileLength; // WARNING: Big Endian. Length in 16-bit words
    INT32 m_version;    // Little Endian 

    INT32 m_shapeType;       // Little Endian.
    SBoundBox m_boundingBox; // Little Endian Actual extent of the shapes in the file

    INT32 m_unused2[8];      // reserved space under Measured or Z type

    // bytes order normalization of struct members
    NOTW void NormalizeStruct();
};

//
// SShpRecordHeader structure
//
// record header in .shp file. WARNING: in this version of shape reader we support only the 
// records with types are equal to type of entire shape file

struct SShpRecordHeader
{
    INT32 m_recordNumber;  // WARNING: Big Endian number of attribute record in .dbf file 
        // (1 based)
    INT32 m_contentLength; // WARNING: Big Endian. Entire record's length in 16-bit words.
        // Such length doesn't include length of the records header but includes length of 
        // m_shapeType. For getting length of pure shape data subtract the m_shapeType length

    INT32 m_shapeType; // WARNING: Little Endian. May not be different from shape type of the
        // whole file

    // byte order normalization of struct members
    NOTW void NormalizeStruct();
};

//
// SShxRecordHeader structure
//
// record header in .shx file 
//

struct SShxRecordHeader
{
    INT32 m_offset;        // WARNING: Big Endian
    INT32 m_contentLength; // WARNING: Big Endian

    // bytes order normalization of struct members
    NOTW void NormalizeStruct();
};

#pragma pack(pop)

#include "shpdbll.inl"

#endif // __SHPDBLL_H_



