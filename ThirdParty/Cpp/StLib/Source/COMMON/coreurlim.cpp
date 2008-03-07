/////////////////////////////////////////////////////////////////////////////////////////
// coreurlim.cpp
//
// core url implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "coreurlim.h"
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
// static helpers
//

template <class TFType, class TDType>
static CP<CFuzzyData> __CreateData(TFType, TDType data) // exception
{
    CP<TFType> cpDerived(new TFType); // exception
    cpDerived->SetData(data); // exception

    CP<CFuzzyData> cpBase = smart_cast<CFuzzyData>(cpDerived);
    return cpBase;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CCoreUrlBase class
//

// constructor/destructor
CCoreUrlBase::CCoreUrlBase() : m_pUrl(NULL)
{
}

CCoreUrlBase::~CCoreUrlBase()
{
}

// second level initialization
void CCoreUrlBase::SetUrl(CUrlI<CFuzzyData>* pUrl)
{
    ASSERT_ADDRESS(pUrl, CUrlI<CFuzzyData>);
    m_pUrl = pUrl;
}


// CCoreGetUrlI interface
void CCoreUrlBase::Get(const CUrlPartID& nPartID, LPCTSTR* ppData)  const // exception
{
    ASSERT(m_pUrl); // call SetUrl() first
    ASSERT_ADDRESS(m_pUrl, CUrlI<CFuzzyData>);
    ASSERT_ADDRESS(ppData, LPCTSTR);

    CP<CFuzzyData> cpData;
    VRF_NOT_SUPPORTED(m_pUrl->GetPart(nPartID, &cpData)); // exception

    CStringFData* pT;
    VRF_NOT_SUPPORTED(CStringFData::ConvertToType(cpData.Get(), &pT)); // exception

    *ppData = pT->GetData();
}

void CCoreUrlBase::Get(const CUrlPartID& nPartID, UINT32* pnData)  const // exception
{
    ASSERT(m_pUrl); // call SetUrl() first
    ASSERT_ADDRESS(m_pUrl, CUrlI<CFuzzyData>);
    ASSERT_ADDRESS(pnData, UINT32);

    CP<CFuzzyData> cpData;
    VRF_NOT_SUPPORTED(m_pUrl->GetPart(nPartID, &cpData)); // exception

    CUINT32FData* pT;
    VRF_NOT_SUPPORTED(CUINT32FData::ConvertToType(cpData.Get(), &pT)); // exception

    *pnData = pT->GetData();
}

void CCoreUrlBase::Get(const CUrlPartID& nPartID, double* pnData)  const // exception
{
    ASSERT(m_pUrl); // call SetUrl() first
    ASSERT_ADDRESS(m_pUrl, CUrlI<CFuzzyData>);
    ASSERT_ADDRESS(pnData, double);

    CP<CFuzzyData> cpData;
    VRF_NOT_SUPPORTED(m_pUrl->GetPart(nPartID, &cpData)); // exception

    CDoubleFData* pT;
    VRF_NOT_SUPPORTED(CDoubleFData::ConvertToType(cpData.Get(), &pT)); // exception

    *pnData = pT->GetData();
}

void CCoreUrlBase::Get(const CUrlPartID& nPartID, LPUNKNOWN* ppUnk) const // exception
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT(m_pUrl); // call SetUrl() first
    ASSERT_ADDRESS(m_pUrl, CUrlI<CFuzzyData>);
    ASSERT_ADDRESS(ppUnk, LPUNKNOWN);

    CP<CFuzzyData> cpData;
    VRF_NOT_SUPPORTED(m_pUrl->GetPart(nPartID, &cpData)); // exception

    CLPUnknownFData* pT;
    VRF_NOT_SUPPORTED(CLPUnknownFData::ConvertToType(cpData.Get(), &pT)); // exception

    *ppUnk = pT->GetData();
} 

