/////////////////////////////////////////////////////////////////////////////////////////////
// OsVerInfo.h
//
// class for getting OS version information
/////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __OSVERINFO_H_
#define __OSVERINFO_H_


enum EOsType
{
    enOsWin32s, 
    enOsWinCE, 
    enOsWin95, 
    enOsWin98, 
    enOsWinMe, 
    enOsNT4, 
    enOsW2K,
    enOsXP,
    enOsDotNetServer,
    enOsUnknown
};

enum EOsProductType
{
    enNtWorkstation,
    enNtDomainController,
    enNtServer,
    enUnknownOsProductType
};

class COsVerInfo
{
public:

    // constructor/destructor
    NOTW COsVerInfo();
    NOTW ~COsVerInfo();

    // Second level initialization
    void Init(); // exception

    // accessor
    NOTW EOsType GetType();
    void GetDescription(CString* pstrDescription); // exception

    // versions info retrieval
    NOTW UINT32 GetMajorVersion() const { return m_osVerInfo.dwMajorVersion; }
    NOTW UINT32 GetMinorVersion() const { return m_osVerInfo.dwMinorVersion; }
    NOTW UINT32 GetBuildNumber() const { return m_osVerInfo.dwBuildNumber; }

    // service pack retrieval
    NOTW WORD GetServicePackMajorVersion() const { return m_osVerInfo.wServicePackMajor; }
    NOTW WORD GetServicePackMinorVersion() const { return m_osVerInfo.wServicePackMinor; }

protected:
    // helpers
    UINT32 _GetPlatformID() const {return m_osVerInfo.dwPlatformId;}
    EOsProductType _GetProductType() const;

    // WARNING: the following function depends on SDK version
#if (_MSC_VER < 1300) && (WINVER < 0x0501)
    WORD _GetSuiteMask() const { return m_osVerInfo.wReserved[0]; }
#else
    WORD _GetSuiteMask() const { return m_osVerInfo.wSuiteMask; } // for SDK 2003 and later
#endif

private:
    // new types definition
    typedef void (COsVerInfo::*TPGetOsInfo)(CString* pstrOsName, CString* pstrOsProductInfo);

    // specific OS helpers
    void _GetWin95Info(CString* pstrOsName, CString* pstrOsProductInfo); // exception
    void _GetWin98Info(CString* pstrOsName, CString* pstrOsProductInfo); // exception
    void _GetWinMeInfo(CString* pstrOsName, CString* pstrOsProductInfo); // exception
    void _GetNT4Info(CString* pstrOsName, CString* pstrOsProductInfo); // exception
    void _GetW2KInfo(CString* pstrOsName, CString* pstrOsProductInfo); // exception
    void _GetXPInfo(CString* pstrOsName, CString* pstrOsProductInfo); // exception
    void _GetDotNetSInfo(CString* pstrOsName, CString* pstrOsProductInfo); // exception
    void _GetWin32SInfo(CString* pstrOsName, CString* pstrOsProductInfo); // exception
    void _GetWinCEInfo(CString* pstrOsName, CString* pstrOsProductInfo); // exception
    void _GetDefaultInfo(CString* pstrOsName, CString* pstrOsProductInfo); // exception

private:
    OSVERSIONINFOEX m_osVerInfo;
    bool            m_bIsExtendefOsVersionInfo;
};


#endif //__OSVERINFO_H_


