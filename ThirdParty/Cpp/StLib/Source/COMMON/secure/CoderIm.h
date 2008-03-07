/////////////////////////////////////////////////////////////////////////////////////////
// CoderIm.h
//
// Coder interface implementation definition
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef _CODER_INTERFACE_IMPL_H__
#define _CODER_INTERFACE_IMPL_H__

#include "CoderI.h"

//
// CCoderI interface
//
class CDesCoderIm: public CCoderI
{
public:
    
    // CCoderI interface
    // to coding
    virtual void Coding( 
        void *pvCodedBuff, 
        DWORD *pdwnWritenBytes, 
        DWORD dwsCodedBuff, 
        const void *pvDataBuff, 
        DWORD dwsDataBuff, 
        const void *pvPassBuff, 
        DWORD dwsPassBuff); // exception
    
    // to decoding binary data
    virtual void Decoding(
        void *pvCodedBuff, 
        DWORD *pdwnWritenBytes, 
        DWORD dwsCodedBuff, 
        const void *pvDataBuff, 
        DWORD dwsDataBuff, 
        const void *pvPassBuff, 
        DWORD dwsPassBuff); // exception

    // to encoding using archives...
    virtual void Coding( 
        CLoadArchiveI& rInArch, 
        const void *pvKeyBuff, 
        DWORD dwsKeyBuff,
        CSaveArchiveI* pOutArch); // exception
    
    // to decoding using archives...
    virtual void Decoding( 
        CLoadArchiveI& rInArch, 
        const void *pvKeyBuff, 
        DWORD dwsKeyBuff,
        CSaveArchiveI* pOutArch); // exception
    
    
    // get optimal algorithm key size
    NOTW virtual DWORD GetKeySize() const;

private:
    
    void _Code(
        void *pvCodedBuff, 
        DWORD *pdwnWritenBytes, 
        DWORD dwsCodedBuff, 
        const void *pvDataBuff, 
        DWORD dwsDataBuff, 
        const void *pvKeyBuff, 
        DWORD dwsKeyBuff,
        bool bIsCodingProcess); // exception
    
    void _Code( 
        bool bIsCodingProcess,
        CLoadArchiveI& rInArch, 
        const void *pvKeyBuff, 
        DWORD dwsKeyBuff,
        CSaveArchiveI* pOutArch); // exception
    
    
};

typedef enum _enCoderID
{
    enCoderNone = 0,
    enCoderDES = 1,
    // add new IDs here...

    enCoderUnknown = 255
} ECoderID;

//
// CCoderFactory class
//
class CCoderFactory
{
public:
    // creator...
    CCoderI * Create(ECoderID enCoderID); // exception

private:
    
    CDesCoderIm m_DesCoder;
};

#endif // _CODER_INTERFACE_IMPL_H__

