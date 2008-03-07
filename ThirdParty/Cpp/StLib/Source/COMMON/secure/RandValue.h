/////////////////////////////////////////////////////////////////////////////////////////
// RandValue.h
//
// CRandValue class definition
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef _RAND_VALUE_H_
#define _RAND_VALUE_H_

typedef unsigned long HCRYPTPROV;

//
// CRandomValue class
//
class CRandomValue
{
public:
    
    // constructor/destructor
    NOTW CRandomValue();
    NOTW ~CRandomValue();

    //second level initialization
    // open existent container
    void Open(LPCTSTR szContainerName, DWORD dwFlags); // exception
    
	
    NOTW void Close();
    
    // operation
    NOTW bool Get(void *pvBuff, DWORD dwsBuff);
    
    // static helpers
    // create persistant container
	// NOTE: It works properly only under Admin account... 
	// TODO:
    static void Create( 
        LPCTSTR szContainerName, 
        DWORD dwFlags, 
        LPCTSTR szUserAccount,
        CRandomValue *pRandVal); // exception
    
    // delete persistant container
    static void Delete(
        LPCTSTR szContainerName, 
        DWORD dwFlags); // exception

protected:
    
    
    
private:
    
    HCRYPTPROV m_hCryptCntx;  // Handle for a cryptographic provider context.
};

#endif // _RAND_VALUE_H_
