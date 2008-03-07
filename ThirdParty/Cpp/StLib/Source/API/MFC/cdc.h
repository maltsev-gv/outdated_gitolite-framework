/////////////////////////////////////////////////////////////////////////////////////////
// cdc.h
//
// CDC implementation. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CDC_H_
#define __CDC_H_

// forward declaration
class CGdiObject;
class CBitmap;
class CBrush;
class CPen;

//
// CDC class
//

class CDC
{
public:
    HDC m_hDC; // The output DC (must be first data member)

public:
    // constructor/destructor
    NOTW CDC();
    NOTW ~CDC();

    // second level initialization
    NOTW BOOL CreateCompatibleDC(CDC* pDC);

    // device-context functions
    NOTW HDC GetSafeHdc() const;
    NOTW BOOL IsPrinting() { return FALSE; }

    // mapping functions
    NOTW int GetMapMode() const;
    NOTW int SetMapMode(int nMapMode);

    // type-safe selection helpers
    NOTW CBitmap* SelectObject(CBitmap* pBitmap);
    NOTW CBrush* SelectObject(CBrush* pBrush);
    NOTW CPen* SelectObject(CPen* pPen);

    // bitmap functions
    NOTW BOOL BitBlt(int x, int y, int nWidth, int nHeight, CDC* pSrcDC, int xSrc, int ySrc,
            DWORD dwRop);
    NOTW BOOL StretchBlt(int x, int y, int nWidth, int nHeight, CDC* pSrcDC, int xSrc, 
            int ySrc, int nSrcWidth, int nSrcHeight, DWORD dwRop);
    NOTW void FillRect(LPCRECT lpRect, CBrush* pBrush);
    
    // drawing shapes
    BOOL Ellipse(LPCRECT lpRect);
    BOOL Ellipse(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect);
    CPoint MoveTo( int x, int y );
    CPoint MoveTo( POINT point );
    BOOL LineTo( int x, int y );
    BOOL LineTo( POINT point );

    // attach/detach
    NOTW BOOL Attach(HDC hDC);
    NOTW HDC Detach();

protected:
    // used for implementation of non-virtual SelectObject calls
    static CGdiObject* PASCAL SelectGdiObject(HDC hDC, HGDIOBJ h);
};

#endif // __CDC_H_
