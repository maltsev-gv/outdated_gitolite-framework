/////////////////////////////////////////////////////////////////////////////////////////
// errbufi.h
//
// error buffer interface definition
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __ERRBUFI_H_
#define __ERRBUFI_H_

// forward declaration
class CIMExceptionI;

//
// CErrorBufI class
//

class CErrorBufI
{
public:
    // main interface
    virtual NOTW bool AddError(LPCTSTR lpszDesc) = 0; // adds error description, the old
        // errors are not deleted

    // conversion
    virtual NOTW bool Buf2IMEx(CIMExceptionI* pEx) = 0; // converts to inter-module
        // exception
};

#endif // __ERRBUFI_H_ 

