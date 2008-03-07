/////////////////////////////////////////////////////////////////////////////////////////
// profiler.cpp
//
// time prifiler implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "profiler.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif // _DEBUG

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CProfiler class
//

// constructor/destructor
CProfiler::CProfiler(LPCTSTR lpcszClassName, LPCTSTR lpcszFunctionName)
{
    VERIFY(_StartProfiling(lpcszClassName, lpcszFunctionName));
}

CProfiler::~CProfiler()
{
    VERIFY(_StopProfiling());
}

// helper functions
bool CProfiler::_StartProfiling(LPCTSTR lpcszClassName, LPCTSTR lpcszFunctionName)
{
    ASSERT_STRING(lpcszClassName);
    ASSERT_STRING(lpcszFunctionName);

    bool bRes = false;
TRY
{
    m_strClassName = lpcszClassName; // exception
    m_strFunctionName = lpcszFunctionName; // exception

    m_nStartTime = ::GetTickCount();
    bRes = true;
}
END_TRY

    return bRes;
}

bool CProfiler::_StopProfiling()
{
    UINT32 nStopTime = ::GetTickCount();
    ASSERT(m_nStartTime <= nStopTime);

    CProfileContextI* pCntx = CProfileControl::GetContext();
    if(pCntx != 0)
    {
        VERIFY(pCntx->Lock());

        UINT32 nDuration = nStopTime - m_nStartTime;
        bool bRes = pCntx->Push(m_strClassName, m_strFunctionName, nDuration);

        VERIFY(pCntx->UnLock());
        return bRes;
    }

    else
        return false; // no context, so we can't profile
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CProfileControl class
//

CProfileContextI* CProfileControl::m_pOnly = 0;

// constructor/destructor
CProfileControl::CProfileControl(CProfileContextI* pCntx)
{
    ASSERT_ADDRESS(pCntx, CProfileContextI);
    ASSERT(m_pOnly == 0);
    m_pOnly = pCntx;
}

CProfileControl::~CProfileControl()
{
    m_pOnly = 0;
}

