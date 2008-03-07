/////////////////////////////////////////////////////////////////////////////////////////
// overlapped.h
// 
// Wrapper of OVERLAPPED structure
/////////////////////////////////////////////////////////////////////////////////////////

#pragma once

//
// class COverlapped
// It is wrapper of OVERLAPPED structure
class COverlapped: public OVERLAPPED
{
public:
    
    // constructors
    COverlapped() throw();
        
        
    // accessors    
    ULONG_PTR GetError() const throw();
    DWORD GetOffset() const throw();
    DWORD GetOffsetHight() const throw();
    unsigned __int64 GetLLOffset() const throw();
    HANDLE GetEvent() const throw();
    ULONG_PTR GetDataSize() const throw();
    
    void SetDataSize(DWORD dwsData) throw();
};


//
// class CAsynchReq
// It is COverlapped object with a target buffer pointer.
class CAsynchReq: public COverlapped
{
public:

    // constructors
    CAsynchReq();
    CAsynchReq( BYTE* pbtBuff, DWORD dwsBuff);
    ~CAsynchReq();

    
    // accessors
    const BYTE* GetBuff() const;
    DWORD GetAllocatedSize() const;
    
    // modificators
    BYTE* GetBuff();

    // operation
    bool AllocateBuff(DWORD dwsAllocatedBytes);
    void SetBuff(BYTE* pbtBuff, DWORD dwsBuff);
    
protected:
    // protected helpers
    void _Uinit();

protected:
    
    BYTE*   m_pbtBuff;
    DWORD   m_dwsBuff;
    bool    m_bOwns;
};

#include "Overlapped.inl"
