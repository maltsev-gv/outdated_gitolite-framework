/////////////////////////////////////////////////////////////////////////////////////////
// stackmem.cpp
//
// helpers used for creating and managing buffers
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "stackmem.h"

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
// CStackMem class
//

// constructor/destructor
CStackMem::CStackMem() : m_pBuf(0), m_nSize(0)
{
}

CStackMem::~CStackMem()
{
    if ( m_pBuf ) 
       delete [] m_pBuf;

    m_pBuf = 0;
    m_nSize = 0;
}

// memory allocation
void* CStackMem::Allocate(size_t nSize) // exception
{
    if ( nSize == 0 )
       nSize = 1; // allocate at least one byte to avoid MSVC errors

    if ( nSize <= _GetStackBufSize() )
        return _GetStackBuf(); // stack buffer is enough to fit requested data

    // stack buffer is not enough, need to allocate buffer on the heap
    void* pB = new BYTE[nSize]; // exception
     
    if ( m_pBuf )
       delete [] m_pBuf;

    m_pBuf = pB;
    m_nSize = nSize;
    return m_pBuf;
}