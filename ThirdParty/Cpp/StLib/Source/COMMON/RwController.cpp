/////////////////////////////////////////////////////////////////////////////////////////
// RwController.cpp
// Multiple Read-Write controller class  implementation.
// Copyright (c) 2000 Jeffrey Richter
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "RwController.h"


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
// CRwController class
//

// constructor/destructor
CRwController::CRwController()
        :   m_hsemReaders(NULL),
            m_hsemWriters(NULL),
            m_nWaitingReaders(0),
            m_nWaitingWriters(0),
            m_nActive(0)

{
}

CRwController::~CRwController()
{
    _Uninit();
}

// second level initialization
void CRwController::Init() // exception
{
    TRY
    {
        // Initially no readers want access, no writers want access, and 
        // no threads are accessing the resource
        m_nWaitingReaders = m_nWaitingWriters = m_nActive = 0;

        m_hsemReaders = ::CreateSemaphore(NULL, 0, MAXLONG, NULL);
        VRF_USER(m_hsemReaders != NULL); // exception

        m_hsemWriters = ::CreateSemaphore(NULL, 0, MAXLONG, NULL);
        VRF_USER(m_hsemWriters != NULL); // exception
    }
    CATCH_ALL(e)
    {
        _Uninit();
    }
    END_CATCH_ALL
}

void CRwController::_Uninit()
{
    // A CRwController shouldn't be destroyed if any threads are using the resource
    ASSERT(0 == m_nActive);

    m_nWaitingReaders = m_nWaitingWriters = m_nActive = 0;

    if ( m_hsemReaders )
    {
        ::CloseHandle(m_hsemReaders);
        m_hsemReaders = NULL;
    }

    if ( m_hsemWriters )
    {
        ::CloseHandle(m_hsemWriters);
        m_hsemWriters = NULL;
    }
}


// operations

void CRwController::WaitToRead() 
{
    bool bIsResourceWritePending;

    {
        CAutoLock locker(&m_csLock); // ensure exclusive access to the member variables

        // are there writers waiting or is a writer writing?
        bIsResourceWritePending = (m_nWaitingWriters || (m_nActive < 0));

        if (bIsResourceWritePending) 
        {
            m_nWaitingReaders++; // this reader must wait, increment the count of waiting
                // readers
        }

        else
            m_nActive++; // this reader can read, increment the count of active readers

    } // Allow other threads to attempt reading/writing

    if ( bIsResourceWritePending )
        ::WaitForSingleObject(m_hsemReaders, INFINITE); // this thread must wait
}

void CRwController::WaitToWrite() 
{
    bool bIsResourceOwned;

    {
        CAutoLock locker(&m_csLock); // ensure exclusive access to the member variables

        // Are there any threads accessing the resource?
        bIsResourceOwned = (m_nActive != 0);

        if ( bIsResourceOwned )
        {
            // This writer must wait, increment the count of waiting writers
            m_nWaitingWriters++;
        } 
        else 
        {
            // This writer can write, decrement the count of active writers
            m_nActive = -1;
        }

    } // Allow other threads to attempt reading/writing

    if ( bIsResourceOwned )
        ::WaitForSingleObject( m_hsemWriters, INFINITE); // this thread must wait
}


void CRwController::Done() 
{
    HANDLE hsem = NULL;  // Assume no threads are waiting
    LONG lCount = 1;     // Assume only 1 waiter wakes; always true for writers

    {
        CAutoLock locker(&m_csLock); // ensure exclusive access to the member variables

        if (m_nActive > 0) 
            m_nActive--; // readers have control so a reader must be done

        else
            m_nActive++; // writers have control so a writer must be done

        if ( 0 == m_nActive )
        {
            // No thread has access, who should wake up?
            // NOTE: it is possible that readers could never get access if there are always
            // writers wanting to write

            if ( m_nWaitingWriters > 0 )
            {
                // Writers are waiting and they take priority over readers
                m_nActive = -1;         // A writer will get access
                m_nWaitingWriters--;    // One less writer will be waiting
                hsem = m_hsemWriters;   // Writers wait on this semaphore
                // NOTE: The semaphore will release only 1 writer thread
            }
            else if ( m_nWaitingReaders > 0 )
            {
                // Readers are waiting and no writers are waiting
                m_nActive = m_nWaitingReaders;   // All readers will get access
                m_nWaitingReaders = 0;           // No readers will be waiting
                hsem = m_hsemReaders;            // Readers wait on this semaphore
                lCount = m_nActive;              // Semaphore releases all readers
            }
            else
                NULL_OP(); // there are no threads waiting at all; no semaphore gets released
        }

    } // Allow other threads to attempt reading/writing

    if ( hsem != NULL )
        ReleaseSemaphore(hsem, lCount, NULL); // some threads are to be released
}

