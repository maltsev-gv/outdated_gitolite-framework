/////////////////////////////////////////////////////////////////////////////////////////
// MemArcIm.h
//
// save/load memory archive interface implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __MEM_ARCIM_H_
#define __MEM_ARCIM_H_

#include "arci.h"


//
// CMemArchiveIm class
//

class CMemArchiveIm : public CLoadArchiveI, public CSaveArchiveI
{
public:
    // constructor/destructor
    NOTW CMemArchiveIm();
    virtual NOTW ~CMemArchiveIm();

    // second level initialization
    void Init( UINT32 dwSize); // exception
    
    
    // CLoadArchiveI interface
    virtual void Load(void* pBuffer, UINT32 nBufLen, UINT32* pnRead); // exception
    virtual void Seek(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos); // exception

    // CSaveArchiveI interface
    virtual void Save(const void* pBuffer, UINT32 nBufLen); // exception
    virtual void Flush(); // exception
    virtual void SeekW(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos); // exception

    // attach/detach
    // call delete[] by destroing if bAutoRelease equal true
    NOTW void Attach( void *pvBuff, UINT32 dwSize, bool bAutoRelease=true); 
    NOTW void Detach( void **ppvBuff, UINT32 *pdwSize); 
    
    // return current position of IO pointer
    NOTW UINT32 GetCurPos() const { return m_dwCurrPos;}
    
    // return pointer from current position. 
    // return NULL and *pusRemainingBuff equals zero on fatal error.
    // return *pusRemainingBuff equals zero at the end of the memory archive.
    // Be careful with this function! Buffer overflow can possible!
    NOTW void* GetRawBuffPtr(UINT32* pusRemainingBuff);

private:
    BYTE        *m_pbtBuff; 
    UINT32      m_dwsBuff; // size of m_pbtBuff 
    UINT32      m_dwCurrPos; // size of m_pbtBuff 
    bool        m_bAutoRelease;
};

//
// CSectionArchiveIm class
//

class CSectionArchiveIm : public CLoadArchiveI, public CSaveArchiveI
{
public:
    // constructor/destructor
    NOTW CSectionArchiveIm();
    virtual NOTW ~CSectionArchiveIm();

    // second level initialization
    void Init( UINT32 dwSize); // exception
    
    // CLoadArchiveI interface
    virtual void Load(void* pBuffer, UINT32 nBufLen, UINT32* pnRead); // exception
    virtual void Seek(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos); // exception

    // CSaveArchiveI interface
    virtual void Save(const void* pBuffer, UINT32 nBufLen); // exception
    virtual void Flush(); // exception
    virtual void SeekW(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos); // exception
    
    // operation
    // return NULL if error occured...
    NOTW void * GetRawBuffPtr(UINT32* pusRemainingBuff); 
    
private:
    HANDLE              m_hFile;
    CMemArchiveIm       m_MemArc;
};

#endif // __MEM_ARCIM_H_
