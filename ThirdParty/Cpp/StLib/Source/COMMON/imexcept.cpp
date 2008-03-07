/////////////////////////////////////////////////////////////////////////////////////////
// imexcept.cpp
//
// Intermodule exception base class
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"

#include "imexcept.h"
#include <assertex.h>
#include <fileutil.h>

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
// Exception helpers
//

void FillIMEx(CIMExceptionI* pEx, LPCTSTR lpcszFile, int nLine, LPCTSTR lpcszDesc, 
              LPCTSTR lpcszUserDesc, INT32 nCode)
{
    ASSERT_ADDRESS_OR_NULL(pEx, CIMExceptionI);
    ASSERT_STRING(lpcszDesc);
    ASSERT_STRING(lpcszUserDesc);

    if ( pEx != NULL )
    {
        CString strDebug;
        TRY
        {
            // TODO: use resource string
            strDebug = lpcszDesc; // exception

            if ( lpcszFile != NULL )
            {
                CString strFileDesc;
                strFileDesc.Format(_T(", see file: %s, line: %d"), lpcszFile, nLine); // exception

                strDebug += strFileDesc;
            }
        }
        END_TRY

        pEx->SetErrorCode(nCode);
        pEx->SetErrorDbgDesc(strDebug);
        pEx->SetErrorUserDesc(lpcszUserDesc);
    }
}

void FillIMEx(CIMExceptionI* pEx, INT32 nCode)
{
    if ( pEx != NULL )
    {
        ASSERT_ADDRESS(pEx, CIMExceptionI);
        pEx->SetErrorCode(nCode);
        pEx->SetErrorDbgDesc(_T(""));
        pEx->SetErrorUserDesc(_T(""));
    }
}

void UnknownIMEx(CIMExceptionI* pEx)
{
    FillIMEx(pEx, IME_UNKNOWN);
}

void NoSupportIMEx(CIMExceptionI* pEx)
{
    FillIMEx(pEx, IME_NOT_SUPPORTED);
}

void NoImplIMEx(CIMExceptionI* pEx)
{
    FillIMEx(pEx, IME_NOT_IMPL);
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// converting functions
// 

bool ConvertIMEx2HRESULT(const CIMExceptionImpl& ex, HRESULT* pRes)
{
    ASSERT_ADDRESS(pRes, HRESULT);

    switch ( ex.m_nCode )
    {
    case IME_UNKNOWN:         *pRes = E_FAIL; return true;
    case IME_MEMORY:          *pRes = E_OUTOFMEMORY; return true;
    case IME_NOT_SUPPORTED:   *pRes = ERROR_CALL_NOT_IMPLEMENTED; return true;
    case IME_NOT_IMPL:        *pRes = E_NOTIMPL; return true;
    case IME_BUSY:            *pRes = ERROR_BUSY; return true;
    case IME_EOF:             *pRes = ERROR_HANDLE_EOF; return true;
    case IME_BAD_PARAMETER:   *pRes = E_INVALIDARG;  return true;
    case IME_RESOURCE:        *pRes = ERROR_NO_SYSTEM_RESOURCES; return true;
    case IME_USER:            *pRes = ERROR_CANCELLED; return true;
    case IME_FILE_NOT_FOUND:  *pRes = ERROR_FILE_NOT_FOUND; return true;
    case IME_DISK_FULL:       *pRes = ERROR_DISK_FULL; return true;

    default: return false;
    }

}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CIMExceptionImpl class
//

// constructor
CIMExceptionImpl::CIMExceptionImpl()
{
    m_tcDesc[0] = 0;
    m_tcUserDesc[0] = 0;
    m_nCode = IME_UNKNOWN; // by default
}

void CIMExceptionImpl::SetErrorDbgDesc(LPCTSTR lpszDesc)
{
    ASSERT_STRING(lpszDesc);

    _tcsncpy(m_tcDesc, lpszDesc, COUNTOF(m_tcDesc) - 1);
    m_tcDesc[COUNTOF(m_tcDesc) - 1] = 0;
}

void CIMExceptionImpl::SetErrorUserDesc(LPCTSTR lpszDesc)
{
    ASSERT_STRING(lpszDesc);

    _tcsncpy(m_tcUserDesc, lpszDesc, COUNTOF(m_tcUserDesc) - 1);
    m_tcUserDesc[COUNTOF(m_tcUserDesc) - 1] = 0;
}

void CIMExceptionImpl::SetErrorCode(INT32 nCode)
{
    m_nCode = nCode;
}

