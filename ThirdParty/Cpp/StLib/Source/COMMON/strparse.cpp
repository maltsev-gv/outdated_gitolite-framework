/////////////////////////////////////////////////////////////////////////////////////////
// strparse.cpp
//
// string parsers implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "strparse.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif // _DEBUG

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CStringParser class
//

// constructor/destructor
CStringParser::CStringParser(LPCTSTR pData)
{
    ASSERT_STRING(pData);
    ASSERT_ARRAY_ADDRESS(pData, TCHAR, _tcslen(pData) + 2); // +2 terminators, at least
    m_pData = pData;
}

CStringParser::~CStringParser()
{
}

void CStringParser::GetHead(LPCTSTR* ppHead)
{
    ASSERT_ADDRESS(ppHead, LPCTSTR);

    if ( _IsEOS(m_pData) )
        *ppHead = NULL; // end of string

    else
        *ppHead = m_pData;
}

void CStringParser::GetNext(LPCTSTR* ppNext)
{
    ASSERT_STRING(*ppNext);
    ASSERT_ARRAY_ADDRESS(*ppNext, TCHAR, _tcslen(*ppNext) + 2); // +2 terminators, at least
    ASSERT_ADDRESS(ppNext, LPCTSTR);

    LPCTSTR pTemp = *ppNext;

    while( pTemp[0] != _T('\0') )
         pTemp++;

    if ( _IsEOS(pTemp) )
        *ppNext = NULL; // end of string

    else
        *ppNext = ++pTemp;
}

// helper
bool CStringParser::_IsEOS(LPCTSTR pData)
{
    ASSERT_STRING(pData);
    ASSERT_ARRAY_ADDRESS(pData, TCHAR, _tcslen(pData) + 2); // +2 terminators, at least

    if ( _T('\0') == pData[0] && _T('\0') == pData[1] )
        return true;

    return false;
}

