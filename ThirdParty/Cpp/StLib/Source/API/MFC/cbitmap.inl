/////////////////////////////////////////////////////////////////////////////////////////
// cbitmap.inl
//
// CBitmap inline. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CBITMAP_INL_
#define __CBITMAP_INL_

//
// inline functions
//

// second level initialization. Loading
inline BOOL CBitmap::LoadBitmap(LPCTSTR lpszResourceName)
{
    NOT_TESTED1(_PAVEL_); // never tested
    return Attach(::LoadBitmap(::GetModuleHandle(NULL), lpszResourceName));
}

inline BOOL CBitmap::LoadBitmap(UINT nIDResource)
{
    NOT_TESTED1(_PAVEL_); // never tested
    return Attach(::LoadBitmap(::GetModuleHandle(NULL), MAKEINTRESOURCE(nIDResource)));
}

inline BOOL CBitmap::LoadOEMBitmap(UINT nIDBitmap)
{
    return Attach(::LoadBitmap(NULL, MAKEINTRESOURCE(nIDBitmap)));
}

inline BOOL CBitmap::LoadMappedBitmap(UINT nIDBitmap, UINT nFlags,
                                      LPCOLORMAP lpColorMap, int nMapSize)
{
    NOT_TESTED1(_PAVEL_); // never tested
    return Attach(::CreateMappedBitmap(GetModuleHandle(NULL), nIDBitmap, (WORD)nFlags,
        lpColorMap, nMapSize));
}

// second level initialization. Creation
inline BOOL CBitmap::CreateBitmapIndirect(LPBITMAP lpBitmap)
{
    return Attach(::CreateBitmapIndirect(lpBitmap));
}

inline BOOL CBitmap::CreateBitmap(int nWidth, int nHeight, UINT nPlanes,
                                  UINT nBitcount, const void* lpBits)
{
    return Attach(::CreateBitmap(nWidth, nHeight, nPlanes, nBitcount, lpBits));
}

inline BOOL CBitmap::CreateCompatibleBitmap(CDC* pDC, int nWidth, int nHeight)
{
    return Attach(::CreateCompatibleBitmap(pDC->m_hDC, nWidth, nHeight));
}

inline BOOL CBitmap::CreateDiscardableBitmap(CDC* pDC, int nWidth, int nHeight)
{
    return Attach(::CreateDiscardableBitmap(pDC->m_hDC, nWidth, nHeight));
}

// operations
inline DWORD CBitmap::SetBitmapBits(DWORD dwCount, const void* lpBits)
{
    return ::SetBitmapBits((HBITMAP)m_hObject, dwCount, lpBits);
}

inline DWORD CBitmap::GetBitmapBits(DWORD dwCount, LPVOID lpBits) const
{
    return ::GetBitmapBits((HBITMAP)m_hObject, dwCount, lpBits);
}

inline CSize CBitmap::SetBitmapDimension(int nWidth, int nHeight)
{
    SIZE size;
    VERIFY(::SetBitmapDimensionEx((HBITMAP)m_hObject, nWidth, nHeight, &size));
    return size;
}

inline CSize CBitmap::GetBitmapDimension() const
{
    SIZE size;
    VERIFY(::GetBitmapDimensionEx((HBITMAP)m_hObject, &size));
    return size;
}

// attributes
inline int CBitmap::GetBitmap(BITMAP* pBitMap)
{
    ASSERT(m_hObject != NULL);
    return ::GetObject(m_hObject, sizeof(BITMAP), pBitMap);
}

inline CBitmap::operator HBITMAP() const
{
    return (HBITMAP)(this == NULL ? NULL : m_hObject);
}

// static helpers
inline CBitmap* PASCAL CBitmap::FromHandle(HBITMAP hBitmap)
{
    return (CBitmap*) CGdiObject::FromHandle(hBitmap);
}

#endif // __CBITMAP_INL_
