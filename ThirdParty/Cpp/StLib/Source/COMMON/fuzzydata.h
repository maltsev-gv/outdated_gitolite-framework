/////////////////////////////////////////////////////////////////////////////////////////
// fuzzydata.h
//
// fuzzy data interface
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __FUZZYDATA_H_
#define __FUZZYDATA_H_

#include <unknwn.h>
#include <urli.h>

// type declaration
typedef UINT32 CFuzzyID;

// forward declaration
class CFuzzyDataVisitor;

//
// CFuzzyData class
//

class CFuzzyData
{
public:
    // virtual destructor
    virtual NOTW ~CFuzzyData(){}

    // main interface
    virtual NOTW CFuzzyID GetTypeID() const = 0;
    virtual NOTW BOOL Visit(CFuzzyDataVisitor* pVisitor) = 0; // returns FALSE if visit was
        // unsuccessful
};

//
// CFuzzyDataL class
//

template<class TClass, class TType>
class CFuzzyDataL : public CFuzzyData
{
public:
    virtual NOTW BOOL Visit(CFuzzyDataVisitor* pVisitor);
    static NOTW BOOL ConvertToType(CFuzzyData* pInType, TClass** ppOutType);

    // specific interface
    virtual NOTW TType GetData() const = 0;
};

// CFuzzyData interface implementation
template<class TClass, class TType>
BOOL CFuzzyDataL<TClass, TType>::Visit(CFuzzyDataVisitor* pVisitor)
{
    ASSERT_ADDRESS(pVisitor, CFuzzyDataVisitor);
    return pVisitor->Visit(static_cast<TClass*>(this)); // must be derived
}

template<class TClass, class TType>
/*static*/ BOOL CFuzzyDataL<TClass, TType>::ConvertToType(CFuzzyData* pInType,
                                                          TClass** ppOutType)
{
    ASSERT_ADDRESS(pInType, CFuzzyData);
    ASSERT_ADDRESS(ppOutType, TClass*);

    if ( pInType->GetTypeID() == TClass::StGetTypeID() )
    {
       ASSERT_ADDRESS(pInType, TClass);
       *ppOutType = static_cast<TClass*>(pInType);
       return TRUE;
    }

    else
       return FALSE;
}

//
// DEFINE_FUZZY_DATA macro
//

#define DEFINE_FUZZY_DATA(CLASS_NAME, CLASS_ID, TYPE)\
class CLASS_NAME : public CFuzzyDataL<CLASS_NAME, TYPE>\
{\
public:\
    static NOTW CFuzzyID StGetTypeID() { return CLASS_ID; }\
    virtual NOTW CFuzzyID GetTypeID() const { return StGetTypeID(); }\
};

//
// CStringFData class
//

DEFINE_FUZZY_DATA(CStringFData, 0, LPCTSTR);

//
// CUINT32FData class
//

DEFINE_FUZZY_DATA(CUINT32FData, 1, UINT32);

//
// CDoubleFData class
//

DEFINE_FUZZY_DATA(CDoubleFData, 2, double);

//
// CLPUnknownFData class
//

DEFINE_FUZZY_DATA(CLPUnknownFData, 3, LPUNKNOWN);

//
// CUrlFData class
//

typedef const CP<CUrlI<CFuzzyData> > TFuzzyUrl;

DEFINE_FUZZY_DATA(CUrlFData, 4, TFuzzyUrl);

//
// CFuzzyDataVisitor class
//

class CFuzzyDataVisitor
{
public:
    virtual NOTW BOOL Visit(CStringFData* pData) = 0;
    virtual NOTW BOOL Visit(CUINT32FData* pData) = 0;
    virtual NOTW BOOL Visit(CDoubleFData* pData) = 0;
    virtual NOTW BOOL Visit(CLPUnknownFData* pData) = 0;
    virtual NOTW BOOL Visit(CUrlFData* pData) = 0;
};

#endif // __FUZZYDATA_H_
