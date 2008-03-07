/////////////////////////////////////////////////////////////////////////////////////////
// csection.h
//
// simple synchronization objects definition
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CSECTION_H_
#define __CSECTION_H_

//
// CCriticalSection class
//

class CCriticalSection
{
public:
    // constructor/destructor
    NOTW CCriticalSection();
    NOTW ~CCriticalSection();

    // implementation. Better to use following functions instead of using CRITICAL_SECTION
    // directly, because in this case locks counter is checked
    NOTW bool Lock();
    NOTW bool Unlock();

    // attributes
    operator CRITICAL_SECTION*();

private:
    CRITICAL_SECTION m_guard;
    DBG_CODE(INT32 m_nLockCount);
};

// constructor/destructor
inline CCriticalSection::CCriticalSection()
{
    ::InitializeCriticalSection(&m_guard);
    DBG_CODE(m_nLockCount = 0);
}

inline CCriticalSection::~CCriticalSection()
{
    ASSERT(m_nLockCount == 0); // WARNING: Not all threads have leaved this section yet
    ::DeleteCriticalSection(&m_guard);
}

// implementation
inline bool CCriticalSection::Lock()
{
    ::EnterCriticalSection(&m_guard);

    ASSERT(m_nLockCount >= 0); // WARNING: The number of locks and unlocks is different
    DBG_CODE(m_nLockCount++);

    return true;
}

inline bool CCriticalSection::Unlock()
{
    ASSERT(m_nLockCount > 0); // WARNING: The number of locks and unlocks is different
    DBG_CODE(m_nLockCount--);

    ::LeaveCriticalSection(&m_guard);
    return true; 
}

// attributes
inline CCriticalSection::operator CRITICAL_SECTION*()
{
    return (CRITICAL_SECTION*) &m_guard;
}

#endif // __CSECTION_H_
