/////////////////////////////////////////////////////////////////////////////////////////
// bitmaph.cpp
//
// bitmap helper functions
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "bitmaph.h"
#include "autoptr.h"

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
// static helpers
//

static NOTW DWORD _WIDTHBYTES( DWORD dwBits)
{
    return ((((dwBits) + 31) >> 5) << 2);
}

#if _MSC_VER < 1300

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// bitmap helpers
//

void CreateBitmapEx(UINT32 nWidth, UINT32 nHeight, const BYTE *pImage, const RGBQUAD *pPalette,
                    UINT32 nPaletteNum, CBitmap* pRes) // exception
{
    ASSERT_ARRAY_ADDRESS(pImage, BYTE, nWidth * nHeight);
    ASSERT_ARRAY_ADDRESS(pPalette, RGBQUAD, nPaletteNum);
    ASSERT_ADDRESS(pRes, CBitmap);
    ASSERT(pRes->m_hObject == NULL); // detach object before

    ASSERT(nPaletteNum <= 256); // such palette size is not supported now
    VRF_NOT_SUPPORTED(nPaletteNum <= 256); // exception

    // fill in the BITMAPINFOHEADER
    UINT32 nBitInfoSize = sizeof(BITMAPINFOHEADER) + (nPaletteNum * sizeof(RGBQUAD));

    CAutoAP<BYTE> apBitInfo ( new BYTE[nBitInfoSize] ); // exception
    LPBITMAPINFO lpbi = (LPBITMAPINFO)apBitInfo.Get();

    lpbi->bmiHeader.biSize = sizeof(BITMAPINFOHEADER);
    lpbi->bmiHeader.biWidth = nWidth;
    lpbi->bmiHeader.biHeight = nHeight;
    lpbi->bmiHeader.biPlanes = 1;
    lpbi->bmiHeader.biBitCount = 8;
    lpbi->bmiHeader.biCompression = BI_RGB;
    lpbi->bmiHeader.biSizeImage = _WIDTHBYTES((DWORD)nWidth * 8) * nHeight;
    lpbi->bmiHeader.biXPelsPerMeter = 0;
    lpbi->bmiHeader.biYPelsPerMeter = 0;
    lpbi->bmiHeader.biClrUsed = nPaletteNum;
    lpbi->bmiHeader.biClrImportant = 0;

    RGBQUAD *prgbQuad = (RGBQUAD *)lpbi->bmiColors;
    for ( UINT32 nX = 0; nX < nPaletteNum; nX++)
    {
        prgbQuad->rgbRed = pPalette[nX].rgbRed;
        prgbQuad->rgbGreen = pPalette[nX].rgbGreen;
        prgbQuad->rgbBlue = pPalette[nX].rgbBlue;
        prgbQuad->rgbReserved = pPalette[nX].rgbReserved;

        prgbQuad++;
    }

    // fill in the RGB color table
    BYTE *pbtBits = NULL;
    CWindowDC dc(NULL);

    HBITMAP hBitmap = CreateDIBSection( dc.m_hDC, lpbi, DIB_RGB_COLORS, (VOID**)&pbtBits, NULL, 0 );
    VRF_RESOURCE(hBitmap != NULL); // exception
    
    if (!pRes->Attach(hBitmap))
    {
        DeleteObject(hBitmap);
        VRF_RESOURCE(FALSE); // exception
    }

    for (UINT32 nY = 0; nY < nHeight; nY++ )
    {   
        BYTE* pRow = (pbtBits + _WIDTHBYTES((DWORD)nWidth * 8) * nY);

        for (UINT32 nX = 0; nX < nWidth; nX++)
            *pRow++ = pImage[(nHeight - nY - 1) * nWidth + nX];
    }
}

#endif // #if _MSC_VER < 1300