/////////////////////////////////////////////////////////////////////////////////////////
// cmdlnparse.cpp
//
// implementation of a command line parameter parser
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "cmdlnparse.h"
#include "stackmem.h"
#include "strutil.h"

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
// CCmdLineColl class
//

// static consts
/*static*/ const TCHAR CCmdLineColl::ms_szDEF_LINE_PARAM_SEPS[] = _T(" ");

// constructor/destructor
CCmdLineColl::CCmdLineColl()
{
    m_strSeps = ms_szDEF_LINE_PARAM_SEPS; // WARNING: memory exception is ignored. TODO:
    DBG_CODE(m_bInit = false);
}

CCmdLineColl::~CCmdLineColl()
{
}

// parse helpers
void CCmdLineColl::SetParamsSep(LPCTSTR lpcszSeps) // exception
{
    ASSERT_STRING(lpcszSeps);
    m_strSeps = lpcszSeps;
}

// second level initialization
void CCmdLineColl::Create(LPCTSTR lpcszParams) // exception
{
    ASSERT(!m_bInit); // can be called only once
    ASSERT_STRING(lpcszParams);

    CStackMemT<TCHAR, 256> params; // to avoid heap reallocation

    size_t nLen = _tcslen(lpcszParams);
    TCHAR* pCopy = params.Allocate(nLen + 1); // exception, +1 for terminator

    _tcscpy(pCopy, lpcszParams); // safe copy, cannot cause overflow

    // start string parsing
    TCHAR* pToken = _tcstok(pCopy, m_strSeps); // get the first param
    ASSERT_STRING_OR_NULL(pToken); // incorrect param

    if ( pToken == NULL )
        return; // there is not any param

    // do while there is any param
    while ( pToken != 0 )
    {
        CString strToken = pToken; // exception

         // remove leading-trailing whitespaces
        strToken.TrimLeft();
        strToken.TrimRight();

        if ( !strToken.IsEmpty() )
            m_params.Add(strToken); // exception

        pToken = _tcstok(NULL, m_strSeps); // get the next param
        ASSERT_STRING_OR_NULL(pToken); // incorrect param
    }

    DBG_CODE(m_bInit = true);
}

UINT32 CCmdLineColl::GetParamsNum()
{
    ASSERT(m_bInit); // call Create the first
    return static_cast<UINT32>(m_params.GetSize());
}

