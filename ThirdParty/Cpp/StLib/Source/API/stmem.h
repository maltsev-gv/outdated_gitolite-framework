/////////////////////////////////////////////////////////////////////////////////////////
// stmem.h
//
// helpers for memory tracking allocation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __STMEM_H_
#define __STMEM_H_

//
// Global helpers
//

#ifdef _DEBUG
void* __cdecl operator new(size_t nSize, LPCSTR lpszFileName, int nLine);

// it's just matching operator delete that frees memory if initialization throws an exception
#if _MSC_VER >= 1200
void __cdecl operator delete(void* pData, LPCSTR lpszFileName, int nLine);
#endif // _MSC_VER >= 1200

#define DEBUG_NEW new(THIS_FILE, __LINE__)
#else // _DEBUG

#define DEBUG_NEW new
#endif // _RELEASE

#endif //__STMEM_H_

