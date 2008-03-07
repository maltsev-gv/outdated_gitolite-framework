/////////////////////////////////////////////////////////////////////////////////////////
// mapshpim.h
//
// map shape implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __MAPSHPIM_H_
#define __MAPSHPIM_H_

#include "mapshapes.h"

//
// CMapShapeIm class
//

template<class TBase, class TType>
class CMapShapeIm : public TBase
{
public:
    // constructor/destructor
    NOTW CMapShapeIm() {}
    NOTW ~CMapShapeIm() {}

    // second level initialization
    NOTW void Set(const TType& t) { ASSERT(t.IsEmpty() == false); m_t = t; }

    // specific interface
    virtual NOTW const TType& GetShape() const { ASSERT(m_t.IsEmpty() == false); return m_t; }

private:
    TType m_t;
};

//
// CMapPointShapeIm class
//

class CMapPointShapeIm : public CMapShapeIm<CMapPointShape, CMapPoint>
{
};

//
// CMapLineShapeIm class
//

class CMapLineShapeIm : public CMapShapeIm<CMapLineShape, CMapLine>
{
};

//
// CMapRectShapeIm class
//

class CMapRectShapeIm : public CMapShapeIm<CMapRectShape, CMapRect>
{
};

//
// CMapCircleShapeIm class
//

class CMapCircleShapeIm : public CMapShapeIm<CMapCircleShape, CMapCircle>
{
};

//
// CMapRingShapeIm class
//

class CMapRingShapeIm : public CMapShapeIm<CMapRingShape, CMapRing>
{
};

//
// CMapRingShapeIm class
//

class CMapCrossShapeIm : public CMapShapeIm<CMapCrossShape, CMapCross>
{
};

//
// CMapPieShapeIm class
//

class CMapPieShapeIm : public CMapShapeIm<CMapPieShape, CMapPie>
{
};

//
// CMapTACompositeShapeIm class
//

class CMapTACompositeShapeIm : public CMapShapeIm<CMapTACompositeShape, CMapTAComposite>
{
};


#endif // __MAPSHPIM_H_
