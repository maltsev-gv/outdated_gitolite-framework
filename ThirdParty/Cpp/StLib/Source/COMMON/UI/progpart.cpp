/////////////////////////////////////////////////////////////////////////////////////////
// progpart.h
//
// part of progress indicator implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "progpart.h"
#include "mathex.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CProgressPart class
//

// constructor/destructor
CProgressPart::CProgressPart() : m_pProgress(0), m_nPartsNum(UINT32_MAX), 
                                 m_nMin(UINT32_MAX), m_nMax(UINT32_MAX)
{
}

CProgressPart::~CProgressPart()
{
}

// second level initialization
void CProgressPart::Init(UINT32 nPartsNum, CProgressI* pProgress)
{
    ASSERT_ADDRESS(pProgress, CProgressI);
    ASSERT(nPartsNum > 0); // is not supported

    m_nPartsNum = nPartsNum;
    m_pProgress = pProgress;
}

void CProgressPart::SetPart(UINT32 nPart)
{
    ASSERT(nPart < m_nPartsNum);
    m_nCurPart = nPart;
    SetCurValue ( 0 );
}

// CProgressIndI interface
void CProgressPart::GetMinMax(UINT32* pnMin, UINT32* pnMax)
{
    ASSERT(m_pProgress); // call Init the first
    ASSERT_ADDRESS(pnMin, UINT32);
    ASSERT_ADDRESS(pnMax, UINT32);

    *pnMin = m_nMin;
    *pnMax = m_nMax;
}

UINT32 CProgressPart::GetCurValue()
{
    ASSERT(m_pProgress); // call Init the first

    UINT32 nOutPos = m_pProgress->GetCurValue();

    UINT32 nInPos;
    _Outer2InnerPos(nOutPos, &nInPos);

    return nInPos;
}

UINT32 CProgressPart::GetStepValue()
{
    ASSERT(m_pProgress); // call Init the first
    return m_pProgress->GetStepValue();
}

void CProgressPart::GetTitle(LPTSTR lpBuffer, UINT32 nSize, UINT32* pnFullSize)
{
    ASSERT(m_pProgress); // call Init the first
    ASSERT_ARRAY_ADDRESS(lpBuffer, TCHAR, nSize);
    ASSERT_ADDRESS(pnFullSize, UINT32);

    m_pProgress->GetTitle(lpBuffer, nSize, pnFullSize);
}

UINT32 CProgressPart::GetUpdateSpeed()
{
    ASSERT(m_pProgress); // call Init the first
    return m_pProgress->GetUpdateSpeed();
}

// modifiers
void CProgressPart::SetMinMax(UINT32 nMin, UINT32 nMax)
{
    ASSERT(m_pProgress); // call Init the first
    ASSERT(nMin <= nMax);

    if ( nMax < nMin )
        nMin = nMax; // fix incorrect call

    m_nMin = nMin;
    m_nMax = nMax;
}

void CProgressPart::SetCurValue(UINT32 nVal)
{
    ASSERT(m_pProgress); // call Init the first

    UINT32 nAdjusted = _AdjustPosition(nVal);

    UINT32 nOutPos;
    _Inner2OuterPos(nAdjusted, &nOutPos);

    m_pProgress->SetCurValue(nOutPos);
}

void CProgressPart::SetStepValue(UINT32 nVal)
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT(m_pProgress); // call Init the first
    ASSERT(nVal > 0); // is not supported

    ASSERT(m_nMin <= m_nMax); // to check progress initialization
    UINT32 nLen = m_nMax - m_nMin; // length of relative range
    ASSERT(nLen > 0); // never tested

    FLOAT64 nRelVal = (FLOAT64)nLen / nVal;
    ASSERT(nRelVal != 0.0);

    UINT32 nTotalLen = _GetTotalLen();
    ASSERT(nTotalLen > 0); // never tested

    ASSERT(m_nPartsNum != 0); // to check initialization
    UINT32 nPartLen = (nTotalLen / m_nPartsNum); // length of indicator part

    FLOAT64 nAbsVal = nPartLen / nRelVal;

    m_pProgress->SetStepValue( (UINT32)nAbsVal );
}

void CProgressPart::StepIt(UINT32 nSteps/* = 1*/)
{
    ASSERT(m_pProgress); // call Init the first
    m_pProgress->StepIt(nSteps);
}

void CProgressPart::SetTitle(LPCTSTR lpszName)
{
    ASSERT(m_pProgress); // call Init the first
    ASSERT_STRING(lpszName);
    m_pProgress->SetTitle(lpszName);
}

