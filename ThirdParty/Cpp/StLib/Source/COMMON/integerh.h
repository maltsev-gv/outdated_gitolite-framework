/////////////////////////////////////////////////////////////////////////////////////////
// integerh.h
//
// helpers for integer numbers
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __INTEGERH_H_
#define __INTEGERH_H_

// converters
NOTW UINT32 ConvStrToUINT32(LPCTSTR lpszVal); // returns 0 if the given string is empty,
    // otherwise 32 bits code gotten from the first four string's symbols

NOTW bool ConvUINT32ToStr(UINT32 nVal, TCHAR* pBuf, size_t nBufSize); // returns false if
    // resulting buffer is not enough to fit uint32 value

#endif // __INTEGERH_H_