void CCoreUrlBase::Get(const CUrlPartID& nPartID, CP<CFuzzyData>* pcpData) const // exception
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT(m_pUrl); // call SetUrl() first
    ASSERT_ADDRESS(m_pUrl, CUrlI<CFuzzyData>);
    ASSERT_ADDRESS(pcpData, CP<CFuzzyData>);

    VRF_NOT_SUPPORTED(m_pUrl->GetPart(nPartID, pcpData)); // exception
}

bool CCoreUrlBase::Lookup(const CUrlPartID& nPartID) const
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT(m_pUrl); // call SetUrl() first
    ASSERT_ADDRESS(m_pUrl, CUrlI<CFuzzyData>);

    return m_pUrl->Lookup(nPartID);
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CCoreUrlIm class
//

// constructor/destructor
CCoreUrlIm::CCoreUrlIm()
{
    m_base.SetUrl((CUrlI<CFuzzyData>*)&m_url);
}

CCoreUrlIm::~CCoreUrlIm()
{
}

// CCoreSetUrlI interfase
void CCoreUrlIm::Set(const CUrlPartID& nPartID, LPCTSTR lpcszData) // exception
{
    ASSERT_STRING(lpcszData);

    CP<CFuzzyData> cpData = __CreateData(CStringFDataIm(), lpcszData); // exception
    m_url.SetPart(nPartID, cpData); // exception
}

void CCoreUrlIm::Set(const CUrlPartID& nPartID, UINT32 nData) // exception
{
    CP<CFuzzyData> cpData = __CreateData(CUINT32FDataIm(), nData); // exception
    m_url.SetPart(nPartID, cpData); // exception
}

void CCoreUrlIm::Set(const CUrlPartID& nPartID, double nData) // exception
{
    CP<CFuzzyData> cpData = __CreateData(CDoubleFDataIm(), nData); // exception
    m_url.SetPart(nPartID, cpData); // exception
}

void CCoreUrlIm::Set(const CUrlPartID& nPartID, LPUNKNOWN pUnk) // exception
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT_ADDRESS(pUnk, IUnknown);

    CP<CFuzzyData> cpData = __CreateData(CLPUnknownFDataIm(), pUnk); // exception
    m_url.SetPart(nPartID, cpData); // exception
}

void CCoreUrlIm::Set(const CUrlPartID& nPartID, const CP<CFuzzyData>& cpData) // exception
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT_CP(cpData);

    m_url.SetPart(nPartID, cpData); // exception
}

// CCoreGetUrlI interface
void CCoreUrlIm::Get(const CUrlPartID& nPartID, LPCTSTR* ppData) const // exception
{
    ASSERT_ADDRESS(ppData, LPCTSTR);
    m_base.Get(nPartID, ppData); // exception
}

void CCoreUrlIm::Get(const CUrlPartID& nPartID, UINT32* pnData) const // exception
{
    ASSERT_ADDRESS(pnData, UINT32);
    m_base.Get(nPartID, pnData); // exception
}

void CCoreUrlIm::Get(const CUrlPartID& nPartID, double* pnData) const // exception
{
    ASSERT_ADDRESS(pnData, double);
    m_base.Get(nPartID, pnData); // exception
}

void CCoreUrlIm::Get(const CUrlPartID& nPartID, LPUNKNOWN* ppUnk) const // exception
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT_ADDRESS(ppUnk, LPUNKNOWN);

    m_base.Get(nPartID, ppUnk); // exception
}

void CCoreUrlIm::Get(const CUrlPartID& nPartID, CP<CFuzzyData>* pcpData) const // exception
{
    NOT_TESTED1(_PAVEL_); // never tested
    ASSERT_ADDRESS(pcpData, CP<CFuzzyData>);

    m_base.Get(nPartID, pcpData); // exception
}

bool CCoreUrlIm::Lookup(const CUrlPartID& nPartID) const
{
    NOT_TESTED1(_PAVEL_); // never tested
    return m_base.Lookup(nPartID);
}

