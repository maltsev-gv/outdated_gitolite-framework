/////////////////////////////////////////////////////////////////////////////////////////
// WsaBuff.h
// 
// Definition of Wrapper of WSABUF.
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef _WSABUFF_H__
#define _WSABUFF_H__

#include <winsock2.h>

//
// CWsaBuff class
// Wrapper of WSABUF

class CWsaBuff: private WSABUF
{   
public:
    // constructors
    CWsaBuff() throw();
    CWsaBuff( BYTE* pbtBuff, DWORD dwLen) throw();
    CWsaBuff(const WSABUF& rwsaBuff) throw();
        
    // accessors
    DWORD GetLength() const throw();
    BYTE* GetAddr() throw();

    const BYTE* GetBuff() const throw();
    
    //operators
    operator WSABUF* () throw();
};

// inline methods
#include "WsaBuff.inl"

#endif // _WSABUFF_H__