/////////////////////////////////////////////////////////////////////////////////////////
// maptypecnv.h
//
// map type converters implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __MAPTYPECNV_H_
#define __MAPTYPECNV_H_

#include "maptypes.h"

// forward declaration
class CMapShape;

//
// helpers for map type converters
//
// all following functions copy simple map types to the base shape type

NOTW bool MapType2Shape(const CMapPoint& point, CP<CMapShape>* pcpShape);
NOTW bool MapType2Shape(const CMapLine& line, CP<CMapShape>* pcpShape);
NOTW bool MapType2Shape(const CMapRect& rect, CP<CMapShape>* pcpShape);
NOTW bool MapType2Shape(const CMapCircle& circle, CP<CMapShape>* pcpShape);
NOTW bool MapType2Shape(const CMapRing& ring, CP<CMapShape>* pcpShape);
NOTW bool MapType2Shape(const CMapCross& rCross, CP<CMapShape>* pcpShape);
NOTW bool MapType2Shape(const CMapPie& pie, CP<CMapShape>* pcpShape);
NOTW bool MapType2Shape(const CMapTAComposite& TAComposite, CP<CMapShape>* pcpShape);

#endif // __MAPTYPECNV_H_
