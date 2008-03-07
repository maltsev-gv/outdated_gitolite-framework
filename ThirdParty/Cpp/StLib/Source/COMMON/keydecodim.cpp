/////////////////////////////////////////////////////////////////////////////////////////
// keydecodim.cpp
//
// CKeyDecoderI interface implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "keydecodim.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


#pragma warning(disable: 4701) // disable atlcoll.h(1012) warning C4701

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CSampleKeyDecoder class
//

// constructor/destructor
CSampleKeyDecoder::CSampleKeyDecoder()
{
    DBG_CODE(m_bInited = false);
}

CSampleKeyDecoder::~CSampleKeyDecoder()
{
}

// second level initialization
void CSampleKeyDecoder::Init(LPCTSTR lpcszFileName, LPCTSTR lpcszSection)
{
    ASSERT_STRING(lpcszFileName);
    _tcsncpy(m_szFileName, lpcszFileName, COUNTOF(m_szFileName));

    ASSERT_STRING(lpcszSection);
    _tcsncpy(m_szSection, lpcszSection, COUNTOF(m_szSection));

    m_szFileName[COUNTOF(m_szFileName) - 1] = _T('\0'); // set terminated symbol
    m_szSection[COUNTOF(m_szSection) - 1] = _T('\0'); // set terminated symbol

    DBG_CODE(m_bInited = true);
}

