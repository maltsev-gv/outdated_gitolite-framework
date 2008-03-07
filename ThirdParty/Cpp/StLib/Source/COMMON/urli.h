/////////////////////////////////////////////////////////////////////////////////////////
// urli.h
//
// url interface definition
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __URLI_H_
#define __URLI_H_

// url part id declaration
typedef UINT32 CUrlPartID;

//
// CUrlI class
//

template<class T>
class CUrlI
{
public:
    // main interface
    virtual NOTW bool GetPart(const CUrlPartID& nPartID, CP<T>* pcpData) const = 0;
    virtual NOTW bool Lookup(const CUrlPartID& nPartID) const = 0;
};

#endif // __URLI_H_

