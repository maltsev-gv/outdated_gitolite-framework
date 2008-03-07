/////////////////////////////////////////////////////////////////////////////////////////
// CoderIm.cpp
//
// Coder interface implementation and coder's factory
/////////////////////////////////////////////////////////////////////////////////////////
#include "StdAfx.h"
#include "CoderIm.h"
#include "des.h"

// StLib
#include <MemEx.h>


const static DWORD c_dwsTemporaryBuffForArchive = 4096;

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif


/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CDesCoderIm class
//

const static DWORD c_dwsDesKeySize = 8; // 8 bytes

// to coding binary data
void CDesCoderIm::Coding( 
        void *pvCodedBuff, 
        DWORD *pdwnWritenBytes, 
        DWORD dwsCodedBuff, 
        const void *pvDataBuff, 
        DWORD dwsDataBuff, 
        const void *pvKeyBuff, 
        DWORD dwsKeyBuff) // exception
{
    BYTE mbKeyBuff[8] = {0,0,0,0,0,0,0,0};
    
    VRF_MEMORY( 
        MemCpy( mbKeyBuff, pvKeyBuff, min(dwsKeyBuff, sizeof(mbKeyBuff)))
        ); // exception

    _Code(
        pvCodedBuff, 
        pdwnWritenBytes, 
        dwsCodedBuff, 
        pvDataBuff, 
        dwsDataBuff, 
        mbKeyBuff, 
        sizeof(mbKeyBuff),
        true
        ); // exception   
}
    
// to decoding binary data
void CDesCoderIm::Decoding(
    void *pvCodedBuff, 
    DWORD *pdwnWritenBytes, 
    DWORD dwsCodedBuff, 
    const void *pvDataBuff, 
    DWORD dwsDataBuff, 
    const void *pvKeyBuff, 
    DWORD dwsKeyBuff) // exception
{
    BYTE mbKeyBuff[8] = {0,0,0,0,0,0,0,0};
    
    VRF_MEMORY( 
        MemCpy( mbKeyBuff, pvKeyBuff, min(dwsKeyBuff, sizeof(mbKeyBuff)))
        ); // exception

    _Code(
        pvCodedBuff, 
        pdwnWritenBytes, 
        dwsCodedBuff, 
        pvDataBuff, 
        dwsDataBuff, 
        mbKeyBuff, 
        sizeof(mbKeyBuff),
        false
        ); // exception
}


// to encoding using archives...
void CDesCoderIm::Coding( 
    CLoadArchiveI& rInArch, 
    const void *pvKeyBuff, 
    DWORD dwsKeyBuff,
    CSaveArchiveI* pOutArch) // exception
{
    _Code(
        true,
        rInArch, 
        pvKeyBuff, 
        dwsKeyBuff,
        pOutArch
        ); // exception   
}

// to decoding using archives...
void CDesCoderIm::Decoding( 
    CLoadArchiveI& rInArch, 
    const void *pvKeyBuff, 
    DWORD dwsKeyBuff,
    CSaveArchiveI* pOutArch) // exception
{
    _Code(
        false,
        rInArch, 
        pvKeyBuff, 
        dwsKeyBuff,
        pOutArch
        ); // exception   
}


// get optimal algorithm key size
DWORD CDesCoderIm::GetKeySize() const
{
    return c_dwsDesKeySize;
}


void CDesCoderIm::_Code(
    void *pvCodedBuff, 
    DWORD *pdwnWritenBytes, 
    DWORD dwsCodedBuff, 
    const void *pvDataBuff, 
    DWORD dwsDataBuff, 
    const void *pvKeyBuff, 
    DWORD dwsKeyBuff,
    bool bIsCodingProcess) // exception

{
    ASSERT_ARRAY_ADDRESS(pvCodedBuff, BYTE, dwsCodedBuff);
    ASSERT_ADDRESS(pdwnWritenBytes, DWORD);
    ASSERT_ARRAY_ADDRESS_RONLY(pvDataBuff, BYTE, dwsDataBuff);
    ASSERT_ARRAY_ADDRESS_RONLY(pvKeyBuff, BYTE, dwsKeyBuff);

    // control size of key
    VRF_USER(dwsKeyBuff >= GetKeySize()); // exception

    DWORD dwnBlocks = dwsDataBuff/c_dwsDesKeySize;
    DWORD dwsPart = dwsDataBuff%c_dwsDesKeySize;
    DWORD dwsNeeded = dwsDataBuff; 
    if (dwsPart != 0)
        dwsNeeded = (dwnBlocks + 1)*c_dwsDesKeySize;
       
    // size of pvCodedBuff must be enough...
    VRF_USER(dwsCodedBuff >= dwsNeeded); // exception

    void (*pfnCodeFunc)(unsigned char *, unsigned char *, unsigned char *) = 
        (bIsCodingProcess)? encode : decode;

    for( DWORD i = 0; i < dwsDataBuff; i += c_dwsDesKeySize)
    {
        
        (*pfnCodeFunc)(
            (BYTE *)pvDataBuff + i,
            (BYTE *)pvKeyBuff,
            (BYTE *)pvCodedBuff + i);    
    }

    if (dwsPart)
    {
        BYTE mbtBuff[c_dwsDesKeySize];
        ::memset(mbtBuff, 0 , sizeof(mbtBuff));
        VRF_MEMORY(MemCpy( 
            mbtBuff, 
            (BYTE *)pvDataBuff + dwsDataBuff - dwsPart, 
            dwsPart)
            ); // exception
        
        (*pfnCodeFunc)( 
            mbtBuff,
            (BYTE *)pvKeyBuff,
            (BYTE *)pvCodedBuff + dwsDataBuff - dwsPart
            );
    }

    *pdwnWritenBytes = dwsNeeded;
}


void CDesCoderIm::_Code(
    bool bIsCodingProcess,
    CLoadArchiveI& rInArch, 
    const void *pvKeyBuff, 
    DWORD dwsKeyBuff,
    CSaveArchiveI* pOutArch) // exception
{
    BYTE mbtBuff[c_dwsTemporaryBuffForArchive];
    UINT32 unBytesLoaded;
    rInArch.Load(mbtBuff, sizeof(mbtBuff), &unBytesLoaded); // exception
    DWORD dwnWritenBytes;
    while (unBytesLoaded != sizeof(mbtBuff))
    {
        _Code(
            mbtBuff, 
            &dwnWritenBytes, 
            sizeof(mbtBuff), 
            mbtBuff, 
            unBytesLoaded, 
            pvKeyBuff, 
            dwsKeyBuff,
            bIsCodingProcess
            ); // exception
        
        pOutArch->Save(mbtBuff, dwnWritenBytes); // exception
        rInArch.Load(mbtBuff, sizeof(mbtBuff), &unBytesLoaded); // exception
    }
    
    // process end part of data...
    if (unBytesLoaded)
    {
        _Code(
            mbtBuff, 
            &dwnWritenBytes, 
            sizeof(mbtBuff), 
            mbtBuff, 
            unBytesLoaded, 
            pvKeyBuff, 
            dwsKeyBuff,
            bIsCodingProcess
            ); // exception

        pOutArch->Save(mbtBuff, dwnWritenBytes); // exception   
    }
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CCoderFactory class
//


// creator     
CCoderI * CCoderFactory::Create(ECoderID enCoderID) // exception
{
    switch(enCoderID)
    {
    case enCoderDES:
        return &m_DesCoder;
    }
    ASSERT(!_T("CCoderFactory::Create: unknown coder ID!"));
    BAD_FORMAT(); // exception
    return NULL; // dummy return...
}
