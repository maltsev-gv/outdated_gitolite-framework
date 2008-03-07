/////////////////////////////////////////////////////////////////////////////////////////
// uicntxi.h
//
// user interface context
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __UICNTXI_H_
#define __UICNTXI_H_

// forward declaration
class CBreakerI;
class CProgressFactI;

//
// CUiContexI class
//

class CUiContexI
{
public:
    // main interface
    virtual NOTW bool GetBreaker(CBreakerI** ppBreaker) = 0;
        // returns false only if there is not any breaker. Don't keep returned breaker 
        // longer than this object
    virtual NOTW bool GetProgress(CProgressFactI** ppProgFact) = 0;
        // returns false only if there is not any progress. Don't keep returned progress
        // factory longer than this object
};

#endif // __UICNTXI_H_

