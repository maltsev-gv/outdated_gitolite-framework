/////////////////////////////////////////////////////////////////////////////////////////
// cdc.cpp
//
// CDC implementation. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "cdc.h"

// gdi objects
#include "cbitmap.h"
#include "cbrush.h"
#include "cpen.h"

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
// CDC class
//

CDC::CDC() : m_hDC(NULL)
{
}

CDC::~CDC()
{
    ASSERT_THIS(); // somebody has already destroyed us

    if ( m_hDC != NULL )
        ::DeleteDC(Detach());
}

// second level initialization
BOOL CDC::CreateCompatibleDC(CDC* pDC)
{
    return Attach(::CreateCompatibleDC(pDC->GetSafeHdc()));
}

// device-context functions
HDC CDC::GetSafeHdc() const
{
    return this == NULL ? NULL : m_hDC;
}

// type-safe selection helpers
CBitmap* CDC::SelectObject(CBitmap* pBitmap)
{
    ASSERT(m_hDC != NULL);
    return (CBitmap*) SelectGdiObject(m_hDC, pBitmap->GetSafeHandle());
}

CBrush* CDC::SelectObject(CBrush* pBrush)
{
    ASSERT(m_hDC != NULL);
    return (CBrush*) SelectGdiObject(m_hDC, pBrush->GetSafeHandle());
}

CPen* CDC::SelectObject(CPen* pPen)
{
    ASSERT(m_hDC != NULL);
    return (CPen*) SelectGdiObject(m_hDC, pPen->GetSafeHandle());
}

// mapping functions
int CDC::GetMapMode() const
{
    ASSERT(m_hDC != NULL);
    return ::GetMapMode(m_hDC );
}

int CDC::SetMapMode(int nMapMode)
{
    ASSERT(m_hDC != NULL);
    int nRetVal = ::SetMapMode(m_hDC, nMapMode);
    return nRetVal;
}

// bitmap functions
BOOL CDC::BitBlt(int x, int y, int nWidth, int nHeight, CDC* pSrcDC,
                        int xSrc, int ySrc, DWORD dwRop)
{
    ASSERT(m_hDC != NULL);
    return ::BitBlt(m_hDC, x, y, nWidth, nHeight, pSrcDC->GetSafeHdc(), xSrc, ySrc, dwRop);
}

BOOL CDC::StretchBlt(int x, int y, int nWidth, int nHeight, CDC* pSrcDC,
                            int xSrc, int ySrc, int nSrcWidth, int nSrcHeight, DWORD dwRop)
{
    ASSERT(m_hDC != NULL);
    return ::StretchBlt(m_hDC, x, y, nWidth, nHeight, pSrcDC->GetSafeHdc(), xSrc, ySrc, 
        nSrcWidth, nSrcHeight,dwRop);
}

void CDC::FillRect(LPCRECT lpRect, CBrush* pBrush)
{
    ASSERT(m_hDC != NULL);
    ::FillRect(m_hDC, lpRect, (HBRUSH)pBrush->GetSafeHandle());
}

BOOL CDC::Ellipse(LPCRECT lpRect)
{
    ASSERT(m_hDC != NULL);
    return Ellipse( lpRect->left, lpRect->top, lpRect->right, lpRect->bottom);
}

BOOL CDC::Ellipse(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect)
{
    ASSERT(m_hDC != NULL);
    return ::Ellipse( m_hDC, nLeftRect, nTopRect, nRightRect, nBottomRect);
}

CPoint CDC::MoveTo( int x, int y )
{
    ASSERT(m_hDC != NULL);
    CPoint PrevPoint;
    ::MoveToEx( m_hDC, x, y, &PrevPoint);
    return PrevPoint;
}

CPoint CDC::MoveTo( POINT point )
{
    ASSERT(m_hDC != NULL);
    return MoveTo( point.x, point.y);
}

BOOL CDC::LineTo( int x, int y )
{
    ASSERT(m_hDC != NULL);
    return ::LineTo( m_hDC, x, y);
}
BOOL CDC::LineTo( POINT point )
{
    ASSERT(m_hDC != NULL);
    return LineTo( point.x, point.y);
}


// attach/detach
BOOL CDC::Attach(HDC hDC)
{
    ASSERT(m_hDC == NULL); // only attach once, detach on destroy

    if (hDC == NULL)
        return FALSE;

    m_hDC = hDC;
    return TRUE;
}

HDC CDC::Detach()
{
    HDC hDC = m_hDC;
    m_hDC = NULL;
    return hDC;
}

// helper
CGdiObject* PASCAL CDC::SelectGdiObject(HDC hDC, HGDIOBJ h)
{
    return CGdiObject::FromHandle(::SelectObject(hDC, h));
}

