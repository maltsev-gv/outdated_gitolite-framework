/////////////////////////////////////////////////////////////////////////////////////////
// strutil.cpp
//
// string utilities
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "strutil.h"

// system
#include <comdef.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif // _DEBUG

// consts
static const TCHAR gs_tcQuote = _T('\"');

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// string helpers
//

void TcsnCpy1(const TCHAR* pSource, TCHAR* pDest, size_t nDestLen, size_t* pnFullSize)
{
    ASSERT_STRING(pSource);
    ASSERT_ADDRESS_OR_NULL(pnFullSize, size_t);
    ASSERT_ARRAY_ADDRESS_OR_NULL(pDest, TCHAR, nDestLen);

    if ( pnFullSize )
        *pnFullSize = _tcslen(pSource) + 1; // actual size + null terminator

    if ( nDestLen == 0 )
        return; // length of the dest string is zero, nothing to copy

    _tcsncpy(pDest, pSource, nDestLen - 1); // nothing is copied if the length is just 1
    pDest[nDestLen - 1] = 0; // set terminator
}

void TcsnCat(const TCHAR* pSource, TCHAR* pDest, size_t nDestLen, size_t* pnFullSize)
{
    ASSERT_STRING(pSource);
    ASSERT_STRING(pDest);
    ASSERT_ADDRESS(pnFullSize, size_t);
    ASSERT_ARRAY_ADDRESS_OR_NULL(pDest, TCHAR, nDestLen);

    *pnFullSize = _tcslen(pSource) + _tcslen(pDest) + 1; // +1 for terminator

    if ( nDestLen == 0 )
        return; // length of the dest string is zero, nothing to copy

    _tcsncat(pDest, pSource, nDestLen - _tcslen(pDest));
    pDest[nDestLen - 1] = 0; // set terminator
}

size_t TcsLSeqLen(const TCHAR* pStr, TCHAR tcSymbol)
{
    ASSERT_STRING(pStr);

    size_t nL = 0; // length of the left sequence
    while ( pStr[nL] != _T('\0') && pStr[nL] == tcSymbol )
        nL++;

    return nL; // == _tcslen(pStr) if the string contains the given symbol only
}

size_t TcsRSeqLen(const TCHAR* pStr, TCHAR tcSymbol)
{
    ASSERT_STRING(pStr);

    size_t nLen = _tcslen(pStr);
    size_t nR = 0; // length of the right sequence

    while ( nLen != 0 && pStr[nLen - 1] == tcSymbol ) // -1 to skip the last terminator
        nR++, nLen--;

    return nR; // == _tcslen(pStr) if the string contains the given symbol only
}

namespace QFixSymbol
{

// helper for FixSymbol() function
static NOTW bool __CheckBufSize(QFixSymbol::Enum nWhereFix, size_t nBufSize,
                                size_t nL, size_t nR)
{
    ASSERT(nL <= nR);

    if ( nWhereFix == noNeed )
    {
        if ( nBufSize < nR - nL + 1 ) // +1 for terminator
            return false; // can't fit
    }

    else if ( nWhereFix == needLeft || nWhereFix == needRight )
    {
        if ( nBufSize < nR - nL + 2 ) // +2 for terminator and for a symbol
            return false; // can't fit
    }

    else if ( nWhereFix == needBoth )
    {
        if ( nBufSize < nR - nL + 3 ) // +3 for terminator and for left/right symbol
            return false; // can't fit
    }

    else
        ASSERT(false); // unknown fix type

    return true;
}

} // namespace QFixSymbol

