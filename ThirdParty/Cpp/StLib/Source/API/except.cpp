/////////////////////////////////////////////////////////////////////////////////////////
// except.cpp
//
// Exceptions throwing and handling macros
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "except.h"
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
// CMemoryException class
//

class CMemoryException : public CException
{
public:
    // constructor/destructor
    NOTW CMemoryException(LPCTSTR lpcszDesc, bool bAutoDel = true);
    NOTW ~CMemoryException();
};

// constructor/destructor
CMemoryException::CMemoryException(LPCTSTR lpcszDesc, bool bAutoDel/* = true*/) : 
    CException(lpcszDesc, bAutoDel)
{
    SetErrorCode(IME_MEMORY);
}

CMemoryException::~CMemoryException()
{
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CUserException class
//

class CUserException : public CException
{
public:
    // constructor/destructor
    NOTW CUserException(LPCTSTR lpcszDesc, bool bAutoDel = true);
    NOTW ~CUserException();
};

// constructor/destructor
CUserException::CUserException(LPCTSTR lpcszDesc, bool bAutoDel/* = true*/) : 
    CException(lpcszDesc, bAutoDel)
{
    SetErrorCode(IME_USER);
}

CUserException::~CUserException()
{
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CResourceException class
//

class CResourceException : public CException
{
public:
    // constructor/destructor
    NOTW CResourceException(LPCTSTR lpcszDesc, bool bAutoDel = true);
    NOTW ~CResourceException();
};

// constructor/destructor
CResourceException::CResourceException(LPCTSTR lpcszDesc, bool bAutoDel/* = true*/) : 
    CException(lpcszDesc, bAutoDel)
{
    SetErrorCode(IME_RESOURCE);
}

CResourceException::~CResourceException()
{
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CNotSupportedException class
//

class CNotSupportedException : public CException
{
public:
    // constructor/destructor
    NOTW CNotSupportedException(LPCTSTR lpcszDesc, bool bAutoDel = true);
    NOTW ~CNotSupportedException();
};

// constructor/destructor
CNotSupportedException::CNotSupportedException(LPCTSTR lpcszDesc, bool bAutoDel/* = true*/) : 
    CException(lpcszDesc, bAutoDel)
{
    SetErrorCode(IME_NOT_SUPPORTED);
}

CNotSupportedException::~CNotSupportedException()
{
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CFileException class
//

class CFileException : public CException
{
public:
    // constructor/destructor
    NOTW CFileException(HRESULT nCode, LPCTSTR lpcszDesc, bool bAutoDel = true);
    NOTW ~CFileException();
};

// constructor/destructor
CFileException::CFileException(HRESULT nCode, LPCTSTR lpcszDesc, bool bAutoDel/* = true*/) : 
    CException(lpcszDesc, bAutoDel)
{
    SetErrorCode((INT32)nCode);
}

CFileException::~CFileException()
{
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// standard exceptions
//

static CFileException s_exFileFormat(ERROR_FILE_CORRUPT, _T("Unexpected file format."), false);
static CFileException s_exFileVersion(ERROR_FILE_CORRUPT, _T("Incorrect file version."), false);
static CFileException s_exFileName(ERROR_INVALID_NAME, _T("Incorrect file name."), false);

static CResourceException s_exResource(_T("A required resource was unavailable."), false);
static CMemoryException s_exMemory(_T("Out of memory."), false);
static CUserException s_exUser(_T("An unknown error has occurred."), false);
static CNotSupportedException s_exNotSupported(_T("An unsupported operation was attempted."), false);

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// exception functions
//

// error in file format
void ThrowFormatException()
{
    THROW(&s_exFileFormat); // exception
}

void ThrowVersionException()
{
    THROW(&s_exFileVersion); // exception
}

void ThrowFileExceptionRT()
{
    CException* pEx = new CException(_T("File exception"), true); // exception
    pEx->SetErrorCode((INT32)errno);
    THROW(pEx); // exception
}

void ThrowFileExceptionOS ( const TCHAR* szFileName )
{
    TCHAR szDesc [MAX_PATH] = _T("File error");

    if ( szFileName )
    {   // add file name to description
        size_t iDescLen = _tcslen ( szDesc );
        szDesc[iDescLen++] = _T(' ');
        TcsnCpy1 ( szFileName, szDesc + iDescLen, MAX_PATH - iDescLen, 0 );
    }

    CException* pEx = new CException ( szDesc, true ); // exception
    pEx->SetErrorCode((INT32)::GetLastError());
    THROW(pEx); // exception
}

void ThrowFileException(int nCode)
{
    CException* pEx = new CException(_T("File exception"), true); // exception
    pEx->SetErrorCode(nCode);
    THROW(pEx); // exception
}

void ThrowFileNameException()
{
    THROW(&s_exFileName); // exception
}

// other errors
void ThrowResourceException()
{
    THROW(&s_exResource); // exception
}

void ThrowMemoryException()
{
    THROW(&s_exMemory); // exception
}

void ThrowUserException()
{
    THROW(&s_exUser); // exception
}

void ThrowNotSupportedException()
{
    THROW(&s_exNotSupported); // exception
}

void ThrowOsException(HRESULT nCode, LPCTSTR lpcszDesc /*= NULL*/)
{
    ASSERT_STRING_OR_NULL(lpcszDesc);

    CException* pEx = NULL;

    if ( lpcszDesc == NULL )
        pEx = new CException(_T("Operation system error"), true); // exception

    else
        pEx = new CException(lpcszDesc, true); // exception

    pEx->SetErrorCode((INT32)nCode);
    THROW(pEx); // exception
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CException class
//

// constructor/destructor
CException::CException(LPCTSTR lpcszDesc, bool bAutoDel /*= true*/)
{
    CIMExceptionImpl::SetErrorDbgDesc(lpcszDesc);
    CIMExceptionImpl::SetErrorUserDesc(lpcszDesc); // debug dbg desc is the same to user
    CIMExceptionImpl::SetErrorCode(IME_UNKNOWN);

    m_bAutoDel = bAutoDel;
}

CException::~CException()
{
}

// implementation
void CException::Delete()
{
    if ( m_bAutoDel )
        delete this;
}

BOOL CException::GetErrorMessage(LPTSTR lpszBuf, size_t nBufLen)
{
    ASSERT_ARRAY_ADDRESS(lpszBuf, TCHAR, nBufLen);

    if ( nBufLen == 0 || _tcslen(m_tcDesc) == 0 )
        return false;

    size_t nDummy;
    TcsnCpy1(m_tcDesc, lpszBuf, nBufLen, &nDummy);

    return true;
}
