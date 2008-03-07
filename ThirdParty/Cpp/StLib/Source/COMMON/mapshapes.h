/////////////////////////////////////////////////////////////////////////////////////////
// mapshapes.h
//
// map shape declaration based on visitors technology
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __MAPSHAPES_H_
#define __MAPSHAPES_H_

#include "maptypecnv.h"

// type declaration
typedef UINT32 CMapShapeID;

// forward declaration
class CMapShapeVisitor;

//
// CMapShape class
//

class CMapShape
{
public:
    // virtual destructor
    virtual NOTW ~CMapShape(){}

    // main interface
    virtual NOTW CMapShapeID GetShapeID() const = 0;
    virtual NOTW bool Visit(CMapShapeVisitor* pVisitor) = 0; // returns false if visit was
        // unsuccessful
};

//
// CMapShapeL class
//

template<class TClass, class TType>
class CMapShapeL : public CMapShape
{
public:
    virtual NOTW bool Visit(CMapShapeVisitor* pVisitor);
    static NOTW bool ConvertToShape(CMapShape* pInType, TClass** ppOutType);

    // specific interface
    virtual NOTW const TType& GetShape() const = 0;
};

// CMapShape interface implementation
template<class TClass, class TType>
bool CMapShapeL<TClass, TType>::Visit(CMapShapeVisitor* pVisitor)
{
    ASSERT_ADDRESS(pVisitor, CMapShapeVisitor);
    return pVisitor->Visit(static_cast<TClass*>(this)); // must be derived
}

template<class TClass, class TType>
/*static*/ bool CMapShapeL<TClass, TType>::ConvertToShape(CMapShape* pInType,
                                                          TClass** ppOutType)
{
    ASSERT_ADDRESS(pInType, CMapShape);
    ASSERT_ADDRESS(ppOutType, TClass*);

    if ( pInType->GetShapeID() == TClass::StGetShapeID() )
    {
       ASSERT_ADDRESS(pInType, TClass);
       *ppOutType = static_cast<TClass*>(pInType);
       return true;
    }

    else
       return false;
}

//
// DEFINE_NEW_SHAPE_TYPE macro
//

#define DEFINE_NEW_SHAPE_TYPE(CLASS_NAME, CLASS_ID, TYPE)\
class CLASS_NAME : public CMapShapeL<CLASS_NAME, TYPE>\
{\
public:\
    /* definition of map class type*/\
    typedef TYPE TMapType;\
\
public:\
    static NOTW CMapShapeID StGetShapeID() { return CLASS_ID; }\
    virtual NOTW CMapShapeID GetShapeID() const { return StGetShapeID(); }\
};

//
// CMapPointShape class
//

DEFINE_NEW_SHAPE_TYPE(CMapPointShape, 0, CMapPoint);

//
// CMapLineShape class
//

DEFINE_NEW_SHAPE_TYPE(CMapLineShape, 1, CMapLine);

//
// CMapRectShape class
//

DEFINE_NEW_SHAPE_TYPE(CMapRectShape, 2, CMapRect);

//
// CMapCircleShape class
//

DEFINE_NEW_SHAPE_TYPE(CMapCircleShape, 3, CMapCircle);

//
// CMapRingShape class
//

DEFINE_NEW_SHAPE_TYPE(CMapRingShape, 4, CMapRing);

//
// CMapCrossShape class
//

DEFINE_NEW_SHAPE_TYPE(CMapCrossShape, 5, CMapCross);

//
// CMapPieShape class
//

DEFINE_NEW_SHAPE_TYPE(CMapPieShape, 6, CMapPie);

//
// CMapTACompositeShape class
//

DEFINE_NEW_SHAPE_TYPE(CMapTACompositeShape, 7, CMapTAComposite);


//
// CMapShapeVisitor class
//

class CMapShapeVisitor
{
public:
    virtual NOTW bool Visit(CMapPointShape* pData) = 0;
    virtual NOTW bool Visit(CMapLineShape* pData) = 0;
    virtual NOTW bool Visit(CMapRectShape* pData) = 0;
    virtual NOTW bool Visit(CMapCircleShape* pData) = 0;
    virtual NOTW bool Visit(CMapRingShape* pData) = 0;
    virtual NOTW bool Visit(CMapCrossShape* pData) = 0;
    virtual NOTW bool Visit(CMapPieShape* pData) = 0;
    virtual NOTW bool Visit(CMapTACompositeShape* pData)
    {
        CP<CMapShape> cpRing;
        CP<CMapShape> cpBS;
        CP<CMapShape> cpPosition;

        CMapRing ring;
        CMapPoint pntBS;
        CMapPoint pntPosition; 

        pData->GetShape().GetRing( ring );
        pData->GetShape().GetBS( pntBS );
        pData->GetShape().GetPosition( pntPosition );

        MapType2Shape ( ring, &cpRing );
        MapType2Shape ( pntBS, &cpBS );
        MapType2Shape ( pntPosition, &cpPosition );
        bool bResult(false);
        if( cpRing->Visit(this) && 
            cpBS->Visit(this) &&
            cpPosition->Visit(this) )
        {
            bResult = true;
        }
        return bResult;
    }
};

#endif // __MAPSHAPES_H_