bool FixSymbol(LPCTSTR pStr, QFixSymbol::Enum nWhereFix, TCHAR tcSymbol, TCHAR* pBuf, 
               size_t nBufSize)
{
    ASSERT_STRING(pStr);
    ASSERT_ARRAY_ADDRESS(pBuf, TCHAR, nBufSize);

    size_t nLen = _tcslen(pStr);
    if ( nLen == 0 )
        return true; // input string is empty so nothing to do

    size_t nL = TcsLSeqLen(pStr, tcSymbol); // nL points on the first none given symbol
    size_t nR = TcsRSeqLen(pStr, tcSymbol);

    if ( nR == nLen )
        ASSERT(nL == nLen); // the string consist of given symbol only

    else
    {
        ASSERT(nR <= nLen); // nR is out from the string, TcsRSeqLen works incorrectly
        nR = nLen - nR; // nR points on the last none given symbol
    }

    ASSERT(nL <= nR); // sequence lengths were found incorretly

    if ( !QFixSymbol::__CheckBufSize(nWhereFix, nBufSize, nL, nR) )
        return false; // buffer can't fit the result

    switch ( nWhereFix )
    {
    case QFixSymbol::noNeed:
        {
            _tcsncpy(pBuf, pStr + nL, nR - nL); // safe copy
            pBuf[nR - nL] = _T('\0'); // set terminator
            break;
        }

    case QFixSymbol::needLeft:
        {
            _tcsncpy(pBuf + 1, pStr + nL, nR - nL); // safe copy
            pBuf[0] = tcSymbol; // set leading symbol
            pBuf[nR - nL + 1] = _T('\0'); // set terminator
            break;
        }

    case QFixSymbol::needRight:
        {
            _tcsncpy(pBuf, pStr + nL, nR - nL); // safe copy
            pBuf[nR - nL] = tcSymbol; // set trailing symbol
            pBuf[nR - nL + 1] = _T('\0'); // set terminator
            break;
        }

    case QFixSymbol::needBoth:
        {
            _tcsncpy(pBuf + 1, pStr + nL, nR - nL); // safe copy
            pBuf[0] = tcSymbol; // set leading symbol
            pBuf[nR - nL + 1] = tcSymbol; // set trailing symbol
            pBuf[nR - nL + 2] = _T('\0'); // set terminator
            break;
        }

    default:
            ASSERT(false); // unknown fix type
    }

    return true;
}

void Variant2String(const VARIANT& var, CString* pstr) // exception
{
    ASSERT(var.vt != VT_EMPTY);
    ASSERT_ADDRESS(pstr, CString);

    if ( var.vt == VT_BSTR )
    {
        try
        {
            _bstr_t bstrT(var.bstrVal, true); // exception
            *pstr = (LPCTSTR)bstrT; // exception
        }
        catch(_com_error&)
        {
            VRF_MEMORY(false); // exception. Convert to standard exception
        }
    }

    else
    {
        ASSERT(false); // unknown var type
        VRF_NOT_SUPPORTED(false); // exception
    }
}

bool HexStringToBin( 
    LPCTSTR szData, 
    BYTE *pbtDataBuff, 
    UINT32 usDataBuff, 
    UINT32 *punBytesWriten)
{
    TCHAR szBuff[8];
    TRY
    {
        CString strData(szData); // exception
        strData.Remove(' '); 
        const TCHAR *szTmp = (LPCTSTR)strData;
        DWORD i = 0;
        DWORD k = 0;
        DWORD dwnChars = strData.GetLength();
        if (dwnChars&0x01)
        {
            szBuff[i] = '0'; // add zerow
            i++;
        }
    
        if (((dwnChars>>1) + dwnChars&0x01) > usDataBuff)
            return false; // buffer too small...
    
        while(*szTmp)
        {
            if(_istgraph(*szTmp))
            {
                szBuff[i++] = *szTmp;
                if (!(i&0x01))
                {
                    szBuff[i] = '\x0';
                    TCHAR *szStop;
                    pbtDataBuff[k++] = (BYTE)_tcstoul( szBuff, &szStop, 16);
                    i = 0;
                }   
            }
            szTmp++;
        }

        *punBytesWriten = k;
    }
    CATCH_ALL(e)
    {
        return false; // exception occured...
    }
    END_CATCH_ALL
    
    return true;
}

