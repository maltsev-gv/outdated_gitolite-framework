//////////////////////////////////////////////////////////////////////////////////////////////
// seh.h
//
// helper for conversion structured exception to cpp exception
//////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __SEH_H_
#define __SEH_H_

// system
#include <eh.h>

//
// CSEx class. WARNING: if you use structured exception then objects' destructors are not
// called. Therefore you must be sure you have not objects needing in destruction while you
// operating with the following classes

class CSEx
{
public:
    // constructor/destructor
    NOTW CSEx(PEXCEPTION_POINTERS pep);
    NOTW ~CSEx();

    // return an address where the exception occurs
    NOTW PVOID GetSExAddr() { return (m_err.ExceptionAddress); }

    // operators
    NOTW operator DWORD() { return(m_err.ExceptionCode); }

private:
    EXCEPTION_RECORD m_err; // platform independent information about exception
    CONTEXT m_cntx; // platform dependent information about exception
};

//
// CSehFrame class
//

class CSehFrame
{
public:
    // constructor/destructor
    NOTW CSehFrame();
    NOTW ~CSehFrame();

    // helpers. If need to handle structured exception on different you have to call MapSe2Ce
    // on each thread (because each thread has its own se translator)
    void MapSe2Ce();
    void UnmapSe2Ce(); // asserts if MapSe2Ce was not called before

private:
        // hooks
    static void _cdecl _TranslateSe2Ce(UINT nCode, PEXCEPTION_POINTERS pep); // exception

private:
    _se_translator_function m_func;

#ifdef _DEBUG
    bool m_bMapped; // false if MapSe2Ce was not called
#endif
};

//
// CSehFrameH class. Holder for seh frame
//

class CSehFrameH
{
public:
    // constructor/destructor
    NOTW CSehFrameH(CSehFrame* pFrame) { pFrame->MapSe2Ce(); m_pFrame = pFrame; }
    NOTW ~CSehFrameH() { m_pFrame->UnmapSe2Ce(); m_pFrame = 0; }

private:
    CSehFrame* m_pFrame;
};

//
// DECLARE_STRUCTURED_EXCEPTION macros
//

#define DECLARE_STRUCTURED_EXCEPTION(CLASS_NAME)\
\
class CLASS_NAME: public CSEx\
{\
public:\
    NOTW CLASS_NAME(PEXCEPTION_POINTERS pep) : CSEx(pep) {}\
};

// implementation of some kinds of structured exceptions. NOTE: don't forget to add a throwing
// of the new structured exception in the _TranslateSe2Ce. TODO: add others
DECLARE_STRUCTURED_EXCEPTION(CAccessViolation)
DECLARE_STRUCTURED_EXCEPTION(CDivideByZero)
DECLARE_STRUCTURED_EXCEPTION(CStackOverflow)

#endif // __SEH_H_

