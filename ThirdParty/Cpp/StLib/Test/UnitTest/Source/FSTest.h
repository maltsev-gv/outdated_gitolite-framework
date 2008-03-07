/////////////////////////////////////////////////////////////////////////////////////////
// FSTest.h
// File System Test...
// Test fixture class definition...
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef _FSTEST_H__
#define _FSTEST_H__

// CppUnit Lib
#pragma warning(push, 3)
#pragma warning ( disable : 4100 )
#include <cppunit/TestFixture.h>
#include <cppunit/extensions/HelperMacros.h>
#pragma warning ( default : 4100 )
#pragma warning(pop)


//
//  CFsTest class
//
class CFsTest: public CPPUNIT_NS::TestFixture
{
public:
    // constructor/destructor
    NOTW CFsTest();
    NOTW ~CFsTest();
    
    // CPPUNIT_NS::TestFixture interface
    void setUp(); // exception
    void tearDown();  // exception
    
    // make test methods map...
    CPPUNIT_TEST_SUITE(CFsTest);
    CPPUNIT_TEST(_DirCreation);  
    CPPUNIT_TEST(_ChangeFileTitle);  
    CPPUNIT_TEST(_LogMultipleInstancesSupport);
    CPPUNIT_TEST_SUITE_END();
    
protected:

    // test methods...
    void _DirCreation();  // exception
    void _ChangeFileTitle(); // exception
    void _LogMultipleInstancesSupport(); // exception

    
private:
    
    
};



#endif // _FSTEST_H__