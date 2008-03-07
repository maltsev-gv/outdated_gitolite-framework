/////////////////////////////////////////////////////////////////////////////////////////
// mtobj.h
//
// mt-safe synchronization objects definition
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __MTOBJ_H_
#define __MTOBJ_H_

// forward declaration
class CAutoLockEx;

//
// CCriticalSectionEx class
//

class CCriticalSectionEx
{
public:
    // constructor/destructor
    NOTW CCriticalSectionEx();
    NOTW ~CCriticalSectionEx(); // disconnects from parent

    // main interface
    NOTW void Lock();
    NOTW void Unlock();

    // connect/disconect to safe auto locker. Critical section may die more early than the 
    // object which keeps it
    void Connect(CAutoLockEx* pParent);  // asserts if some auto locker was already connected
    void Disconnect(CAutoLockEx* pParent); // asserts if auto locker was not connected

private:
    CCriticalSection m_guard; // mt-safe
    CAutoLockEx* m_pParent;
};

#endif // __MTOBJ_H_
