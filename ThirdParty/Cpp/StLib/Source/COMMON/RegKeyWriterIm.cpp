/////////////////////////////////////////////////////////////////////////////////////////
//
// RegKeyWriterIm.h: implementation of interface for the CKeyWriterI class.
//
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "RegKeyWriterIm.h"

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
// CRegKeyWriterIm class
//

// Construction/Destruction
#pragma warning(disable : 4355)
CRegKeyWriterIm::CRegKeyWriterIm(): 
	CAutoDelImpl<CRegKeyWriterIm>( this ), 
	m_hKey(0)
{
}
#pragma warning(default : 4355)

CRegKeyWriterIm::~CRegKeyWriterIm()
{
	if(0 != m_hKey )
	{
		::RegCloseKey( m_hKey );
	}
}

bool CRegKeyWriterIm::Init( LPCTSTR lpcszFileName, HKEY hKey )
{
	LONG lReturnValue;
	lReturnValue = 
		::RegCreateKeyEx(
			hKey, 
			lpcszFileName, 
			0,
			0,
			REG_OPTION_NON_VOLATILE,
			KEY_WRITE,
			0,
			&m_hKey,
			0);
	if( ERROR_SUCCESS == lReturnValue )
	{
		return true;
	}
	return false;
}


bool CRegKeyWriterIm::WriteValue( LPCTSTR lpcszValueName, LPCTSTR lpcszValueData) const
{
	ASSERT( 0 != m_hKey ); //Checking if the instance was initialised.
	return ERROR_SUCCESS == ::RegSetValueEx( 
			m_hKey, 
			lpcszValueName, 
			0, 
			REG_SZ, 
			(CONST BYTE *)lpcszValueData, 
			( 0 == lpcszValueData )? 0: _tcslen( lpcszValueData )+ sizeof(TCHAR) );

}


bool CRegKeyWriterIm::DeleteValue( LPCTSTR lpcszKeyName ) const
{
	ASSERT( 0 != m_hKey ); //Checking if the instance was initialised.
	return 	ERROR_SUCCESS == ::RegDeleteValue( m_hKey, lpcszKeyName);
}


CRegKeyWriterImPtr CRegKeyWriterIm::Create( LPCTSTR lpcszFileName, HKEY hKey )
{
	CRegKeyWriterImPtr p_oKeyWriterIm( new CRegKeyWriterIm ); //creation of an CRegKeyWriterIm instance
	
	if( p_oKeyWriterIm->Init( lpcszFileName, hKey ) )// Initialisation of the instance 
	{
		return p_oKeyWriterIm;
	}
	return CRegKeyWriterImPtr();
}


