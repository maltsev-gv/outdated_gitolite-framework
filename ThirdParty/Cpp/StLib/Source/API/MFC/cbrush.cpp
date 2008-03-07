/////////////////////////////////////////////////////////////////////////////////////////
// cbrush.cpp
//
// CBrush definition. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "cbrush.h"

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
// CBitmap class
//

// constructor/destructor
CBrush::CBrush()
{
}

CBrush::~CBrush()
{
    ASSERT_THIS(); // somebody has already destroy us
}

CBrush::CBrush(COLORREF crColor)
{
    if (!Attach(::CreateSolidBrush(crColor)))
        ThrowResourceException();
}

CBrush::CBrush(int nIndex, COLORREF crColor)
{
    if (!Attach(::CreateHatchBrush(nIndex, crColor)))
        ThrowResourceException();
}

CBrush::CBrush(CBitmap* pBitmap)
{
    ASSERT_ADDRESS(pBitmap, CBitmap);

    if (!Attach(::CreatePatternBrush((HBITMAP)pBitmap->m_hObject)))
        ThrowResourceException();
}

BOOL CBrush::CreateDIBPatternBrush(HGLOBAL hPackedDIB, UINT nUsage)
{
    ASSERT(hPackedDIB != NULL);
    const void* lpPackedDIB = ::GlobalLock(hPackedDIB);

    ASSERT(lpPackedDIB != NULL);
    BOOL bResult = Attach(::CreateDIBPatternBrushPt(lpPackedDIB, nUsage));

    ::GlobalUnlock(hPackedDIB);
    return bResult;
}
