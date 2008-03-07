/////////////////////////////////////////////////////////////////////////////////////////
// stacktrace.cpp
//
// helper class for generation stack trace for current thread
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "stacktrace.h"

// WARNING: we link old version of dbghlp.dll (it guarantees it will work on Windows 95,98)
#include <imagehlp.h>
#pragma comment(lib, "imagehlp.lib")

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif // _DEBUG

// TODO: MAKE WIN64 compartible code !!!!
#pragma warning(disable: 4244)
#pragma warning(disable: 4312)

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// helper functions
//

static DWORD __stdcall GetModuleBase(HANDLE hProcess, DWORD dwReturnAddress)
{
    IMAGEHLP_MODULE moduleInfo;

    if ( SymGetModuleInfo(hProcess, dwReturnAddress, &moduleInfo) )
        return moduleInfo.BaseOfImage;

    // get information about a range of pages within the virtual address space of a specified 
    // process
    MEMORY_BASIC_INFORMATION buffer;

    if (::VirtualQueryEx(hProcess, (LPVOID) dwReturnAddress, &buffer, sizeof(buffer)))
    {
        CHAR szFile[MAX_PATH];
        DWORD dwRes = GetModuleFileNameA((HINSTANCE)buffer.AllocationBase, szFile, MAX_PATH);

        LPSTR lpszModuleName = (dwRes ? szFile : NULL);
        UINT_PTR dwBaseOfDll = (UINT_PTR) buffer.AllocationBase;

        if ( !SymLoadModule(hProcess, NULL, lpszModuleName, NULL, dwBaseOfDll, 0))
            NULL_OP(); // ignore the return code since we can't do anything with it.

        return dwBaseOfDll;
    }
    else
        NULL_OP(); // there is not information about pages

    return 0;
}

namespace
{
static const UINT32 gs_nMODULE_NAME_LEN = 64;
static const UINT32 gs_nSYMBOL_NAME_LEN = 128;

struct SSymbolInfo
{
    TCHAR szModule[gs_nMODULE_NAME_LEN];
    TCHAR szSymbol[gs_nSYMBOL_NAME_LEN];
};

} // namespace

