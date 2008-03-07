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
    return AfxIsValidString(lpszString, nLength);
}

// string validation for ANSI strings
inline BOOL IsValidString(LPCSTR lpszString, int nLength = -1)
{
    return AfxIsValidString(lpszString, nLength);
}

// address validation
inline BOOL IsValidAddress(const void* pAddr, UINT nBytes, BOOL bReadWrite = TRUE)
{
    return AfxIsValidAddress(pAddr, nBytes, bReadWrite);
}

// code validation
inline BOOL IsValidCode(const void* pCode)
{
    return (pCode != NULL && !IsBadCodePtr((FARPROC)pCode)) ;
}

#endif // __VALIDADRS_H_



