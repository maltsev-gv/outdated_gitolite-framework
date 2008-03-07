/////////////////////////////////////////////////////////////////////////////////////////
// namedlst.h
//
// named list implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __NAMEDLST_H_
#define __NAMEDLST_H_

// atl
#include <atlbase.h> // must be removed later

//
// CNamedList class
//

class CNamedList
{
public:
    // constructor/destructor
    NOTW CNamedList();
    NOTW ~CNamedList();

    // second level initialization
    void Init(const CComVariant& varList); // exception. Throws an exception if given variant
        // is not two-dimension. Indexes of the array must be in following forms: {nI, 0}
        // must point to a parameter name (BSTR type), and {nI, 1} must points on parameter
        // value

    // implementation
    NOTW UINT32 GetParamsNum() const;
    NOTW LPCTSTR GetParamName(UINT32 nPos) const; // asserts if param position is incorect

    NOTW CComVariant GetParamValue(UINT32 nPos) const ; // asserts if position is incorect
    NOTW bool FindParam(LPCTSTR lpcszName, CComVariant* pValue) const ; // returns false if
        // there is not param with such name

private:
    //
    // SUsedParam
    //
    struct SUsedParam
    {
        CString m_strName;
        CComVariant m_varValue;
    };

private:
    CArray<SUsedParam, SUsedParam&> m_params;

#ifdef _DEBUG
    bool m_bInited;
#endif
};

// helper functions. Following helpers return false if list has not param with given name.
// Also they return false if type of given parameter doesn't match parameter from the list
NOTW bool GetParam(const CNamedList& list, LPCTSTR lpcszParamName, CString* pValue);
NOTW bool GetParam(const CNamedList& list, LPCTSTR lpcszParamName, UINT32* pValue);
NOTW bool GetParam(const CNamedList& list, LPCTSTR lpcszParamName, INT32* pValue);
NOTW bool GetParam(const CNamedList& list, LPCTSTR lpcszParamName, INT16* pValue);
NOTW bool GetParam(const CNamedList& list, LPCTSTR lpcszParamName, UINT16* pValue);
NOTW bool GetParam(const CNamedList& list, LPCTSTR lpcszParamName, FLOAT64* pValue);

#endif // __NAMEDLST_H_

