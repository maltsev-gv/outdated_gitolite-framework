/////////////////////////////////////////////////////////////////////////////////////////
// bitmaph.h
//
// bitmap helper functions
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __BITMAPH_H_
#define __BITMAPH_H_

//
// bitmap helpers
//

void CreateBitmapEx(UINT32 nWidth, UINT32 nHeight, const BYTE *pImage, const RGBQUAD *pPalette,
        UINT32 nPaletteNum, CBitmap* pRes); // exception
    // creates bitmap from array of colors. pImage is array of indexes for colors in palette
    // (it has size at least equal to nWidth * nHeight). WARNING: now it works only for palette
    // with 256 or less colors number (asserts and throws an exception if colors number are
    // greater than 256)

#endif // __BITMAPH_H_
