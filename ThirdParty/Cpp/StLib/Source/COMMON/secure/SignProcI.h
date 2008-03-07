/////////////////////////////////////////////////////////////////////////////////////////
// SignProcI.h
//
// Definition of signature processor interface
/////////////////////////////////////////////////////////////////////////////////////////
#ifndef _SIGNATURE_PROCESSOR_INTERFACE_H__
#define _SIGNATURE_PROCESSOR_INTERFACE_H__

// forward declaration
class CLoadArchiveI;

//
// CSignProcI interface
//
class CSignProcI
{
public:
    // calculate signature of binary buffer 
    virtual void Process( 
        void *pvSignBuff,
        DWORD dwsSignBuff, // max size
        const void *pvPrevSignBuff, // initial signature value has length GetSignSize() bytes 
        const void *pvBuff, 
        DWORD dwsBuff) = 0; // exception
    
    // calculate signature using archive...
    virtual void Process( 
        CLoadArchiveI& rArch,
        const void *pvPrevSignBuff, // initial signature value has length GetSignSize() bytes 
        void *pvSignBuff,
        DWORD dwsSignBuff) = 0; // exception
    
    virtual NOTW DWORD GetSignSize() const = 0; // return size in bytes of signature
    virtual void GetStartSign( 
        void *pvSignBuff, 
        DWORD dwsSignBuff) const = 0; // return start signature
};


#endif // _SIGNATURE_PROCESSOR_INTERFACE_H__