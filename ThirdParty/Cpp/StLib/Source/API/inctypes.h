/////////////////////////////////////////////////////////////////////////////////////////
// inctypes.h
//
// incompatible data types
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __INCTYPES_H_
#define __INCTYPES_H_

#if _MSC_VER >= 1300
#include <atltypes.h>
#else

//
// CPoint class
//

class CPoint : public POINT
{
public:
    // constructors
    CPoint() {}
    CPoint(int nX, int nY) { x = nX; y = nY; }
    CPoint(const POINT& point) { *(POINT*)this = point; }
};

//
// CRect class
//

class CRect : public RECT
{
public:
    
    // constructors
    NOTW CRect() {};
    NOTW CRect(const RECT& rect) { ::CopyRect(this, &rect); }
    NOTW CRect(int l, int t, int r, int b) { left = l; top = t; right = r; bottom = b; }
    NOTW CRect(const POINT& rPoint, const SIZE& rSize) 
    {
        left = rPoint.x; 
        top = rPoint.y; 
        right = rPoint.x + rSize.cx; 
        bottom = rPoint.y + rSize.cy;
    }
    
    // helpers
    NOTW CPoint& TopLeft() { return *((CPoint*)this); }
    NOTW CPoint& BottomRight() { return *((CPoint*)this + 1); }

    NOTW const CPoint& TopLeft() const { return *((CPoint*)this); }
    NOTW const CPoint& BottomRight() const { return *((CPoint*)this + 1); }

    // empty rect manipulators
    NOTW BOOL IsRectEmpty() const { return ::IsRectEmpty(this); }
    NOTW BOOL IsRectNull() const{ return (left == 0 && right == 0 && top == 0 && bottom == 0); }
    NOTW void SetRectEmpty() { ::SetRectEmpty(this); }

    // size operators
    NOTW int Width() const { return right - left; }
    NOTW int Height() const { return bottom - top; }

    // geometry functions
    NOTW BOOL PtInRect(POINT point) const { return ::PtInRect(this, point); }
    NOTW BOOL EqualRect(LPCRECT pRect) const { return ::EqualRect(this, pRect); }
    NOTW CPoint CenterPoint() const { return CPoint((left + right ) / 2, ( top + bottom) / 2); }

    NOTW void NormalizeRect();
    NOTW BOOL IntersectRect(LPCRECT lpRect1, LPCRECT lpRect2);

    // type casting operators
    NOTW operator LPRECT() { return this; }
    NOTW operator LPCRECT() const { return this; }
};

//
// CSize class
//
class CSize : public SIZE
{
public:
    // constructors
    NOTW CSize() {}
    NOTW CSize(const SIZE& size) { *(SIZE*)this = size; }
    NOTW CSize(int Cx, int Cy) { cx = Cx; cy = Cy; }
};

#endif // _MSC_VER < 1300

#endif // __INCTYPES_H_
