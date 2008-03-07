/////////////////////////////////////////////////////////////////////////////////////////
// cbrush.h
//
// CBrush definition. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CBRUSH_H_
#define __CBRUSH_H_


#include "cgdiobject.h"

//
// CBrush class
//

class CBrush : public CGdiObject
{
public:
    // constructors/destructor
    CBrush();
    CBrush(COLORREF crColor);             // CreateSolidBrush
    CBrush(int nIndex, COLORREF crColor); // CreateHatchBrush
    CBrush(CBitmap* pBitmap);          // CreatePatternBrush
    virtual ~CBrush();

    BOOL CreateSolidBrush(COLORREF crColor);
    BOOL CreateHatchBrush(int nIndex, COLORREF crColor);
    BOOL CreateBrushIndirect(const LOGBRUSH* lpLogBrush);
    BOOL CreatePatternBrush(CBitmap* pBitmap);
    BOOL CreateDIBPatternBrush(HGLOBAL hPackedDIB, UINT nUsage);
    BOOL CreateDIBPatternBrush(const void* lpPackedDIB, UINT nUsage);
    BOOL CreateSysColorBrush(int nIndex);

    // attributes
    operator HBRUSH() const;
    int GetLogBrush(LOGBRUSH* pLogBrush);

    // static helpers
    static CBrush* PASCAL FromHandle(HBRUSH hBrush);
};

#include "cbrush.inl"

#endif // __CBITMAP_H_
