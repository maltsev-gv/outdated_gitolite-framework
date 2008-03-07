/////////////////////////////////////////////////////////////////////////////////////////
// cpalette.h
//
// CPalette definition. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CPALETTE_H_
#define __CPALETTE_H_

#include "cgdiobject.h"



//
// CPalette class
//

class CPalette : public CGdiObject
{
public:
    // constructor/destructor
    CPalette();
    virtual ~CPalette();

    // second level initialization
    BOOL CreatePalette(LPLOGPALETTE lpLogPalette);
    BOOL CreateHalftonePalette(CDC* pDC);

    // implementation
    int GetEntryCount();
    UINT GetPaletteEntries(UINT nStartIndex, UINT nNumEntries,
            LPPALETTEENTRY lpPaletteColors) const;
    UINT SetPaletteEntries(UINT nStartIndex, UINT nNumEntries,
            LPPALETTEENTRY lpPaletteColors);

    // operations
    void AnimatePalette(UINT nStartIndex, UINT nNumEntries,
            LPPALETTEENTRY lpPaletteColors);
    UINT GetNearestPaletteIndex(COLORREF crColor) const;
    BOOL ResizePalette(UINT nNumEntries);

    // attributes
    operator HPALETTE() const;

    // static helpers
    static CPalette* PASCAL FromHandle(HPALETTE hPalette);
};

#include "cpalette.inl"



#endif // __CPALETTE_H_

