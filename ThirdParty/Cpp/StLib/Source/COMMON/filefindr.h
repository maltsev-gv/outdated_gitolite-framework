/////////////////////////////////////////////////////////////////////////////////////////
// filefindr.h
//
// search of files by mask in directory and all subdirectories
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __FILEFINDR_H_
#define __FILEFINDR_H_

//
// CFileFindCached class
//

class CFileFindCached
{
public:
    // constructor/destructor
    NOTW CFileFindCached();
    NOTW ~CFileFindCached();

    // second level initialization
    void Init(LPCTSTR lpcszRootDir, LPCTSTR lpcszMask); // exception

    // implementation
    NOTW UINT32 GetFilesNumber();
    NOTW LPCTSTR GetFileName(UINT32 nFilePos);

    //diagnostic functions
#ifdef _DEBUG
    NOTW void Dump(); // put into trace trace all found files with their nesting level
#endif

private:
    bool m_bInited;
    CArray<CString, CString&> m_files; // there is a weak place because we must reallocate
        // all ellements each time when add a new file name. TODO: redesign in the future
};

//
// EWhereToFind enum
//

enum EWhereToFind
{
    onlyRoot, // file finder searches the files in the root directory only
    everyWhere, // file finder searches the files in all subfolders from given root directory
    onlyInLeafs // file finder searches the files only in leafs of given root directory tree
};

//
// CFileFinderBaseR class
//

class CFileFinderBaseR
{
    // consts
    static const TCHAR ms_szWILD_CARD[]; // *.* mask

public:
    // constructor/destructor
    NOTW CFileFinderBaseR();
    NOTW ~CFileFinderBaseR();

protected:
    // initialization helper
    void _Init(LPCTSTR lpcszRootDir, LPCTSTR lpcszMask, EWhereToFind direction); // exception
        // searches the files to from given root directory, nDirection defines direction
        // where the files are searched

    // hooks for derived class
    virtual void _Add(LPCTSTR lpcszFileName) = 0; // exception

private:
    // helper functions
    void _FindNext(LPCTSTR lpcszRootDir); // exception
    void _FindDirectory(LPCTSTR lpcszRootDir, bool* pbDirExist); // exception
        // fills pbDirExist with false if there isn't any subfolder, and true otherwise. It
        // can help us to determinate leaf directories (if pbDirExist == false then we are 
        // performing the leaf directory)

    void _AddFile(LPCTSTR lpcszDir, LPCTSTR lpcszFileName); // exception

private:
    LPCTSTR m_lpcszMask; // file mask. Only for internal use, during the initialization
    EWhereToFind m_direction; // where to find. Only for internal use, during the initialization

#ifdef _DEBUG
    bool m_bInited;
#endif
};

//
// CFileFinderAR class. The file finder based on CArray class
//

class CFileFinderAR : private CFileFinderBaseR
{
public:
    // constructor/destructor
    NOTW CFileFinderAR();
    NOTW ~CFileFinderAR();

    // second level initialization
    void Init(LPCTSTR lpcszRootDir, LPCTSTR lpcszMask, EWhereToFind direction); // exception
        // searches the files to from given root directory, nDirection defines direction
        // where the files are searched

    // implementation
    NOTW UINT32 GetFilesNum() const;
    NOTW LPCTSTR GetFileName(UINT32 nFile) const;
        // asserts if file indeex is incorrect. Don't use pointer after death of this object

    // data helpers
    NOTW bool Copy(CArray<CString, const CString&>* pFiles) const;

    //diagnostic functions
#ifdef _DEBUG
    NOTW void Dump(); // put into trace trace all found files
#endif

private:
    // hooks of base class
    virtual void _Add(LPCTSTR lpcszFileName); // exception

private:
    CArray<CString, const CString&> m_files; // list of found files matching the mask
    UINT32 m_nGrowBy;

#ifdef _DEBUG
    bool m_bInited;
#endif
};

//
// CFileFinderLR class. The file finder based on CList class. WARNING_MT: not mt-safe
//

class CFileFinderLR: private CFileFinderBaseR
{
public:
    // constructor/destructor
    NOTW CFileFinderLR();
    NOTW ~CFileFinderLR();

    // second level initialization
    void Init(LPCTSTR lpcszRootDir, LPCTSTR lpcszMask, EWhereToFind direction); // exception
        // searches the files to from given root directory, nDirection defines direction
        // where the files are searched

    // implementation. WARNING_MT: not mt-safe
    NOTW void GoTop(); // restarts browsing of found files
    NOTW LPCTSTR GetNext(); // asserts if it's tried to read out of browsed files
    NOTW bool IsEOF(); // returns true if all files were browsed

private:
    // hooks of base class
    virtual void _Add(LPCTSTR lpcszFileName); // exception

private:
    CList<CString, const CString&> m_files; // list of found files matching the mask
    POSITION m_cur; // current possition

#ifdef _DEBUG
    bool m_bInited;
#endif
};

// new type declaration, only for compatible with old code
typedef CFileFinderAR CFileFinderR;

#endif //__FILEFINDR_H_

