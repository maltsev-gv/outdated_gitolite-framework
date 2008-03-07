/////////////////////////////////////////////////////////////////////////////////////////
// cgdiobject.cpp
//
// CGdiObject definition. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "cgdiobject.h"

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
// CGdiHandleMap class
//

class CGdiHandleMap
{
public:
    // constructor/destructor
    NOTW CGdiHandleMap();
    NOTW ~CGdiHandleMap(); // delete all unregistered objects

    // implementation
    NOTW bool LookUp(HGDIOBJ hObject, CGdiObject** ppObject);

    // registration
    void Register(CGdiObject* pObject, bool bAutoDel = false); // exception
    NOTW void UnRegister(CGdiObject* pObject);

private:
    // SMapObject struct
    struct SMapObject
    {
        CGdiObject* m_pObject;
        bool m_bAutoDel;
    };

private:
    CArray<SMapObject, SMapObject> m_objects;
};

// constructor/destructor
CGdiHandleMap::CGdiHandleMap()
{
}

CGdiHandleMap::~CGdiHandleMap()
{
    ASSERT_THIS(); // somebody has already destroy us

    // delete all objects allocated by us
    size_t nObjectsNum = m_objects.GetSize();
    for(size_t nO = 0; nO < nObjectsNum; nO++)
    {
        SMapObject obj = m_objects[nO];
        ASSERT(obj.m_bAutoDel == true); // such gdi object must delete itself. We didn't
        // allocate this object, but now we are trying to delete it. Pperhaps somebody has
        // already deleted it, and in this case we will have a gpf when try to call delete

        if ( obj.m_pObject->m_hObject == NULL )
            break;

        ::DeleteObject(obj.m_pObject->m_hObject);
        obj.m_pObject->m_hObject = NULL; // avoid to recursion because destructor of 
        // CGdiObject calls unregister of this object

        delete obj.m_pObject;
    }
}

// implementation
bool CGdiHandleMap::LookUp(HGDIOBJ hObject, CGdiObject** ppObject)
{
    ASSERT_ADDRESS(ppObject, CGdiObject*);

    size_t nObjectsNum = m_objects.GetSize();
    for(size_t nO = 0; nO < nObjectsNum; nO++)
    {
        SMapObject obj = m_objects[nO];
        if ( obj.m_pObject->m_hObject == hObject)
        {
            *ppObject = obj.m_pObject;
            return true; // such gdi object has been already registered
        }
    }

    return false; // there is not such gdi object
}

// registration
void CGdiHandleMap::Register(CGdiObject* pObject, bool bAutoDel/* = false*/) // exception
{
    ASSERT_ADDRESS(pObject, CGdiObject);

    SMapObject obj;
    obj.m_pObject = pObject;
    obj.m_bAutoDel = bAutoDel;

    m_objects.Add(obj); // exception
}

void CGdiHandleMap::UnRegister(CGdiObject* pObject)
{
    ASSERT_ADDRESS(pObject, CGdiObject);

    size_t nObjectsNum = m_objects.GetSize();
    for(size_t nO = 0; nO < nObjectsNum; nO++)
    {
        SMapObject obj = m_objects[nO];
        if ( obj.m_pObject->m_hObject == pObject->m_hObject)
        {
            ASSERT(obj.m_bAutoDel == false); // somebody tries to remove information about 
            // dynamic, allocated object. Therefore there is memory leak because this object 
            // will not be destroyed in destructor

            m_objects.RemoveAt(nO);
            return;
        }
    }

    ASSERT(false); // there is not such object in the map
}

static CGdiHandleMap s_gdiMap;

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CGdiObject class
//

// constructor/destructor
CGdiObject::CGdiObject() : m_hObject(NULL)
{
}

CGdiObject::~CGdiObject()
{
    ASSERT_THIS(); // somebody has already destroy us
    DeleteObject();
}

// attach/detach
BOOL CGdiObject::Attach(HGDIOBJ hObject)
{
    ASSERT(m_hObject == NULL); // only attach once, detach on destroy

    if (hObject == NULL)
        return FALSE;

    CGdiObject* pDummy;
    if ( s_gdiMap.LookUp(hObject, &pDummy) )
        ASSERT(FALSE); // the same object has been already registered in the map

    m_hObject = hObject;
    s_gdiMap.Register(this); // WARNING: egnore exception

    return TRUE;
}

HGDIOBJ CGdiObject::Detach()
{
    s_gdiMap.UnRegister(this);
    HGDIOBJ hObject = m_hObject;

    m_hObject = NULL;
    return hObject;
}

BOOL CGdiObject::DeleteObject()
{
    if (m_hObject == NULL)
        return FALSE;

    return ::DeleteObject(Detach());
}

// static helpers
CGdiObject* PASCAL CGdiObject::FromHandle(HGDIOBJ h)
{
    CGdiObject* pObject;
    if ( s_gdiMap.LookUp(h, &pObject) )
        return pObject; // such object has been already created

    // create new object
    pObject = new CGdiObject; // WARNING: egnore exception
    pObject->m_hObject = h;

    s_gdiMap.Register(pObject, true); // WARNING: egnore exception
    return pObject;
}

