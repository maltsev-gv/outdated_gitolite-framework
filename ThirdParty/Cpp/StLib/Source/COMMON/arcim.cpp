/////////////////////////////////////////////////////////////////////////////////////////
// arcim.cpp
//
// save/load archive interface implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "arcim.h"
#include "safearray.h"
#include "memex.h"
#include "autoptr.h"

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
// CFileArchiveImpl class
//

// constructor/destructor
CFileArchiveIm::CFileArchiveIm() : m_bOpened(false)
{
}

CFileArchiveIm::~CFileArchiveIm()
{
    if ( m_bOpened )
    {
    TRY
    {
        m_file.Close(); // exception
        m_bOpened = false;
    }
    CATCH_ALL(e)
    {
        m_file.Abort();
    }
    END_CATCH_ALL
    }
}

// second level initialization
void CFileArchiveIm::Init(LPCTSTR lpcszFileName, UINT32 nFlags) // exception
{
    ASSERT(!m_bOpened); // must be call only once
    ASSERT_STRING(lpcszFileName);

    // our flags are the same with CFile's flags so we can use them directly
    VRF_OS_FILE_ERROR(m_file.Open(lpcszFileName, nFlags)); // exception
    m_bOpened = true;
}

// CLoadArchiveI interface
void CFileArchiveIm::Load(void* pBuffer, UINT32 nBufLen, UINT32* pnRead) // exception
{
    ASSERT(m_bOpened); // call init first
    ASSERT_ARRAY_ADDRESS(pBuffer, BYTE, nBufLen);
    ASSERT_ADDRESS(pnRead, UINT32);

    UINT32 nRead = m_file.Read(pBuffer, nBufLen); // exception
    *pnRead = nRead;
}

void CFileArchiveIm::Seek(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos) // exception
{
    ASSERT(m_bOpened); // call init first
    ASSERT_ADDRESS(pnNewPos, INT32);

    DWORD dwFrom = CFile::begin; // avoid warning about uninitialized local variable

    if (nFrom == QArcOffset::begin)
        dwFrom = CFile::begin;

    else if (nFrom == QArcOffset::current)
        dwFrom = CFile::current;

    else if (nFrom == QArcOffset::end)
        dwFrom = CFile::end;

    else
    {
        ASSERT(false); // unknown seek offset
        VRF_NOT_SUPPORTED(false); // exception
    }

#if _MSC_VER < 1300
    // for Microsoft Visual C++ 6.0 and early
    *pnNewPos = m_file.Seek(lOffset, dwFrom); // exception

#else
    // for Microsoft Visual C++ .NET and later
    NOT_TESTED1(_PAVEL_); // never tested
    ULONGLONG nNewPos = m_file.Seek(lOffset, dwFrom); // exception

    ASSERT(nNewPos < (ULONGLONG)INT32_MAX); // overflow, too long file
    VRF_MEMORY(nNewPos < (ULONGLONG)INT32_MAX); // exception

    *pnNewPos = (INT32)nNewPos;
#endif
}

// CSaveArchiveI interface
void CFileArchiveIm::Save(const void* pBuffer, UINT32 nBufLen) // exception
{
    ASSERT(m_bOpened); // call init first
    ASSERT_ARRAY_ADDRESS(pBuffer, BYTE, nBufLen);
    
    m_file.Write(pBuffer, nBufLen); // exception
}

void CFileArchiveIm::Flush() // exception
{
    ASSERT(m_bOpened); // call init first
    m_file.Flush(); // exception
}

