/////////////////////////////////////////////////////////////////////////////////////////
// namedlst.cpp
//
// named list implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "namedlst.h"
#include "autoptr.h"
#include "safearray.h"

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
// CNamedList class
//

// constructor/destructor
CNamedList::CNamedList()
{
    DBG_CODE(m_bInited = false);
}

CNamedList::~CNamedList()
{
}

// second level initialization
void CNamedList::Init(const CComVariant& varList) // exception
{
    ASSERT(!m_bInited); // could be called only once

    // extract the array properties
    CSafeArray array;
    array = varList;
    VRF_NOT_SUPPORTED(array.GetDim() == 2); // exception

    long nLowBound; // index of low array bound
    array.GetLBound(1, &nLowBound); // exception

    long nUpperBound; // index of upper array bound
    array.GetUBound(1, &nUpperBound); // exception

    for(long nI = nLowBound; nI <= nUpperBound; nI++ )
    {
        // we compare nI with nUpperBound on less or equal because we operate with array 
        // indexes, but not with array size (in this case we will compare on less only)

        CComVariant varName;
        long nNameIndex[2] = {nI, 0};

        array.GetElement(nNameIndex, &varName); // exception
        VRF_NOT_SUPPORTED(varName.vt == VT_BSTR); // exception

        CComVariant varValue;
        long nValueIndex[2] = {nI, 1};

        array.GetElement(nValueIndex, &varValue); // exception

        SUsedParam param;
        param.m_strName = CComBSTR(varName.bstrVal); // exception
        param.m_varValue = varValue;

        m_params.Add(param); // exception
    }

    DBG_CODE(m_bInited = true);
}

// implementation
UINT32 CNamedList::GetParamsNum() const
{
    ASSERT(m_bInited); // call init first
    return static_cast<UINT32>(m_params.GetSize());
}

LPCTSTR CNamedList::GetParamName(UINT32 nPos) const
{
    ASSERT(m_bInited); // call init first
    ASSERT(nPos < GetParamsNum());
    return m_params[nPos].m_strName;
}

CComVariant CNamedList::GetParamValue(UINT32 nPos) const
{
    ASSERT(m_bInited); // call init first
    ASSERT(nPos < GetParamsNum());
    return m_params[nPos].m_varValue;
}

bool CNamedList::FindParam(LPCTSTR lpcszName, CComVariant* pValue) const
{
    ASSERT(m_bInited); // call init first
    ASSERT_STRING(lpcszName);
    ASSERT_ADDRESS(pValue, CComVariant);

    UINT32 nParamsNum = GetParamsNum();
    for(UINT32 nP = 0; nP < nParamsNum; nP++)
    {
        if ( m_params[nP].m_strName.CompareNoCase(lpcszName) == 0 )
        {
            *pValue = m_params[nP].m_varValue;
            return true; // we found such param
        }
    }
    
    return false; // param with given name was not found
}

// helper functions
bool GetParam(const CNamedList& list, LPCTSTR lpcszParamName, CString* pValue)
{
    ASSERT_STRING(lpcszParamName);
    ASSERT_ADDRESS(pValue, CString);

    CComVariant varParam;
    if ( !list.FindParam(lpcszParamName, &varParam) )
        return false;

    if ( varParam.vt != VT_BSTR )
    {
        ASSERT(false); // type of the parameter is different from expected
        return false;
    }

    *pValue = CComBSTR(varParam.bstrVal);
    return true;
}

bool GetParam(const CNamedList& list, LPCTSTR lpcszParamName, UINT32* pValue)
{
    ASSERT_STRING(lpcszParamName);
    ASSERT_ADDRESS(pValue, UINT32);

    CComVariant varParam;
    if ( !list.FindParam(lpcszParamName, &varParam) )
        return false;

    if ( varParam.vt != VT_UI4 )
    {
        // VB don't know UI4 therefore in VB we
        // replace UI4 type on I4
        //ASSERT(false); // type of the parameter is different from expected
        return false;
    }

    *pValue = (UINT32)varParam.lVal;
    return true;
}

bool GetParam(const CNamedList& list, LPCTSTR lpcszParamName, INT32* pValue)
{
    ASSERT_STRING(lpcszParamName);
    ASSERT_ADDRESS(pValue, INT32);

    CComVariant varParam;
    if ( !list.FindParam(lpcszParamName, &varParam) )
        return false;

    if ( varParam.vt != VT_I4 )
    {
        ASSERT(false); // type of the parameter is different from expected
        return false;
    }

    *pValue = (INT32)varParam.lVal;
    return true;
}

bool GetParam(const CNamedList& list, LPCTSTR lpcszParamName, INT16* pValue)
{
    ASSERT_STRING(lpcszParamName);
    ASSERT_ADDRESS(pValue, INT16);

    CComVariant varParam;
    if ( !list.FindParam(lpcszParamName, &varParam) )
        return false;

    if ( varParam.vt != VT_I2 )
    {
        ASSERT(false); // type of the parameter is different from expected
        return false;
    }

    *pValue = (INT16)varParam.iVal;
    return true;
}

bool GetParam(const CNamedList& list, LPCTSTR lpcszParamName, UINT16* pValue)
{
    ASSERT_STRING(lpcszParamName);
    ASSERT_ADDRESS(pValue, UINT16);

    CComVariant varParam;
    if ( !list.FindParam(lpcszParamName, &varParam) )
        return false;

    if ( varParam.vt != VT_UI2 )
    {
        // VB don't know UI2 therefore in VB we
        // replace UI2 type on I2
        //ASSERT(false); // type of the parameter is different from expected
        return false;
    }

    *pValue = (UINT16)varParam.iVal;
    return true;
}

bool GetParam(const CNamedList& list, LPCTSTR lpcszParamName, FLOAT64* pValue)
{
    ASSERT_STRING(lpcszParamName);
    ASSERT_ADDRESS(pValue, FLOAT64);

    CComVariant varParam;
    if ( !list.FindParam(lpcszParamName, &varParam) )
        return false;

    if ( varParam.vt != VT_R8 )
    {
        ASSERT(false); // type of the parameter is different from expected
        return false;
    }

    *pValue = (FLOAT64)varParam.dblVal;
    return true;
}