static void ResolveSymbol(HANDLE hProcess, DWORD dwAddress, SSymbolInfo* pSymbol)
{
    ASSERT(hProcess != 0);
    ASSERT(dwAddress != 0);
    ASSERT_ADDRESS(pSymbol, SSymbolInfo);

    IMAGEHLP_MODULE mi;
    memset(pSymbol, 0, sizeof(SSymbolInfo));
    mi.SizeOfStruct = sizeof(IMAGEHLP_MODULE);

    // gets module name
    if ( !SymGetModuleInfo(hProcess, dwAddress, &mi) )
        _tcscpy(pSymbol->szModule, _T("<no module>"));

    else
    {
        CString strF = mi.ImageName; // egnore exception. For unicode compatible
        _tcsncpy(pSymbol->szModule, strF, COUNTOF(pSymbol->szModule));
    }

    // get function name and offset from base dll address
try
{
    union
    {
        IMAGEHLP_SYMBOL sym;
        CHAR szSymbols[sizeof(IMAGEHLP_SYMBOL) + 255]; // it's just interested trick to allocate
        // extra memory for symbol name. TODO: think about is't portable
    };

    sym.SizeOfStruct = sizeof(IMAGEHLP_SYMBOL);
    sym.Address = dwAddress;
    sym.MaxNameLength = 255;
    
    DWORD dwOffset;
    if ( SymGetSymFromAddr(hProcess, dwAddress, &dwOffset, &sym) )
    {
        LPSTR pszSymbol = sym.Name;
        CHAR szUndec[256]; // this buffer must be enough
        
        if ( UnDecorateSymbolName(sym.Name, szUndec, COUNTOF(szUndec), 
             UNDNAME_NO_MS_KEYWORDS | UNDNAME_NO_ACCESS_SPECIFIERS))
        {
            pszSymbol = szUndec;
        }

        // add offset from base dll address
        CString strF = pszSymbol; // ignore exception. For unicode compatible

        TCHAR szWithOffset[256]; // this buffer must be enough
        wsprintf(szWithOffset, _T("%s + %d bytes"), strF, dwOffset);

        // form resulted symbol string
        _tcsncpy(pSymbol->szSymbol, szWithOffset, COUNTOF(pSymbol->szSymbol));
    }
    else
        _tcsncpy(pSymbol->szSymbol, _T("<no symbol>"), COUNTOF(pSymbol->szSymbol));
}
catch(...)
{
    NOT_TESTED1(_PAVEL_); // never tested
    _tcsncpy(pSymbol->szSymbol, _T("<EX: no symbol>"), COUNTOF(pSymbol->szSymbol));
}
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CStackTrace class
//

// constructor/destructor
CStackTrace::CStackTrace()
{
}

CStackTrace::~CStackTrace()
{
}

// implementation
void CStackTrace::Dump()
{
    CSTraceControl* pControl = CSTraceControl::GetControl();
    if ( pControl != 0 )
    {
        HANDLE hProcess = ::GetCurrentProcess();
        HANDLE hThread = ::GetCurrentThread();

        if ( !SymInitialize(hProcess, NULL, FALSE) )
            return; // IMAGEHLP.DLL wasn't found so nothing to trace

        CSTraceContextI* pCntx = pControl->GetContext();
        _DumpThreadStack(hProcess, hThread, pCntx);

        // deallocates all resources associated with the process handler
        if ( !SymCleanup(hProcess) )
            NULL_OP(); // may be memory and resource leaks
    }

    else
        NULL_OP(); // no context, so we can't trace the stack
}

// helper functions
void CStackTrace::_DumpThreadStack(HANDLE hProcess, HANDLE hThread, CSTraceContextI* pCntx)
{
    ASSERT(hProcess != NULL);
    ASSERT(hThread != NULL);
    ASSERT_ADDRESS(pCntx, CSTraceContextI);

    // force undecorated names to get params
    DWORD dw = SymGetOptions();
    dw &= ~SYMOPT_UNDNAME;
    SymSetOptions(dw);

    // WARNING: this version of stack trace is valid only for current thread. If it's
    // going to change in the future then given thread must be suspended during of context
    // getting (we can get valid registers only if thread is suspended, but now we can't
    // suspend itself)
    CONTEXT threadContext;
    threadContext.ContextFlags = CONTEXT_FULL;

    if ( !::GetThreadContext(hThread, &threadContext) )
    {
        // this context is required only when the machine type parameter is not IMAGE_FILE_MACHINE_I386.
        // However, it is recommended that this parameter contain a valid context record. This 
        // allows StackWalk to handle a greater variety of situations (see MSDN comments about 
        // StackWalk)
        NOT_TESTED1(_PAVEL_); // never tested
        memset(&threadContext, 0, sizeof(threadContext));
    }

    STACKFRAME stackFrame;
    memset(&stackFrame, 0, sizeof(stackFrame));

    stackFrame.AddrPC.Mode = AddrModeFlat;
    DWORD dwMachType;

#if defined(_M_IX86)
    dwMachType                  = IMAGE_FILE_MACHINE_I386;

    // program counter, stack pointer, and frame pointer
    stackFrame.AddrPC.Offset    = threadContext.Eip;
    stackFrame.AddrStack.Offset = threadContext.Esp;
    stackFrame.AddrStack.Mode   = AddrModeFlat;
    stackFrame.AddrFrame.Offset = threadContext.Ebp;
    stackFrame.AddrFrame.Mode   = AddrModeFlat;
#else
// TODO: implement stack frame for others CPUs
#error CPU-dependent code: unknown target machine
#endif

    CArray<DWORD, DWORD> adwAddress;
    adwAddress.SetSize(0, 16);

    for (int nFrame = 0; nFrame < 1024; nFrame++)
    {
        if (!StackWalk(dwMachType, hProcess, hThread, &stackFrame, &threadContext, NULL,
            SymFunctionTableAccess, GetModuleBase, NULL))
        {
            break;
        }

        adwAddress.SetAtGrow(nFrame, stackFrame.AddrPC.Offset); // ignore exception
    }

    // dump it out now
    size_t cAddresses = adwAddress.GetSize();
    ASSERT(cAddresses != 0); // at least a adress must be present. Why?

    for (size_t nAddress = 0; nAddress < cAddresses; nAddress++)
    {
        DWORD dwAddress = adwAddress[nAddress];

        SSymbolInfo info;
        ResolveSymbol(hProcess, dwAddress, &info);

        TCHAR szAddress[255];
        wsprintf(szAddress, _T("Address %8.8X: "), dwAddress);

        TCHAR szDump[255];
        wsprintf(szDump, _T("%s %s %s\n"), szAddress, info.szModule, info.szSymbol);

        pCntx->Push(szDump);
    }
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CSTraceControl class
//

CSTraceControl* CSTraceControl::m_pOnly = 0;

// constructor/destructor
CSTraceControl::CSTraceControl(CSTraceContextI* pCntx)
{
    ASSERT_ADDRESS(pCntx, CSTraceContextI);
    ASSERT(m_pOnly == 0); // must be only once copy of trace control (use helper macroes)

    m_pCntx = pCntx;
    m_pOnly = this;
}

CSTraceControl::~CSTraceControl()
{
    ASSERT(m_pOnly == this);
    m_pOnly = 0;
}

// lock functions
/*static*/ void CSTraceControl::Lock()
{
    CSTraceControl* pControl = CSTraceControl::GetControl();

    if ( pControl != 0 )
        VERIFY(pControl->m_guard.Lock());
}

/*static*/ void CSTraceControl::UnLock()
{
    CSTraceControl* pControl = CSTraceControl::GetControl();

    if ( pControl != 0 )
        VERIFY(pControl->m_guard.Unlock());
}

