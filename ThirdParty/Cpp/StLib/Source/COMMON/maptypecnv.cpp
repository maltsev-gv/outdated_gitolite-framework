/////////////////////////////////////////////////////////////////////////////////////////
// maptypecnv.cpp
//
// map type converters implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "maptypecnv.h"
#include "mapshpim.h"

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
// static helpers
//

template<class TMapType, class TMapShapeImpl>
static NOTW bool __WrapType(const TMapType& type, CAutoDelWrap<TMapShapeImpl>** ppImpl)
{
    ASSERT_ADDRESS(ppImpl, CAutoDelWrap<TMapShapeImpl>*);

    bool bRes = false;
TRY
{
    CAutoDelWrap<TMapShapeImpl>* pWrapper = new CAutoDelWrap<TMapShapeImpl>(TRUE); // exception
    pWrapper->Set(type);

    *ppImpl = pWrapper;
    bRes = true;
}
END_TRY

    return bRes;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// helpers for map type converters
//

bool MapType2Shape(const CMapPoint& point, CP<CMapShape>* pcpShape)
{
    ASSERT(point.IsEmpty() == false); // we can't convert empty point
    ASSERT_ADDRESS(pcpShape, CP<CMapShape>);

    CAutoDelWrap<CMapPointShapeIm>* pWrapper;
    if ( !__WrapType(point, &pWrapper) )
        return false;

    *pcpShape = CP<CMapShape>(pWrapper);
    return true;
}

bool MapType2Shape(const CMapLine& line, CP<CMapShape>* pcpShape)
{
    ASSERT(line.IsEmpty() == false); // we can't convert empty line
    ASSERT_ADDRESS(pcpShape, CP<CMapShape>);

    CAutoDelWrap<CMapLineShapeIm>* pWrapper;
    if ( !__WrapType(line, &pWrapper) )
        return false;

    *pcpShape = CP<CMapShape>(pWrapper);
    return true;
}

bool MapType2Shape(const CMapRect& rect, CP<CMapShape>* pcpShape)
{
    ASSERT(rect.IsEmpty() == false); // we can't convert empty rect
    ASSERT_ADDRESS(pcpShape, CP<CMapShape>);

    CAutoDelWrap<CMapRectShapeIm>* pWrapper;
    if ( !__WrapType(rect, &pWrapper) )
        return false;

    *pcpShape = CP<CMapShape>(pWrapper);
    return true;
}

bool MapType2Shape(const CMapCircle& circle, CP<CMapShape>* pcpShape)
{
    ASSERT(circle.IsEmpty() == false); // we can't convert empty circle
    ASSERT_ADDRESS(pcpShape, CP<CMapShape>);

    CAutoDelWrap<CMapCircleShapeIm>* pWrapper;
    if ( !__WrapType(circle, &pWrapper) )
        return false;

    *pcpShape = CP<CMapShape>(pWrapper);
    return true;
}

bool MapType2Shape(const CMapRing& ring, CP<CMapShape>* pcpShape)
{
    ASSERT(ring.IsEmpty() == false); // we can't convert empty ring
    ASSERT_ADDRESS(pcpShape, CP<CMapShape>);

    CAutoDelWrap<CMapRingShapeIm>* pWrapper;
    if ( !__WrapType(ring, &pWrapper) )
        return false;

    *pcpShape = CP<CMapShape>(pWrapper);
    return true;
}

bool MapType2Shape(const CMapCross& rCross, CP<CMapShape>* pcpShape)
{
    ASSERT(rCross.IsEmpty() == false); // we can't convert empty ring
    ASSERT_ADDRESS(pcpShape, CP<CMapShape>);

    CAutoDelWrap<CMapCrossShapeIm>* pWrapper;
    if ( !__WrapType(rCross, &pWrapper) )
        return false;

    *pcpShape = CP<CMapShape>(pWrapper);
    return true;
}

bool MapType2Shape(const CMapPie& pie, CP<CMapShape>* pcpShape)
{
    ASSERT(pie.IsEmpty() == false); // we can't convert empty pie
    ASSERT_ADDRESS(pcpShape, CP<CMapShape>);

    CAutoDelWrap<CMapPieShapeIm>* pWrapper;
    if ( !__WrapType(pie, &pWrapper) )
        return false;

    *pcpShape = CP<CMapShape>(pWrapper);
    return true;
}

bool MapType2Shape(const CMapTAComposite& pie, CP<CMapShape>* pcpShape)
{
    ASSERT(pie.IsEmpty() == false); // we can't convert empty pie
    ASSERT_ADDRESS(pcpShape, CP<CMapShape>);

    CAutoDelWrap<CMapTACompositeShapeIm>* pWrapper;
    if ( !__WrapType(pie, &pWrapper) )
        return false;

    *pcpShape = CP<CMapShape>(pWrapper);
    return true;
}
