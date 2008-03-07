/////////////////////////////////////////////////////////////////////////////////////////
// nullprog.h
//
// null progress indicator implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __NULLPROG_H_
#define __NULLPROG_H_

#include "progressi.h"

//
// CNullProgress class
//

class CNullProgress: public CProgressI
{
public:
    // virtual destructor
    virtual NOTW ~CNullProgress() {}

    // selectors
    virtual NOTW void GetMinMax(UINT32*, UINT32*){}; // max will be >= min
    virtual NOTW UINT32 GetCurValue(){ return 0;};
    virtual NOTW UINT32 GetStepValue(){return 0;}; // returns a value > 0
    virtual NOTW void GetTitle(LPTSTR, UINT32, UINT32*){};
        // returns title of progress bar, fills pnFullSize with real length of copied string
        // If progress hasn't the title then empty string is returned and pnFullSize is 
        // filled with 0
    virtual NOTW UINT32 GetUpdateSpeed(){return 0;};

    // modifiers
    virtual NOTW void SetMinMax(UINT32, UINT32){}; // min must be <= max
    virtual NOTW void SetCurValue(UINT32){};
    virtual NOTW void SetStepValue(UINT32){};
    virtual NOTW void StepIt(UINT32){};
    virtual NOTW void SetTitle(LPCTSTR){};
    virtual NOTW void SetUpdateSpeed(UINT32){};

    virtual NOTW void Delete(){};
};


#endif //__NULLPROG_H_

