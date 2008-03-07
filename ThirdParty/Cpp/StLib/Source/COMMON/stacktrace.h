/////////////////////////////////////////////////////////////////////////////////////////
// stacktrace.h
//
// helper class for generation stack trace for current thread
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __STACKTRACE_H_
#define __STACKTRACE_H_

#include "stackcntx.h"

//
// CStackTrace class
//
// Based on DbgHelp library. WARNING_MT: all DbgHelp functions are single threaded. Therefore,
// calls from more than one thread to this function will likely result in unexpected behavior 
// or memory corruption. To avoid this, you must synchronize all concurrent calls from more 
// than one thread to functions of this class. 
// TODO: never tested in unicode and on the following platforms: Windows 95, 98, NT4

class CStackTrace
{
public:
    // constructor/destructor
    NOTW CStackTrace();
    NOTW ~CStackTrace();

    // implementation
    NOTW void Dump();

private:
    // helper functions
    NOTW void _DumpThreadStack(HANDLE hProcess, HANDLE hThread, CSTraceContextI* pCntx);
};

//
// CSTraceControl class
//
// WARNING_MT: you must define one and only one istance of this class and init it before use
// of CStackTrace. Pointer returned from GetControl is MT safe. Use Lock functions in order 
// to use CStackTrace instances

class CSTraceControl
{
public:
    // constructor/destructor
    NOTW CSTraceControl(CSTraceContextI* pCntx);
    NOTW ~CSTraceControl();

    // access function
    NOTW CSTraceContextI* GetContext() { ASSERT(m_pCntx != 0); return m_pCntx; }

    // lock functions
    static NOTW void Lock();
    static NOTW void UnLock();

    // static function
    static NOTW CSTraceControl* GetControl() { return m_pOnly; }
        // access to the only copy of CSTraceControl context.  Returns null if there is not 
        // any declared control

private:
    CSTraceContextI* m_pCntx;
    CCriticalSection m_guard;

    static CSTraceControl* m_pOnly;
};

//
// specific stace tracer declaration
//
// WARNING: you must define one and only one of these macroses before use of CStackTracer.

#define DECLARE_TRACE_STACK_TRACER() static CTraceSTraceCntx cntx; static CSTraceControl ctrl(&cntx)
#define DECLARE_OUTPUT_STACK_TRACER() static COutputSTraceCntx cntx; static CSTraceControl ctrl(&cntx)
#define DECLARE_FILE_STACK_TRACER(FILE_NAME) static CFileSTraceCntx cntx(FILE_NAME); static CSTraceControl ctrl(&cntx)

//
// helper macros
//
// Put this macros in the the function which you want to trace the stack

#define TRACE_STACK() do { CSTraceControl::Lock(); CStackTrace tracer; tracer.Dump(); CSTraceControl::UnLock(); } while(0)

#endif //__STACKTRACE_H_

