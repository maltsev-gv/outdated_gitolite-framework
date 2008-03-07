/////////////////////////////////////////////////////////////////////////////////////////////
// assertex.h
//
// Extended assert macros
/////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __ASSERTEX_H_
#define __ASSERTEX_H_

#include "validadrs.h"
#include "validfunc.h"

// more standarts ASSERTs
#define ASSERT_CODE(pCode) \
    ASSERT(((pCode) != NULL) && IsValidCode(pCode))
#define ASSERT_ADDRESS(pVal, className) \
    ASSERT(((pVal) != NULL) && IsValidAddress((pVal), sizeof(className)))
#define ASSERT_ARRAY_ADDRESS(pArray, className, nItems)\
    ASSERT(((pArray) != NULL && nItems != 0) && IsValidAddress(pArray, nItems * sizeof(className)))

// null asserts
#define ASSERT_CODE_OR_NULL(pCode)\
    ASSERT(((pCode) == NULL) || IsValidCode(pCode))
#define ASSERT_ADDRESS_OR_NULL(pVal, className) \
    ASSERT(((pVal) == NULL) || IsValidAddress((pVal), sizeof(className)))
#define ASSERT_ARRAY_ADDRESS_OR_NULL(pArray, className, nItems)\
    ASSERT(((pArray) == NULL && nItems == 0) || IsValidAddress(pArray, nItems * sizeof(className)))

// read only asserts
#define ASSERT_ADDRESS_RONLY(pVal, className) \
    ASSERT(((pVal) != NULL) && IsValidAddress((pVal), sizeof(className), FALSE))
#define ASSERT_ARRAY_ADDRESS_RONLY(pArray, className, nItems)\
    ASSERT(((pArray) != NULL && nItems != 0) && IsValidAddress(pArray, nItems * sizeof(className), FALSE))
#define ASSERT_ARRAY_ADDRESS_OR_NULL_RONLY(pArray, className, nItems)\
    ASSERT(((pArray) == NULL && nItems == 0) || IsValidAddress(pArray, nItems * sizeof(className),FALSE))

// specific assertion
#define ASSERT_STRING(pString) ASSERT(IsValidString(pString))
#define ASSERT_STRING_OR_NULL(pString) ASSERT(((pString) == NULL) || IsValidString(pString))

#define ASSERT_CP(cp) ASSERT(!cp.IsNull())
#ifdef _W64
#define ASSERT_THIS() ASSERT((UINT_PTR)this != 0 && (UINT_PTR)this != 0xcccccccccccccccc)
#else
#define ASSERT_THIS() ASSERT((UINT_PTR)this != 0 && (UINT_PTR)this != 0xcccccccc)
#endif
#define ASSERT_WINDOW(hWnd) ASSERT(::IsWindow(hWnd))

#define ASSERT_FILE(pFileName) ASSERT(IsFile(pFileName, QFileAccess::existence))
#define ASSERT_FILE_RONLY(pFileName) ASSERT(IsFile(pFileName, QFileAccess::existence | QFileAccess::read) )

// help macros
#define COUNTOF(X) (sizeof(X)/sizeof(X[0]))

#ifdef _DEBUG
#define DBG_CODE(line) line
#else
#define DBG_CODE(line)
#endif //_DEBUG

#ifdef _DEBUG
inline void NULL_OP() {}
#else
#define NULL_OP()
#endif //_DEBUG

#define NOT_USED(x) x

#endif // __ASSERTEX_H_



