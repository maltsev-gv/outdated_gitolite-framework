/////////////////////////////////////////////////////////////////////////////////////////
// archelp.h
//
// helpers for archives
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __ARCHELP_H_
#define __ARCHELP_H_

#include "arci.h"

//
// CSizeArchive class
//
// WARNING: such class doesn't serialize anything, just determinates the size of the
// serialization

class CSizeArchive : public CSaveArchiveI
{
public:
    // constructor/destructor
    NOTW CSizeArchive();
    NOTW ~CSizeArchive();

    // implementation
    NOTW UINT32 GetSize(); // asserts if there was not a serialization

    // CSaveArchiveI interface
    virtual void Save(const void* pBuffer, UINT32 nBufLen); // exception
    virtual void Flush(); // exception
    virtual void SeekW(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos); // exception

private:
    UINT32 m_nSize;
};

//
// serialization helpers
//
// retrivies size of the buffer needed for serialization of given type. Returns false on
// any error

template<class T>
NOTW bool GetSerializationSize(T& type, UINT32* pnSize)
{
    bool bRes = false;
TRY
{
    CSizeArchive ar;
    ar << type; // exception

    *pnSize = ar.GetSize();
    bRes = true;
}
END_TRY

    return bRes;
}


//
// common archive helpers
//

void IsEndOfArchive( CLoadArchiveI& rArc, bool* pbIsEnd); // exception

__inline void IsEndOfArchive( CLoadArchiveI& rArc, bool* pbIsEnd) // exception
{
    ASSERT_ADDRESS( pbIsEnd, bool);

    INT32 nCurrPos;
    rArc.Seek( 0, QArcOffset::current, &nCurrPos); // exception
    
    INT32 nEndPos;
    rArc.Seek( 0, QArcOffset::end, &nEndPos); // exception
    
    *pbIsEnd = (nEndPos == nCurrPos);
    
    if (!*pbIsEnd)    
        // restore original position
        rArc.Seek( nCurrPos, QArcOffset::begin, &nCurrPos); // exception  
    
}

void GetSizeFromCurrPos(CLoadArchiveI& rSrcArc, UINT32* pdwsArch); // exception

__inline void GetSizeFromCurrPos(CLoadArchiveI& rSrcArc, UINT32* pdwsArch) // exception
{
    ASSERT_ADDRESS( pdwsArch, UINT32);

    INT32 nCurPos;
    rSrcArc.Seek( 0, QArcOffset::current, &nCurPos); // exception
    
    INT32 nEndPos;
    rSrcArc.Seek( 0, QArcOffset::end, &nEndPos); // exception
    ASSERT(nEndPos >= nCurPos);

    rSrcArc.Seek( nCurPos, QArcOffset::begin, &nCurPos); // exception
    ASSERT(nEndPos >= nCurPos);

    *pdwsArch = nEndPos - nCurPos;
}

#endif // __ARCHELP_H_


