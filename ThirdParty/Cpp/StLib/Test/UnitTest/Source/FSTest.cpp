/////////////////////////////////////////////////////////////////////////////////////////
// FSTest.cpp
// 
// File System test class implementation...
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "FSTest.h"
#include "..\\..\\Source\\common\\fileutil.h"
#include "..\\..\\Source\\common\\Log\\FileLog.h"
#include "..\\..\\Source\\common\\fileh.h"


// StLib
#include <MemArcIm.h>
#include <AutoPtr.h>
#include <StrUtil.h>

// static helpers
NOTW void _DeleteFileLog(CFileLog& robjFileLog);


extern void _LoadStrHelper(CLoadArchiveI& rArc, char* szBuff, DWORD dwsMaxBuff); // exception
extern void _SaveStrHelper( const char* szBuff, DWORD dwsMaxBuff, CSaveArchiveI* pArc); // exception

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
//  CFsTest class
//
// constructor/destructor
CFsTest::CFsTest()
{
}

CFsTest::~CFsTest()
{
}

// CPPUNIT_NS::TestFixture interface
void CFsTest::setUp() // exception
{
}

void CFsTest::tearDown()  // exception
{
}

// test cases...

void CFsTest::_DirCreation()  // exception
{
    TRY
    {
        // test local dir creation
        CString strTempDirName;
    
        // Creates an unique temp directory, returns
        // the name of the directory with ending slash
        CreateTempDir(&strTempDirName); // exception. 
        
        CString strTestDirName(strTempDirName + _T("1\\2\\3\\4\\5\\6\\7\\8\\9\\10\\"));
        DWORD dwErr = DirectoryCreater(strTestDirName);
        CPPUNIT_ASSERT(NO_ERROR == dwErr); // exception
    
        DWORD dwAttr = ::GetFileAttributes(strTestDirName);   // name of file or directory
        CPPUNIT_ASSERT(INVALID_FILE_ATTRIBUTES != dwAttr); // exception
        CPPUNIT_ASSERT(FILE_ATTRIBUTE_DIRECTORY&dwAttr); // exception
    
        bool bIsDone = RemoveDirectoryEx(strTempDirName); // removes all files and folders in
        // given directory recursively, remove read only flag before. Returns false in case
        // if any file or folder can't be removed
    
        CPPUNIT_ASSERT(bIsDone); // exception
    }
    CATCH_ALL(e)
    {
        CPPUNIT_ASSERT(FALSE); // exception
    }
    END_CATCH_ALL
}

void CFsTest::_ChangeFileTitle()  // exception
{
    TRY
    {
        CString sFileTitle (_T("testfile"));
        CString sFileExt (_T("bak"));
        CString sFullFileName (_T("c:/temp"));
        CString sNewTitle (_T("puper"));

        //  this function replace name & extension of the file on new title
        CString sResFullFileName = ChangeFileTitle(sFullFileName + _T("/") 
            + sFileTitle + _T(".") + sFileExt , sNewTitle );
        CString sTestRes = sFullFileName + _T("/") + sNewTitle; // + _T(".") + sFileExt; 
        CPPUNIT_ASSERT(sTestRes.Compare(sResFullFileName) == 0); // exception

        TRY
        {
            sNewTitle.Empty();
            for( WORD i = 0; i < _MAX_PATH -1; i++ )
                sNewTitle += _T("a");
            sResFullFileName = ChangeFileTitle(sFullFileName + _T("/") 
            + sFileTitle + _T(".") + sFileExt , sNewTitle );
            CPPUNIT_ASSERT(FALSE); // exception
        }
        CATCH_ALL(e)
        {
            // success!
            // MUST THROW exception!
        }
        END_CATCH_ALL
    }
    CATCH_ALL(e)
    {
        CPPUNIT_ASSERT(FALSE); // exception
    }
    END_CATCH_ALL
}


void CFsTest::_LogMultipleInstancesSupport() // exception
{
    CFileLog objFileLog;
    CFileLog objFileLog2;
    CFileLog objFileLog3;

    TRY
    {
        DWORD dwFileCreationMask = 
            CFile::OpenFlags::modeWrite |
            CFile::OpenFlags::shareDenyWrite |
            CFile::OpenFlags::modeCreate |
            CFile::OpenFlags::modeNoTruncate; // default mask for log object

        objFileLog.Init( _T("Foo.log"), dwFileCreationMask); // exception


        // use the same name to emulate the access from another process...
        // initialization must be successfully done and file name must be 
        // Foo#1.log
        objFileLog2.Init( _T("Foo.log"), dwFileCreationMask); // exception
        
        CString strNewFileName;
        objFileLog2.GetFileName(&strNewFileName); // exception

        // get file name only witout path...
        strNewFileName = GetFileName(strNewFileName); // exception

        objFileLog.LogPrint(_T("%s"), _T("Hello motherfuckers! This is small log test message."));
        objFileLog.Flush();
        
        objFileLog2.LogPrint(_T("%s"), _T("Hello motherfuckers! This is small log test message too."));
        objFileLog2.Flush();

        objFileLog3.Init( _T("Foo.log"), dwFileCreationMask); // exception
        
        CString strNewFileName3;
        objFileLog3.GetFileName(&strNewFileName3); // exception
        // get file name only witout path...
        strNewFileName3 = GetFileName(strNewFileName3); // exception


        objFileLog3.LogPrint(_T("%s"), _T("Hello motherfuckers! This is small log test message too."));
        objFileLog3.Flush();



        _DeleteFileLog(objFileLog);
        _DeleteFileLog(objFileLog2);
        _DeleteFileLog(objFileLog3);

        CPPUNIT_ASSERT(strNewFileName == _T("Foo#1.log")); // exception
        CPPUNIT_ASSERT(strNewFileName3 == _T("Foo#2.log")); // exception
    }
    CATCH_ALL(e)
    {
        CPPUNIT_ASSERT(FALSE); // exception
    }
    END_CATCH_ALL
}


/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
// 
//  static helpers
// 


void _DeleteFileLog(CFileLog& robjFileLog)
{
    CFile* pobjFile = robjFileLog.GetFileObject();
    if (!IsFileNull(*pobjFile))
    {
        TRY
        {
            CString strFileName;
        
            robjFileLog.GetFileName( &strFileName); // exception
            pobjFile->Close();
            CFile::Remove( strFileName);
        }
        END_TRY // ignore exception
    }
}
