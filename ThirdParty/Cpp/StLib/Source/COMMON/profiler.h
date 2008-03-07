/////////////////////////////////////////////////////////////////////////////////////////
// profiler.h
//
// time prifiler implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __PROFILER_H_
#define __PROFILER_H_

#include "prflcntx.h"

//
// CProfiler class
//

class CProfiler
{
public:
    // constructor/destructor
    NOTW CProfiler(LPCTSTR lpcszClassName, LPCTSTR lpcszFunctionName);
    NOTW ~CProfiler();

private:
    // helper functions
    NOTW bool _StartProfiling(LPCTSTR lpcszClassName, LPCTSTR lpcszFunctionName);
    NOTW bool _StopProfiling();

private:
    CString m_strClassName;
    CString m_strFunctionName;

    UINT32 m_nStartTime;
};

//
// CProfileControl class
//

class CProfileControl
{
public:
    // constructor/destructor
    NOTW CProfileControl(CProfileContextI* pCntx);
    NOTW ~CProfileControl();

    // access function
    static NOTW CProfileContextI* GetContext() { ASSERT(m_pOnly); return m_pOnly; }
        // access to the only copy of CProfileContextI context

private:
    static CProfileContextI* m_pOnly;
};

//
// specific profiler declaration
//
// WARNING: you must define one and only one of these macroes before use of CProfiler.
// TODO: to check whether context always is created before the control (maybe we can't rely 
// on it, because of they are global but order of creation of global variables is not defined)

#define DECLARE_TRACE_PROFILER() static CTraceProfileContext cntx; CProfileControl cntrl(&cntx)
#define DECLARE_MBOX_PROFILER() static CMBoxProfileContext cntx; CProfileControl cntrl(&cntx)
#define DECLARE_FILE_PROFILER(FILE_NAME) static CFileProfileContext cntx(FILE_NAME); CProfileControl cntrl(&cntx)

//
// helper macros
//
// Put this macros at the begging of the function which you want to profile

#ifdef _DEBUG
#define PROFILE(CLASS_NAME, FUNC_NAME)
#else
#define PROFILE(CLASS_NAME, FUNC_NAME) CProfiler profiler(_T(#CLASS_NAME), _T(#FUNC_NAME))
#endif //_DEBUG

#endif //__PROFILER_H_

