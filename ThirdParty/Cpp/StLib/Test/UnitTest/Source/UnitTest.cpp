/////////////////////////////////////////////////////////////////////////////////////////
// UnitTest.cpp
//
// Defines the entry point for the console application.
//////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"

#pragma warning(disable : 4514)
#pragma warning(disable : 4786)

// CppUnit Lib
#pragma warning(push, 3)
#pragma warning(disable : 4100)

#include <cppunit/CompilerOutputter.h>
#include <cppunit/TestResult.h>
#include <cppunit/TestResultCollector.h>
#include <cppunit/ui/text/TestRunner.h>
#include <cppunit/TextTestProgressListener.h>
#include <cppunit/BriefTestProgressListener.h>
#include <cppunit/extensions/TestFactoryRegistry.h>
#include <stdexcept>
#include <cppunit/extensions/HelperMacros.h>

#pragma warning ( default : 4100 )
#pragma warning(pop)


// CppUnit

// including suits...
#include "FsTest.h"
#include "StrTest.h"

CPPUNIT_TEST_SUITE_REGISTRATION(CFsTest);
CPPUNIT_TEST_SUITE_REGISTRATION(CStringTest);

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// Main entry point...
//

int 
main( int argc, char* argv[] )
{
    CPPUNIT_NS::TestResultCollector result;

    try
    {
        std::cout << 
            "-------------------------------------------------------------------------------"  
            <<  std::endl << "Running Stlib Unit test: "  <<  std::endl;
        
        // Retreive test path from command line first argument. Default to "" which resolve
        // to the top level suite.
        std::string testPath = (argc > 1) ? std::string(argv[1]) : std::string("");
    
        // Create the event manager and test controller
        CPPUNIT_NS::TestResult controller;

        // Add a listener that colllects test result
        controller.addListener( &result );        
    
        // Add a listener that print dots as test run.
        CPPUNIT_NS::TextTestProgressListener progress;
        controller.addListener( &progress );      
    
        // Add the top suite to the test runner
        CPPUNIT_NS::TestRunner runner;
        CPPUNIT_NS::TestFactoryRegistry& rFactRegistry = 
            CPPUNIT_NS::TestFactoryRegistry::getRegistry();
        runner.addTest(rFactRegistry.makeTest());   
    
        runner.run( controller, testPath );

        // std::cerr << std::endl;

        // Print test in a compiler compatible format.
        CPPUNIT_NS::CompilerOutputter outputter( &result, std::cout);
        outputter.write(); 
    }
    catch ( std::invalid_argument &e )  // Test path not resolved
    {
        std::cout << std::endl  << "ERROR: "  <<  e.what() << std::endl;
        std::cout  << " Failures !!!" << std::endl;
        return -1;
    }
    
    return result.wasSuccessful() ? 0 : -1;
}
