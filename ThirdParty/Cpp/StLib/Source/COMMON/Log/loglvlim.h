/////////////////////////////////////////////////////////////////////////////////////////
// loglvlim.h
//
// log level interface implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __LOGLVLIM_H_
#define __LOGLVLIM_H_

#include "loglvli.h"

//
// CRegLogLevelIm class
//

class CRegLogLevelIm : public CLogLevelI
{
public:
    // constructor
    NOTW CRegLogLevelIm(
        LPCTSTR lpcszRegDirPathName, 
        LPCTSTR lpcszKeyName,
        HKEY hKey = HKEY_CURRENT_USER,
        ELogLevel enDefault = LOG_LEVEL__RELEASE
        );

    // CLogLevelI interface
    virtual NOTW ELogLevel GetLogLevel() const;

private:
    ELogLevel m_enLogLevel;
};


//
// CRegLogLevelIm class
//

class CIniFileLogLevelIm : public CLogLevelI
{
public:
    // constructor
    NOTW CIniFileLogLevelIm(
        LPCTSTR szIniFileName, 
        LPCTSTR szSectionName,
        LPCTSTR szLogLevelKeyName,
        ELogLevel enDefault = LOG_LEVEL__RELEASE
        );

    // CLogLevelI interface
    virtual NOTW ELogLevel GetLogLevel() const;

private:
    ELogLevel m_enLogLevel;
};

#endif // __LOGLVLIM_H_
