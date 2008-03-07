/////////////////////////////////////////////////////////////////////////////////////////
// strparse.h
//
// string parsers implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __STRPARSE_H_
#define __STRPARSE_H_

//
// CStringParser class
//

class CStringParser
{
public:
    // constructor/destructor
    NOTW CStringParser(LPCTSTR pData); // WARNING: the pointer is stored inside
    NOTW ~CStringParser();

    // implementation
    NOTW void GetHead(LPCTSTR* ppHead);
    NOTW void GetNext(LPCTSTR* ppNext);

private:
    // helper
    NOTW bool _IsEOS(LPCTSTR lpcszData); // returns true if it points to end of string

private:
    LPCTSTR m_pData;
};

#endif //__STRPARSE_H_

