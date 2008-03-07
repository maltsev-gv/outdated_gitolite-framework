/////////////////////////////////////////////////////////////////////////////////////////
// threadi.h
//
// thread interface
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __THREADI_H_
#define __THREADI_H_

// forward declaration
class CRunnableI;
class CRunnableExI;

//
// CThreadI class
//

class CThreadI
{
public:
    // main interface
    virtual ~CThreadI(){};
    virtual NOTW bool Process(CRunnableI* pObject) = 0;
};


//
// CThreadExI class
//

class CThreadExI
{
public:
    // main interface
    virtual ~CThreadExI(){}
    virtual NOTW bool Process(CRunnableExI* pObject) = 0;
    virtual NOTW bool Abort() = 0; // asserts if process was not called before
};

#endif // __THREADI_H_



