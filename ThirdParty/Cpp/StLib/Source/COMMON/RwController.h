/////////////////////////////////////////////////////////////////////////////////////////
// RwController.h
// Multiple Read-Write controller class definition
// Copyright (c) 2000 Jeffrey Richter
/////////////////////////////////////////////////////////////////////////////////////////
#ifndef __RWCONTROLLER_H_
#define __RWCONTROLLER_H_

//
// CRwController class
//
// WARNING: Call dectructor you sure there are not waiting thread in this moment!!!
// TODO: implement Abort functionality

class CRwController
{
public:
    // constructor/destructor
    NOTW CRwController();
    NOTW ~CRwController(); // calls _Uninit inside

    // second level initialization
    void Init(); // exception

    // operation
    NOTW void WaitToRead(); // call this to gain shared read access
    NOTW void WaitToWrite(); // call this to gain exclusive write access
    NOTW void Done(); // call this when done accessing the resource

protected:
    // helpers
    NOTW void _Uninit();

private:
    CCriticalSection m_csLock; // Permits exclusive access to other members

    HANDLE m_hsemReaders;      // Readers wait on this if a writer has access
    HANDLE m_hsemWriters;      // Writers wait on this if a reader has access

    int    m_nWaitingReaders;  // Number of readers waiting for access
    int    m_nWaitingWriters;  // Number of writers waiting for access

    int    m_nActive;          // Number of threads currently with access
                               // (0=no threads, >0=# of readers, -1=1 writer)
};


//
// CAutoReadAccessor class
//

class CAutoReadAccessor
{

public:
    // constructor/destructor
    NOTW CAutoReadAccessor(CRwController* pController) : m_pController(pController)
    {
        ASSERT_ADDRESS(m_pController, CRwController);
        m_pController->WaitToRead();
    }

    NOTW ~CAutoReadAccessor()
    {
        m_pController->Done();
    }

private:
    CRwController* m_pController;
};

//
// CAutoWriteAccessor class
//

class CAutoWriteAccessor
{

public:
    // constructor/destructor
    NOTW CAutoWriteAccessor(CRwController* pController) :  m_pController(pController)
    {
        ASSERT(m_pController);
        m_pController->WaitToWrite();
    }

    NOTW ~CAutoWriteAccessor()
    {
        m_pController->Done();
    }

private:
    CRwController* m_pController;
};


#endif //__RWCONTROLLER_H_

