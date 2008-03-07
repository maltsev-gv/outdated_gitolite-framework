//////////////////////////////////////////////////////////////////////
//
// KeyWriterI.h: interface for the CKeyWriterI class.
//
//////////////////////////////////////////////////////////////////////

#ifndef __KEYWRITERI_H_
#define __KEYWRITERI_H_

class CKeyWriterI  
{
public:
	// WARNING: virtual destructor is absent, class can be used only through CP
	// Writing the value
	virtual bool WriteValue( LPCTSTR lpcszKeyName, LPCTSTR lpcszKeyValue = 0 ) const = 0;
	// Deleting the value
	virtual bool DeleteValue( LPCTSTR lpcszKeyName ) const = 0;
};



#endif // __KEYWRITERI_H_
