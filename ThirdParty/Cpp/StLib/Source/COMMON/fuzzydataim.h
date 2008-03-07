/////////////////////////////////////////////////////////////////////////////////////////
// fuzzydataim.h
//
// fuzzy data implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __FUZZYDATAIM_H_
#define __FUZZYDATAIM_H_

#include "fuzzydata.h"
#include "autodel.h"

//
// CStringFDataIm class
//

class CStringFDataIm : public CStringFData,
                       public CAutoDelImpl<CStringFDataIm>
{
public:
    // constructor/destructor
    NOTW CStringFDataIm(BOOL bAutoDel = TRUE);
    NOTW ~CStringFDataIm();

    // implementation
    void SetData(LPCTSTR lpcszData); // exception
    virtual NOTW LPCTSTR GetData() const;

private:
    CString m_strData;
    bool m_bInited;
};

//
// CUINT32FDataIm class
//

class CUINT32FDataIm : public CUINT32FData,
                       public CAutoDelImpl<CUINT32FDataIm>
{
public:
    // constructor/destructor
    NOTW CUINT32FDataIm(BOOL bAutoDel = TRUE);
    NOTW ~CUINT32FDataIm();

    // implementation
    void SetData(UINT32 nData);
    virtual NOTW UINT32 GetData() const;

private:
    UINT32 m_nData;
    bool m_bInited;
};

//
// CDoubleFDataIm class
//

class CDoubleFDataIm : public CDoubleFData,
                       public CAutoDelImpl<CDoubleFDataIm>
{
public:
    // constructor/destructor
    NOTW CDoubleFDataIm(BOOL bAutoDel = TRUE);
    NOTW ~CDoubleFDataIm();

    // implementation
    void SetData(double nData);
    virtual NOTW double GetData() const;

private:
    double m_nData;
    bool m_bInited;
};

//
// CLPUnknownFDataIm class
//

class CLPUnknownFDataIm : public CLPUnknownFData,
                          public CAutoDelImpl<CLPUnknownFDataIm>
{
public:
    // constructor/destructor
    NOTW CLPUnknownFDataIm(BOOL bAutoDel = TRUE);
    NOTW ~CLPUnknownFDataIm();

    // implementation
    void SetData(LPUNKNOWN pData);
    virtual NOTW LPUNKNOWN GetData() const;
        // this functions adds reference to the unknown so you have to release it later

private:
    LPUNKNOWN m_pData;
    bool m_bInited;
};

//
// CUrlFDataIm class
//

class CUrlFDataIm : public CUrlFData,
                    public CAutoDelImpl<CUrlFDataIm>
{
public:
    // constructor/destructor
    NOTW CUrlFDataIm(BOOL bAutoDel = TRUE);
    NOTW ~CUrlFDataIm();

    // implementation
    void SetData(TFuzzyUrl& cpData);
    virtual NOTW TFuzzyUrl GetData() const;

private:
    CP<CUrlI<CFuzzyData> > m_cpData;
    bool m_bInited;
};

#endif // __FUZZYDATAIM_H_
