/////////////////////////////////////////////////////////////////////////////////////////
// coreurl.h
//
// core url interface
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __COREURL_H_
#define __COREURL_H_

#include "urli.h"

// forward declaration
class CFuzzyData;

//
// CCoreSetUrlI class
//

class CCoreSetUrlI
{
public:
    // main interface
    virtual void Set(const CUrlPartID& nPartID, LPCTSTR lpcszData) = 0; // exception
    virtual void Set(const CUrlPartID& nPartID, UINT32 nData) = 0; // exception
    virtual void Set(const CUrlPartID& nPartID, double nData) = 0; // exception
    virtual void Set(const CUrlPartID& nPartID, LPUNKNOWN pUnk) = 0; // exception
    virtual void Set(const CUrlPartID& nPartID, const CP<CFuzzyData>& cpData) = 0; // exception
};

//
// CCoreGetUrlI class
//

class CCoreGetUrlI
{
public:
    // main interface. WARNING: the returned values are valid only while the url exist.
    // DON'T use them after the url death
    virtual void Get(const CUrlPartID& nPartID, LPCTSTR* ppData) const = 0; // exception
    virtual void Get(const CUrlPartID& nPartID, UINT32* pnData) const = 0; // exception
    virtual void Get(const CUrlPartID& nPartID, double* pnData) const = 0; // exception
    virtual void Get(const CUrlPartID& nPartID, LPUNKNOWN* ppUnk) const = 0; // exception
    virtual void Get(const CUrlPartID& nPartID, CP<CFuzzyData>* pcpData) const = 0; // exception

    virtual NOTW bool Lookup(const CUrlPartID& nPartID) const = 0;
};

#endif // __COREURL_H_

