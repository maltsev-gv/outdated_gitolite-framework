/////////////////////////////////////////////////////////////////////////////////////////
// autolock.h
//
// auto critical section implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __AUTOLOCK_H_
#define __AUTOLOCK_H_

// forward declaration
class CCriticalSection;
class CCriticalSectionEx;

//
// CAutoLock class
//

class CAutoLock
{
public: 
    // constructor/destructor
    NOTW CAutoLock(CCriticalSection* pSection);
    NOTW ~CAutoLock();

private:
    CCriticalSection* m_pSection;
};

//
// CAutoLockEx class
//
// variation of auto locker that can work ok even the critical section is removed

class CAutoLockEx
{
public: 
    // constructor/destructor
    NOTW CAutoLockEx(CCriticalSectionEx* pSection);
    NOTW ~CAutoLockEx(); // works ok if even pSection was removed. But you must be sure
        // that _Disconnect() was called

private:
    // helpers
    void _Lock();
    void _Unlock();

    // disconnect
    void _Disconnect(CCriticalSectionEx* pSection);
        // unlocks and disconnets from critical section. Nothing happens if it tries to 
        // disconnect not our object

    // friend
    friend class CCriticalSectionEx;

private:
    CCriticalSectionEx* m_pSection;
};

#endif // __AUTOLOCK_H_
