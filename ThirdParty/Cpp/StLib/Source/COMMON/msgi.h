/////////////////////////////////////////////////////////////////////////////////////////
// msgi.h
//
// message interface
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __MSGI_H_
#define __MSGI_H_

// forward declaration
class CMsgVisitor;

//
// CMsgTarget class
//

class CMsgTarget
{
public:
    // main interface
    virtual NOTW bool Visit(CMsgVisitor* pVisitor) = 0; // returns false if visit was
        // unsuccessful
};

//
// CMsgSource class
//

class CMsgSource
{
public:
    // main interface
    virtual NOTW bool Connect(CMsgTarget* pMsg) = 0;
};

//
// CMsgTargetL class
//
// lite message target implementation (just for easy call of visitor)

template<class TClass>
class CMsgTargetL : public CMsgTarget
{
public:
    // CMsgTarget interface
    virtual NOTW bool Visit(CMsgVisitor* pVisitor)
    {
        ASSERT_ADDRESS(pVisitor, CMsgVisitor);
        return pVisitor->Visit(static_cast<TClass*>(this)); // must be derived
    }
};

#endif // __MSGI_H_

