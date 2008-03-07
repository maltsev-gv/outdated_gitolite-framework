/////////////////////////////////////////////////////////////////////////////////////////
// cpen.h
//
// CPen definition. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CPEN_H_
#define __CPEN_H_


#include "cgdiobject.h"


//
// CPen class
//

class CPen : public CGdiObject
{
public:
    // constructors/destructor
    CPen();
    CPen(int nPenStyle, int nWidth, COLORREF crColor); 
    CPen( int nPenStyle, int nWidth, const LOGBRUSH* pLogBrush, int nStyleCount = 0, 
        const DWORD* lpStyle = NULL);
    virtual ~CPen();

    // second level initialization
    BOOL CreatePen(int nPenStyle, int nWidth, COLORREF crColor);
    BOOL CreatePen(int nPenStyle, int nWidth, const LOGBRUSH* pLogBrush, int nStyleCount = 0,
            const DWORD* lpStyle = NULL);
    BOOL CreatePenIndirect(LPLOGPEN lpLogPen);

    // attributes
    operator HPEN() const;
    int GetLogPen(LOGPEN* pLogPen);
    int GetExtLogPen(EXTLOGPEN* pLogPen);

    // static helpers
    static CPen* PASCAL FromHandle(HPEN hPen);
};

#include "cpen.inl"



#endif // __CPEN_H_
