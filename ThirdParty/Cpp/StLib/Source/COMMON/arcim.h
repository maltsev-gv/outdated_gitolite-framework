/////////////////////////////////////////////////////////////////////////////////////////
// arcim.h
//
// save/load archive interface implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __ARCIM_H_
#define __ARCIM_H_

#include "arci.h"

// forward declaration
class CSafeArray;

//
// NOpenFlags
//

namespace NOpenFlags
{
const UINT32 ModeRead =       0x0000;
const UINT32 ModeWrite =      0x0001;
const UINT32 ModeReadWrite =  0x0002;
const UINT32 ShareCompat =    0x0000;
const UINT32 ShareExclusive = 0x0010;
const UINT32 ShareDenyWrite = 0x0020;
const UINT32 ShareDenyRead =  0x0030;
const UINT32 ShareDenyNone =  0x0040;
const UINT32 ModeNoInherit =  0x0080;
const UINT32 ModeCreate =     0x1000;
const UINT32 ModeNoTruncate = 0x2000;
const UINT32 TypeText =       0x4000;
const UINT32 TypeBinary =     0x8000;
}

//
// CFileArchiveIm class
//

class CFileArchiveIm : public CLoadArchiveI, public CSaveArchiveI
{
public:
    // constructor/destructor
    NOTW CFileArchiveIm();
    NOTW ~CFileArchiveIm();

    // second level initialization
    void Init(LPCTSTR lpcszFileName, UINT32 nFlags); // exception

    // CLoadArchiveI interface
    virtual void Load(void* pBuffer, UINT32 nBufLen, UINT32* pnRead); // exception
    virtual void Seek(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos); // exception

    // CSaveArchiveI interface
    virtual void Save(const void* pBuffer, UINT32 nBufLen); // exception
    virtual void Flush(); // exception
    virtual void SeekW(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos); // exception

private:
    CFile m_file;
    bool m_bOpened; // true if file was opened and need to be closed in the destructor
};

// forward declaration
namespace QSafeArray
{
class CLoadOperator;
class CSaveOperator;
} // namespace QSafeArray

//
// CSafeArrayArcIm class
//
// WARNING: be carefull because there is a risk of using such array in read and write mode 
// simultaneously. In this case behaviour of the system is unexpected. To avoid such 
// situation need to use synchronize mechanisms of archive locking

class CSafeArrayArcIm : public CLoadArchiveI, public CSaveArchiveI
{
public:
    // constructor/destructor
    NOTW CSafeArrayArcIm();
    NOTW ~CSafeArrayArcIm(); // flushes the data

    // second level initialization
    NOTW void Init(CSafeArray* pArray); // WARNING: pointer is stored therefore given 
        // safearray can't die early than our archive otherwise it crashes the system

    // CLoadArchiveI interface. Loads data from initial safe array
    virtual void Load(void* pBuffer, UINT32 nBufLen, UINT32* pnRead); // exception
    virtual void Seek(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos); // exception

    // CSaveArchiveI interface. Save data in initial safe array. If you want to use such
    // archive optimally then you should save all data before and only that to call Flush().
    virtual void Save(const void* pBuffer, UINT32 nBufLen); // exception
    virtual void Flush(); // exception. Call it to flush all data in the archive
    virtual void SeekW(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos); // exception

private:
    CSafeArray* m_pArray;

    // helper operators
    QSafeArray::CLoadOperator* m_pLoader;
    QSafeArray::CSaveOperator* m_pSaver;
};

#endif // __ARCIM_H_
