/////////////////////////////////////////////////////////////////////////////////////////
// runnablei.h
//
// runnable interface declaration
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __RUNNABLEI_H_
#define __RUNNABLEI_H_

//
// CRunnableI class
//

class CRunnableI
{
public:
    // main interface. When an object implementing interface Runnable is used to create a
    // thread, starting the thread causes the object's run method to be called in that
    // separately executing thread
    virtual NOTW bool Run() = 0; // returns false in case of any error
};

//
// CRunnableExI class
//

class CRunnableExI : public CRunnableI
{
public:
    // main interface. Implement this method if your object, running on a different thread,
    // must support soft abortion
    virtual NOTW void Abort() = 0; // can be called several times (maybe called even for
        // already terminated object)
};

//
// CRunnableT class
//

template<class T>
class CRunnableT
{
public:
    // main interface
    virtual NOTW bool Run(const T& data) = 0; // returns false in case of any error
};

#endif // __RUNNABLEI_H_



