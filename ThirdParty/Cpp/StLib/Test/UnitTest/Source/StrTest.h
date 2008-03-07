/////////////////////////////////////////////////////////////////////////////////////////
// StrTest.h
// String Test...
// Test fixture class definition...
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef _STRTEST_H__
#define _STRTEST_H__

// CppUnit Lib
#pragma warning(push, 3)
#pragma warning ( disable : 4100 )
#include <cppunit/TestFixture.h>
#include <cppunit/extensions/HelperMacros.h>
#pragma warning ( default : 4100 )
#pragma warning(pop)


//
//  CStringTest class
//
class CStringTest: public CPPUNIT_NS::TestFixture
{
public:
    // constructor/destructor
    NOTW CStringTest();
    NOTW ~CStringTest();
    
    // CPPUNIT_NS::TestFixture interface
    void setUp(); // exception
    void tearDown();  // exception
    
    // make test methods map...
    CPPUNIT_TEST_SUITE(CStringTest);
    CPPUNIT_TEST(_Delete);  
    CPPUNIT_TEST_SUITE_END();
    
protected:

    // test methods...
    void _Delete();  // exception
    
private:
    
    
};



#endif // _STRTEST_H__