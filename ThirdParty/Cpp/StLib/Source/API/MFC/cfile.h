/////////////////////////////////////////////////////////////////////////////////////////
// cfile.h
// CFile, CStdioFile implementation. 
//NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CFILE_H_
#define __CFILE_H_
/*
#if _MSC_VER >= 1300
#include <atlfile.h>

typedef CAtlFile CFile;

#else
*/
//
// CFileStatus class
//

struct CFileStatus
{
    CTime m_ctime;          // creation date/time of file
    CTime m_mtime;          // last modification date/time of file
    CTime m_atime;          // last access date/time of file
    LONG m_size;            // logical size of file in bytes
    BYTE m_attribute;       // logical OR of CFile::Attribute enum values
    BYTE _m_padding;        // pad the structure to a WORD
    TCHAR m_szFullName[_MAX_PATH]; // absolute path name
};

#pragma warning(disable: 4311)

//
// CFile class
//

class CFile
{
public:
    //
    // CFile::OpenFlags enum
    //
    enum OpenFlags
    {
        modeRead =          0x0000,
        modeWrite =         0x0001,
        modeReadWrite =     0x0002,
        shareCompat =       0x0000,
        shareExclusive =    0x0010,
        shareDenyWrite =    0x0020,
        shareDenyRead =     0x0030,
        shareDenyNone =     0x0040,
        modeNoInherit =     0x0080,
        modeCreate =        0x1000,
        modeNoTruncate =    0x2000,
        typeText =          0x4000, // typeText and typeBinary are used in
        typeBinary =   (int)0x8000 // derived classes only
    };

    //
    // CFile::Attribute enum
    //
    enum Attribute
    {
       normal =    0x00,
       readOnly =  0x01,
       hidden =    0x02,
       system =    0x04,
       volume =    0x08,
       directory = 0x10,
       archive =   0x20
    };

    //
    // CFile::SeekPosition enum
    //
    enum SeekPosition
    {
        begin =   0x0,
        current = 0x1,
        end =     0x2
    };

#define hFileNull INVALID_HANDLE_VALUE

public:
    // constructor/destructor
    NOTW CFile();
    NOTW ~CFile();

    // second level initialization
    NOTW BOOL Open(LPCTSTR lpszFileName, UINT nOpenFlags);

    // implementation
    UINT Read(void* lpBuf, UINT nCount); // exception
    void Write(const void* lpBuf, UINT nCount); // exception

    void Flush(); // exception
    void Close(); // exception
    NOTW void Abort();

    // positioning
    LONG Seek(LONG lOff, UINT nFrom); // exception
    LONG SeekToEnd() { return Seek(0, CFile::end); } // exception
    void SeekToBegin() { Seek(0, CFile::begin); } // exception

    LONG GetPosition() const; // exception

    // helpers
    void SetLength(DWORD dwNewLen); // exception
    DWORD GetLength() const; // exception

    // lock/unlock region
    void LockRange(DWORD dwPos, DWORD dwCount); // exception
    void UnlockRange(DWORD dwPos, DWORD dwCount); // exception

    
    // attributes
    NOTW operator HFILE() const { return (HFILE)(m_hFile); }
    

    // static helpers
    static void Rename(LPCTSTR lpszOldName, LPCTSTR lpszNewName); // exception
    static void Remove(LPCTSTR lpszFileName); // exception

    static BOOL PASCAL GetStatus(LPCTSTR lpszFileName, CFileStatus& status);
    static void PASCAL SetStatus(LPCTSTR lpszFileName, const CFileStatus& status);

protected:
    
    BOOL m_bCloseOnDelete;
    HANDLE m_hFile;
    CString m_strFileName;

private:
    
};


class CStdioFile : public CFile
{
public:
    // constructor/destructor
	NOTW CStdioFile();
	NOTW ~CStdioFile();

    // Attributes
	FILE* m_pStream;    // stdio FILE
						// m_hFile from base class is _fileno(m_pStream)

    // Operations
	// reading and writing strings
	void WriteString(LPCTSTR lpsz); // exception
	LPTSTR ReadString(LPTSTR lpsz, UINT nMax); // exception
	BOOL ReadString(CString& rString); // exception

// Implementation
public:
	
	DWORD GetPosition() const; // exception
	NOTW BOOL Open(LPCTSTR lpszFileName, UINT nOpenFlags);

	UINT Read(void* lpBuf, UINT nCount); // exception
	void Write(const void* lpBuf, UINT nCount); // exception
	LONG Seek(LONG lOff, UINT nFrom); // exception
	NOTW void Abort();
	void Flush(); // exception
	void Close(); // exception

    /*
	// Unsupported APIs
	CFile* Duplicate() const;
	void LockRange(DWORD dwPos, DWORD dwCount);
	void UnlockRange(DWORD dwPos, DWORD dwCount);
    */
};


//#endif

#endif // __CFILE_H_
