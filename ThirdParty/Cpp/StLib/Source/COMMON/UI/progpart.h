/////////////////////////////////////////////////////////////////////////////////////////
// progpart.h
//
// part of progress indicator implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __PROGPART_H_
#define __PROGPART_H_

#include "progressi.h"

//
// CProgressPart class
//

class CProgressPart : public CProgressI
{
public:
    // constructor/destructor
    NOTW CProgressPart();
    NOTW ~CProgressPart();

    // second level initialization
    NOTW void Init(UINT32 nPartsNum, CProgressI* pProgress); // max parts must be greater
        // than 0, asserts if it's not so

    NOTW void SetPart(UINT32 nPart);

    // CProgressI interface
    virtual NOTW void GetMinMax(UINT32* pnMin, UINT32* pnMax);
    virtual NOTW UINT32 GetCurValue();
    virtual NOTW UINT32 GetStepValue();
    virtual NOTW void GetTitle(LPTSTR lpBuffer, UINT32 nSize, UINT32* pnFullSize);
    virtual NOTW UINT32 GetUpdateSpeed();

    // modifiers
    virtual NOTW void SetMinMax(UINT32 nMin, UINT32 nMax); // asserts and fixes if nMax < 
        // nMin
    virtual NOTW void SetCurValue(UINT32 nVal);
    virtual NOTW void SetStepValue(UINT32 nVal);
    virtual NOTW void StepIt(UINT32 nSteps = 1);
    virtual NOTW void SetTitle(LPCTSTR lpszName);
    virtual NOTW void SetUpdateSpeed(UINT32 nSpeed);

    virtual NOTW void Delete();

private:
    // helper functions
    NOTW UINT32 _GetTotalLen(); // returns total length of whole progress bar
    NOTW void _GetPartLenAndStartPosition( 
               UINT32 &p_ruiPartLen,
               UINT32 &p_ruiPartStartPos); //sets current part length & its start position
    NOTW UINT32 _AdjustPosition(UINT32 nPos); // adjusts position according to min. max

    // convertors
    NOTW void _Inner2OuterPos(UINT32 nInPos, UINT32* pnOutPos);
    NOTW void _Outer2InnerPos(UINT32 nOutPos, UINT32* pnInPos);

    // heleprs
    NOTW UINT32 _GetOuterMin();
    NOTW UINT32 _GetOuterMax();

private:
    CProgressI* m_pProgress; // outer progress

    UINT32 m_nMin;
    UINT32 m_nMax;

    UINT32 m_nPartsNum;
    UINT32 m_nCurPart;
};

//
// TODO: implement CProgressPartColl to split progress into several parts (this class has
// to mimic a behaviour of a factory pattern)
//

#endif // __PROGPART_H_