bool FixQuotes(LPCTSTR lpszStr, QFixQuotes::Enum nNeed, TCHAR* pBuf, size_t nBufSize)
{
    ASSERT_STRING(lpszStr);
    ASSERT_ARRAY_ADDRESS(pBuf, TCHAR, nBufSize);
    ASSERT(QFixQuotes::needQuotes == nNeed || QFixQuotes::noQuotes == nNeed); // unknown

    QFixSymbol::Enum need = (nNeed == QFixQuotes::noQuotes? QFixSymbol::noNeed: QFixSymbol::needBoth);
    return FixSymbol(lpszStr, need, gs_tcQuote, pBuf, nBufSize);
}

void FixQuotes(LPCTSTR lpszStr, QFixQuotes::Enum nNeed, CString* pstrRes) // exception
{
    ASSERT_STRING(lpszStr);
    ASSERT_ADDRESS(pstrRes, CString);

    size_t nLen = _tcslen(lpszStr) + 2; // extra byte for quotes if it needs

    // WARNING: to disable warning about W64 compart. i use static_cast<int>... but its no good...
    LPTSTR szBuffer = pstrRes->GetBuffer(static_cast<int>(nLen)); // exception. CString allocates extra byte
        // for null terminator so we don't have to append it directly

    VERIFY(FixQuotes(lpszStr, nNeed, szBuffer, nLen + 1)); // must be true because size
        // of the buffer is correct. +1 for null terminator

    pstrRes->ReleaseBuffer(); // unlock the buffer
}

bool MakeDump( 
    EDumpMode eDumpMode, 
    const unsigned char *pbDumpBuff, 
    UINT32 usDumpBuff,
    CString *pstrTextDump)
{
    static const char szDumpHeader[] =        "     00 01 02 03 04 05 06 07 08 09 0A 0B 0C 0D 0E 0F  ASCII  Symbols";
    static const char szDumpHeaderOEM[] =     "     00 01 02 03 04 05 06 07 08 09 0A 0B 0C 0D 0E 0F   OEM   Symbols";
    static const char szDumpHeaderLine[] =    "____________________________________________________ ________________";
    
    bool bIsDoneOk = false;    
    TRY
    {
        // reserve 4Kb...
        CString strDump; 
        strDump.GetBuffer(4096); // exception
        strDump.ReleaseBuffer(4096); // allocate 4K ...

        strDump = _T('\r'); // exception
        strDump += _T('\n'); // exception
        
        if (eDumpMode == DUMP_MODE_ASCII)
            strDump += szDumpHeader; // exception
        else 
            strDump += szDumpHeaderOEM; // exception
        
        strDump += _T('\r'); // exception
        strDump += _T('\n'); // exception
        
        strDump += szDumpHeaderLine; // exception
        
        strDump += _T('\r'); // exception
        strDump += _T('\n'); // exception
        
        CString strHexValues; 
        CString strCharValues;
        CString strHexVal;
        UINT32 i = 0;
        while(i < usDumpBuff)
        {        
            // copy raw...
            if (i && !(i%16))
            {
                strDump += _T('\r'); // exception
                strDump += _T('\n'); // exception
                // dwraw raw index..
                strHexVal.Format( _T("%.2X  "), (i - 1)>>4);  // exception
                strDump += strHexVal; // exception
                // add hex values...
                strDump += strHexValues; // exception
                // make separator
                strDump += _T(' '); // exception
                // add char values...
                strDump += strCharValues; // exception
                // clear ...
                strHexValues = _T(""); // exception
                strCharValues = _T(""); // exception
            }
            
            strHexVal.Format(_T(" %.2x"), pbDumpBuff[i]); // exception
            strHexValues += strHexVal; // exception
            
            TCHAR ch = pbDumpBuff[i];
            if (_T(' ') > ch)
                ch = _T('.');
            else if (eDumpMode == DUMP_MODE_OEM)
            {
                char chTmp;
                ::CharToOemBuff(LPCTSTR(pbDumpBuff + i), &chTmp, 1);
                ch = chTmp; // for conversion from CHAR to WCHAR
            }
            
            strCharValues += ch; // exception
            
            i++;
        }
                
        if (!strHexValues.IsEmpty())
        {
            strDump += _T('\r'); // exception
            strDump += _T('\n'); // exception
            // dwraw raw index..
            strHexVal.Format( _T("%.2X  "), i>>4);  // exception
            strDump += strHexVal; // exception
            // add hex values...
            strDump += strHexValues; // exception
            
            if (i%16)
                for (UINT32 n = 16 - i%16, k = 0; k < n; k++)
                    strDump += _T("   "); // exception
            
            // make separator
            strDump += _T(' '); // exception
            
            // add char values...
            strDump += strCharValues; // exception
            // clear ...
            strHexValues = _T(""); // exception
            strCharValues = _T(""); // exception
        }
        
        strDump += _T('\r'); // exception
        strDump += _T('\n'); // exception
        
        *pstrTextDump = strDump; // exception
        bIsDoneOk = true;
    }
    END_TRY

    return bIsDoneOk;
}

