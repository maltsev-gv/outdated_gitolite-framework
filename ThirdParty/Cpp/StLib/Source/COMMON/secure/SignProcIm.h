/////////////////////////////////////////////////////////////////////////////////////////
// SignProcIm.h
//
// Definition of signature processor interface
/////////////////////////////////////////////////////////////////////////////////////////
#ifndef _SIGNATURE_PROCESSOR_IMPLEMENTATION_H__
#define _SIGNATURE_PROCESSOR_IMPLEMENTATION_H__

#include "SignProcI.h"

//
// CCrc32SignProc class
//
class CNoneSignProc: public CSignProcI
{
public:
    // constructor/destructor
    //NOTW CNoneSignProc();
    //NOTW ~CNoneSignProc();
    
    // CSignProcI interface
    void Process( 
        void * /*pvSignBuff*/,
        DWORD /*dwsSignBuff*/, // max size
        const void * /*pvPrevSignBuff*/,
        const void * /*pvBuff*/, 
        DWORD /*dwsBuff*/) // exception
    {
        // do nothing...
    }
    
    // calculate signature using archive...
    virtual void Process( 
        CLoadArchiveI& ,
        const void *, // initial signature value has length GetSignSize() bytes 
        void *,
        DWORD ) // exception
    {
        // do nothing...
    }   
    
    virtual NOTW DWORD GetSignSize() const {return 0;} // zero size...

    virtual void GetStartSign( 
        void * /*pvSignBuff*/, 
        DWORD /*dwsSignBuff*/) const  // exception
    {
        // do nothing
    } 
};

//
// CCrc32SignProc class
//
class CCrc32SignProc: public CSignProcI
{
public:
    // constructor/destructor
    //NOTW CCrc32SignProc();
    //NOTW ~CCrc32SignProc();

    // CSignProcI interface
    void Process( 
        void *pvSignBuff,
        DWORD dwsSignBuff, // max size
        const void *pvPrevSignBuff,
        const void *pvBuff, 
        DWORD dwsBuff); // exception

    // calculate signature using archive...
    virtual void Process( 
        CLoadArchiveI& rArch,
        const void *pvPrevSignBuff, // initial signature value has length GetSignSize() bytes 
        void *pvSignBuff,
        DWORD dwsSignBuff); // exception
    

    virtual NOTW DWORD GetSignSize() const {return sizeof(DWORD);}
    
    virtual void GetStartSign( 
        void *pvSignBuff, 
        DWORD dwsSignBuff) const  // exception
    {
        VRF_USER(dwsSignBuff >= GetSignSize()); // exception
        *((DWORD *)pvSignBuff) = 0xffffffff;
    }

private:
    

};

//
// CCrc16SignProc class
//
class CCrc16SignProc: public CSignProcI
{
public:
    // constructor/destructor
    //NOTW CCrc16SignProc();
    //NOTW ~CCrc16SignProc();

    // CSignProcI interface
    void Process( 
        void *pvSignBuff,
        DWORD dwsSignBuff, // max size
        const void *pvPrevSignBuff,
        const void *pvBuff, 
        DWORD dwsBuff); // exception

    // calculate signature using archive...
    virtual void Process( 
        CLoadArchiveI& rArch,
        const void *pvPrevSignBuff, // initial signature value has length GetSignSize() bytes 
        void *pvSignBuff,
        DWORD dwsSignBuff); // exception
    
    virtual NOTW DWORD GetSignSize() const {return sizeof(WORD);}

    virtual void GetStartSign( 
        void *pvSignBuff, 
        DWORD dwsSignBuff) const  // exception
    {
        VRF_USER(dwsSignBuff >= GetSignSize()); // exception
        *((WORD *)pvSignBuff) = 0x0;
    }

private:
    

};

//
// CDesSignProc class
//
class CDesSignProc: public CSignProcI
{
public:
    // constructor/destructor
    //NOTW CDesSignProc();
    //NOTW ~CDesSignProc();

    // CSignProcI interface
    void Process( 
        void *pvSignBuff,
        DWORD dwsSignBuff, // max size
        const void *pvPrevSignBuff,
        const void *pvBuff, 
        DWORD dwsBuff); // exception

    // calculate signature using archive...
    virtual void Process( 
        CLoadArchiveI& rArch,
        const void *pvPrevSignBuff, // initial signature value has length GetSignSize() bytes 
        void *pvSignBuff,
        DWORD dwsSignBuff); // exception
    
    virtual NOTW DWORD GetSignSize() const {return 8;}

    virtual void GetStartSign( 
        void * /*pvSignBuff*/, 
        DWORD /*dwsSignBuff*/) const  // exception
    {
        // not supported....
        // we must have secret key and get it as pvPrevSignBuff 
        // to the Process function...
        BAD_FORMAT(); // exception
    }

private:
    

};


//
// Signature ID constant
//
typedef enum _enSignID
{
    enSignNone = 0,
    enSignXOR = 1,
    enSignCRC8 = 2,
    enSignCRC16 = 3,
    enSignCRC32 = 4,
    enSignDES = 5,
    enSignMD5 = 6,
    // add new SignID here...
    enSignUnknown = 255
} ESignatureID;


//
// CSignProcFactory class
//
class CSignProcFactory
{
public:
    // constructor/destructor
    NOTW CSignProcFactory()
    {
    }
    NOTW ~CSignProcFactory()
    {
    }
    
    // operation
    CSignProcI * CreateSignProcessor(ESignatureID enSignID); // exception
    DWORD GetSignatureSize( ESignatureID enSignID); // exception
private:
    
    CCrc16SignProc  m_Crc16SignProc;
    CCrc32SignProc  m_Crc32SignProc;
    CNoneSignProc   m_NoneSignProc;
    CDesSignProc    m_DesSignProc;

};

#endif // _SIGNATURE_PROCESSOR_IMPLEMENTATION_H__

