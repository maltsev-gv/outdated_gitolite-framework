/////////////////////////////////////////////////////////////////////////////////////////
// verinfo.h
//
// version info class definition
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __VERINFO_H_
#define __VERINFO_H_

//
// CVerInfo class
//

class CVerInfo
{
public:
	
    // constructor
    NOTW CVerInfo();

    // second level initialization
    void Init(HMODULE hTargetModule); // exception
    
    // accessors
    NOTW UINT32 GetFileVersionMS() const {ASSERT(m_bIsInit);return m_vsFixedFileInfo.dwFileVersionMS;}
    NOTW UINT32 GetFileVersionLS() const {ASSERT(m_bIsInit);return m_vsFixedFileInfo.dwFileVersionLS;} 
    NOTW UINT32 GetProductVersionMS() const {ASSERT(m_bIsInit);return m_vsFixedFileInfo.dwProductVersionMS;}
    NOTW UINT32 GetProductVersionLS() const {ASSERT(m_bIsInit);return m_vsFixedFileInfo.dwProductVersionLS;}
    NOTW UINT32 GetFileFlagsMask() const {ASSERT(m_bIsInit);return m_vsFixedFileInfo.dwFileFlagsMask;}
    NOTW UINT32 GetFileFlags() const {ASSERT(m_bIsInit);return m_vsFixedFileInfo.dwFileFlags;}
    NOTW UINT32 GetFileOS() const {ASSERT(m_bIsInit);return m_vsFixedFileInfo.dwFileOS;}
    NOTW UINT32 GetFileType() const {ASSERT(m_bIsInit);return m_vsFixedFileInfo.dwFileType;}
    NOTW UINT32 GetFileSubtype() const {ASSERT(m_bIsInit);return m_vsFixedFileInfo.dwFileSubtype;}
    NOTW CTime GetFileDate() const;


protected:

    NOTW UINT32 _GetSignature()  const {return m_vsFixedFileInfo.dwSignature;}
    NOTW UINT32 _GetStructVersion()  const {return m_vsFixedFileInfo.dwStrucVersion;}

private:    
	
    VS_FIXEDFILEINFO    m_vsFixedFileInfo;
#ifdef _DEBUG
    bool m_bIsInit;
#endif
};



#endif // __VERINFO_H_