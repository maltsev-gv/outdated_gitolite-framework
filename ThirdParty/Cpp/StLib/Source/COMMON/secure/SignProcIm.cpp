/////////////////////////////////////////////////////////////////////////////////////////
// SignProcIm.h
//
// Implementation of signature processor interface
/////////////////////////////////////////////////////////////////////////////////////////
#include "StdAfx.h"

#include "SignProcIm.h"
#include "CoderIm.h"
#include "crc.h"

//StLib
#include <MemEx.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

static const DWORD c_dwsTemporaryBuffForArchive = 4096;


/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CCrc32SignProc class
//


// CSignProcI interface
void CCrc32SignProc::Process( 
    void *pvSignBuff,
    DWORD dwsSignBuff, // max size
    const void *pvPrevSignBuff,
    const void *pvBuff, 
    DWORD dwsBuff) // exception
{
    ASSERT_ARRAY_ADDRESS_RONLY(pvBuff, BYTE, dwsBuff);
    ASSERT_ARRAY_ADDRESS(pvSignBuff, BYTE, dwsSignBuff);
    ASSERT_ARRAY_ADDRESS(pvPrevSignBuff, BYTE, dwsSignBuff);

    VRF_USER(dwsSignBuff >= GetSignSize()); // exception

    *((DWORD *)pvSignBuff) =  GetCRC32( *((DWORD *)pvPrevSignBuff), (BYTE *)pvBuff, dwsBuff);
}

