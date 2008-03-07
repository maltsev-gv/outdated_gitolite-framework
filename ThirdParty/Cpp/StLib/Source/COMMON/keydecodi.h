/////////////////////////////////////////////////////////////////////////////////////////
// keydecodi.h
//
// CKeyDecoderI interface definition
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __KEYDECODI_H_
#define __KEYDECODI_H_

#include "myunkim.h"

//
// CKeyDecoderI class
//

class CKeyDecoderI
{
public:
    // unknown type ID
    DECLARE_UNK_TYPE_ID(CKeyDecoderI);

    // main interface
    virtual NOTW bool DecodeKey(LPCTSTR lpcszKeyName, TCHAR* lpszBuf, UINT32 nBufLen) const = 0;
        // reads value of key. If there is not key with given name or some error occurs
        // then returns false. Type of decoded key could depend on certain client 
        // implementation. Key value is truncated if it isn't fitted in resulting buffer
        // If key name is NULL then all possible key names are copied to the buffer devided
        // by zero
};

//
// EDecodeRes enum
//

enum EDecodeRes
{
    enOk, // data is decoded successfully
    enFail, // some error occurs
    enNeedMoreData // resulting buffer is not enough to fit decoded data
};

//
// CKeyDecoderExI class
//

class CKeyDecoderExI : public CKeyDecoderI
{
public:
    // unknown type ID
    DECLARE_UNK_TYPE_ID(CKeyDecoderExI);

    // extended interface
    virtual NOTW EDecodeRes DecodeKeyEx(LPCTSTR lpcszKeyName, BYTE* lpszBuf, 
                                                              DWORD* pnBufLen) const = 0;
        // pnBufLen must point to a variable that specifies the size, in bytes, of the
        // buffer. When the function returns, pnBufLen contains the size of the data copied
        // to the buffer. If the buffer specified by lpszBuf parameter is not large enough
        // to hold the data, the function returns the value enNeedMoreData, and stores the
        // required buffer size in bytes, into the variable pointed to by pnBufLen (in this
        // case, the contents of the lpszBuf buffer are undefined)
};

#endif // __KEYDECODI_H_


