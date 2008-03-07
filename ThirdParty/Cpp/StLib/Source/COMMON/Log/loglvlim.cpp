/////////////////////////////////////////////////////////////////////////////////////////
// loglvlim.cpp
//
// log level interface implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "loglvlim.h"
#include "keydecodim.h"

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
// CRegLogLevelIm class
//

// constructor
CRegLogLevelIm::CRegLogLevelIm(LPCTSTR lpcszRegDirPathName, 
                               LPCTSTR lpcszKeyName,
                               HKEY hKey/* = HKEY_CURRENT_USER*/,
                               ELogLevel enDefault/* = LOG_LEVEL__RELEASE*/)
{
    ASSERT_STRING(lpcszRegDirPathName);
    ASSERT_STRING(lpcszKeyName);

    CRegKeyDecoder decoder;
    decoder.Init(lpcszRegDirPathName, hKey);

    TCHAR szBuff[_MAX_PATH + 1];
    bool bRet = decoder.DecodeKey(lpcszKeyName, szBuff, _MAX_PATH);

    if ( bRet )
        m_enLogLevel = (ELogLevel)_ttol(szBuff);

    else
        m_enLogLevel = enDefault;

    if ((m_enLogLevel < LOG_LEVEL__MIN_PRIORITY) ||
        (m_enLogLevel > LOG_LEVEL__MAX_PRIORITY))
    {
        m_enLogLevel = LOG_LEVEL__RELEASE; // default value
    }
}

// CLogLevelI interface
ELogLevel CRegLogLevelIm::GetLogLevel() const
{
    return m_enLogLevel;
}


/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CIniFileLogLevelIm class
//

// constructor
CIniFileLogLevelIm::CIniFileLogLevelIm(
    LPCTSTR szIniFileName, // may be ".\\" 
    LPCTSTR szSectionName,
    LPCTSTR szLogLevelKeyName,
    ELogLevel enDefault/* = LOG_LEVEL__RELEASE*/) throw()
{
	ASSERT_STRING_OR_NULL(szIniFileName);
    ASSERT_STRING(szSectionName);
	ASSERT_STRING(szLogLevelKeyName);

	TCHAR szBuff[_MAX_PATH + 1];

    CSampleKeyDecoder decoder;
	bool bDone = true;
	
	if (_tcslen(szIniFileName) > 2 && _T('.') == szIniFileName[0] && _T('\\') == szIniFileName[1])
	{
		if (!GetModuleFileName( NULL, szBuff, COUNTOF(szBuff)))
			bDone = false;	
		else
		{
			bDone = false;	
			szIniFileName += 2; // skip two simbols - ".\\"
			TRY
			{
				CString str = GetFilePath(szBuff) + szIniFileName; // exception
				decoder.Init(str, szSectionName);
				bDone = true;	
			}
			END_TRY
		}
	}		
	else
	{
		decoder.Init(szIniFileName, szSectionName);
		
	}
	
	m_enLogLevel = enDefault; // set default value first

	if (bDone)
	{
		bDone = decoder.DecodeKey(szLogLevelKeyName, szBuff, _MAX_PATH);
		if (bDone)
			m_enLogLevel = static_cast<ELogLevel>(_ttol(szBuff));
	}        

    if ((m_enLogLevel < LOG_LEVEL__MIN_PRIORITY) ||
        (m_enLogLevel > LOG_LEVEL__MAX_PRIORITY))
    {
        m_enLogLevel = LOG_LEVEL__RELEASE; // default value
    }
}


// CLogLevelI interface
ELogLevel CIniFileLogLevelIm::GetLogLevel() const throw()
{
    return m_enLogLevel;
}
