/////////////////////////////////////////////////////////////////////////////////////////
// imexcept.h
//
// intermodule exception base class
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __IMEXCEPT_H_
#define __IMEXCEPT_H_

//
// CIMExceptionI class
//

// standard error compatible with Windows codes. TODO: we must not rely on Windows errors
const INT32 IME_UNKNOWN =        (INT32)E_FAIL;
const INT32 IME_MEMORY =         (INT32)E_OUTOFMEMORY; // memory allocation problem
const INT32 IME_NOT_SUPPORTED =  (INT32)ERROR_CALL_NOT_IMPLEMENTED; // function call will
    // never succeed
const INT32 IME_NOT_IMPL =       (INT32)E_NOTIMPL; // not implemented yet, probably in the
    // future
const INT32 IME_BUSY =           (INT32)ERROR_BUSY; // function call may succeed but later
const INT32 IME_EOF =            (INT32)ERROR_HANDLE_EOF; // EOF was encountered
const INT32 IME_BAD_PARAMETER =  (INT32)E_INVALIDARG; // incorrect parameter supplied to 
    // a function
const INT32 IME_RESOURCE =       (INT32)ERROR_NO_SYSTEM_RESOURCES; // resource error
const INT32 IME_USER =           (INT32)ERROR_CANCELLED; // user cancelled the action
const INT32 IME_FILE_NOT_FOUND = (INT32)ERROR_FILE_NOT_FOUND; // file not found/bad path
    // error. Use string functions to tell which file was not found
const INT32 IME_DISK_FULL =      (INT32)ERROR_DISK_FULL; // disk is full

class CIMExceptionI
{
public:
    // every function must be called by exception raiser to insure proper initialization. But
    // string functions can be called with "" value to show no-specific value set by exception
    // raiser
    virtual NOTW void SetErrorDbgDesc(LPCTSTR lpszDesc) = 0; // description of error for
        // debug report.
    virtual NOTW void SetErrorUserDesc(LPCTSTR lpszDesc) = 0; // description of error for 
        // showing to user. It may be different from technical error provided by ErrorDesc,
        // it's more an advice how user can fix his problem.
    virtual NOTW void SetErrorCode(INT32 nCode) = 0; // user defined error code. Can be
        // interpreted as OS specific code. IME_UNKNOWN means code is unknown.

    // TODO: think about other debug diagnostics: stack tracing, nested exceptions etc
};

//
// Exception helpers
//

// all following functions may supply null pointer. If pEx is NULL then nothing happens
NOTW void FillIMEx(CIMExceptionI* pEx, LPCTSTR lpcszFile, int nLine, LPCTSTR lpcszDesc,
        LPCTSTR lpcszUserDescr, INT32 nCode); // Use __FILE__ and __LINE__
    // for source file and line definition. 

NOTW void FillIMEx(CIMExceptionI* pEx, INT32 nCode); // Descriptions are set to null

NOTW void UnknownIMEx(CIMExceptionI* pEx); // Sets unknown exception
NOTW void NoSupportIMEx(CIMExceptionI* pEx); // Sets Not Supported exception
NOTW void NoImplIMEx(CIMExceptionI* pEx); // Sets Not Implemented exception

//
// define FILL_IM_EX macro
//

#ifdef _DEBUG
#define FILL_IM_EX(EX, DESC, USER_DESC, CODE) FillIMEx((EX), __FILE__, __LINE__, (DESC),\
    (USER_DESC), (CODE))
#else // _DEBUG
#define FILL_IM_EX(EX, DESC, USER_DESC, CODE) FillIMEx((EX), NULL, 0, (DESC), (USER_DESC),\
    (CODE))
#endif // _DEBUG

//
// converting functions
// 

// forward declaration
class CIMExceptionImpl;

NOTW bool ConvertIMEx2HRESULT(const CIMExceptionImpl& ex, HRESULT* pRes); // returns false
    // if a standard intermodule exception can't be converted to HRESULT (use application
    // specfic function in this case)

//
// CIMExceptionImpl class
//
// Simple implementation of CIMExceptionI interface.
//

const UINT32 IMEXCEPT_MAX_LEN = 256;

class CIMExceptionImpl : public CIMExceptionI
{
public:
    TCHAR m_tcDesc[IMEXCEPT_MAX_LEN + 1]; // debug information
    TCHAR m_tcUserDesc[IMEXCEPT_MAX_LEN + 1]; // the message needs showing to user
    INT32 m_nCode; // user specific code

public:
    // constructor
    NOTW CIMExceptionImpl();

    // CIMExceptionI interface
    virtual NOTW void SetErrorDbgDesc(LPCTSTR lpszDesc);
    virtual NOTW void SetErrorUserDesc(LPCTSTR lpszDesc);
    virtual NOTW void SetErrorCode(INT32 nCode);
};

#endif //__IMEXCEPT_H_

