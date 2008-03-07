/////////////////////////////////////////////////////////////////////////////////////////
// overlapped.h
// 
// Defines a __inline methods of wrapper of OVERLAPPED structure
/////////////////////////////////////////////////////////////////////////////////////////

#pragma once

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// class COverlapped
// It is wrapper of OVERLAPPED structure

// constructors
__inline COverlapped::COverlapped() throw()
{        
    Internal = 0;
    InternalHigh = 0;
    Offset = 0;
    OffsetHigh = 0;
    hEvent = NULL;
}
// accessors

__inline ULONG_PTR COverlapped::GetError() const  throw()
{
    return Internal;
}

__inline DWORD COverlapped::GetOffset() const  throw() 
{
    return Offset;
}

__inline DWORD COverlapped::GetOffsetHight() const  throw()
{
    return OffsetHigh;
}  

__inline unsigned __int64 COverlapped::GetLLOffset() const  throw()
{
    return (((unsigned __int64)OffsetHigh)<<32) | Offset;
}

__inline HANDLE COverlapped::GetEvent() const  throw()
{
    return hEvent;
}

__inline ULONG_PTR COverlapped::GetDataSize() const  throw()
{
    return InternalHigh;
}

__inline void COverlapped::SetDataSize(DWORD dwsData)  throw()
{
    InternalHigh = dwsData;
}



/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// class CAsynchReq
// It is COverlapped object with a target buffer pointer.


// constructors
__inline CAsynchReq::CAsynchReq() throw()
:   m_pbtBuff(NULL),
    m_dwsBuff(0),
    m_bOwns(false)
{
}

__inline CAsynchReq::CAsynchReq( BYTE* pbtBuff, DWORD dwsBuff) throw()
{
    _ASSERT (pbtBuff);
    SetBuff(pbtBuff, dwsBuff);
}

__inline CAsynchReq::~CAsynchReq()  throw()
{
}

// accessors
__inline const BYTE* CAsynchReq::GetBuff() const  throw()
{
    _ASSERT ( m_pbtBuff );
    return m_pbtBuff;
}

__inline DWORD CAsynchReq::GetAllocatedSize() const  throw()
{
    return m_dwsBuff;
}

// modificators
__inline BYTE* CAsynchReq::GetBuff()  throw()
{
    _ASSERT ( m_pbtBuff );
    return m_pbtBuff;
}

// protected helpers
__inline void CAsynchReq::_Uinit()  throw()
{
    if (m_bOwns)
    {
        delete[] m_pbtBuff;
    }
    m_pbtBuff = NULL;
    m_bOwns = false;
}

// operation
__inline bool CAsynchReq::AllocateBuff(DWORD dwsAllocatedBytes)  throw()
{
    _Uinit();

    TRY
    {
        m_pbtBuff = new BYTE [dwsAllocatedBytes]; // exception
    }
    CATCH_ALL(e)
    {
        return false; // memory problem
    }
    END_CATCH_ALL
    
    m_bOwns = true;
    return true;
}

__inline void CAsynchReq::SetBuff(BYTE* pbtBuff, DWORD dwsBuff)  throw()
{
    _Uinit();

    _ASSERT ( pbtBuff );
    m_pbtBuff = pbtBuff;
    m_dwsBuff = dwsBuff;
    m_bOwns = false;
}


