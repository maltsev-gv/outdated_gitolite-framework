/////////////////////////////////////////////////////////////////////////////////////////
// validadrs.h
//
// functions of address validation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __VALIDADRS_H_
#define __VALIDADRS_H_

// string validation for UNICODE strings
inline BOOL IsValidString(LPCWSTR lpszString, int nLength = -1)
{
    if ( lpszString == NULL )
        return FALSE;

    return ::IsBadStringPtrW(lpszString, nLength) == 0;
}

// string validation for ANSI strings
inline BOOL IsValidString(LPCSTR lpszString, int nLength = -1)
{
    if ( lpszString == NULL )
        return FALSE;

    return ::IsBadStringPtrA(lpszString, nLength) == 0;
}

// address validation
inline BOOL IsValidAddress(const void* pAddr, size_t nBytes, BOOL bReadWrite = TRUE)
{
    return (pAddr != NULL && !IsBadReadPtr(pAddr, nBytes) &&
        (!bReadWrite || !IsBadWritePtr((LPVOID)pAddr, nBytes)));
}

// code validation
inline BOOL IsValidCode(const void* pCode)
{
    return (pCode != NULL && !IsBadCodePtr((FARPROC)pCode));
}

#endif // __VALIDADRS_H_



