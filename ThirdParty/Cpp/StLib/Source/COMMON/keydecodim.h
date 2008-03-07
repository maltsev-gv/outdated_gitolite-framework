/////////////////////////////////////////////////////////////////////////////////////////
// keydecodim.h
//
// CKeyDecoderI interface implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __KEYDECODIM_H_
#define __KEYDECODIM_H_

#include "keydecodi.h"

//
// CSampleKeyDecoder class
//

class CSampleKeyDecoder : public CKeyDecoderI
{
public:
    // constructor/destructor
    NOTW CSampleKeyDecoder();
    NOTW ~CSampleKeyDecoder();

    // second level initialization
    NOTW void Init(LPCTSTR lpcszFileName, LPCTSTR lpcszSection);

    // CKeyDecoderI interface
    virtual NOTW bool DecodeKey(LPCTSTR lpcszKeyName, TCHAR* lpszBuf, UINT32 nBufLen) const;

private:
    TCHAR m_szFileName[_MAX_PATH];
    TCHAR m_szSection[_MAX_PATH];

#ifdef _DEBUG
    bool m_bInited;
#endif
};

//
// CRegKeyDecoder class
//

class CRegKeyDecoder : public CKeyDecoderExI
{
public:
    // constructor/destructor
    NOTW CRegKeyDecoder() : m_hRootKey(NULL) {}
    NOTW ~CRegKeyDecoder() {}

    // second level initialization
    NOTW void Init(LPCTSTR lpcszPathName, HKEY hKey = HKEY_CURRENT_USER);

    // CKeyDecoderI interface
    virtual NOTW bool DecodeKey(LPCTSTR lpcszKeyName, TCHAR* lpszBuf, UINT32 nBufLen) const;
    virtual NOTW EDecodeRes DecodeKeyEx(LPCTSTR lpcszKeyName, BYTE* lpszBuf,
                                                                   DWORD* pnBufLen) const;

    // Returns all value names in the key
    

    NOTW bool EnumValues ( CArray<CString, const CString&>* paKeys ) const;

private:
    // helpers
    NOTW EDecodeRes _EnumKeys(HKEY hKey, BYTE* lpszBuf, DWORD* pnBufLen) const;
    NOTW bool _GetKeys(HKEY hKey, CArray<CString, const CString&>* paKeys) const;

private:
    TCHAR m_szPathName[_MAX_PATH];
    HKEY  m_hRootKey; // Handle to a currently open key or predefined key... 
};

// TODO: implement cached decoder, grouped decoder and so on

#endif // __KEYDECODIM_H_