void CProgressPart::SetUpdateSpeed(UINT32 nSpeed)
{
    ASSERT(m_pProgress); // call Init the first
    m_pProgress->SetUpdateSpeed(nSpeed);
}

void CProgressPart::Delete()
{
    ASSERT(m_pProgress); // call Init the first
    m_pProgress->Delete();
}

// helper functions
UINT32 CProgressPart::_GetTotalLen()
{
    UINT32 nTotalMin; // min, max for whole progress bar
    UINT32 nTotalMax;

    m_pProgress->GetMinMax(&nTotalMin, &nTotalMax);
    ASSERT(nTotalMin <= nTotalMax); // progress is not normalized

    UINT32 nTotalLen = nTotalMax - nTotalMin; // total length of whole, outer progress
    return nTotalLen;
}

void CProgressPart::_GetPartLenAndStartPosition( 
               UINT32 &p_ruiPartLen,
               UINT32 &p_ruiPartStartPos)
{
    ASSERT(m_nMin <= m_nMax); // incorrect initialization of the inner progress
    ASSERT(m_nMin != UINT32_MAX && m_nMax != UINT32_MAX); // call SetMinMax the first

    UINT32 nOuterLen = _GetTotalLen(); // get length of whole, outer indicator

    if ( nOuterLen == 0 )
    {
        NOT_TESTED1(_PAVEL_); // never tested. Specific situation
        // outer progress is empty
        p_ruiPartLen = 0;
        p_ruiPartStartPos = 0;
    }

    else
    {
        ASSERT(m_nPartsNum != 0); // is not supported. WARNING: divided by zero
        UINT32 nPartLen = (nOuterLen / m_nPartsNum); // length of our progress part
        p_ruiPartStartPos = nPartLen * m_nCurPart;
        //for non integer devision
        if( m_nPartsNum - 1 == m_nCurPart )
        {
            nPartLen += nOuterLen % m_nPartsNum;
        }
        p_ruiPartLen = nPartLen;
    }
}

UINT32 CProgressPart::_AdjustPosition(UINT32 nPos)
{
    if ( nPos < m_nMin )
        return m_nMin; // out of min, adjust to min

    if ( nPos > m_nMax )
        return m_nMax; // out of max, adjsut to max

    return nPos; // is suitable for us
}

// convertors
void CProgressPart::_Inner2OuterPos(UINT32 nInPos, UINT32* pnOutPos)
{
    ASSERT_ADDRESS(pnOutPos, UINT32);
    ASSERT(nInPos >= m_nMin && nInPos <= m_nMax); // position is not adjusted
    ASSERT(m_nMin <= m_nMax); // incorrect initialization of the inner progress
    ASSERT(m_nMin != UINT32_MAX && m_nMax != UINT32_MAX); // call SetMinMax the first

    UINT32 nPartLen = 0;
    UINT32 nPartStartPos = 0; // position of outer progress where 
        // our inner part begins
    _GetPartLenAndStartPosition( nPartLen, nPartStartPos);

    ASSERT(nPartStartPos >= _GetOuterMin()); // out of range
    ASSERT(nPartStartPos <= _GetOuterMax());

    if ( m_nMin == m_nMax )
    {
        NOT_TESTED1(_PAVEL_); // never tested. Specific situation
        *pnOutPos = nPartStartPos + nPartLen; // empty part of inner progress
    }

    else
    {
        UINT32 nOffset = MulDivU32(nInPos - m_nMin, nPartLen, m_nMax - m_nMin);
        *pnOutPos = nPartStartPos + nOffset;
    }
}

void CProgressPart::_Outer2InnerPos(UINT32 /*nOutPos*/, UINT32* /*pnInPos*/)
{
    ASSERT(false); // not implemented
}

// heleprs
UINT32 CProgressPart::_GetOuterMin()
{
    UINT32 nMin; // min, max for whole, outer progress bar
    UINT32 nMax;
    m_pProgress->GetMinMax(&nMin, &nMax);

    ASSERT(nMin <= nMax); // progress is not normalized
    return nMin;
}

UINT32 CProgressPart::_GetOuterMax()
{
    UINT32 nMin; // min, max for whole, outer progress bar
    UINT32 nMax;
    m_pProgress->GetMinMax(&nMin, &nMax);

    ASSERT(nMin <= nMax); // progress is not normalized
    return nMax;
}