void CFileArchiveIm::SeekW(INT32 /*lOffset*/, UINT32 /*nFrom*/, 
                           INT32* /*pnNewPos*/) // exception
{
    ASSERT(false); // not implemented yet
    VRF_NOT_SUPPORTED(false); // exception
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// helpers for operators
//

static INT32 __Seek(INT32 lOffset, UINT32 nFrom, UINT32 nDataPos, UINT32 nDataSize) // exception
{
    ASSERT(nDataPos <= nDataSize); // current position beyond the data
    INT32 nRes = 0;

    ASSERT(nDataSize < INT32_MAX); // type overflow
    VRF_FORMAT(nDataSize < INT32_MAX); // exception

    if ( nFrom == QArcOffset::begin )
        nRes = lOffset;

    else if ( nFrom == QArcOffset::current )
    {
        NOT_TESTED1(_PAVEL_); // never tested
        nRes = (INT32)nDataPos + lOffset; // lOffset can be negative
    }

    else if ( nFrom == QArcOffset::end )
    {
        ASSERT(lOffset >= 0); // try to seek beyond the array
        VRF_FORMAT(lOffset >= 0); // exception

        ASSERT((UINT32)lOffset <= nDataSize); // try to seek beyond the array
        VRF_FORMAT((UINT32)lOffset <= nDataSize); // exception

        nRes = (INT32)nDataSize - lOffset;
    }

    else
    {
        ASSERT(false); // unknown seek offset
        VRF_NOT_SUPPORTED(false); // exception
    }

    ASSERT(nRes >= 0 && (UINT32)nRes <= nDataSize); // type overflow
    VRF_FORMAT(nRes >= 0 && (UINT32)nRes <= nDataSize); // exception
    return nRes;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// QSafeArray::CLoadOperator class
//
// WARNING: this operator mades snapshot of current data of array. Operator will work with
// old copy of array's data even if array is changed in the future

namespace QSafeArray
{

class CLoadOperator
{
public:
    // constructor/destructor
    NOTW CLoadOperator();
    NOTW ~CLoadOperator();

    // second level initialization
    void Init(CSafeArray* pArray); // exception. Copy data inside. WARNING: If size of 
        // data is too big then using of such operator is not optimal. The data of given 
        // array is locking during the call of this function

    // implementation
    void Load(void* pBuffer, UINT32 nBufLen, UINT32* pnRead); // exception
    void Seek(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos); // exception

private:
    void* m_pData; // array data

    UINT32 m_nDataSize; // size of array data
    UINT32 m_nDataPos; // current position of data in the array
};

// constructor/destructor
CLoadOperator::CLoadOperator() : m_pData(0), m_nDataSize(INT32_MAX), m_nDataPos(INT32_MAX)
{
}

CLoadOperator::~CLoadOperator()
{
    if ( m_pData != 0 )
    {
        delete [] (BYTE*)m_pData;
        m_pData = 0;
    }

    m_nDataSize = INT32_MAX;
    m_nDataPos = INT32_MAX;
}

// second level initialization
void CLoadOperator::Init(CSafeArray* pArray) // exception
{
    ASSERT_ADDRESS(pArray, CSafeArray);

    pArray->Lock(); // exception. Lock the array (nobody except us can work with it while we 
    // are reading data). This lock guarantees that some client cann't work on different 
    // thread with the same instance of our array in write mode. TODO: need to test it very 
    // carefully

    ReadFromArray(*pArray, (BYTE**)&m_pData, &m_nDataSize); // exception
    pArray->Unlock(); // exception. Unlock array, now other clients can work with it

    m_nDataPos = 0; // we will read from the beginning
}

// implementation
void CLoadOperator::Load(void* pBuffer, UINT32 nBufLen, UINT32* pnRead) // exception
{
    ASSERT(m_pData != 0); // call init the first
    ASSERT(m_nDataPos <= m_nDataSize); // incorrect navigation through array

    UINT32 nRem = m_nDataSize - m_nDataPos;
    UINT32 nRead = min(nRem, nBufLen);

    if ( nRead != 0 )
        VRF_MEMORY(MemCpy(pBuffer, (BYTE*)m_pData + m_nDataPos, nRead)); // exception

    else
        NULL_OP(); // we've already read all data from array

    m_nDataPos += nRead; // shift current position on bytes number which we've just read
    ASSERT(m_nDataPos <= m_nDataSize); // incorrect navigation through array

    *pnRead = nRead;
}

void CLoadOperator::Seek(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos) // exception
{
    ASSERT_ADDRESS(pnNewPos, INT32);

    INT32 nNewPos = __Seek(lOffset, nFrom, m_nDataPos, m_nDataSize); // exception

    m_nDataPos = (UINT32)nNewPos;
    *pnNewPos = nNewPos;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// QSafeArray::CSaveOperator class
//

class CSaveOperator
{
public:
    // constructor/destructor
    NOTW CSaveOperator(UINT32 nGrowBy = 256);
    NOTW ~CSaveOperator(); // calls flush inside

    // second level initialization
    void Init(CSafeArray* pArray); // exception. WARNING: stores pointer inside

    // implementation
    void Save(const void* pBuffer, UINT32 nBufLen); // exception. Reallocates inner buffer
        // but doesn't put any data in the safe array. If you need to put all inner data in 
        // array then you should call Flush() method. NOTE: can be called several times 
        // without the call of Flush method
    void Flush(); // exception
    void Seek(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos); // exception

private:
    CSafeArray* m_pArray;

    BYTE* m_pData; // data that must be flushed in safe array
    UINT32 m_nDataMax;

    UINT32 m_nDataSize; // size of array data
    UINT32 m_nDataPos; // current position of data in the array
    UINT32 m_nGrowBy;
};

// constructor/destructor
CSaveOperator::CSaveOperator(UINT32 nGrowBy/* = 256*/) : 
    m_pArray(0), m_pData(0), m_nDataMax(0), m_nDataSize(0), m_nDataPos(0)
{
    m_nGrowBy = nGrowBy;
}

CSaveOperator::~CSaveOperator()
{
TRY
{
    Flush(); // exception

}
END_TRY

    if ( m_pData != 0 )
    {
        // deallocate all buffers
        ASSERT_ARRAY_ADDRESS(m_pData, BYTE, m_nDataSize);
        delete [] m_pData; // Do we need realy destroy our inner buffers?

        m_pData = 0;
        m_nDataMax = 0;

        m_nDataSize = 0;
        m_nDataPos = 0;
    }
}

// second level initialization
void CSaveOperator::Init(CSafeArray* pArray) // exception
{
    ASSERT(!m_pArray); // never tested
    ASSERT_ADDRESS(pArray, CSafeArray);

    if ( pArray->vt != VT_EMPTY )
    {
        pArray->Lock(); // exception. Lock the array (nobody except us can work with
        // it while we are reading data). This lock guarantees that some client cann't work 
        // on different thread with the same instance of our array in write mode. TODO: need 
        // to test it very carefully

        ReadFromArray(*pArray, &m_pData, &m_nDataSize); // exception

        m_nDataPos = m_nDataSize; // we will be save at the end of the array
        m_nDataMax = m_nDataSize;

        pArray->Unlock(); // exception. Unlock array, now other clients can work with it
    }
    else


    m_pArray = pArray;
}

// implementation
void CSaveOperator::Save(const void* pBuffer, UINT32 nBufLen) // exception
{
    ASSERT(m_pArray); // call init the first
    ASSERT_ARRAY_ADDRESS_RONLY(pBuffer, BYTE, nBufLen);

    UINT32 nSize = m_nDataPos + nBufLen; // size of the new buffer

    if ( m_nDataMax < nSize )
    {
        // our buffer can't fit new data, need to allocate new buffer for new data

        CAutoAP<BYTE> apB(new BYTE[nSize + m_nGrowBy]); // exception
        BYTE* pB = apB.Get();

        if ( m_pData != 0 )
        {
            ASSERT(m_nDataSize != 0); // some data must be already saved in the old buffer
            VRF_MEMORY(MemCpy(pB, m_pData, m_nDataSize)); // exception. Copy old data

            delete [] m_pData; // delete old buffer
            m_pData = 0;
        }
        else
            NULL_OP(); // any data was not saved before

        m_pData = apB.Release();
        m_nDataMax = nSize + m_nGrowBy; // size of entire array

        m_nDataSize = nSize; // size of the data in the array
    }

    else
        if ( m_nDataSize < nSize )
            m_nDataSize = nSize; // new data can be fitted in old buffer, but old data
            // will be appended with new data

        else
            NULL_OP(); // new data will be copied within old data

    ASSERT(m_nDataPos + nBufLen <= m_nDataSize); // out of array
    VRF_MEMORY(MemCpy(m_pData + m_nDataPos, pBuffer, nBufLen)); // exception. Add new data

    m_nDataPos = nSize; // move the marker
}

void CSaveOperator::Flush() // exception
{
    ASSERT(m_pArray); // call init first

    if ( m_pData != 0 )
        WriteToArray(m_pArray, m_pData, m_nDataSize); // exception

    else
        NULL_OP(); // there is not any data so nothing to flush
}

void CSaveOperator::Seek(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos) // exception
{
    INT32 nNewPos = __Seek(lOffset, nFrom, m_nDataPos, m_nDataSize); // exception

    m_nDataPos = (UINT32)nNewPos;
    *pnNewPos = nNewPos;
}

} // namespace QSafeArray

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CSafeArrayArcIm class
//

// constructor/destructor
CSafeArrayArcIm::CSafeArrayArcIm() : m_pArray(0), m_pLoader(0), m_pSaver(0)
{
}

CSafeArrayArcIm::~CSafeArrayArcIm()
{
    if ( m_pLoader )
    {
        delete m_pLoader; // delete copy of array's data
        m_pLoader = 0;
    }

    if ( m_pSaver )
    {
        delete m_pSaver; // calls Flush inside
        m_pSaver = 0;
    }

    m_pArray = 0; // we is not the owner of the inner safe array so we can't destroy it
}

// second level initialization
void CSafeArrayArcIm::Init(CSafeArray* pArray) // exception
{
    ASSERT_ADDRESS(pArray, CSafeArray);
    m_pArray = pArray; // attach to array
}

// CLoadArchiveI interface
void CSafeArrayArcIm::Load(void* pBuffer, UINT32 nBufLen, UINT32* pnRead) // exception
{
    ASSERT(m_pArray != 0); // call init first
    ASSERT_ARRAY_ADDRESS(pBuffer, BYTE, nBufLen);
    ASSERT_ADDRESS(pnRead, UINT32);

    if ( m_pLoader == 0 )
    {
        // we read data from array in the first time. 
        m_pLoader = new QSafeArray::CLoadOperator; // exception
        m_pLoader->Init(m_pArray); // exception. Copy data inside (see LoadOperator comment)

        // now all data were copied from the array and other clients can work with the same
        // instance of array in write mode (we have our own copy of array data and we will
        // work only with this copy)
    }

    m_pLoader->Load(pBuffer, nBufLen, pnRead); // exception
}

void CSafeArrayArcIm::Seek(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos) // exception
{
    ASSERT(m_pArray != 0); // call init first
    ASSERT_ADDRESS(pnNewPos, INT32);

    if ( m_pLoader == 0 )
    {
        // we read data from array in the first time. 
        m_pLoader = new QSafeArray::CLoadOperator; // exception
        m_pLoader->Init(m_pArray); // exception. Copy data inside (see LoadOperator comment)

        // now all data were copied from the array and other clients can work with the 
        // same instance of array in write mode (we have our own copy of array data and
        // will work only with this copy)
    }

    m_pLoader->Seek(lOffset, nFrom, pnNewPos); // exception
}

// CSaveArchiveI interface
void CSafeArrayArcIm::Save(const void* pBuffer, UINT32 nBufLen) // exception
{
    ASSERT(m_pArray != 0); // call init first
    ASSERT_ARRAY_ADDRESS_RONLY(pBuffer, BYTE, nBufLen);

    if ( m_pSaver == 0 )
    {
        // we write data in the array at the first time
        m_pSaver = new QSafeArray::CSaveOperator; // exception
        m_pSaver->Init(m_pArray); // exception
    }

    m_pSaver->Save(pBuffer, nBufLen); // exception
}

void CSafeArrayArcIm::Flush() // exception
{
    ASSERT(m_pArray != 0); // call init first

    if ( m_pSaver == 0 )
    {
        // we have to flush the variant even none of save operations have been done before
        m_pSaver = new QSafeArray::CSaveOperator; // exception
        m_pSaver->Init(m_pArray); // exception
    }

    m_pSaver->Flush(); // exception
}

void CSafeArrayArcIm::SeekW(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos) // exception
{
    ASSERT(m_pArray != 0); // call init first
    ASSERT_ADDRESS(pnNewPos, INT32);

    if ( m_pSaver == 0 )
    {
        // we write data in the array at the first time
        m_pSaver = new QSafeArray::CSaveOperator; // exception
        m_pSaver->Init(m_pArray); // exception
    }

    m_pSaver->Seek(lOffset, nFrom, pnNewPos); // exception
}

