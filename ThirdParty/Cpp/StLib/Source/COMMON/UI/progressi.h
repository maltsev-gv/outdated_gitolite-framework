/////////////////////////////////////////////////////////////////////////////////////////
// progress.h
//
// progress indicator interface
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __PROGRESSI_H_
#define __PROGRESSI_H_

//
// CProgressI class
//

class CProgressI
{
public:
    // virtual destructor
    virtual NOTW ~CProgressI() {}

    // selectors
    virtual NOTW void GetMinMax(UINT32* pnMin, UINT32* pnMax) = 0; // max will be >= min
    virtual NOTW UINT32 GetCurValue() = 0;
    virtual NOTW UINT32 GetStepValue() = 0; // returns a value > 0
    virtual NOTW void GetTitle(LPTSTR lpBuffer, UINT32 nSize, UINT32* pnFullSize) = 0;
        // returns title of progress bar, fills pnFullSize with real length of copied string
        // If progress hasn't the title then empty string is returned and pnFullSize is 
        // filled with 0
    virtual NOTW UINT32 GetUpdateSpeed() = 0;

    // modifiers
    virtual NOTW void SetMinMax(UINT32 nMin, UINT32 nMax) = 0; // min must be <= max
    virtual NOTW void SetCurValue(UINT32 nVal) = 0;
    virtual NOTW void SetStepValue(UINT32 nVal) = 0;
    virtual NOTW void StepIt(UINT32 nSteps = 1) = 0;
    virtual NOTW void SetTitle(LPCTSTR lpszName) = 0;
    virtual NOTW void SetUpdateSpeed(UINT32 nSpeed) = 0;

    virtual NOTW void Delete() = 0;
};

//
// CProgressFactI class
//

class CProgressFactI
{
public:
    // virtual destructor
    virtual NOTW ~CProgressFactI() {}

    // main interface. Following functions returns false only on any error. Don't keep 
    //returned progress longer than you use this class
    virtual NOTW bool CreateProgress(CProgressI** ppProgress) = 0; // init progress ASAP
        // after creation
    virtual NOTW bool CreateProgress(UINT32 nMin, UINT32 nMax, UINT32 nStep, 
                                        LPCTSTR lpcszTitle, CProgressI** ppProgress) = 0;
};

#endif //__PROGRESSI_H_

