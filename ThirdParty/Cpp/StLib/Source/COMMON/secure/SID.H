/////////////////////////////////////////////////////////////////////////////////////////
// SID.h
//
// Definition of Sequrity Identifier (SID) class
/////////////////////////////////////////////////////////////////////////////////////////
#ifndef _SID_H__
#define _SID_H__

// forward declaration



//
//  CSID class
//  
class CSID
{
public:
    // constrictor/destructor 
    NOTW CSID()
        :   m_pSID(NULL)
    {
    }
    NOTW ~CSID()
    {
        _Unint();
    }
    

    // second level initialization
    //NOTE: make the copy of SID
    void Init(PSID pSid); // exception
    
    // operations
    // static operations
    static void GetPrincipalSID(
        CSID *pSid, 
        LPCTSTR szPrincipalName, 
        LPCTSTR szSystemName = NULL); // exception
    
    static void GetCurrentUserSID(CSID *pSid); // exception
    
    // getting well-known SIDs...
    static void GetEveryoneWellKnownSID(CSID *pSid); // exception
    static void GetSystemWellKnownSID(CSID *pSid); // exception
    static void GetInteractiveWellKnownSID(CSID *pSid); // exception
    static void GetAdminsGroupWellKnownSID(CSID *pSid); // exception
    

    // operators
    operator PSID () {return m_pSID;}

    NOTW DWORD GetSize() const 
    {
        return m_pSID ? ::GetLengthSid( m_pSID) : 0;
    }

    NOTW void Detach( CSID *pSID = NULL)
    {
        if (pSID)
        {
            ASSERT_ADDRESS(pSID, CSID);

            pSID->_SetSid(pSID->_GetSid());
            // do not use _SetSid. Its a wrong!
            m_pSID = NULL;
        }
    }

    NOTW void Attach(CSID *pSID)
    {
        _SetSid(pSID);
    }

protected:
    
    NOTW PSID _GetSid() {return m_pSID;}
    NOTW void _SetSid(PSID pSid) {_Unint(); m_pSID = pSid;}

    NOTW void _Unint()
    {
        if (m_pSID)
        {
            delete[] (BYTE *)m_pSID;
            m_pSID = NULL;
        }
    }
    
    // static helpers...
    static void _MakeWellKnownSID(
        CSID *pSid,
        SID_IDENTIFIER_AUTHORITY *pSidAuthority,
        BYTE btnSubAuthorities,
        DWORD dwSubAuthority0 = 0,
        DWORD dwSubAuthority1 = 0,
        DWORD dwSubAuthority2 = 0,
        DWORD dwSubAuthority3 = 0,
        DWORD dwSubAuthority4 = 0,
        DWORD dwSubAuthority5 = 0,
        DWORD dwSubAuthority6 = 0,
        DWORD dwSubAuthority7 = 0
        ); // exception
   
private:
    
    PSID    m_pSID;
};

#endif // _SID_H__