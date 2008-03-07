/////////////////////////////////////////////////////////////////////////////////////////////////
// shptypes.h
//
// the file contains the low level format constants
/////////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __SHPTYPES_H_
#define __SHPTYPES_H_

// shape object constants
const INT32 SH_NULL = 0; // special case, can't be type of the file, but can be type of
   // the shape to indicate null shape
const INT32 SH_POINT = 1;
const INT32 SH_ARC = 3;
const INT32 SH_POLYGON = 5;
const INT32 SH_MULTIPOINT = 8;

// shape file constants
const INT32 SH_MAGICDWORD = 9994L; // SHAPE file magic dword. During reading or writing 
  // will be transformed to BIG ENDIAN notation
const INT32 SH_VERSION = 1000L; // version number of .shp files which we support

#endif // __SHPTYPES_H_