// CKeyDecoderI interface
bool CSampleKeyDecoder::DecodeKey(LPCTSTR lpcszKeyName, TCHAR* lpszBuf, UINT32 nBufLen) const
{
    ASSERT(m_bInited); // call init first
    ASSERT_STRING_OR_NULL(lpcszKeyName);
    ASSERT_ARRAY_ADDRESS(lpszBuf, TCHAR, nBufLen);

    DWORD dwCopied = ::GetPrivateProfileString(m_szSection, lpcszKeyName, _T(""), lpszBuf,
            nBufLen, m_szFileName);

    if ( dwCopied == 0 || _tcslen(lpszBuf) == 0 )
        return false;

    return true;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CAutoHKey class
//

class CAutoHKey
{
public:
    // constructor/destructor
    NOTW CAutoHKey(HKEY hKey);
    NOTW ~CAutoHKey();

private:
    HKEY m_hKey;
};

// constructor/destructor
CAutoHKey::CAutoHKey(HKEY hKey) : m_hKey(hKey)
{
    ASSERT(hKey != NULL);
}

CAutoHKey::~CAutoHKey()
{
    ASSERT(m_hKey);
    VERIFY(::RegCloseKey(m_hKey) == ERROR_SUCCESS); // we can't close handle. Why?
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CRegKeyDecoder class
//

// second level initialization
void CRegKeyDecoder::Init(LPCTSTR lpcszPathName, HKEY hKey/* = HKEY_CURRENT_USER*/)
{
    ASSERT_STRING(lpcszPathName);
    _tcsncpy(m_szPathName, lpcszPathName, COUNTOF(m_szPathName));

    m_szPathName[COUNTOF(m_szPathName) - 1] = _T('\0'); // set terminated symbol
    m_hRootKey = hKey;
}

// CKeyDecoderI interface
bool CRegKeyDecoder::DecodeKey(LPCTSTR lpcszKeyName, TCHAR* lpszBuf, UINT32 nBufLen) const
{
    ASSERT_STRING_OR_NULL(lpcszKeyName);
    ASSERT_ARRAY_ADDRESS(lpszBuf, TCHAR, nBufLen);
    ASSERT_STRING(m_szPathName);
    ASSERT(m_hRootKey); // call init first

    DWORD nLen = (DWORD)nBufLen * sizeof(TCHAR);
    EDecodeRes nRes = DecodeKeyEx(lpcszKeyName, (BYTE*)lpszBuf, &nLen);

    if ( nRes == enOk )
        return true;

    else
        return false;
}

EDecodeRes CRegKeyDecoder::DecodeKeyEx(LPCTSTR lpcszKeyName, BYTE* lpszBuf,
                                       DWORD* pnBufLen) const
{
    ASSERT_STRING_OR_NULL(lpcszKeyName);
    ASSERT_ARRAY_ADDRESS_OR_NULL(lpszBuf, BYTE, *pnBufLen);
    ASSERT_ADDRESS(pnBufLen, DWORD);
    ASSERT_STRING(m_szPathName);
    ASSERT(m_hRootKey); // call init first

    HKEY hKey;
    DWORD dwRet = ::RegOpenKeyEx(m_hRootKey, m_szPathName, 0L, KEY_READ, &hKey);

    if ( dwRet != ERROR_SUCCESS )
        return enFail; // can't open registry key

    CAutoHKey key(hKey); // auto key destroyer

    if ( NULL == lpcszKeyName )
        return _EnumKeys(hKey, lpszBuf, pnBufLen);

    DWORD dwKeyType; // key value type
    dwRet = ::RegQueryValueEx(hKey, lpcszKeyName, NULL, &dwKeyType, lpszBuf, pnBufLen);

    if ( ERROR_MORE_DATA == dwRet )
        return enNeedMoreData; // the buffer is not enough to hold the data

    else if ( dwRet != ERROR_SUCCESS )
        return enFail;

    return enOk;
}

NOTW bool CRegKeyDecoder::EnumValues ( CArray<CString, const CString&>* paKeys )
    const
{
    ASSERT ( paKeys );

    HKEY hKey;
    DWORD dwRet = ::RegOpenKeyEx(m_hRootKey, m_szPathName, 0L, KEY_READ, &hKey);
    if ( dwRet != ERROR_SUCCESS )
        return false; // can't open registry key

    CAutoHKey key(hKey);
    return _GetKeys ( hKey, paKeys );
}

// static helpers
static void __ZeroBuffer(TCHAR* pBuf, int nBufLen)
{
    ASSERT_ARRAY_ADDRESS(pBuf, TCHAR, nBufLen);

    for ( int nI = 0; nI < nBufLen; nI++ )
        pBuf[nI] = _T('\0');
}

// helpers
EDecodeRes CRegKeyDecoder::_EnumKeys(HKEY hKey, BYTE* lpszBuf, DWORD* pnBufLen) const
{
    ASSERT(hKey);

    CArray<CString, const CString&> aKeys;
    bool bRes = _GetKeys(hKey, &aKeys);

    if ( !bRes )
        return enFail; // can't read all keys

    int nNeeded = 0; // needed size in TCHARs, including all terminators

    // calculate total size needed for keys copying
#if _MSC_VER >= 1300 && (!defined(_STLIB_MFC))
	size_t nK;
    for ( nK = 0; nK < aKeys.GetSize(); nK++ )
#else
    for ( int nK = 0; nK < aKeys.GetSize(); nK++ )
#endif
        nNeeded += aKeys[nK].GetLength() + 1; // +1 for terminator

    if ( 0 == nNeeded )
        nNeeded++; // for the terminator of the first string

    nNeeded ++; // for the ending terminator
    ASSERT(nNeeded >= 2 && nNeeded < INT_MAX); // int overflow

    if ( *pnBufLen / sizeof(TCHAR) < (DWORD)nNeeded )
    {
        *pnBufLen = nNeeded * sizeof(TCHAR); // needed size in bytes
        return enNeedMoreData;
    }

    TCHAR* pBuf = (TCHAR*)lpszBuf;
    __ZeroBuffer(pBuf, nNeeded);

    // copying data to resulted buffer
    for ( nK = 0; nK < aKeys.GetSize(); nK++ )
    {
        int nLen = aKeys[nK].GetLength(); // without terminator
        ASSERT(nLen > 0 && nLen < nNeeded); // we are not support empty keys

        ASSERT_ARRAY_ADDRESS(pBuf, TCHAR, nLen + 1);
        _tcsncpy(pBuf, aKeys[nK], nLen + 1); // copying terminator too

        pBuf += nLen + 1;
    }

    *pnBufLen = nNeeded * sizeof(TCHAR); // copied bytes
    return enOk;
}

// static helper
static LONG __RegEnumValue(HKEY hKey, DWORD dwIndex, LPTSTR lpName, LPDWORD lpcbName)
{
    return ::RegEnumValue(hKey, dwIndex, lpName, lpcbName, 0,0,0,0);
}

bool CRegKeyDecoder::_GetKeys(HKEY hKey, CArray<CString, const CString&>* paKeys) const
{
    bool bRes = false;
TRY
{
    CArray<TCHAR, TCHAR> aValue;
    aValue.SetSize(1024); // exception. Will be realocated later if ERROR_MORE_DATA 
        // returned

    for ( DWORD dwIndex = 0; ; )
    {
        DWORD dwCount = static_cast<DWORD>(aValue.GetSize()); // in TCHARs
        LONG lRes = __RegEnumValue(hKey, dwIndex, aValue.GetData(), &dwCount);

        if ( ERROR_NO_MORE_ITEMS == lRes )
        {
            bRes = true;
            break; // finish browsing
        }
        else if ( ERROR_SUCCESS == lRes )
        {
            CString strTest(aValue.GetData()); // exception
            strTest;

            paKeys->Add(aValue.GetData()); // exception
            dwIndex++; // read next key
        }
        else if ( ERROR_MORE_DATA == lRes )
        {
            // try allocate bigger array and load the key one more time
            size_t nSize = aValue.GetSize();
            size_t nStep = 512;
            VRF_MEMORY(INT_MAX - nSize >= nStep); // exception
            
            aValue.SetSize(nSize + nStep); // exception
        }
        else
        {
            bRes = false;
            break;
        }
    }
}
END_TRY

    return bRes;
}
