/////////////////////////////////////////////////////////////////////////////////////////
// MemArcIm.h
//
// save/load memory archive interface implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "StdAfx.h"
#include "MemArcIm.h"
#include "MemEx.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

//////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////
//
// CMemArchiveIm Class
//


// constructor/destructor
CMemArchiveIm::CMemArchiveIm()
{
    m_pbtBuff = NULL;
    m_dwsBuff = 0;
    m_dwCurrPos = 0;
    m_bAutoRelease = false;
}

CMemArchiveIm::~CMemArchiveIm()
{
    if (m_pbtBuff&&m_bAutoRelease)
    {
        delete[] m_pbtBuff;
        m_pbtBuff = NULL;
        m_dwsBuff = 0;
        m_dwCurrPos = 0;
        m_bAutoRelease = false;
    }
}

// second level initialization

void CMemArchiveIm::Init( UINT32 dwSize) // exception
{
    ASSERT(m_pbtBuff == NULL);

    m_pbtBuff = new BYTE [dwSize]; // exception
    m_dwsBuff = dwSize;
    m_dwCurrPos = 0;
    m_bAutoRelease = true;
}

void CMemArchiveIm::Attach( void *pvBuff, UINT32 dwSize, bool bAutoRelease/*=true*/) 
{
    ASSERT_ADDRESS(pvBuff, dwSize);
    ASSERT(m_pbtBuff == NULL); // must be uninitialized

    m_pbtBuff = (BYTE *)pvBuff;
    m_dwsBuff = dwSize;
    m_dwCurrPos = 0;
    m_bAutoRelease = bAutoRelease;
}

void CMemArchiveIm::Detach( void **ppvBuff, UINT32 *pdwSize) 
{
    ASSERT_ADDRESS(ppvBuff, void *);
    ASSERT_ADDRESS(pdwSize, UINT32);

    ASSERT(m_pbtBuff);

    *ppvBuff = m_pbtBuff;
    *pdwSize = m_dwsBuff;
    m_pbtBuff = NULL;
    m_dwsBuff = 0;
    m_dwCurrPos = 0;
    m_bAutoRelease = false;
}


// CLoadArchiveI interface
void CMemArchiveIm::Load( void* pBuffer, UINT32 nBufLen, UINT32* pnRead) // exception
{
    ASSERT(m_dwsBuff);
    ASSERT_ARRAY_ADDRESS( m_pbtBuff, BYTE, m_dwsBuff);
    ASSERT_ARRAY_ADDRESS( pBuffer, BYTE, nBufLen);
    
    
    // BUGFIX: we must not throw exception if client want to read more then arc contains!
    // ASSERT(m_dwCurrPos + nBufLen <= m_dwsBuff);
    // VRF_FORMAT(m_dwCurrPos + nBufLen <= m_dwsBuff); // exception

    nBufLen = min( nBufLen, m_dwsBuff - m_dwCurrPos);
    VRF_FORMAT(MemCpy( pBuffer, m_pbtBuff + m_dwCurrPos, nBufLen)); // exception

    m_dwCurrPos += nBufLen;
    *pnRead = nBufLen;
}

