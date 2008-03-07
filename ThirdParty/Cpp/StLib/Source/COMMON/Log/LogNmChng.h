/////////////////////////////////////////////////////////////////////////////////////////
// LogNmChng.h
// 
// Declaration of the CFileNameChangerL class to rename log file name after midnight
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef LOGNMCHNG_H__
#define LOGNMCHNG_H__

#include "threads\runnablei.h"

// forward declaration 
class CFileLogCntx;
class CFileLog;
class CLogNameBuilderI;
class CKeyDecoderI;


//
// CFileNameChangerL class
// 
class CLogNameChanger: public CRunnableI
{
public:
    
    // constuctor/destructor
    NOTW CLogNameChanger( CFileLog& rLog, DWORD dwIntervalInMS, CLogNameBuilderI* pBuilderI);
    NOTW ~CLogNameChanger()
    {
    }

    // accessors

    // return time in sec of interval for calling Execute method...
    NOTW DWORD GetCallingIntervalInSec() const 
    {
        return (m_dwIntervalInMS > 1000)? m_dwIntervalInMS/1000 : 1; // 1 sec by default
    }
        
protected:
    
    // CRunnableI interface implementation
    virtual NOTW bool Run(); // returns false in case of any error
    
private:

    void _ChangeLog( LPCTSTR szNewLogFileName); //exception
    
private:

    CFileLog            *m_pFileLog;
    DWORD               m_dwIntervalInMS;
    INT32               m_TodayDay;
    CLogNameBuilderI*   m_pBuilderI;
};




//
// CLogNameBuilderI interface
//

class CLogNameBuilderI
{
public:
    // virtual destructor
    ~CLogNameBuilderI();
    
    // build method
    virtual void BuildLogName(CString* pstrLogName) = 0; // exception

};

inline CLogNameBuilderI::~CLogNameBuilderI()
{
}


//
// CLogNameBuilderW class
// 

class CLogNameBuilderW: public CLogNameBuilderI
{
public:
    
    // constructor/destructor
    // if szRootLogDirPath equals NULL then root log dir equals the .exe module path
    NOTW CLogNameBuilderW(LPCTSTR  szSuffix, LPCTSTR szRootLogDirPath = NULL);
    NOTW CLogNameBuilderW(const CKeyDecoderI* pCoderI, LPCTSTR szKeyName, LPCTSTR  szSuffix);
    NOTW ~CLogNameBuilderW();
    
    // build method
    virtual void BuildLogName(CString* pstrLogName) = 0; // exception
    
    // operation
    NOTW CString GetLogName();
    
protected:
    
    // protected accessor
    NOTW LPCTSTR _GetSuffix() const;
    NOTW bool _SetRootLogDir(LPCTSTR szRootLogDir);
    bool _SetRootLogDir( const CKeyDecoderI* pCoderI, LPCTSTR szKeyName);

    
    // protected initialization helpers
    void _InitSuffix(LPCTSTR szSuffix);
    void _InitRootLogDir(LPCTSTR szRootLogDirPath);
    
protected:
    
    TCHAR       m_szSuffix[MAX_PATH + 1];
    TCHAR       m_szRootLogDirPath[MAX_PATH + 1]; // with ended '\\' !!!
};

//
// CKftLogNameBuilderIm class
// 

// WARNING: This class stores POINTER on suffix string
// keep your ese opened!!! Time of life szSuffix parametr must be equal or 
// greter then m_szSuffix's life time!!! It is implemented in this manner because
// object must not have init function (global using of this object in most cases)

class CKftLogNameBuilderIm: public CLogNameBuilderW
{
public:

    // constructor/destructor
    // Constructor uses "KftLogDir" registry string value to get Kft root log folder path, 
    // if this entry is not exist uses default path C:\kftstory
    
    NOTW CKftLogNameBuilderIm(
        HKEY hKey, // for example HKEY_CURRENT_USER,
        LPCTSTR lpcszRegKeyName, // path in the registry...
        LPCTSTR  szSuffix);
    NOTW ~CKftLogNameBuilderIm();

    // build method
    // CLogNameBuilderI interface implementation
    virtual void BuildLogName(CString* pstrLogName); // exception

private:
    // private helper
    void _GetLogName(CString* pstrLogName); // exception
};

//
//
//

// WARNING: This class stores POINTER on suffix string
// keep your ese opened!!! Time of life szSuffix parametr must be equal or 
// greter then m_szSuffix's life time!!! It is implemented in this manner because
// object must not have init function (global using of this object in most cases)

// stores all logs in the one folder named "Log"
class CSimpleLogNameBuilderIm: public CLogNameBuilderW
{
public:

    // constructor/destructor
    NOTW CSimpleLogNameBuilderIm(LPCTSTR  szSuffix);
    NOTW ~CSimpleLogNameBuilderIm();

    // build method
    // CLogNameBuilderI interface implementation
    virtual void BuildLogName(CString* pstrLogName); // exception

private:
    // private helper
    void _GetLogName(CString* pstrLogName); // exception

};

__inline CString CLogNameBuilderW::GetLogName()
{
    CString strLogName;
    TRY
    {
        BuildLogName(&strLogName); // exception
    }
    CATCH_ALL(e)
    {
        return CString();
    }
    END_CATCH_ALL
    
    return strLogName;
}



#endif // LOGNMCHNG_H__
