/////////////////////////////////////////////////////////////////////////////////////////
// cpalette.inl
//
// CPalette inline. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CPALETTE_INL_
#define __CPALETTE_INL_

//
// inline functions
//

// second level initialization
inline BOOL CPalette::CreatePalette(LPLOGPALETTE lpLogPalette)
{
    return Attach(::CreatePalette(lpLogPalette));
}

inline BOOL CPalette::CreateHalftonePalette(CDC* pDC)
{
    ASSERT(pDC != NULL && pDC->m_hDC != NULL);
    return Attach(::CreateHalftonePalette(pDC->m_hDC));
}

// implementation
inline int CPalette::GetEntryCount()
{
    ASSERT(m_hObject != NULL); WORD nEntries;
    ::GetObject(m_hObject, sizeof(WORD), &nEntries);

    return (int)nEntries;
}

inline UINT CPalette::GetPaletteEntries(UINT nStartIndex, UINT nNumEntries,
                                        LPPALETTEENTRY lpPaletteColors) const
{
    ASSERT(m_hObject != NULL);
    return ::GetPaletteEntries((HPALETTE)m_hObject, nStartIndex, nNumEntries, lpPaletteColors);
}

inline UINT CPalette::SetPaletteEntries(UINT nStartIndex, UINT nNumEntries,
                                        LPPALETTEENTRY lpPaletteColors)
{
    ASSERT(m_hObject != NULL); 
    return ::SetPaletteEntries((HPALETTE)m_hObject, nStartIndex, nNumEntries, 
                               lpPaletteColors);
}

// operations
inline void CPalette::AnimatePalette(UINT nStartIndex, UINT nNumEntries,
                                     LPPALETTEENTRY lpPaletteColors)
{
    ASSERT(m_hObject != NULL);
    ::AnimatePalette((HPALETTE)m_hObject, nStartIndex, nNumEntries, lpPaletteColors);
}

inline UINT CPalette::GetNearestPaletteIndex(COLORREF crColor) const
{
    ASSERT(m_hObject != NULL);
    return ::GetNearestPaletteIndex((HPALETTE)m_hObject, crColor);
}

inline BOOL CPalette::ResizePalette(UINT nNumEntries)
{
    ASSERT(m_hObject != NULL);
    return ::ResizePalette((HPALETTE)m_hObject, nNumEntries);
}

// attributes
inline CPalette::operator HPALETTE() const
{
    return (HPALETTE)(this == NULL ? NULL : m_hObject);
}

// static helpers
inline CPalette* PASCAL CPalette::FromHandle(HPALETTE hPalette)
{
    return (CPalette*) CGdiObject::FromHandle(hPalette);
}

#endif // __CPALETTE_INL_
