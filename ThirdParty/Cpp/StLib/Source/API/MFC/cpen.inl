/////////////////////////////////////////////////////////////////////////////////////////
// cpen.inline
//
// CPen inline. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CPEN_INL_
#define __CPEN_INL_

//
// inline functions
//

//constructors/destructor
inline CPen::CPen()
{
}
    
inline CPen::CPen(int nPenStyle, int nWidth, COLORREF crColor)
{
    if (!Attach(::CreatePen(nPenStyle, nWidth, crColor)))
        ThrowResourceException();
}

inline CPen::CPen(int nPenStyle, int nWidth, const LOGBRUSH* pLogBrush,
    int nStyleCount/*= 0*/, const DWORD* lpStyle/*= NULL*/)
{
    if (!Attach(::ExtCreatePen(nPenStyle, nWidth, pLogBrush, nStyleCount, lpStyle)))
        ThrowResourceException();
}

inline CPen::~CPen()
{
}

// second level initialization
inline BOOL CPen::CreatePen(int nPenStyle, int nWidth, COLORREF crColor)
{ 
    return Attach(::CreatePen(nPenStyle, nWidth, crColor)); 
}

inline BOOL CPen::CreatePenIndirect(LPLOGPEN lpLogPen)
{ 
    return Attach(::CreatePenIndirect(lpLogPen)); 
}

inline BOOL CPen::CreatePen(int nPenStyle, int nWidth, const LOGBRUSH* pLogBrush, 
                            int nStyleCount, const DWORD* lpStyle)
{ 
    return Attach(::ExtCreatePen(nPenStyle, nWidth, pLogBrush, nStyleCount, lpStyle)); 
}

// attributes
inline CPen::operator HPEN() const
{ 
    return (HPEN)(this == NULL ? NULL : m_hObject); 
}

inline int CPen::GetExtLogPen(EXTLOGPEN* pLogPen)
{ 
    ASSERT(m_hObject != NULL);
    return ::GetObject(m_hObject, sizeof(EXTLOGPEN), pLogPen); 
}

inline int CPen::GetLogPen(LOGPEN* pLogPen)
{ 
    ASSERT(m_hObject != NULL);
    return ::GetObject(m_hObject, sizeof(LOGPEN), pLogPen); 
}

// static helpers
inline CPen* PASCAL CPen::FromHandle(HPEN hPen)
{ 
    return (CPen*) CGdiObject::FromHandle(hPen); 
}

#endif // __CPEN_INL_

