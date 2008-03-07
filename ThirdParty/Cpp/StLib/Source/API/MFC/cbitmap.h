/////////////////////////////////////////////////////////////////////////////////////////
// cbitmap.h
//
// CBitmap definition. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CBITMAP_H_
#define __CBITMAP_H_



#include "cgdiobject.h"

// system
#include <commctrl.h>

//
// CBitmap class
//

class CBitmap : public CGdiObject
{
public:
    // constructor/destructor
    CBitmap();
    virtual ~CBitmap();

    // second level initialization. Loading
    NOTW BOOL LoadBitmap(LPCTSTR lpszResourceName);
    NOTW BOOL LoadBitmap(UINT nIDResource);
    NOTW BOOL LoadOEMBitmap(UINT nIDBitmap); // for OBM_/OCR_/OIC_
    NOTW BOOL LoadMappedBitmap(UINT nIDBitmap, UINT nFlags = 0, LPCOLORMAP lpColorMap = NULL, 
            int nMapSize = 0);

    // second level initialization. Creation
    NOTW BOOL CreateBitmapIndirect(LPBITMAP lpBitmap);
    NOTW BOOL CreateCompatibleBitmap(CDC* pDC, int nWidth, int nHeight);
    NOTW BOOL CreateDiscardableBitmap(CDC* pDC, int nWidth, int nHeight);
    NOTW BOOL CreateBitmap(int nWidth, int nHeight, UINT nPlanes, UINT nBitcount, 
            const void* lpBits);

    // attributes
    NOTW operator HBITMAP() const;
    NOTW int GetBitmap(BITMAP* pBitMap);

    // operations
    NOTW DWORD SetBitmapBits(DWORD dwCount, const void* lpBits);
    NOTW DWORD GetBitmapBits(DWORD dwCount, LPVOID lpBits) const;
    NOTW CSize SetBitmapDimension(int nWidth, int nHeight);
    NOTW CSize GetBitmapDimension() const;

    // static helpers
    static CBitmap* PASCAL FromHandle(HBITMAP hBitmap);
};

#include "cbitmap.inl"


#endif // __CBITMAP_H_
