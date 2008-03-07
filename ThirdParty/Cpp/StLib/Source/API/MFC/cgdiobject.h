/////////////////////////////////////////////////////////////////////////////////////////
// cgdiobject.h
//
// CGdiObject definition. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CGDIOBJECT_H_
#define __CGDIOBJECT_H_





//
// CGdiObject class
//

class CGdiObject
{
public:
    // constructor/destructor
    CGdiObject(); // must Create a derived class object
    virtual ~CGdiObject();

    // attributes
    HGDIOBJ m_hObject;                  // must be first data member
    operator HGDIOBJ() const;

    HGDIOBJ GetSafeHandle() const;
    BOOL DeleteObject();

    // operations
    int GetObject(int nCount, LPVOID lpObject) const;
    UINT GetObjectType() const;
    BOOL CreateStockObject(int nIndex);
    BOOL UnrealizeObject();

    // overloaded operations
    BOOL operator==(const CGdiObject& obj) const;
    BOOL operator!=(const CGdiObject& obj) const;

        // attach/detach
    BOOL Attach(HGDIOBJ hObject);
    HGDIOBJ Detach();

    // static helpers
    static CGdiObject* PASCAL FromHandle(HGDIOBJ hObject);
};

#include "cgdiobject.inl"



#endif // __CGDIOBJECT_H_