void CMemArchiveIm::Seek(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos) // exception
{
    ASSERT(m_pbtBuff);
    ASSERT(m_dwsBuff);
    ASSERT_ADDRESS(pnNewPos, INT32);
    ASSERT_ARRAY_ADDRESS(m_pbtBuff, BYTE, m_dwsBuff);

    switch(nFrom)
    {
        case QArcOffset::begin:
            {
            VRF_FORMAT(lOffset >= 0); // exception
            VRF_FORMAT( m_dwCurrPos < INT32_MAX); // exception
            // BUGFIX: Set pos to EOF
            VRF_FORMAT( lOffset <= (INT32)m_dwsBuff); // exception

            m_dwCurrPos = lOffset;
            break;
            }

        case QArcOffset::current:
            
            // BUFFIX: We can not read position if we are located
            // in the end of archive. Exception generated...
            // if (lOffset < 0)
            //  { lOffset = -lOffset;
            //    VRF_FORMAT( m_dwCurrPos < INT32_MAX); // exception
            //    VRF_FORMAT( lOffset /!! < !!/ (INT32)m_dwCurrPos); // exception

            if (lOffset <= 0)
            {
                lOffset = -lOffset;
                VRF_FORMAT( m_dwCurrPos < INT32_MAX); // exception

                VRF_FORMAT( lOffset <= (INT32)m_dwCurrPos); // exception
                m_dwCurrPos -= (UINT32)lOffset;
            }
            else 
            {
                // BUFFIX: We can not reach end position from current. This is BUG
                // Old code:
                // VRF_FORMAT( (m_dwCurrPos + lOffset) < m_dwsBuff); // exception
                
                VRF_FORMAT( (m_dwCurrPos + lOffset) <= m_dwsBuff); // exception
                m_dwCurrPos += (UINT32)lOffset;
            }
            
            break;

        case QArcOffset::end:
            if (lOffset <= 0)
            {
                lOffset = -lOffset;
                VRF_FORMAT( m_dwCurrPos < INT32_MAX); // exception
                // BUGFIX: Set pos to EOF
                VRF_FORMAT( lOffset <= (INT32)m_dwsBuff); // exception
                m_dwCurrPos = m_dwsBuff - (UINT32)lOffset;
            }
            else
            {
                VRF_NOT_SUPPORTED( FALSE); // exception
            }
            break;

        default:
            VRF_NOT_SUPPORTED( FALSE); // exception
    }

    *pnNewPos = m_dwCurrPos;
}

// CSaveArchiveI interface
void CMemArchiveIm::Save(const void* pBuffer, UINT32 nBufLen) // exception
{   
    ASSERT(m_dwsBuff);
    ASSERT_ARRAY_ADDRESS( m_pbtBuff, BYTE, m_dwsBuff);
    ASSERT_ARRAY_ADDRESS( pBuffer, BYTE, nBufLen);
    
    ASSERT((m_dwCurrPos + nBufLen) <= m_dwsBuff);
    VRF_FORMAT((m_dwCurrPos + nBufLen) <= m_dwsBuff); // exception
    
    VRF_FORMAT(MemCpy( m_pbtBuff + m_dwCurrPos, pBuffer, nBufLen)); // exception
    m_dwCurrPos += nBufLen;
}

void CMemArchiveIm::Flush() // exception
{
    ASSERT(m_pbtBuff);
    ASSERT(m_dwsBuff);
    ASSERT_ARRAY_ADDRESS( m_pbtBuff, BYTE, m_dwsBuff);
    
    // always return true
}

void CMemArchiveIm::SeekW(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos) // exception
{
    Seek(lOffset, nFrom, pnNewPos); // exception
}

// return pointer from current position. 
// return NULL and *pusRemainingBuff equals zero on fatal error.
// return *pusRemainingBuff equals zero at the end of the memory archive.
// Be careful with this function! Buffer overflow can possible!
void* CMemArchiveIm::GetRawBuffPtr(UINT32* pusRemainingBuff)
{
    void *pvBuff = NULL;

    *pusRemainingBuff = 0;

    if (m_dwsBuff >= GetCurPos())
    {
        *pusRemainingBuff = m_dwsBuff - GetCurPos();
        pvBuff = m_pbtBuff + GetCurPos(); 
    }

    return pvBuff;
}


//////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////
//
// CSectionArchiveIm Class
//

// constructor/destructor
CSectionArchiveIm::CSectionArchiveIm() : m_hFile(NULL)
{
}

