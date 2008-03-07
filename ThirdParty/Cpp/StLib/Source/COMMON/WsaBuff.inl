/////////////////////////////////////////////////////////////////////////////////////////
// WsaBuff.inl
// 
// Definition of inline methods of wrapper of WSABUF
/////////////////////////////////////////////////////////////////////////////////////////

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CWsaBuff class
// Wrapper of WSABUF

// constructors
__inline CWsaBuff::CWsaBuff() throw()
{        
    len = 0;
    buf = NULL;
}

__inline CWsaBuff::CWsaBuff( BYTE* pbtBuff, DWORD dwLen) throw()
{        
    len = dwLen;
    buf = (char *)pbtBuff;
}

__inline CWsaBuff::CWsaBuff(const WSABUF& rwsaBuff) throw()
{        
    len = rwsaBuff.len;
    buf = rwsaBuff.buf;
}
    
// accessors
__inline DWORD CWsaBuff::GetLength() const  throw() { return len;}
__inline const BYTE* CWsaBuff::GetBuff() const  throw() { return (BYTE*)buf;}

__inline BYTE* CWsaBuff::GetAddr()  throw() { return (BYTE*)buf;}

//operators
__inline CWsaBuff::operator WSABUF* ()  throw() {return static_cast<WSABUF *>(this);}

