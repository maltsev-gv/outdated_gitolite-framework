/////////////////////////////////////////////////////////////////////////////////////////
// coletime.h
//
// COleDateTime inline. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __COLETIME_INL_
#define __COLETIME_INL_

// constructors
inline COleDateTime::COleDateTime()
{
    m_dt = 0;
    SetStatus(valid);
}

inline COleDateTime::COleDateTime(const COleDateTime& dateSrc)
{
    m_dt = dateSrc.m_dt;
    m_status = dateSrc.m_status;
}

inline COleDateTime::COleDateTime(const VARIANT& varSrc)
{
    *this = varSrc;
}

inline COleDateTime::COleDateTime(DATE dtSrc)
{
    m_dt = dtSrc;
    SetStatus(valid);
}

inline COleDateTime::COleDateTime(time_t timeSrc)
{
    *this = timeSrc;
}

inline COleDateTime::COleDateTime(const SYSTEMTIME& systimeSrc)
{
    *this = systimeSrc;
}

inline COleDateTime::COleDateTime(const FILETIME& filetimeSrc)
{
    *this = filetimeSrc;
}

inline COleDateTime::COleDateTime(int nYear, int nMonth, int nDay, int nHour, int nMin,
                                  int nSec)
{
    SetDateTime(nYear, nMonth, nDay, nHour, nMin, nSec);
}

inline COleDateTime::COleDateTime(WORD wDosDate, WORD wDosTime)
{
    m_status = DosDateTimeToVariantTime(wDosDate, wDosTime, &m_dt) ? valid : invalid;
}

// time status support
inline COleDateTime::DateTimeStatus COleDateTime::GetStatus() const
{
    return m_status;
}

inline void COleDateTime::SetStatus(DateTimeStatus status)
{
    m_status = status;
}

// overload operators
inline const COleDateTime& COleDateTime::operator=(const COleDateTime& dateSrc)
{
    m_dt = dateSrc.m_dt;
    m_status = dateSrc.m_status;
    return *this;
}

inline BOOL COleDateTime::operator==(const COleDateTime& date) const
{
    return (m_status == date.m_status && m_dt == date.m_dt);
}

inline BOOL COleDateTime::operator!=(const COleDateTime& date) const
{
    return (m_status != date.m_status || m_dt != date.m_dt);
}

inline COleDateTime::operator DATE() const
{
    return m_dt;
}

inline int COleDateTime::SetDate(int nYear, int nMonth, int nDay)
{
    return SetDateTime(nYear, nMonth, nDay, 0, 0, 0);
}

inline int COleDateTime::SetTime(int nHour, int nMin, int nSec)
{
    // set date to zero date - 12/30/1899
    return SetDateTime(1899, 12, 30, nHour, nMin, nSec);
}

#endif // __COLETIME_INL_
