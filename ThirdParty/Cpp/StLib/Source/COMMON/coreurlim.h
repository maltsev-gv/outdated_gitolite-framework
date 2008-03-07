/////////////////////////////////////////////////////////////////////////////////////////
// coreurlim.h
//
// core url implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __COREURLIM_H_
#define __COREURLIM_H_

#include "fuzzydata.h"
#include "urlim.h"
#include "coreurl.h"

//
// CCoreUrlBase class
//

class CCoreUrlBase : public CCoreGetUrlI
{
public:
    // constructor/destructor
    NOTW CCoreUrlBase();
    NOTW ~CCoreUrlBase();

    // second level initialization
    void SetUrl(CUrlI<CFuzzyData>* pUrl);

    // CCoreGetUrlI interface
    virtual void Get(const CUrlPartID& nPartID, LPCTSTR* ppData) const; // exception
    virtual void Get(const CUrlPartID& nPartID, UINT32* pnData) const; // exception
    virtual void Get(const CUrlPartID& nPartID, double* pnData) const; // exception
    virtual void Get(const CUrlPartID& nPartID, LPUNKNOWN* ppUnk) const; // exception
    virtual void Get(const CUrlPartID& nPartID, CP<CFuzzyData>* pcpData) const; // exception

    virtual NOTW bool Lookup(const CUrlPartID& nPartID) const;

private:
    CUrlI<CFuzzyData>* m_pUrl;
};

//
// CCoreUrlIm class
//

class CCoreUrlIm : public CCoreSetUrlI, public CCoreGetUrlI
{
public:
    // constructor/destructor
    NOTW CCoreUrlIm();
    NOTW ~CCoreUrlIm();

    // CCoreSetUrlI interfase
    virtual void Set(const CUrlPartID& nPartID, LPCTSTR lpcszData); // exception
    virtual void Set(const CUrlPartID& nPartID, UINT32 nData); // exception
    virtual void Set(const CUrlPartID& nPartID, double nData); // exception
    virtual void Set(const CUrlPartID& nPartID, LPUNKNOWN pUnk); // exception
    virtual void Set(const CUrlPartID& nPartID, const CP<CFuzzyData>& cpData); // exception

    // CCoreGetUrlI interface
    virtual void Get(const CUrlPartID& nPartID, LPCTSTR* ppData) const; // exception
    virtual void Get(const CUrlPartID& nPartID, UINT32* pnData) const; // exception
    virtual void Get(const CUrlPartID& nPartID, double* pnData) const; // exception
    virtual void Get(const CUrlPartID& nPartID, LPUNKNOWN* ppUnk) const; // exception
    virtual void Get(const CUrlPartID& nPartID, CP<CFuzzyData>* pcpData) const; // exception
    virtual NOTW bool Lookup(const CUrlPartID& nPartID) const;

private:
    CCoreUrlBase m_base;
    CUrlImpl<CFuzzyData> m_url;
};

#endif // __COREURLIM_H_
