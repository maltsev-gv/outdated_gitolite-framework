/////////////////////////////////////////////////////////////////////////////////////////
// RandValue.cpp
//
// CRandValue class implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "StdAfx.h"
#include "RandValue.h"
#include "SD.h"
#include "SID.h"

#include <wincrypt.h>

// stlib
#include <log/logger.h>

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
// CRandomValue class
//

// constructor/destructor
CRandomValue::CRandomValue()
    : m_hCryptCntx(NULL)
{
}
CRandomValue::~CRandomValue()
{
    Close();
}

//second level initialization
void CRandomValue::Open(LPCTSTR szContainerName, DWORD dwFlags) // exception
{
    ASSERT_STRING_OR_NULL(szContainerName);

    // Attempt to acquire a context and a key
    // container. The context will use the default CSP
    // for the RSA_FULL provider type. DwFlags is set to 0
    // to attempt to open an existing key container.

    BOOL bRet = ::CryptAcquireContext(
            &m_hCryptCntx,               // Handle to the CSP
            szContainerName,              // Container name 
            NULL,                      // Use the default provider
            PROV_RSA_FULL,             // Provider type
            dwFlags       // Flag values
            );
    
    if (!bRet)
    { 
        if (NTE_BAD_KEYSET == ::GetLastError())
        {
            // An error occurred in acquiring the context. This could mean
            // that the key container requested does not exist. In this case,
            // the function can be called again to attempt to create a new key 
            // container. 
            
            bRet = ::CryptAcquireContext(
                    &m_hCryptCntx, 
                    szContainerName, 
                    NULL, 
                    PROV_RSA_FULL, 
                    dwFlags | CRYPT_NEWKEYSET
                    );
            if (!bRet&&(NTE_EXISTS == ::GetLastError()))
            {
                // access denied
                LogTS(
                    LOG_LEVEL__DEBUG, 
                    _T("CRandomValue::Init: Can not work with Crypt context: Access DENIED...\r\n")
                    );
                
                VRF_WIN_ERROR(ERROR_ACCESS_DENIED); // exception    
            }
                
        }
        if (!bRet)
        {
            DWORD dwErr = ::GetLastError();
            LogPrintTS(
                LOG_LEVEL__DEBUG, 
                _T("CRandomValue::Init: Cant initialize Crypt context, LastError:0x%08x...\r\n"),
                dwErr
                );
            VRF_WIN_ERROR(dwErr); // exception
        }
    }
}

void CRandomValue::Close()
{
    if (m_hCryptCntx)
    {
        ::CryptReleaseContext( m_hCryptCntx, 0);
        m_hCryptCntx = NULL;
    }
}


// operation
bool CRandomValue::Get( void *pvBuff, DWORD dwsBuff)
{
    ASSERT_ARRAY_ADDRESS(pvBuff, BYTE, dwsBuff);
    ASSERT(m_hCryptCntx); // must be initialized

    if (!m_hCryptCntx)
        return false;
    
    return ::CryptGenRandom( 
        m_hCryptCntx, 
        dwsBuff, 
        reinterpret_cast<BYTE*>(pvBuff)
        ) != FALSE;
}



// static helpers

// Work properly only under Admin account rights. TODO: Write set and reset privileges
// to take owenship for another user (for no admin account)
void CRandomValue::Create(
    LPCTSTR szContainerName, 
    DWORD dwFlags, 
    LPCTSTR szUserAccount, 
    CRandomValue* pRandomValue) // exception
{
    ASSERT_STRING_OR_NULL(szContainerName);
    ASSERT_STRING_OR_NULL(szUserAccount);

    // try to open container if it is exist...
    TRY
    {
        pRandomValue->Open(
            szContainerName, 
            dwFlags
            ); // exception

        CRandomValue::Delete(
            szContainerName,
            dwFlags
            ); // exception
    }
    END_TRY
    // close in all cases...
    pRandomValue->Close(); 
    
    BOOL bRet = ::CryptAcquireContext(
        &pRandomValue->m_hCryptCntx, 
        szContainerName, 
        NULL, 
        PROV_RSA_FULL, 
        dwFlags | CRYPT_NEWKEYSET
        );
    if (!bRet)
    {
        LogPrintTS(
            LOG_LEVEL__DEBUG, 
            _T("CRandomValue::Create: Can't create Crypt context, LastError: %x...\r\n"),
            ::GetLastError()
            );
        // Error...
        VRF_WIN_ERROR(::GetLastError()); // exception
    }
    CSecurityDesc SD;
	
    HRESULT hr = SD.InitializeFromProcessToken();
    VRF_OS_ERROR(hr); // exception
    
    CSID SID;
    CSID::GetAdminsGroupWellKnownSID(&SID); // exception
    hr = SD.Allow( (PSID)SID, GENERIC_ALL);
    VRF_OS_ERROR(hr); // exception
    
    if (szUserAccount)
    {
        CSID::GetPrincipalSID( &SID, szUserAccount); // exception
        hr = SD.Allow( (PSID)SID, GENERIC_ALL);
        VRF_OS_ERROR(hr); // exception
    }
    
    CSID::GetSystemWellKnownSID( &SID); // exception
    hr = SD.Allow( (PSID)SID, GENERIC_ALL);
    VRF_OS_ERROR(hr); // exception
    
    // setup container SID...
    bRet = ::CryptSetProvParam(
        pRandomValue->m_hCryptCntx,
        PP_KEYSET_SEC_DESCR,
        reinterpret_cast<BYTE *>((PSECURITY_DESCRIPTOR)SD),
        DACL_SECURITY_INFORMATION
        );
    if (!bRet)
    {
        LogPrintTS(
            LOG_LEVEL__DEBUG, 
            _T("CRandomValue::Init: Can't set SD of Crypt context, LastError: %x...\r\n"),
            ::GetLastError()
            );
        // Error...
        VRF_WIN_ERROR(::GetLastError()); // exception
    }
}

void CRandomValue::Delete(
    LPCTSTR szContainerName, 
    DWORD dwFlags) // exception
{
    HCRYPTPROV hCryptCntx = NULL;
    // NOTE: the value returned in m_hCryptCntx is undefined, and thus, 
    // the CryptReleaseContext function need not be called afterwards.
    BOOL bRet = ::CryptAcquireContext(
        &hCryptCntx, 
        szContainerName, 
        NULL, 
        PROV_RSA_FULL, 
        dwFlags | CRYPT_DELETEKEYSET
        );
    
    if (!bRet)
    {
        LogPrintTS(
            LOG_LEVEL__DEBUG, 
            _T("CRandomValue::Init: Can't delete SD of Crypt context, LastError: %d...\r\n"),
            ::GetLastError()
            );
        
        // Error ...
        VRF_WIN_ERROR(::GetLastError()); // exception
    }
}