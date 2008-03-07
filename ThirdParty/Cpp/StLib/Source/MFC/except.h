/////////////////////////////////////////////////////////////////////////////////////////////
// except.h
//
// MFC exceptions functions
/////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __EXCEPT_H_
#define __EXCEPT_H_

//
// error in file format
//

inline void ThrowFormatException() { AfxThrowArchiveException(CArchiveException::badIndex); }
inline void ThrowVersionException() { AfxThrowArchiveException(CArchiveException::badSchema); }
inline void ThrowFileExceptionRT() { CFileException::ThrowErrno(errno); }
inline void ThrowFileExceptionOS() { CFileException::ThrowOsError((LONG)::GetLastError()); }
inline void ThrowFileException(int nCode) { AfxThrowFileException(nCode); }
inline void ThrowFileNameException() { AfxThrowFileException(CFileException::badPath); }

//
// other errors
//

inline void ThrowResourceException() { AfxThrowResourceException(); }
inline void ThrowMemoryException() { AfxThrowMemoryException(); }
inline void ThrowUserException() { AfxThrowUserException(); }
inline void ThrowNotSupportedException() { AfxThrowNotSupportedException(); }
inline void ThrowOsException(HRESULT nCode, LPCTSTR /*lpcszDesc*/) { AfxThrowOleException(nCode); }

//
// common exception helpers
//

inline void ThrowException() // exception
{
    ThrowUserException(); // exception
}

inline void ThrowException(LPCTSTR lpcszFormat, ...) // exception
{
    ASSERT_STRING(lpcszFormat);

    va_list args;
    va_start(args, lpcszFormat);

    TCHAR szBuf[4096];
    int nBuf = _vsntprintf(szBuf, COUNTOF(szBuf), lpcszFormat, args);

    ASSERT(nBuf < COUNTOF(szBuf)); // output truncated as it was > sizeof(szBuffer)
    va_end(args);

    ThrowUserException(); // exception
}

#endif // __EXCEPT_H_

