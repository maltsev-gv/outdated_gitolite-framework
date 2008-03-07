/////////////////////////////////////////////////////////////////////////////////////////
// cgdiobject.inl
//
// CGdiObject inline. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CGDIOBJECT_INL_
#define __CGDIOBJECT_INL_

//
// inline functions
//

// attributes
inline CGdiObject::operator HGDIOBJ() const
{
    return this == NULL ? NULL : m_hObject;
}

inline HGDIOBJ CGdiObject::GetSafeHandle() const
{
    return this == NULL ? NULL : m_hObject;
}

// operations
inline int CGdiObject::GetObject(int nCount, LPVOID lpObject) const
{
    ASSERT(m_hObject != NULL); 
    return ::GetObject(m_hObject, nCount, lpObject);
}

inline UINT CGdiObject::GetObjectType() const
{
    return (UINT)::GetObjectType(m_hObject);
}

inline BOOL CGdiObject::CreateStockObject(int nIndex)
{
    return (m_hObject = ::GetStockObject(nIndex)) != NULL;
}

inline BOOL CGdiObject::UnrealizeObject()
{
    ASSERT(m_hObject != NULL);
    return ::UnrealizeObject(m_hObject);
}

// overloaded operations
inline BOOL CGdiObject::operator==(const CGdiObject& obj) const
{
    return ((HGDIOBJ) obj) == m_hObject;
}

inline BOOL CGdiObject::operator!=(const CGdiObject& obj) const
{
    return ((HGDIOBJ) obj) != m_hObject;
}

#endif // __CGDIOBJECT_INL_
