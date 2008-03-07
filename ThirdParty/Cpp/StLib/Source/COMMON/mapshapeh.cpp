/////////////////////////////////////////////////////////////////////////////////////////
// mapshapeh.cpp
//
// map shape helpers
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "mapshapeh.h"
#include "mapshpim.h"
#include "maptypecnv.h"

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
// CShapeLoader class
//

class CShapeLoader
{
public:
    // constructor/destructor
    NOTW CShapeLoader();
    NOTW ~CShapeLoader();

    // implementation
    void Load(CLoadArchiveI& ar, CP<CMapShape>* pcpShape); // exception

private:
    // load helpers
    template <class TType>
    void _Load(TType, CLoadArchiveI& ar, CP<CMapShape>* pcpShape) // exception
    {
        NOT_TESTED1(_PAVEL_); // never tested

        TType shape;
        shape.Load(ar); // exception
        VRF_MEMORY(MapType2Shape(shape, pcpShape)); // exception
    }
};

// constructor/destructor
CShapeLoader::CShapeLoader()
{
}

CShapeLoader::~CShapeLoader()
{
}

// implementation
void CShapeLoader::Load(CLoadArchiveI& ar, CP<CMapShape>* pcpShape) // exception
{
    ASSERT_ADDRESS(pcpShape, CP<CMapShape>);

    CMapShapeID nID;
    ar >> nID; // exception

    if ( CMapPointShape::StGetShapeID() == nID )
        _Load(CMapPointShape::TMapType(), ar, pcpShape); // exception

    else if ( CMapLineShape::StGetShapeID() == nID )
        _Load(CMapLineShape::TMapType(), ar, pcpShape); // exception

    else if ( CMapRectShape::StGetShapeID() == nID )
        _Load(CMapRectShape::TMapType(), ar, pcpShape); // exception

    else if ( CMapCircleShape::StGetShapeID() == nID )
        _Load(CMapCircleShape::TMapType(), ar, pcpShape); // exception

    else if ( CMapRingShape::StGetShapeID() == nID )
        _Load(CMapRingShape::TMapType(), ar, pcpShape); // exception

    else if ( CMapCrossShape::StGetShapeID() == nID )
        _Load(CMapCrossShape::TMapType(), ar, pcpShape); // exception

    else if ( CMapPieShape::StGetShapeID() == nID )
        _Load(CMapPieShape::TMapType(), ar, pcpShape); // exception

    else
    {
        ASSERT(false); // unknown shape type
        VRF_NOT_SUPPORTED(false); // exception
    }
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CShapeSaver class
//

class CShapeSaver : private CMapShapeVisitor
{
public:
    // constructor/destructor
    NOTW CShapeSaver();
    NOTW ~CShapeSaver();

    // implementation
    void Save(CSaveArchiveI& ar, const CP<CMapShape>& cpShape); // exception

private:
    // CMapShapeVisitor interface
    virtual NOTW bool Visit(CMapPointShape* pData);
    virtual NOTW bool Visit(CMapLineShape* pData);
    virtual NOTW bool Visit(CMapRectShape* pData);
    virtual NOTW bool Visit(CMapCircleShape* pData);
    virtual NOTW bool Visit(CMapRingShape* pData);
    virtual NOTW bool Visit(CMapCrossShape* pData);
    virtual NOTW bool Visit(CMapPieShape* pData);

private:
    CSaveArchiveI* m_pArchive;
};

// constructor/destructor
CShapeSaver::CShapeSaver() : m_pArchive(0)
{
}

CShapeSaver::~CShapeSaver()
{
}

// implementation
void CShapeSaver::Save(CSaveArchiveI& ar, const CP<CMapShape>& cpShape) // exception
{
    ASSERT_CP(cpShape);

    CMapShapeID nID = cpShape->GetShapeID();
    ar << nID; // exception

    m_pArchive = &ar;
    VRF_FORMAT(cpShape->Visit(this)); // exception
}

// CMapShapeVisitor interface
bool CShapeSaver::Visit(CMapPointShape* pData)
{
    ASSERT(m_pArchive != 0);
    ASSERT_ADDRESS(pData, CMapPointShape);

    bool bRes = false;
TRY
{
    pData->GetShape().Save(*m_pArchive); // exception
    bRes = true;
}
END_TRY

    return bRes;
}

bool CShapeSaver::Visit(CMapLineShape* pData)
{
    ASSERT(m_pArchive != 0);
    ASSERT_ADDRESS(pData, CMapLineShape);

    bool bRes = false;
TRY
{
    pData->GetShape().Save(*m_pArchive); // exception
    bRes = true;
}
END_TRY

    return bRes;
}

bool CShapeSaver::Visit(CMapRectShape* pData)
{
    ASSERT(m_pArchive != 0);
    ASSERT_ADDRESS(pData, CMapRectShape);

    bool bRes = false;
TRY
{
    pData->GetShape().Save(*m_pArchive); // exception
    bRes = true;
}
END_TRY

    return bRes;
}

bool CShapeSaver::Visit(CMapCircleShape* pData)
{
    ASSERT(m_pArchive != 0);
    ASSERT_ADDRESS(pData, CMapCircleShape);

    bool bRes = false;
TRY
{
    pData->GetShape().Save(*m_pArchive); // exception
    bRes = true;
}
END_TRY

    return bRes;
}

bool CShapeSaver::Visit(CMapRingShape* pData)
{
    ASSERT(m_pArchive != 0);
    ASSERT_ADDRESS(pData, CMapRingShape);

    bool bRes = false;
TRY
{
    pData->GetShape().Save(*m_pArchive); // exception
    bRes = true;
}
END_TRY

    return bRes;
}

bool CShapeSaver::Visit(CMapCrossShape* pData)
{
    ASSERT(m_pArchive != 0);
    ASSERT_ADDRESS(pData, CMapCrossShape);

    bool bRes = false;
TRY
{
    pData->GetShape().Save(*m_pArchive); // exception
    bRes = true;
}
END_TRY

    return bRes;
}

bool CShapeSaver::Visit(CMapPieShape* pData)
{
    ASSERT(m_pArchive != 0);
    ASSERT_ADDRESS(pData, CMapPieShape);

    bool bRes = false;
TRY
{
    pData->GetShape().Save(*m_pArchive); // exception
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
// serialization
//

void LoadShape(CLoadArchiveI& ar, CP<CMapShape>* pcpShape) // exception
{
    ASSERT_ADDRESS(pcpShape, CP<CMapShape>);
    CShapeLoader loader;
    loader.Load(ar, pcpShape); // exception
}

void SaveShape(CSaveArchiveI& ar, const CP<CMapShape>& cpShape) // exception
{
    ASSERT_CP(cpShape);
    CShapeSaver saver;
    saver.Save(ar, cpShape); // exception
}
