/////////////////////////////////////////////////////////////////////////////////////////
// StrTest.cpp
// 
// File System test class implementation...
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "StrTest.h"
#include "..\\..\\Source\\common\\fileutil.h"


// StLib
#include <MemArcIm.h>
#include <AutoPtr.h>
#include <StrUtil.h>



extern void _LoadStrHelper(CLoadArchiveI& rArc, char* szBuff, DWORD dwsMaxBuff); // exception
extern void _SaveStrHelper( const char* szBuff, DWORD dwsMaxBuff, CSaveArchiveI* pArc); // exception

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
//  CStringTest class
//
// constructor/destructor
CStringTest::CStringTest()
{
}

CStringTest::~CStringTest()
{
}

// CPPUNIT_NS::TestFixture interface
void CStringTest::setUp() // exception
{
}

void CStringTest::tearDown()  // exception
{
}

// test cases...

void CStringTest::_Delete()  // exception
{
    TRY
    {
        CString strTest = "Hockey is best!";

        int n = strTest.Delete(6, 3);
        
        CString strEtalon(_T("Hockey best!")); // exception
        
        CPPUNIT_ASSERT(n == strEtalon.GetLength()); // exception
        CPPUNIT_ASSERT( strEtalon == strTest); // exception
        
        
        strTest = "Hockey is best!"; // exception
        
        n = strTest.Delete(6, 338); // delete all from six position
        
        CPPUNIT_ASSERT(6 == n); // exception
        CPPUNIT_ASSERT(6 == strTest.GetLength()); // exception
    }
    CATCH_ALL(e)
    {
        CPPUNIT_ASSERT(FALSE); // exception
    }
    END_CATCH_ALL
}
