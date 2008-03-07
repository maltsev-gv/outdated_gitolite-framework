/////////////////////////////////////////////////////////////////////////////////////////
// cmdlnparse.h
//
// implementation of a command line parameter parser
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CMDLNPARSE_H_
#define __CMDLNPARSE_H_

//
// CCmdLineColl class
//

class CCmdLineColl
{
    // static consts
    static const TCHAR ms_szDEF_LINE_PARAM_SEPS[];

public:
    // constructor/destructor
    NOTW CCmdLineColl();
    NOTW ~CCmdLineColl(); // calls clear command line inside

    // parse helpers
    void SetParamsSep(LPCTSTR lpcszSeps); // exception. If the function is not called then
        // default separators are used. Must be called before creation

    // second level initialization
    void Create(LPCTSTR lpcszParams); // exception. Creates the collection of the parsed
        // params. You can rely on fact that the first param from the command line can be
        // gotten by the first index, the second param by the second index etc.

    // params browsing
    NOTW UINT32 GetParamsNum(); // can return 0 if there is not any param
    NOTW LPCTSTR GetParam(UINT32 nParam);

private:
    CArray<CString, const CString&> m_params; // collection of parsed params
    CString m_strSeps; // empty if params separators are not set explicitly

#ifdef _DEBUG
    bool m_bInit; // false if Create is not called
#endif
};

//
// CCmdLineParser class. Parses app commands line. Params in the command line maybe in the
// following form: "/param /param_name:param_value". Invalid combination of the params are:
// "/some_param_name:" or "/:some_param_value"

class CCmdLineParser
{
    // static consts
    static const TCHAR ms_szDEF_PARAM_PREFIX[]; // by default _T("-/") separatos are used
    static const TCHAR ms_szDEF_VALUE_PREFIX[]; // _T(":") is used

public:
    // constructor/destructor
    NOTW CCmdLineParser();
    NOTW ~CCmdLineParser(); // calls clear command line inside

    // parse helpers. If you don't call the following methods then default symbols are used.
    // Must be called before Init
    void SetParamPrefix(LPCTSTR lpcszString); // exception
    void SetValuePrefix(LPCTSTR lpcszString); // exception
        // param prefix define the string from which all tokens begin. Value prefix define
        // the string separating param names from values

    // second level initialization. TODO: init method contains too many memory reallocation
    // rewrite in the future, use stack buffers instead of CString classes
    void Init(LPCTSTR lpcszParams); // exception. lpcszParams must be app command line where
        // the first param is the name of the app module.Throws an exception if the list of
        // the params contains one of the invalid combinations (see comments above)

    // implementations
    NOTW UINT32 GetParamsNum(); // can be 0 if there is not any param
    NOTW LPCTSTR GetParamName(UINT32 nParam);
    NOTW bool LookUp(LPCTSTR lpcszParamName, UINT32* pnIndex);

    // param values novigation
    NOTW LPCTSTR GetParamValue(UINT32 nParam); // returns empty string if param has not a value
    NOTW bool GetParamValue(LPCTSTR lpcszParamName, LPCTSTR* ppValue); // returns false if the
        // collection doesn't have param with asked named. Fills ppValue with empty string if
        // the param has not a value

private:
    // SUsedParam struct
    struct SUsedParam
    {
        CString strName; // may not be empty
        CString strValue; // can be empty
    };

private:
    // helpers
    void _CreateParam(LPCTSTR lpcszName, LPCTSTR lpcszValue, SUsedParam* pParam); // exception

private:
    CArray<SUsedParam, const SUsedParam&> m_params; // collection of command line params

    CString m_strParamsPrefix; // used prefix for search of param name tokens
    CString m_strValuesPrefix; // used prefix for search of param value tokens

#ifdef _DEBUG
    bool m_bInit; // false if init is not called
#endif
};

#endif // __CMDLNPARSE_H_