// find
int FindOneOf(LPCTSTR lpcszStr, LPCTSTR lpszCharSet)
{
    ASSERT_STRING(lpcszStr);
    ASSERT_STRING(lpszCharSet);

    size_t nChars = _tcslen(lpszCharSet);
    size_t nLen = _tcslen(lpcszStr);

    for ( size_t nI = 0; nI < nLen; nI++ )
        for ( size_t nJ = 0; nJ < nChars; nJ++ )
        {
            if ( lpcszStr[nI] == lpszCharSet[nJ] )
                return static_cast<int>(nI);
        }

    return -1; // not found
}

int RevFindOneOf(LPCTSTR lpcszStr, LPCTSTR lpszCharSet)
{
    ASSERT_STRING(lpcszStr);
    ASSERT_STRING(lpszCharSet);

    size_t nChars = _tcslen(lpszCharSet);
    size_t nLen = _tcslen(lpcszStr);

    for ( size_t nI = nLen - 1; nI >= 0 ; nI-- )
        for ( size_t nJ = 0; nJ < nChars; nJ++ )
        {
            if ( lpcszStr[nI] == lpszCharSet[nJ] )
                return static_cast<int>(nI);
        }

    return -1; // not found
}

// string delimiters
static const LPCTSTR gs_szStrDel = _T(" \t");

// substring extraction
void GetLeftString(LPCTSTR lpcszStr, CString* pstrRes) // exception
{
    ASSERT_STRING(lpcszStr);
    ASSERT_ADDRESS(pstrRes, CString);

    CString str = lpcszStr; // exception
    str.TrimLeft();
    str.TrimRight();

    int nPos = FindOneOf(str, gs_szStrDel);
    if ( -1 == nPos )
        *pstrRes = str; // exception, there are not any words except that

    else
        *pstrRes = str.Left(nPos); // exception
}

void GetRightString(LPCTSTR lpcszStr, CString* pstrRes) // exception
{
    ASSERT_STRING(lpcszStr);
    ASSERT_ADDRESS(pstrRes, CString);

    CString str = lpcszStr; // exception
    str.TrimLeft();
    str.TrimRight();

    int nPos = RevFindOneOf(str, gs_szStrDel);
    if ( -1 == nPos )
        *pstrRes = str; // exception, there are not any words except that

    else
    {
        ASSERT(nPos < str.GetLength());
        *pstrRes = str.Mid(nPos + 1); // exception
    }
}

void TrimRightString(LPCTSTR lpcszStr, CString* pstrRes) // exception
{
    ASSERT_STRING(lpcszStr);
    ASSERT_ADDRESS(pstrRes, CString);

    CString str = lpcszStr; // exception
    str.TrimLeft();
    str.TrimRight();

    int nPos = RevFindOneOf(str, gs_szStrDel);
    if ( -1 == nPos )
        *pstrRes = _T(""); // exception, there are not any words except that

    else
    {
        ASSERT(nPos < str.GetLength());
        *pstrRes = str.Left(nPos); // exception
    }
}

