/////////////////////////////////////////////////////////////////////////////////////////
// tmrange.h
//
// time range implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __TMRANGE_H_
#define __TMRANGE_H_

//
// CTimeRange class
//

class CTimeRange
{
public:
    // constructor/destructor
    NOTW CTimeRange();
    NOTW ~CTimeRange();

    // third level initialization
    NOTW void SetFrom(const CTime& tmFrom);
    NOTW void SetTo(const CTime& tmTo);

    // selectors
    NOTW bool GetFrom(CTime* pFrom) const; // returns false if's not defined
    NOTW bool GetTo(CTime* pTo) const; // returns false if's not defined

    // implementation
    NOTW bool IsEmpty() const; // returns true if From or To is inited
    NOTW bool IsInRange(const CTime& tmTime) const; // returns false if From and To is not
        // defined. If From or To is not defined then +/- time infinity is used

private:
    bool m_bTimeFrom;
    CTime m_tmFrom; // from mask

    bool m_bTimeTo;
    CTime m_tmTo; // to mask
};

#endif //__TMRANGE_H_
