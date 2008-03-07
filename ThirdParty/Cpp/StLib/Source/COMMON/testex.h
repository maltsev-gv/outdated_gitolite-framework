/////////////////////////////////////////////////////////////////////////////////////////
// testex.h
//
// Exception test helpers
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __TESTEX_H_
#define __TESTEX_H_

// forward declaration
class CTestExControl;

class CSmplTestException;
class COrderTestException;
class CRndTestException;

//
// define THROW_TEST_EXCEPTION macro. WARNING: before using this macro, any test exception 
// factory must be defined. Asserts if none of factories is not defined

#define THROW_TEST_EXCEPTION() CTestExControl::TryToThrow()

//
// define test exception factories. WARNING: you must define one and only one of this macros
// before using of any test exceptions. If you don't want to use these macros then you must
// create one instance of the test exception implementation and one instance of test exception
// control (you must be sure that test control is created after the test exception implementation)

#define DECLARE_SMPL_TESTEX_FACTORY() static CSmplTestException s_ex; CTestExControl ex_ctrl(&s_ex);
#define DECLARE_ORDER_TESTEX_FACTORY() static COrderTestException s_ex; CTestExControl ex_ctrl(&s_ex);
#define DECLARE_RND_TESTEX_FACTORY(EX_LIMIT) static CRndTestException s_ex(EX_LIMIT); CTestExControl ex_ctrl(&s_ex);

//
// define BEGIN_TEST_EXCEPTIONS macro
//
// commands between these macroes are being executed while any test exception is thrown. Be
// carefull because if test is written incorrectly then you may get in an infinite loop. In 
// this case better to modify bExDone manually with true value. These macroes are very useful
// to use together with order test exception

#define BEGIN_TEST_EXCEPTIONS() \
    bool bExDone = false; /*true if test of exceptions is done*/\
    while ( !bExDone ) \
    {\
TRY\
{\

//
// define END_TEST_EXCEPTIONS macro
//

#define END_TEST_EXCEPTIONS() \
    bExDone = true; /*if we reach this line then test of exceptions was done*/ \
}\
END_TRY \
    }

//
// CTestExceptionI class
//

class CTestExceptionI
{
public:
    // main interface
    virtual void Throw() = 0; // exception. If some conditions are not accomplished then an
        // exception woun't be thrown. Therefore don't rely on fact that each call of this
        // function throws the the exception
};

//
// CTestExControl class. Must be only an instance of such class. WARNING_MT; use the instance
// of the test control to get mt-safe access to test exception implementation

class CTestExControl
{
public:
    // constructor/destructr
    NOTW CTestExControl(CTestExceptionI* pEx); // asserts if there is more than a instance
    NOTW ~CTestExControl();

    // implementation. Throws an exception if all conditions were accomplished. In fact
    // throws the memory exception. Asserts if instance of this class is not created at all
    // The function calls Lock/Unlock methods inside therefore you don't have to call these
    // methods to support mt-safe
    static void TryToThrow(); // exception

    // mt-safe support
    static NOTW bool Lock();
    static NOTW bool UnLock();

private:
    CTestExceptionI* m_pEx;
    CCriticalSection m_guard; // mt-safe

    static CTestExControl* m_pOnly;
};

//
// CSmplTestException class. Simple implementation of test exception. WARNING_MT: not mt-safe
// don't use it on multi-threads without mt-safe guard

class CSmplTestException : public CTestExceptionI
{
public:
    // constructor/destructor
    NOTW CSmplTestException() {} // by default counter is set to 0
    NOTW ~CSmplTestException() {}

    // CTestExceptionI interface
    virtual void Throw(); // exception. Throws an exception if inner counter is equal to 0.
        // If counter is not equal to 0 then it's reduced by 1. Before throwing test
        // exception counter is set to start value. You can affect the counter changing
        // start counter value or inner counter directly, during debugging

private:
     static int m_nEx; // inner counter. May be changed manually during debugging
     static int m_nExStart; // start counter value. May be changed manually during debugging
};

//
// COrderTestException class. Order test exeception implementation. WARNING_MT: not mt-safe
// don't use it on multi-threads without mt-safe guard

class COrderTestException : public CTestExceptionI
{
public:
    // constructor/destructor
    NOTW COrderTestException() {}
    NOTW ~COrderTestException() {}

    // CTestExceptionI interface
    virtual void Throw(); // exception. Throws an exception if current exception number is
        // equal to defined limit. After that limit is increased by 1

private:
    static int m_nEx; // if it's equal to 0 then test exception is throws
    static int m_nExLimit; // defines exception limit
};

//
// CRndTestException class
//
// it can be usefull for testing of COM stability and memory leaks. It could be also very 
// helpful to use this class together with any stress test. WARNING_MT: not mt-safe don't
// use it on multi-threads without mt-safe guard

class CRndTestException : public CTestExceptionI
{
public:
    // constructor/destructor
    NOTW CRndTestException(int nMaxExLimit);
    NOTW ~CRndTestException();

    // CTestExceptionI interface
    virtual void Throw(); // exception. Throws an exception if current exception number is
        // equal to defined limit. After that limit is increased by 1

private:
    static int m_nEx; // if it's equal to 0 then test exception is thrown
    static int m_nMaxExLimit; // defines lmit for random test exceptions
};

#endif //__TESTEX_H_