CSectionArchiveIm::~CSectionArchiveIm()
{
    void* pvMapedBuff;
    UINT32 dwSize; 
    
    m_MemArc.Detach( &pvMapedBuff, &dwSize);

    if (pvMapedBuff)
    {
        ASSERT(m_hFile); // must exist
        ::UnmapViewOfFile( pvMapedBuff); // unmap our file mapping
        pvMapedBuff = NULL;
    }
    
    if (m_hFile)
    {
        ::CloseHandle(m_hFile);
        m_hFile = NULL;
    }
}

// second level initialization

void CSectionArchiveIm::Init( UINT32 dwSize) // exception
{
    ASSERT(m_hFile == NULL);
    
    ASSERT( dwSize); // only non zero value
    VRF_USER( dwSize);

    m_hFile = ::CreateFileMapping(
        INVALID_HANDLE_VALUE,   
        NULL,                 // security
        PAGE_READWRITE,       // protection
        0,                    // high-order DWORD of size
        dwSize,               // low-order DWORD of size
        NULL                  // object name
        );
    
    ASSERT( m_hFile); 
    VRF_USER( m_hFile != NULL); // exception
    
    VOID* pvMapping = ::MapViewOfFile(
        m_hFile,   
        FILE_MAP_ALL_ACCESS,       
        0,      
        0,      
        0 // entire file is mapped
        );
    
    ASSERT(pvMapping);
    VRF_USER(pvMapping != NULL); // exception

    m_MemArc.Attach( pvMapping, dwSize);
    
}

// CLoadArchiveI interface
void CSectionArchiveIm::Load( void* pvBuffer, UINT32 nBufLen, UINT32* pnRead) // exception
{
    ASSERT_ARRAY_ADDRESS( pvBuffer, BYTE, nBufLen);
    ASSERT_ADDRESS( pnRead, UINT32);
    ASSERT(m_hFile);
    
    m_MemArc.Load( pvBuffer, nBufLen, pnRead);
}

void CSectionArchiveIm::Seek(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos) // exception
{
    ASSERT(m_hFile);
    ASSERT_ADDRESS(pnNewPos, INT32);
    
    m_MemArc.Seek( lOffset, nFrom, pnNewPos); // exception
}

// CSaveArchiveI interface
void CSectionArchiveIm::Save( const void* pvBuffer, UINT32 nBufLen) // exception
{
    ASSERT(m_hFile);
    ASSERT_ARRAY_ADDRESS_RONLY( pvBuffer, BYTE, nBufLen);
#ifdef _DEBUG
    TRY
    {

        m_MemArc.Save( pvBuffer, nBufLen); // exception
    }
    CATCH_ALL(e)
    {
        TRACE1("\nCSectionArchiveIm::Save FAILED <%d> \n", ::GetLastError());
    }
    END_CATCH_ALL
#else 
    m_MemArc.Save( pvBuffer, nBufLen); // exception
#endif // _DEBUG
}

void CSectionArchiveIm::Flush() // exception
{
    ASSERT(m_hFile);
    /*
    void *pvBuff = NULL;
    UINT32 dwSize = 0;
    
    m_MemArc.Detach( &pvBuff, &dwSize); 
    BOOL bRet = ::FlushViewOfFile( pvBuff, 0);
    m_MemArc.Attach( pvBuff, dwSize); 

    ASSERT (bRet);
    VRF_USER(bRet);
    */
    // Because we work only with map view and dont use data exchange by section
    // we dont need in ::FlushViewOfFile( pvBuff, 0)
    
    m_MemArc.Flush(); 
}

void CSectionArchiveIm::SeekW(INT32 /*lOffset*/, UINT32 /*nFrom*/,
                               INT32* /*pnNewPos*/) // exception
{
    ASSERT(false); // not implemented yet
    VRF_NOT_SUPPORTED(false); // exception
}

// operation
void* CSectionArchiveIm::GetRawBuffPtr(UINT32* pusRemainingBuff)
{
    return m_MemArc.GetRawBuffPtr(pusRemainingBuff);
}
