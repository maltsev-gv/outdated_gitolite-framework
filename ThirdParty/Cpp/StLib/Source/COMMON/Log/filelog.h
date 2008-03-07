/////////////////////////////////////////////////////////////////////////////////////////
// filelog.h
//
// CFileLog class implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __FILELOG_H_
#define __FILELOG_H_

//
// CFileLog class. WARNING_MT: this clas is not mt-safe!
//

class CFileLog
{
public:
    // constructor/destructor
    NOTW CFileLog();
    NOTW ~CFileLog(); // calls Uninit

    //secondlevel initialization
    void Init(LPCTSTR szFullFileName, DWORD dwFileCreationMask = 0); // exception
    NOTW void Uninit(); // can be called even Init is not called before

    // operations
    NOTW bool Log(LPCTSTR szInfo);
    NOTW bool Log(const void *pvBuff, UINT32 dwsBuff);
    NOTW bool Log(CTime Time);
    NOTW bool LogPrint(LPCTSTR szFormat, ...);

    NOTW bool Flush();

    // returns full path mane of the file
    void GetFileName(CString* strFileName); // exception

    CFile* GetFileObject() {return &m_objFile;}
    
private:

    class CMyFile: public CFile
    {
    public:
        
        void GetFileName(CString* pstrFileName) // exception
        {
            ASSERT_ADDRESS(pstrFileName, CString);
            *pstrFileName = m_strFileName; // exception    
        }
    };
    
    CMyFile m_objFile;
    bool    m_bShowTimeOnly;
};

#include "filelog.inl"

#endif // __FILELOG_H_

