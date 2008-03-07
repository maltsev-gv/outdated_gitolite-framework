/////////////////////////////////////////////////////////////////////////////////////////
// cwindowdc.h
//
// CWindowDC. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CWINDOWDC_H_
#define __CWINDOWDC_H_

//
// CWindowDC class
//

class CWindowDC : public CDC
{
public:
    // constructor/destructor
    NOTW CWindowDC(LPVOID* pUnused);
    NOTW ~CWindowDC();
};

#endif // __CWINDOWDC_H_
