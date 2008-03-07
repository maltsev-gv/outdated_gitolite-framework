/////////////////////////////////////////////////////////////////////////////////////////////
// excepth.h
//
// exceptions throwing helpers
/////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __EXCEPTH_H_
#define __EXCEPTH_H_

// include specific exception functions for different libraries
#include "except.h"

#ifndef TEST_EX

// common exception helper
inline void ThrowException(); // exception, throws an exception without any description
inline void ThrowException(LPCTSTR lpcszFormat, ...); // exception, with formatted description

// error in file format
inline void VRF_FORMAT(BOOL bRes) { if(!bRes) ThrowFormatException(); }
inline void BAD_FORMAT() { ThrowFormatException(); }
inline void VRF_VERSION(BOOL bRes) { if(!bRes) ThrowVersionException(); }
inline void VRF_RT_FILE_ERROR(BOOL bRes) { if (!bRes) ThrowFileExceptionRT(); }
inline void VRF_OS_FILE_ERROR(BOOL bRes) { if (!bRes) ThrowFileExceptionOS(); }
inline void VRF_FILE_ERROR_(BOOL bRes, int nCode) { if (!bRes) ThrowFileException(nCode); }
inline void VRF_FILE_NAME(BOOL bRes) { if (!bRes) ThrowFileNameException(); }

// other errors
inline void VRF_RESOURCE(BOOL bRes) { if(!bRes) ThrowResourceException(); }
inline void VRF_MEMORY(BOOL bRes) { if(!bRes) ThrowMemoryException(); }
inline void VRF_USER(BOOL bRes) { if(!bRes) ThrowUserException(); }
inline void VRF_NOT_SUPPORTED(BOOL bRes) { if(!bRes) ThrowNotSupportedException(); }
inline void VRF_OS_ERROR(HRESULT nCode, LPCTSTR lpcszDesc = NULL) { if(FAILED(nCode)) ThrowOsException(nCode, lpcszDesc); }
inline void VRF_WIN_ERROR(DWORD dwErr) { VRF_OS_ERROR(HRESULT_FROM_WIN32(dwErr));}

#else // #ifdef TEST_EX

// test
#include "testex.h"

// the following functions work only if the project defines the global TEST_EX macros. You
// may use them to be sure that all your exceptions are catched correctly. WARNING: don't
// use TEST_EX macros in release product version (just for test). 

// error in file format
inline void VRF_FORMAT(BOOL bRes)
{
    THROW_TEST_EXCEPTION(); // may throw test exception
    if(!bRes) ThrowFormatException();
}

inline void BAD_FORMAT()
{
    THROW_TEST_EXCEPTION(); // may throw test exception
    ThrowFormatException();
}

inline void VRF_VERSION(BOOL bRes)
{
    THROW_TEST_EXCEPTION(); // may throw test exception
    if(!bRes) ThrowVersionException();
}

inline void VRF_RT_FILE_ERROR(BOOL bRes)
{
    THROW_TEST_EXCEPTION(); // may throw test exception
    if (!bRes) ThrowFileExceptionRT();
}

inline void VRF_OS_FILE_ERROR(BOOL bRes)
{
    THROW_TEST_EXCEPTION(); // may throw test exception
    if (!bRes) ThrowFileExceptionOS();
}

inline void VRF_FILE_ERROR_(BOOL bRes, int nCode)
{
    THROW_TEST_EXCEPTION(); // may throw test exception
    if (!bRes) ThrowFileException(nCode);
}

inline void VRF_FILE_NAME(BOOL bRes)
{
    THROW_TEST_EXCEPTION(); // may throw test exception
    if (!bRes) ThrowFileNameException();
}

// other errors
inline void VRF_RESOURCE(BOOL bRes)
{
    THROW_TEST_EXCEPTION(); // may throw test exception
    if(!bRes) ThrowResourceException();
}

inline void VRF_MEMORY(BOOL bRes)
{
    THROW_TEST_EXCEPTION(); // may throw test exception
    if(!bRes) ThrowMemoryException();
}

inline void VRF_USER(BOOL bRes)
{
    THROW_TEST_EXCEPTION(); // may throw test exception
    if(!bRes) ThrowUserException();
}

inline void VRF_NOT_SUPPORTED(BOOL bRes)
{
    THROW_TEST_EXCEPTION(); // may throw test exception
    if(!bRes) ThrowNotSupportedException();
}

inline void VRF_OS_ERROR(HRESULT nCode, LPCTSTR lpcszDesc = NULL)
{
    THROW_TEST_EXCEPTION(); // may throw test exception
    if(FAILED(nCode)) ThrowOsException(nCode, lpcszDesc);
}

inline void VRF_WIN_ERROR(DWORD dwErr)
{
    THROW_TEST_EXCEPTION(); // may throw test exception
    VRF_OS_ERROR(HRESULT_FROM_WIN32(dwErr));
}

#endif // TEST_EX

#endif // __EXCEPTH_H_