// calculate signature using archive...
void CCrc32SignProc::Process( 
    CLoadArchiveI& rArch,
    const void *pvPrevSignBuff, // initial signature value has length GetSignSize() bytes 
    void *pvSignBuff,
    DWORD dwsSignBuff) // exception
{
    VRF_USER(dwsSignBuff >= GetSignSize()); // exception
    // get size of archive...
    INT32 BeginPosition, EndPosition;
    rArch.Seek(0, QArcOffset::current, &BeginPosition); // exception
    rArch.Seek(0, QArcOffset::end, &EndPosition); // exception
    UINT32 dwsArch = EndPosition - BeginPosition;
    // return to back, use BeginPosition as dummy value
    rArch.Seek(BeginPosition, QArcOffset::begin, &BeginPosition); // exception
    
    *(reinterpret_cast<DWORD *>(pvSignBuff)) = GetCRC32( 
        rArch, 
        dwsArch, 
        *(reinterpret_cast<const DWORD *>(pvPrevSignBuff))
        ); // exception
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CCrc16SignProc class
//


// CSignProcI interface
void CCrc16SignProc::Process( 
    void *pvSignBuff,
    DWORD dwsSignBuff, // max size
    const void *pvPrevSignBuff,
    const void *pvBuff, 
    DWORD dwsBuff) // exception
{
    ASSERT_ARRAY_ADDRESS_RONLY(pvBuff, BYTE, dwsBuff);
    ASSERT_ARRAY_ADDRESS(pvSignBuff, BYTE, dwsSignBuff);
    ASSERT_ARRAY_ADDRESS(pvPrevSignBuff, BYTE, dwsSignBuff);    

    VRF_USER(dwsSignBuff >= GetSignSize()); // exception

    *((WORD *)pvSignBuff) =  GetCRC16( *((WORD *)pvPrevSignBuff), (BYTE *)pvBuff, dwsBuff);
}


// calculate signature using archive...
void CCrc16SignProc::Process( 
    CLoadArchiveI& rArch,
    const void *pvPrevSignBuff, // initial signature value has length GetSignSize() bytes 
    void *pvSignBuff,
    DWORD dwsSignBuff) // exception
{
    VRF_USER(dwsSignBuff >= GetSignSize()); // exception
    // get size of archive...
    INT32 BeginPosition, EndPosition;
    rArch.Seek(0, QArcOffset::current, &BeginPosition); // exception
    rArch.Seek(0, QArcOffset::end, &EndPosition); // exception
    UINT32 dwsArch = EndPosition - BeginPosition;
    // return to back, use BeginPosition as dummy value
    rArch.Seek(BeginPosition, QArcOffset::begin, &BeginPosition); // exception
    
    *(reinterpret_cast<WORD *>(pvSignBuff)) = GetCRC16( 
        rArch, 
        dwsArch, 
        *(reinterpret_cast<const WORD *>(pvPrevSignBuff))
        ); // exception
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CDesSignProc class
//


// CSignProcI interface
void CDesSignProc::Process( 
    void *pvSignBuff,
    DWORD dwsSignBuff, // max size
    const void *pvPrevSignBuff,
    const void *pvBuff, 
    DWORD dwsBuff) // exception
{
    ASSERT_ARRAY_ADDRESS_RONLY(pvBuff, BYTE, dwsBuff);
    ASSERT_ARRAY_ADDRESS(pvSignBuff, BYTE, dwsSignBuff);
    ASSERT_ARRAY_ADDRESS(pvPrevSignBuff, BYTE, dwsSignBuff);

    VRF_USER(dwsSignBuff >= GetSignSize()); // exception
    
    CCoderFactory CoderFactory;
    CCoderI *pCoderI = CoderFactory.Create( enCoderDES); // exception
    
    DWORD dwnWritenBytes = 0;
    ASSERT(GetSignSize() == 8);
    DWORD n = dwsBuff>>3; // divide by 8
    BYTE mbtMessageBuff[8];
    BYTE mbtHashBuff[8];
    *((DWORD *)mbtHashBuff) = *((DWORD *)pvPrevSignBuff);
    *((DWORD *)mbtHashBuff + 1) = *((DWORD *)pvPrevSignBuff + 1);
    DWORD dwMessageIndex = 0;
	DWORD i;
    for (i = 0; i < n; i++)
    {
        *((DWORD *)mbtMessageBuff) = 
            *((DWORD *)pvBuff + dwMessageIndex)^*((DWORD *)mbtHashBuff);
        *((DWORD *)mbtMessageBuff + 1) = 
            *((DWORD *)pvBuff + dwMessageIndex + 1)^*((DWORD *)mbtHashBuff + 1);
        
        pCoderI->Coding(
            pvSignBuff, 
            &dwnWritenBytes, 
            dwsSignBuff, 
            mbtMessageBuff, // data to encode
            sizeof(mbtMessageBuff),  
            mbtHashBuff, // key
            8  // key size
            );
        
        ASSERT(dwnWritenBytes == 8); // must fill entire block 
        *((DWORD *)mbtHashBuff) = 
            *((DWORD *)pvSignBuff)^*((DWORD *)pvBuff + dwMessageIndex);
        *((DWORD *)mbtHashBuff + 1) = 
            *((DWORD *)pvSignBuff + 1)^*((DWORD *)pvBuff + dwMessageIndex + 1);
        
        dwMessageIndex += 2; 
    }
    
    n = dwsBuff%8;
    if (n)
    {
        for (i = 0; i < n; i++)
            mbtMessageBuff[i] = (BYTE)(*((BYTE *)pvBuff + dwMessageIndex + i)^mbtHashBuff[i]);
        for (; i < 8; i++)
            mbtMessageBuff[i] = (BYTE)(0^mbtHashBuff[i]);

        pCoderI->Coding(
            pvSignBuff, 
            &dwnWritenBytes, 
            dwsSignBuff, 
            mbtMessageBuff, // data to encode
            sizeof(mbtMessageBuff),  
            mbtHashBuff, // key
            dwnWritenBytes  // key size
            );
        
        ASSERT(dwnWritenBytes == 8); // must fill entire block 
        for (i = 0; i < n; i++)
            mbtHashBuff[i] = (BYTE)(*((BYTE *)pvSignBuff + i)^*((BYTE *)pvBuff + dwMessageIndex + i));
        for (; i < 8; i++)
            mbtHashBuff[i] = (BYTE)(*((BYTE *)pvSignBuff + i)^0);
    }
}


// calculate signature using archive...
void CDesSignProc::Process( 
    CLoadArchiveI& rArch,
    const void *pvPrevSignBuff, // initial signature value has length GetSignSize() bytes 
    void *pvSignBuff,
    DWORD dwsSignBuff) // exception
{
    VRF_USER(dwsSignBuff >= GetSignSize()); // exception
    // get size of archive...
    INT32 BeginPosition, EndPosition;
    rArch.Seek( 0, QArcOffset::current, &BeginPosition); // exception
    rArch.Seek( 0, QArcOffset::end, &EndPosition); // exception
    UINT32 dwsArch = EndPosition - BeginPosition;
    // return to back, use BeginPosition as dummy value
    rArch.Seek(BeginPosition, QArcOffset::begin, &BeginPosition); // exception
    
    *(reinterpret_cast<WORD *>(pvSignBuff)) = GetCRC16( 
        rArch, 
        dwsArch, 
        *(reinterpret_cast<const WORD *>(pvPrevSignBuff))
        ); // exception
    
    
    VRF_MEMORY(MemCpy(pvSignBuff, pvPrevSignBuff, GetSignSize())); // exception
    
    BYTE mbtBuff[c_dwsTemporaryBuffForArchive];
    UINT32 unBytesLoaded;
    rArch.Load(mbtBuff, sizeof(mbtBuff), &unBytesLoaded); // exception
    while (unBytesLoaded != sizeof(mbtBuff))
    {
        Process( 
            pvSignBuff,
            dwsSignBuff, // max size
            pvSignBuff,
            mbtBuff, 
            unBytesLoaded
            ); // exception
        rArch.Load(mbtBuff, sizeof(mbtBuff), &unBytesLoaded); // exception
    }
    // process end part of data...
    if (unBytesLoaded)
    {
        Process( 
            pvSignBuff,
            dwsSignBuff, // max size
            pvSignBuff,
            mbtBuff, 
            unBytesLoaded
            ); // exception
    }
}



/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CSignProcFactory class
//
    
// operation

CSignProcI * CSignProcFactory::CreateSignProcessor(ESignatureID enSignID) // exception
{
    switch(enSignID)
    {
    case enSignNone: return &m_NoneSignProc;
    case enSignCRC16: return &m_Crc16SignProc;
    case enSignCRC32: return &m_Crc32SignProc;
    case enSignDES: return &m_DesSignProc;
    //case enSignCRC8: 
    //case enSignMD5: 
    }
    ASSERT(!_T("CSignProcFactory::CreateSignProcessor: unknown processor ID!"));
    // unknown sign ID...
    VRF_NOT_SUPPORTED(FALSE); // exception
    return NULL;
}

DWORD CSignProcFactory::GetSignatureSize( ESignatureID enSignID) // exception
{
    CSignProcI *pSignProcI = CreateSignProcessor(enSignID); // exception
    
    return pSignProcI->GetSignSize();
}
