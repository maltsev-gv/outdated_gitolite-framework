//////////////////////////////////////////////////////////////////////
//
// RegKeyWriterIm.h: implementation of interface for the CKeyWriterI class.
//
//////////////////////////////////////////////////////////////////////

#ifndef __REGKEYWRITERIM_H_
#define __REGKEYWRITERIM_H_

#include"keywriteri.h"

//
// CRegKeyWriterIm class
//

class CRegKeyWriterIm;
typedef CP< CRegKeyWriterIm > CRegKeyWriterImPtr;


class CRegKeyWriterIm: public CKeyWriterI, public CAutoDelImpl<CRegKeyWriterIm>
{
private:
	HKEY m_hKey;
public:
	// constructor/destructor
	CRegKeyWriterIm();
	virtual ~CRegKeyWriterIm();

	// CKeyWriterI interface
	virtual bool WriteValue( LPCTSTR lpcszKeyName, LPCTSTR lpcszKeyValue = 0 ) const;
	virtual bool DeleteValue( LPCTSTR lpcszKeyName ) const;

	// second level initialization
	bool Init( LPCTSTR lpcszFileName, HKEY hKey );
	//The fuction creates and initiates an instance of the CRegKeyWriterIm
	static CRegKeyWriterImPtr Create( LPCTSTR lpcszFileName, HKEY hKey );
};



#endif // __KEYWRITERIM_H_
