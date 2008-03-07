/////////////////////////////////////////////////////////////////////////////////////////
// srvprms.cpp
//
// service command line params
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "srvprms.h"

// stlib
#include <cmdlnparse.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

using namespace QService;

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CCmdLineParams class
//

// static consts
/*static*/ const TCHAR CCmdLineParams::ms_szDEF_REGISTER_TOKEN[] = _T("RegServer");
/*static*/ const TCHAR CCmdLineParams::ms_szDEF_UNREGISTER_TOKEN[] = _T("UnregServer");

/*static*/ const TCHAR CCmdLineParams::ms_szDEF_USER_TOKEN[] = _T("User");
/*static*/ const TCHAR CCmdLineParams::ms_szDEF_PWD_TOKEN[] = _T("Password");
/*static*/ const TCHAR CCmdLineParams::ms_szDEF_REMOTE_REG_TOKEN[] = _T("AsProxy");

// constructor/destructor
CCmdLineParams::CCmdLineParams() : m_launchType(eUnk)
{
    m_strRegToken = ms_szDEF_REGISTER_TOKEN; // WARNING: exception is ignored, TODO
    m_strUnregToken = ms_szDEF_UNREGISTER_TOKEN; // WARNING: exception is ignored, TODO

    m_strUserToken = ms_szDEF_USER_TOKEN; // WARNING: exception is ignored, TODO
    m_strPwdToken = ms_szDEF_PWD_TOKEN; // WARNING: exception is ignored, TODO
    m_strRemoteRegToken = ms_szDEF_REMOTE_REG_TOKEN; // WARNING: exception is ignored, TODO
}

CCmdLineParams::~CCmdLineParams()
{
}

// implementation
void CCmdLineParams::Process(LPCTSTR lpcszParamsLine) // exception
{
    ASSERT_STRING(lpcszParamsLine);

    CCmdLineParser parser;
    parser.Init(lpcszParamsLine); // exception

    UINT32 nDummy;

    if ( parser.LookUp(m_strRegToken, &nDummy) )
        _Register(parser); // exception

    else if ( parser.LookUp(m_strUnregToken, &nDummy) )
        _Unregister(parser); // exception

    else
        _Execute(parser); // exception. Execute by default
}

// token helpers
void CCmdLineParams::SetRegToken(LPCTSTR lpcszToken) // exception
{
    ASSERT_STRING(lpcszToken);
    m_strRegToken = lpcszToken; // exception
}

void CCmdLineParams::SetUnregToken(LPCTSTR lpcszToken) // exception
{
    ASSERT_STRING(lpcszToken);
    m_strUnregToken = lpcszToken; // exception
}

void CCmdLineParams::SetUserToken(LPCTSTR lpcszToken) // exception
{
    ASSERT_STRING(lpcszToken);
    m_strUserToken = lpcszToken;
}

void CCmdLineParams::SetPwdToken(LPCTSTR lpcszToken) // exception
{
    ASSERT_STRING(lpcszToken);
    m_strPwdToken = lpcszToken;
}

void CCmdLineParams::SetRemoteRegToken(LPCTSTR lpcszToken) // exception
{
    ASSERT_STRING(lpcszToken);
    m_strRemoteRegToken = lpcszToken;
}

// properties
ELaunchType CCmdLineParams::_GetLaunchType() const
{
    return m_launchType;
}

bool CCmdLineParams::_GetUserName(LPCTSTR* ppName) const
{
    ASSERT_ADDRESS(ppName, LPCTSTR);

    if ( m_strUser.IsEmpty() )
        return false; // user has not beed set

    *ppName = (LPCTSTR)m_strUser;
    return true;
}

bool CCmdLineParams::_GetPassword(LPCTSTR* ppPwd) const
{
    ASSERT_ADDRESS(ppPwd, LPCTSTR);

    if ( m_strPwd.IsEmpty() )
        return false; // password has not beed set

    *ppPwd = (LPCTSTR)m_strPwd;
    return true;
}

// helper functions
void CCmdLineParams::_Register(CCmdLineParser& parser) // exception
{
    ASSERT(m_launchType == eUnk); // must be uninited yet

    UINT32 nDummy;
    VRF_NOT_SUPPORTED(!parser.LookUp(m_strUnregToken, &nDummy)); // exception. Server can be
        // registered and unregistered at the same time

    LPCTSTR lpcszRegType; // registration type
    VRF_NOT_SUPPORTED(parser.GetParamValue(m_strRegToken, &lpcszRegType)); // exception

    // we've just read the type of the server registration, it can take the following values:
    // if regtype is empty then server is registered as usual. If regtype is equal to remote
    // token then server is registered remotely

    if ( _tcsicmp(lpcszRegType, m_strRemoteRegToken) == 0 )
    {
        m_launchType = eRemoteReg; // remote registration. In case of remote registration we
            // dont need neither user name nor password
    }

    else if ( _tcslen(lpcszRegType) == 0 ) // the condition of usual registration
    {
        // server is registered as usual. Get user name from command line
        LPCTSTR lpcszUser;
        if ( parser.GetParamValue(m_strUserToken, &lpcszUser) )
        {
            ASSERT(_tcslen(lpcszUser) > 0); // parser has to return false if param is empty
            m_strUser = lpcszUser; // exception
        }

        // get password from command line
        LPCTSTR lpcszPwd;
        if ( parser.GetParamValue(m_strPwdToken, &lpcszPwd) )
        {
            ASSERT(_tcslen(lpcszPwd) > 0); // parser has to return false if param is empty
            m_strPwd = lpcszPwd; // exception
        }

        // WARNING: user or password can be empty so the client is responsible for processing
        // of such cases
        m_launchType = eReg; // usual registration
    }

    else
        m_launchType = eUnk; // unknown registration

    // call handlers of the derived class
    VRF_MEMORY(_OnCommonInit()); // exception
    VRF_MEMORY(_OnRegister()); // exception
    VRF_MEMORY(_OnCommonTerm()); // exception
}

void CCmdLineParams::_Unregister(CCmdLineParser& parser) // exception
{
    ASSERT(m_launchType == eUnk); // must be uninited yet

    UINT32 nDummy;
    VRF_NOT_SUPPORTED(!parser.LookUp(m_strRegToken, &nDummy)); // exception. Server can be 
        // registered and unregistered at the same time

    m_launchType = eUnreg;

    // call handlers of the derived class
    VRF_MEMORY(_OnCommonInit()); // exception
    VRF_MEMORY(_OnUnRegister()); // exception
    VRF_MEMORY(_OnCommonTerm()); // exception
}

void CCmdLineParams::_Execute(CCmdLineParser& parser) // exception
{
    ASSERT(m_launchType == eUnk); // must be uninited yet

    // server cann't be registered or unregistered during execution
    UINT32 nDummy;
    VRF_NOT_SUPPORTED(!parser.LookUp(m_strRegToken, &nDummy)); // exception
    VRF_NOT_SUPPORTED(!parser.LookUp(m_strUnregToken, &nDummy)); // exception

    m_launchType = eExec;

    // call handlers of the derived class
    VRF_MEMORY(_OnCommonInit()); // exception
    VRF_MEMORY(_OnExecute()); // exception
    VRF_MEMORY(_OnCommonTerm()); // exception
}

