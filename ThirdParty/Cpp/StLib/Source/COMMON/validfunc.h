/////////////////////////////////////////////////////////////////////////////////////////
// validfunc.h
//
// validation functions checking some expression
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __VALIDFUNC_H_
#define __VALIDFUNC_H_

// system
#include <io.h>

//
// QFileAccess
//
namespace QFileAccess
{
enum EPermission
{
    existence = 0, // existence only
    write     = 2, // write permission
    read      = 4, // read permission
    full      = 6  // read and write permission
};
} // QFileAccess namespace

// file validation function. Returns false if given file hasn't got the required permission
NOTW inline bool IsFile(LPCTSTR lpcszFileName, QFileAccess::EPermission mode)
{
    ASSERT(lpcszFileName != NULL);
    ASSERT(mode == QFileAccess::existence || mode == QFileAccess::write || 
           mode == QFileAccess::read || mode == QFileAccess::full); // unknown access mode

#if _MSC_VER < 1400
    if (_taccess(lpcszFileName, mode) == -1 )
        return false; // file hasn't got required permission
    return true; // file has got the  permission
#else
	return 0 == _taccess_s(lpcszFileName, mode);
#endif

}

// works only on Windows NT/2000/XP for the following objects: access token, event, file,
// file mapping, job, mailslot, mutex, pipe, printer, process, registry key, semaphore,
// serial communication device, socket, thread, or waitable timer
NOTW inline bool IsHandle(HANDLE hObj)
{
    DWORD dwDummy;
    BOOL bRes = ::GetHandleInformation(hObj, &dwDummy);

    return bRes ? true : false;
}

#endif // __VALIDFUNC_H_



