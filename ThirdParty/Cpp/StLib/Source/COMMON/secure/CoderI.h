/////////////////////////////////////////////////////////////////////////////////////////
// CoderI.h
//
// Coder interface definition
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef _CODER_INTERFACE_H__
#define _CODER_INTERFACE_H__

//
// CCoderI interface
//
class CCoderI
{
public:
    // to coding
    virtual void Coding( 
        void *pvCodedBuff, 
        DWORD *pdwnWritenBytes, 
        DWORD dwsCodedBuff, 
        const void *pvDataBuff, 
        DWORD dwsDataBuff, 
        const void *pvKeyBuff, 
        DWORD dwsKeyBuff) = 0; // exception

    // to decoding binary data
    virtual void Decoding(
        void *pvCodedBuff, 
        DWORD *pdwnWritenBytes, 
        DWORD dwsCodedBuff, 
        const void *pvDataBuff, 
        DWORD dwsDataBuff, 
        const void *pvKeyBuff, 
        DWORD dwsKeyBuff) = 0; // exception

    // to encoding using archives...
    virtual void Coding( 
        CLoadArchiveI& rInArch, 
        const void *pvKeyBuff, 
        DWORD dwsKeyBuff,
        CSaveArchiveI* pOutArch) = 0; // exception
    
    // to decoding using archives...
    virtual void Decoding( 
        CLoadArchiveI& rInArch, 
        const void *pvKeyBuff, 
        DWORD dwsKeyBuff,
        CSaveArchiveI* pOutArch) = 0; // exception
    
    // get optimal algorithm key size
    NOTW virtual DWORD GetKeySize() const = 0;
};


#endif // _CODER_INTERFACE_H__

