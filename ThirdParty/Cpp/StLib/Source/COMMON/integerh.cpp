/////////////////////////////////////////////////////////////////////////////////////////
// integerh.cpp
//
// helpers for integer numbers
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "integerh.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// converters
//

// used consts
static const UINT32 gs_nUINT32_BYTES_LEN = sizeof(UINT32); // the length of uint32 type

UINT32 ConvStrToUINT32(LPCTSTR lpszVal)
{
    ASSERT_STRING(lpszVal);

    size_t nValLen = _tcslen(lpszVal);
    nValLen = min(nValLen, gs_nUINT32_BYTES_LEN); // cut too long value

    BYTE btBuf[gs_nUINT32_BYTES_LEN]; // resulting buffer
	size_t nI;
    for ( nI = 0; nI < nValLen; nI++ )
        btBuf[nI] = BYTE(lpszVal[nI]);

    for(; nI < gs_nUINT32_BYTES_LEN; nI++)
        btBuf[nI] = 0; // set to zero the remaining bytes

    return *(UINT32*)&btBuf;
}

bool ConvUINT32ToStr(UINT32 nVal, TCHAR* pBuf, size_t nBufSize)
{
    ASSERT_ARRAY_ADDRESS(pBuf, TCHAR, nBufSize);

    if ( nBufSize < gs_nUINT32_BYTES_LEN + 1 )
        return false;

    BYTE* pVal = (BYTE*)&nVal;
	UINT32 nI;
    for( nI = 0; nI < gs_nUINT32_BYTES_LEN; nI++)
        pBuf[nI] = TCHAR(pVal[nI]);

    pBuf[nI] = _T('\0'); // set terminator
    return true;
}


