/////////////////////////////////////////////////////////////////////////////////////////
// srvprms.h
//
// service command line params
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __SRVPRMS_H_
#define __SRVPRMS_H_

// forward declaration
class CCmdLineParser;

namespace QService
{

//
// ELaunchType enum
//

enum ELaunchType
{
    eUnk = 0,
    eExec = 1, // server is running for execution
    eReg = 2, // server is running for registration
    eRemoteReg = 3, // server is running for remote registration
    eUnreg = 4, // server is running for unregistration
};

//
// CCmdLineParams class. Parses command line params for a server. Case of the params is not
// sensitive

class CCmdLineParams
{
    // default command line tokens
    static const TCHAR ms_szDEF_REGISTER_TOKEN[]; // default registration token "RegServer"
    static const TCHAR ms_szDEF_UNREGISTER_TOKEN[]; // default unregistration token "UnregServer"

    static const TCHAR ms_szDEF_USER_TOKEN[]; // default user token "User"
    static const TCHAR ms_szDEF_PWD_TOKEN[]; // default password token "Password"
    static const TCHAR ms_szDEF_REMOTE_REG_TOKEN[]; // default password token "AsProxy"

public:
    // constructor/destructor
    NOTW CCmdLineParams();
    NOTW ~CCmdLineParams();

    // implementation
    void Process(LPCTSTR lpcszParamsLine); // exception

    // token helpers. If some functions are not called then default tokens are used. The
    // functions must be called before Process()
    void SetRegToken(LPCTSTR lpcszToken); // exception
    void SetUnregToken(LPCTSTR lpcszToken); // exception
    void SetUserToken(LPCTSTR lpcszToken); // exception
    void SetPwdToken(LPCTSTR lpcszToken); // exception
    void SetRemoteRegToken(LPCTSTR lpcszToken); // exception

protected:
    // hooks for derived classes
    virtual NOTW bool _OnCommonInit() = 0; // on common initialization
    virtual NOTW bool _OnCommonTerm() = 0; // on common termination

    // the following hooks are called on specific actions
    virtual NOTW bool _OnRegister() = 0;
    virtual NOTW bool _OnUnRegister() = 0;
    virtual NOTW bool _OnExecute() = 0;

    // properties
    NOTW ELaunchType _GetLaunchType() const; // returns eUnk in case of unknown launch type

    NOTW bool _GetUserName(LPCTSTR* ppName) const;
    NOTW bool _GetPassword(LPCTSTR* ppPwd) const;

private:
    // helper functions
    void _Register(CCmdLineParser& parser); // exception
    void _Unregister(CCmdLineParser& parser); // exception
    void _Execute(CCmdLineParser& parser); // exception

private:
    ELaunchType m_launchType;

    CString m_strUser; // contains valid value only during server registration, empty otherwise
    CString m_strPwd; // the same as m_strUser

    // command line tokens
    CString m_strRegToken;
    CString m_strUnregToken;
    CString m_strUserToken;
    CString m_strPwdToken;
    CString m_strRemoteRegToken;
};

} // QService namespace

#endif // __SRVPRMS_H_
