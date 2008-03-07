/////////////////////////////////////////////////////////////////////////////////////////
// stmem.cpp
//
// helpers for memory tracking allocation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "stmem.h"

// system
#include <new>

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// helpers
//

static void __HandleOutOfMemory(size_t nSize) // exception
{
    // allocation was unsuccessful; find out what the current error-handling function is
    _PNH pHandler = _set_new_handler(NULL);
    _set_new_handler(pHandler);

    if ( pHandler != NULL )
    {
        try
        {
            (*pHandler)(nSize); // call global out-of-memory handler, can throw std::bad_alloc
        }
        catch(std::bad_alloc&)
        {
            VRF_MEMORY(false); // exception, convert to standard exception
        }
    }

    else
        VRF_MEMORY(false); // exception, throw default
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// non-diagnostic memory routines
//

void* __cdecl operator new(size_t nSize)
{
    while(1)
    {

#ifdef _DEBUG
        void* pResult = _malloc_dbg(nSize, _NORMAL_BLOCK, NULL, 0);
#else // _DEBUG
        void* pResult = malloc(nSize);
#endif // _RELEASE

        if (pResult != NULL)
            return pResult;

        __HandleOutOfMemory(nSize); // exception
    }

    return NULL; // fake return
}

void __cdecl operator delete(void* p)
{
#ifdef _DEBUG
    _free_dbg(p, _NORMAL_BLOCK);
#else // _DEBUG
    free(p);
#endif // _RELEASE
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// debug memory diagnostic globals helpers
//

#ifdef _DEBUG
// Debug verion of memory allocated operators
void* __cdecl operator new(size_t nSize, LPCSTR lpszFileName, int nLine)
{
    while(1)
    {
        void* pResult = _malloc_dbg(nSize, _NORMAL_BLOCK, lpszFileName, nLine);

        if (pResult != NULL)
            return pResult;

        __HandleOutOfMemory(nSize); // exception
    }

    return NULL; // fake return
}
#else // _DEBUG
// Release verion of memory allocated operators. These operators work only when debugging
// client tries to link release version of stlib. And they don't work when client is release
void* __cdecl operator new(size_t nSize, LPCSTR /*lpszFileName*/, int /*nLine*/)
{
    return ::operator new(nSize);
}
#endif // _RELEASE

#if _MSC_VER >= 1200
void __cdecl operator delete(void* pData, LPCSTR /*lpszFileName*/, int /*nLine*/)
{
    ::operator delete(pData);
}
#endif // _MSC_VER >= 1200

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CDebugState class
//

#ifdef _DEBUG
class CDebugState
{
public:
    // constructor/destructor
    CDebugState();
    ~CDebugState();
};

// constructor/destructor
CDebugState::CDebugState()
{
    // add here all you suppose is necessary for debug initialization
}

CDebugState::~CDebugState()
{
    _CrtDumpMemoryLeaks();
}

#pragma warning(disable: 4074)
#pragma init_seg(compiler) // we must be sure that we will be constructed the first
static CDebugState dbg_state; // just for memory leak reports

#endif // _DEBUG

