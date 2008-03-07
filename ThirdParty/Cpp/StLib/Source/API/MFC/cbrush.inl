/////////////////////////////////////////////////////////////////////////////////////////
// cbrush.inline
//
// CBrush inline. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CBRUSH_INL_
#define __CBRUSH_INL_

//
// inline functions
//

// second level initialization
inline BOOL CBrush::CreateSolidBrush(COLORREF crColor)
{
    return Attach(::CreateSolidBrush(crColor));
}

inline BOOL CBrush::CreateHatchBrush(int nIndex, COLORREF crColor)
{
    return Attach(::CreateHatchBrush(nIndex, crColor));
}

inline BOOL CBrush::CreateBrushIndirect(const LOGBRUSH* lpLogBrush)
{
    return Attach(::CreateBrushIndirect(lpLogBrush));
}

inline BOOL CBrush::CreatePatternBrush(CBitmap* pBitmap)
{
    return Attach(::CreatePatternBrush((HBITMAP)pBitmap->GetSafeHandle()));
}

inline BOOL CBrush::CreateDIBPatternBrush(const void* lpPackedDIB, UINT nUsage)
{
    return Attach(::CreateDIBPatternBrushPt(lpPackedDIB, nUsage));
}

inline BOOL CBrush::CreateSysColorBrush(int nIndex)
{
    return Attach(::GetSysColorBrush(nIndex));
}

inline int CBrush::GetLogBrush(LOGBRUSH* pLogBrush)
{
    ASSERT(m_hObject != NULL);
    return ::GetObject(m_hObject, sizeof(LOGBRUSH), pLogBrush);
}

// attributes
inline CBrush::operator HBRUSH() const
{
    return (HBRUSH)(this == NULL ? NULL : m_hObject);
}

// static helpers
inline CBrush* PASCAL CBrush::FromHandle(HBRUSH hBrush)
{
    return (CBrush*) CGdiObject::FromHandle(hBrush);
}

#endif // __CBRUSH_INL_
