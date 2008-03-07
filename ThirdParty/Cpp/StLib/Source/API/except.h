/////////////////////////////////////////////////////////////////////////////////////////////
// except.h
//
// exceptions throwing and handling macros
/////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __EXCEPT_H_
#define __EXCEPT_H_

#include "imexcept.h"

// system
#include <stdio.h>

//
// error in file format
//

void ThrowFormatException();
void ThrowVersionException();
void ThrowFileExceptionRT();
void ThrowFileExceptionOS ( const TCHAR* szFileName = 0 );
void ThrowFileException(int nCode);
void ThrowFileNameException();

//
// other errors
//

void ThrowResourceException();
void ThrowMemoryException();
void ThrowUserException();
void ThrowNotSupportedException();
void ThrowOsException(HRESULT nCode, LPCTSTR lpcszDesc = NULL);

//
// CException class
//

class CException : public CIMExceptionImpl
{
public:
    // constructor/destructor
    NOTW CException(LPCTSTR lpcszDesc, bool bAutoDel = true);
    NOTW ~CException();

    // specific implementation
    NOTW void Delete();
    virtual BOOL GetErrorMessage(LPTSTR lpszBuf, size_t nBufLen);

private:
    bool m_bAutoDel;
};

//
// CExceptionOwner class. Just deletes connected exception
//

class CExceptionOwner   
{
public:
    // constructor/destructor
    NOTW CExceptionOwner(CException* pEx) { ASSERT_ADDRESS(pEx, CException); m_pEx = pEx; }
    NOTW ~CExceptionOwner() { if ( m_pEx != 0 ) m_pEx->Delete(); m_pEx = 0; }

    // disconnect
    NOTW void Disconnect() { ASSERT(m_pEx != 0); m_pEx = 0; }

private:
    CException* m_pEx;
};

// handling macros
#define TRY try {
#define END_TRY } catch (CException* e) { CExceptionOwner ex_owner(e); }
#define CATCH(class, e) } catch (class* e) { CExceptionOwner ex_owner(e);
#define END_CATCH }
#define AND_CATCH_ALL(e) } catch (CException* e) { CExceptionOwner ex_owner(e);
#define CATCH_ALL(e) } catch (CException* e) { CExceptionOwner ex_owner(e);
#define END_CATCH_ALL }
#define THROW(e) throw e
#define THROW_LAST() (ex_owner.Disconnect(), throw)

//
// common exception helpers
//

inline void ThrowException() // exception
{
    throw new CException(_T(""), true); // exception
}

inline void ThrowException(LPCTSTR lpcszFormat, ...) // exception
{
    ASSERT_STRING(lpcszFormat);

    va_list args;
    va_start(args, lpcszFormat);

    TCHAR szBuf[4096];
#if _MSC_VER < 1400
    int nBuf = _vsntprintf(szBuf, COUNTOF(szBuf), lpcszFormat, args);
#else
	int nBuf = _vsntprintf_s(szBuf, sizeof(szBuf), COUNTOF(szBuf) - 1, lpcszFormat, args);
#endif

    ASSERT(nBuf < COUNTOF(szBuf)); // output truncated as it was > sizeof(szBuffer)
    va_end(args);

    throw new CException(szBuf, true); // exception
}

#endif // __EXCEPT_H_

