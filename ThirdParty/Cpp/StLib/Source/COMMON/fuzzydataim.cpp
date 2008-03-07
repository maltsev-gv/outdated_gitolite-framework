/////////////////////////////////////////////////////////////////////////////////////////
// fuzzydataim.cpp
//
// fuzzy data implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "fuzzydataim.h"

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
// CStringFDataIm class
//

// constructor/destructor
#pragma warning(disable : 4355)
CStringFDataIm::CStringFDataIm(BOOL bAutoDel/* = TRUE*/) : 
    CAutoDelImpl<CStringFDataIm>(this, bAutoDel)
{
    m_bInited = false;
}
#pragma warning(default : 4355)

CStringFDataIm::~CStringFDataIm()
{
}

// implementation
void CStringFDataIm::SetData(LPCTSTR lpcszData) // exception
{
    ASSERT_STRING(lpcszData);

    m_strData = lpcszData; // exception
    m_bInited = true;
}

LPCTSTR CStringFDataIm::GetData() const
{
    ASSERT(m_bInited); // attempt to get not initialized data
    return m_strData;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CUINT32FDataIm class
//

// constructor/destructor
#pragma warning(disable : 4355)
CUINT32FDataIm::CUINT32FDataIm(BOOL bAutoDel/* = TRUE*/) : 
    CAutoDelImpl<CUINT32FDataIm>(this, bAutoDel)
{
    m_bInited = false;
}
#pragma warning(default : 4355)

CUINT32FDataIm::~CUINT32FDataIm()
{
}

// implementation
void CUINT32FDataIm::SetData(UINT32 nData)
{
    m_nData = nData;
    m_bInited = true;
}

UINT32 CUINT32FDataIm::GetData() const
{
    ASSERT(m_bInited); // attempt to get not initialized data
    return m_nData;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CDoubleFDataIm class
//

// constructor/destructor
#pragma warning(disable : 4355)
CDoubleFDataIm::CDoubleFDataIm(BOOL bAutoDel/* = TRUE*/) : 
    CAutoDelImpl<CDoubleFDataIm>(this, bAutoDel)
{
    m_bInited = false;
}
#pragma warning(default : 4355)

CDoubleFDataIm::~CDoubleFDataIm()
{
}

// implementation
void CDoubleFDataIm::SetData(double nData)
{
    m_nData = nData;
    m_bInited = true;
}

double CDoubleFDataIm::GetData() const
{
    ASSERT(m_bInited); // attempt to get not initialized data
    return m_nData;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CLPUnknownFDataIm class
//

// constructor/destructor
#pragma warning(disable : 4355)
CLPUnknownFDataIm::CLPUnknownFDataIm(BOOL bAutoDel/* = TRUE*/) : 
    CAutoDelImpl<CLPUnknownFDataIm>(this, bAutoDel)
{
    m_bInited = false;
}
#pragma warning(default : 4355)

CLPUnknownFDataIm::~CLPUnknownFDataIm()
{
    if ( m_bInited )
    {
        ASSERT(m_pData);
        m_pData->Release();
    }
}

// implementation
void CLPUnknownFDataIm::SetData(LPUNKNOWN pData)
{
    ASSERT_ADDRESS(pData, LPUNKNOWN);
    pData->AddRef();

    m_pData = pData;
    m_bInited = true;
}

LPUNKNOWN CLPUnknownFDataIm::GetData() const
{
    ASSERT(m_bInited); // attempt to get not initialized data

    m_pData->AddRef();
    return m_pData;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CUrlFDataIm class
//

// constructor/destructor
#pragma warning(disable : 4355)
CUrlFDataIm::CUrlFDataIm(BOOL bAutoDel/* = TRUE*/) : 
    CAutoDelImpl<CUrlFDataIm>(this, bAutoDel)
{
    m_bInited = false;
}
#pragma warning(default : 4355)

CUrlFDataIm::~CUrlFDataIm()
{
}

// implementation
void CUrlFDataIm::SetData(TFuzzyUrl& cpData)
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT_CP(cpData);

    m_cpData = cpData;
    m_bInited = true;
}

TFuzzyUrl CUrlFDataIm::GetData() const
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT(m_bInited); // attempt to get not initialized data
    return m_cpData;
}