LPCTSTR CCmdLineColl::GetParam(UINT32 nParam)
{
    ASSERT(m_bInit); // call Create the first
    ASSERT(nParam < GetParamsNum()); // incorrect param index

    return (LPCTSTR)m_params[nParam];
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CCmdLineParser class
//

// static consts
/*static*/ const TCHAR CCmdLineParser::ms_szDEF_PARAM_PREFIX[] = _T("-/");
/*static*/ const TCHAR CCmdLineParser::ms_szDEF_VALUE_PREFIX[] = _T(":");

// constructor/destructor
CCmdLineParser::CCmdLineParser()
{
    m_strParamsPrefix = ms_szDEF_PARAM_PREFIX; // WARNING: memory exception is ignored, TODO:
    m_strValuesPrefix = ms_szDEF_VALUE_PREFIX; // WARNING: memory exception is ignored, TODO:

    DBG_CODE(m_bInit = false);
}

CCmdLineParser::~CCmdLineParser()
{
}

// second level initialization
void CCmdLineParser::Init(LPCTSTR lpcszParams) // exception
{
    ASSERT(!m_bInit); // must be called only once
    ASSERT_STRING(lpcszParams);

    CCmdLineColl coll;

    coll.SetParamsSep(m_strParamsPrefix); // exception
    coll.Create(lpcszParams); // exception

    // WARNING: we rely on fact that the first param in the list is the name of app module.
    // So we don't process the first param and add it in our params collection as is

    UINT32 nParamsNum = coll.GetParamsNum();
    for ( UINT32 nP = 0; nP < nParamsNum; nP++ )
    {
        CString strToken = coll.GetParam(nP); // exception. Get current param from params list

        if ( nP == 0 )
        {
            SUsedParam param;
            _CreateParam(strToken, _T(""), &param); // exception. App module name

            m_params.Add(param); // exception
            continue;
        }

        int nValuePos = strToken.Find(m_strValuesPrefix); // find value separators
        SUsedParam param;

        if ( nValuePos == -1 )
        {
            _CreateParam(strToken, _T(""), &param); // exception. Current token has not value
            // separator, therefore we suppose that entire param token consist from param
            // name only but param value is not defined at all
        }

        else
        {
            CString strName;
            CString strValue;

            // read param name
            if ( nValuePos > 0 )
                strName = strToken.Mid(0, nValuePos); // exception. Get param name

            else
                VRF_NOT_SUPPORTED(false); // exception. The token looks like: ":some_value"

            // read param value
            if ( nValuePos < strToken.GetLength() - 1 )
                strValue = strToken.Mid(nValuePos + 1); // exception. Get param value

            else
                VRF_NOT_SUPPORTED(false); // exception. The token looks like: "some_name:"

            _CreateParam(strName, strValue, &param); // exception
        }

        // add to params collection
        m_params.Add(param); // exception
    }

    DBG_CODE(m_bInit = true);
}

// modifiers
void CCmdLineParser::SetParamPrefix(LPCTSTR lpcszString) // exception
{
    ASSERT_STRING(lpcszString);
    m_strParamsPrefix = lpcszString; // exception
}

void CCmdLineParser::SetValuePrefix(LPCTSTR lpcszString) // exception
{
    ASSERT_STRING(lpcszString);
    m_strValuesPrefix = lpcszString; // exception
}

// implementations
UINT32 CCmdLineParser::GetParamsNum()
{
    ASSERT(m_bInit); // call Init the first
    return (UINT32)m_params.GetSize(); // can be 0
}

LPCTSTR CCmdLineParser::GetParamName(UINT32 nParam)
{
    ASSERT(m_bInit); // call Init the first
    ASSERT(nParam < GetParamsNum()); // there is not param with such index

    return (LPCTSTR)m_params[nParam].strName;
}

bool CCmdLineParser::LookUp(LPCTSTR lpcszParamName, UINT32* pnIndex)
{
    ASSERT(m_bInit); // call Init the first
    ASSERT_STRING(lpcszParamName);
    ASSERT_ADDRESS(pnIndex, UINT32);

    UINT32 nParamsNum = GetParamsNum();
    for ( UINT32 nP = 0; nP < nParamsNum; nP++ )
    {
        LPCTSTR lpcszT = GetParamName(nP); // get current param name

        if ( _tcsicmp(lpcszParamName, lpcszT) == 0 )
        {
            *pnIndex = nP;
            return true; // we've found asked param name
        }
    }

    return false; // there is not param with given name in this collection
}

// param values novigation
LPCTSTR CCmdLineParser::GetParamValue(UINT32 nParam)
{
    ASSERT(m_bInit); // call Init the first
    ASSERT(nParam < GetParamsNum()); // there is not param with such index

    return (LPCTSTR)m_params[nParam].strValue;
}

bool CCmdLineParser::GetParamValue(LPCTSTR lpcszParamName, LPCTSTR* ppValue)
{
    ASSERT(m_bInit); // call Init the first
    ASSERT_STRING(lpcszParamName);

    UINT32 nIndex;
    if ( !LookUp(lpcszParamName, &nIndex) )
        return false; // there is not param with given name in this collection

    *ppValue = GetParamValue(nIndex);
    return true; // we've found asked param
}

// helpers
void CCmdLineParser::_CreateParam(LPCTSTR lpcszName, LPCTSTR lpcszValue,
                                  SUsedParam* pParam) // exception
{
    ASSERT_STRING(lpcszName);
    ASSERT_STRING(lpcszValue);
    ASSERT_ADDRESS(pParam, SUsedParam);

    CString strName = lpcszName; // exception

    strName.TrimLeft(); // remove leading and trailing whitespaces
    strName.TrimRight();
    FixQuotes(strName, QFixQuotes::noQuotes, &pParam->strName); // exception

    CString strValue = lpcszValue; // exception

    strValue.TrimLeft(); // remove leading and trailing whitespaces
    strValue.TrimRight();
    FixQuotes(strValue, QFixQuotes::noQuotes, &pParam->strValue); // exception
}

