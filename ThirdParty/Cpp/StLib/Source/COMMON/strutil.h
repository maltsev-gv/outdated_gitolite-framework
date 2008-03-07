/////////////////////////////////////////////////////////////////////////////////////////
// strutil.h
//
// string utilities
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __STRUTIL_H_
#define __STRUTIL_H_

//
// string helpers
//

// the following functions work like as usual string functions but fills pnFullSize with
// the actual buffer size necessary to copy whole source string into resulting buffer
// containg null terminator. Nothing copies or appends if length of the dest string is
// zero. WARNING: truncate the result if it is not fitted into resulting buffer
NOTW void TcsnCpy1(const TCHAR* pSource, TCHAR* pDest, size_t nDestLen, size_t* pnFullSize);
NOTW void TcsnCat(const TCHAR* pSource, TCHAR* pDest, size_t nDestLen, size_t* pnFullSize);

// return the sequence length of the given symbol in the string
NOTW size_t TcsLSeqLen(const TCHAR* pStr, TCHAR tcSymbol); // left symbol sequence
NOTW size_t TcsRSeqLen(const TCHAR* pStr, TCHAR tcSymbol); // right symbol sequence

//
// QFixSymbol::Enum enum
//

namespace QFixSymbol
{
enum Enum
{
    noNeed,    // need to remove required symbol at the left and right
    needLeft,  // need to set required symbol only at the left
    needRight, // need to set required symbol only at the right
    needBoth,  // need to set required symbol both at the left and at the right
};
}

NOTW bool FixSymbol(LPCTSTR pStr, QFixSymbol::Enum nWhereFix, TCHAR tcSymbol, TCHAR* pBuf,
                                                                    size_t nBufSize);

NOTW bool HexStringToBin( 
    LPCTSTR szData, // hex value string, for example "afde123456"
    BYTE *pbtDataBuff, // output buffer
    UINT32 usDataBuff,  // max possible size of buffer
    UINT32 *punBytesWriten); // number of writen bytes in the buffer

void Variant2String(const VARIANT& var, CString* pstr); // exception. Throws an exception
    // if var type is not BSTR

//
// QFixQuotes::Enum enum
//

namespace QFixQuotes
{
enum Enum
{
    needQuotes, // need to set the end quotes of the string
    noQuotes    // need to remove the end quotes of the string
};
}

NOTW bool FixQuotes(LPCTSTR lpszStr, QFixQuotes::Enum nNeed, TCHAR* pBuf, size_t nBufSize);
    // fixes the end quotes of the given string. Nothing happens and return true if the
    // input string is empty. Returns an empty string if the input string looks like "\""
    // or "\"\""

void FixQuotes(LPCTSTR lpszStr, QFixQuotes::Enum nNeed, CString* pstrRes); // exception
    // works like the function above

typedef enum _tagDumpMode 
{
    DUMP_MODE_ASCII,
    DUMP_MODE_OEM
} EDumpMode;


NOTW bool MakeDump( 
    EDumpMode eDumpMode, 
    const unsigned char *pbDumpBuff, 
    UINT32 usDumpBuff,
    CString *pstrTextDump);

// find
NOTW int FindOneOf(LPCTSTR lpcszStr, LPCTSTR lpszCharSet);
NOTW int RevFindOneOf(LPCTSTR lpcszStr, LPCTSTR lpszCharSet);

// substring extraction
void GetLeftString(LPCTSTR lpcszStr, CString* pstrRes); // exception
void GetRightString(LPCTSTR lpcszStr, CString* pstrRes); // exception

void TrimRightString(LPCTSTR lpcszStr, CString* pstrRes); // exception

#endif //__STRUTIL_H_

