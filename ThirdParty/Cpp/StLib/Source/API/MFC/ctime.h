/////////////////////////////////////////////////////////////////////////////////////////
// ctime.h
//
// CTime definition. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CTIME_H_
#define __CTIME_H_

#if _MSC_VER >= 1400

#pragma warning( push, 3)

#pragma warning(disable: 4290)  // C++ Exception Specification ignored
#pragma warning(disable: 4701) // disable atlcoll.h(1012) warning C4701

#include <AtlBase.h>
#include <AtlTime.h>

#pragma warning(pop)


#else

#include <time.h>

//
// CTimeSpan and CTime
//

class CTimeSpan
{
public:
    // constructors
    NOTW CTimeSpan();
    NOTW CTimeSpan(time_t time);
    NOTW CTimeSpan(LONG lDays, int nHours, int nMins, int nSecs);

    NOTW CTimeSpan(const CTimeSpan& timeSpanSrc);
    NOTW const CTimeSpan& operator=(const CTimeSpan& timeSpanSrc);

    // attributes. Extract parts
    NOTW LONG GetDays() const;   // total # of days
    NOTW LONG GetTotalHours() const;
    NOTW int GetHours() const;
    NOTW LONG GetTotalMinutes() const;
    NOTW int GetMinutes() const;
    NOTW LONG GetTotalSeconds() const;
    NOTW int GetSeconds() const;

    // operations. Time math
    NOTW CTimeSpan operator-(CTimeSpan timeSpan) const;
    NOTW CTimeSpan operator+(CTimeSpan timeSpan) const;
    NOTW const CTimeSpan& operator+=(CTimeSpan timeSpan);
    NOTW const CTimeSpan& operator-=(CTimeSpan timeSpan);
    NOTW BOOL operator==(CTimeSpan timeSpan) const;
    NOTW BOOL operator!=(CTimeSpan timeSpan) const;
    NOTW BOOL operator<(CTimeSpan timeSpan) const;
    NOTW BOOL operator>(CTimeSpan timeSpan) const;
    NOTW BOOL operator<=(CTimeSpan timeSpan) const;
    NOTW BOOL operator>=(CTimeSpan timeSpan) const;

#ifdef _UNICODE
    // for compatibility with MFC 3.x
    CString Format(LPCSTR pFormat) const;
#endif
    CString Format(LPCTSTR pFormat) const;
    CString Format(UINT nID) const;

    // serialization
    //TODO: create serialization support
private:
    time_t m_timeSpan;
    friend class CTime;
};

//
// CTime class
//

class CTime
{
public:
    // constructors
    static CTime PASCAL GetCurrentTime();

    NOTW CTime();
    NOTW CTime(time_t time);
    NOTW CTime(int nYear, int nMonth, int nDay, int nHour, int nMin, int nSec,
        int nDST = -1);
    NOTW CTime(WORD wDosDate, WORD wDosTime, int nDST = -1);
    NOTW CTime(const CTime& timeSrc);

    NOTW CTime(const SYSTEMTIME& sysTime, int nDST = -1);
    NOTW CTime(const FILETIME& fileTime, int nDST = -1);
    NOTW const CTime& operator=(const CTime& timeSrc);
    NOTW const CTime& operator=(time_t t);

    // attributes
    NOTW struct tm* GetGmtTm(struct tm* ptm = NULL) const;
    NOTW struct tm* GetLocalTm(struct tm* ptm = NULL) const;
    NOTW BOOL GetAsSystemTime(SYSTEMTIME& timeDest) const;

    NOTW time_t GetTime() const;
    NOTW int GetYear() const;
    NOTW int GetMonth() const;       // month of year (1 = Jan)
    NOTW int GetDay() const;         // day of month
    NOTW int GetHour() const;
    NOTW int GetMinute() const;
    NOTW int GetSecond() const;
    NOTW int GetDayOfWeek() const;   // 1=Sun, 2=Mon, ..., 7=Sat

    // operations. Time math
    NOTW CTimeSpan operator-(CTime time) const;
    NOTW CTime operator-(CTimeSpan timeSpan) const;
    NOTW CTime operator+(CTimeSpan timeSpan) const;
    NOTW const CTime& operator+=(CTimeSpan timeSpan);
    NOTW const CTime& operator-=(CTimeSpan timeSpan);
    NOTW BOOL operator==(CTime time) const;
    NOTW BOOL operator!=(CTime time) const;
    NOTW BOOL operator<(CTime time) const;
    NOTW BOOL operator>(CTime time) const;
    NOTW BOOL operator<=(CTime time) const;
    NOTW BOOL operator>=(CTime time) const;

    // formatting using "C" strftime
    CString Format(LPCTSTR pFormat) const;
    CString FormatGmt(LPCTSTR pFormat) const;
    CString Format(UINT nFormatID) const;
    CString FormatGmt(UINT nFormatID) const;

#ifdef _UNICODE
    // for compatibility with MFC 3.x
    CString Format(LPCSTR pFormat) const;
    CString FormatGmt(LPCSTR pFormat) const;
#endif

    // serialization
    //TODO: create serialization support
private:
    time_t m_time;
};


// CTime and CTimeSpan

__inline CTimeSpan::CTimeSpan()
{ 
}

__inline CTimeSpan::CTimeSpan(time_t time)
{ 
    m_timeSpan = time; 
}
__inline CTimeSpan::CTimeSpan(LONG lDays, int nHours, int nMins, int nSecs)
{
    m_timeSpan = nSecs + 60* (nMins + 60* (nHours + 24* lDays)); 
}
__inline CTimeSpan::CTimeSpan(const CTimeSpan& timeSpanSrc)
{ 
    m_timeSpan = timeSpanSrc.m_timeSpan; 
}
__inline const CTimeSpan& CTimeSpan::operator=(const CTimeSpan& timeSpanSrc)
{ 
    m_timeSpan = timeSpanSrc.m_timeSpan; return *this; 
}

__inline LONG CTimeSpan::GetDays() const
{ 
    return (LONG)(m_timeSpan / (24*3600L)); 
}

__inline LONG CTimeSpan::GetTotalHours() const
{ 
    return (LONG)(m_timeSpan/3600); 
}

__inline int CTimeSpan::GetHours() const
{ 
    return (int)(GetTotalHours() - GetDays()*24); 
}

__inline LONG CTimeSpan::GetTotalMinutes() const
{ 
    return (LONG)(m_timeSpan/60); 
}

__inline int CTimeSpan::GetMinutes() const
{ 
    return (int)(GetTotalMinutes() - GetTotalHours()*60); 
}

__inline LONG CTimeSpan::GetTotalSeconds() const
{ 
    return (LONG)(m_timeSpan); 
}

__inline int CTimeSpan::GetSeconds() const
{ 
    return (int)(GetTotalSeconds() - GetTotalMinutes()*60); 
}

__inline CTimeSpan CTimeSpan::operator-(CTimeSpan timeSpan) const
{ 
    return CTimeSpan(m_timeSpan - timeSpan.m_timeSpan); 
}

__inline CTimeSpan CTimeSpan::operator+(CTimeSpan timeSpan) const
{ 
    return CTimeSpan(m_timeSpan + timeSpan.m_timeSpan); 
}

__inline const CTimeSpan& CTimeSpan::operator+=(CTimeSpan timeSpan)
{ 
    m_timeSpan += timeSpan.m_timeSpan; return *this; 
}

__inline const CTimeSpan& CTimeSpan::operator-=(CTimeSpan timeSpan)
{ 
    m_timeSpan -= timeSpan.m_timeSpan; return *this; 
}

__inline BOOL CTimeSpan::operator==(CTimeSpan timeSpan) const
{ 
    return m_timeSpan == timeSpan.m_timeSpan; 
}

__inline BOOL CTimeSpan::operator!=(CTimeSpan timeSpan) const
{ 
    return m_timeSpan != timeSpan.m_timeSpan; 
}

__inline BOOL CTimeSpan::operator<(CTimeSpan timeSpan) const
{ 
    return m_timeSpan < timeSpan.m_timeSpan; 
}

__inline BOOL CTimeSpan::operator>(CTimeSpan timeSpan) const
{ 
    return m_timeSpan > timeSpan.m_timeSpan; 
}

__inline BOOL CTimeSpan::operator<=(CTimeSpan timeSpan) const
{ 
    return m_timeSpan <= timeSpan.m_timeSpan; 
}

__inline BOOL CTimeSpan::operator>=(CTimeSpan timeSpan) const
{ 
    return m_timeSpan >= timeSpan.m_timeSpan; 
}


__inline CTime::CTime()
{ 
}

__inline CTime::CTime(time_t time)
{ 
    m_time = time; 
}

__inline CTime::CTime(const CTime& timeSrc)
{ 
    m_time = timeSrc.m_time; 
}

__inline const CTime& CTime::operator=(const CTime& timeSrc)
{ 
    m_time = timeSrc.m_time; return *this; 
}

__inline const CTime& CTime::operator=(time_t t)
{ 
    m_time = t; return *this; 
}

__inline time_t CTime::GetTime() const
{ 
    return m_time; 
}

__inline int CTime::GetYear() const
{ 
    return (GetLocalTm(NULL)->tm_year) + 1900; 
}

__inline int CTime::GetMonth() const
{ 
    return GetLocalTm(NULL)->tm_mon + 1; 
}

__inline int CTime::GetDay() const
{ 
    return GetLocalTm(NULL)->tm_mday; 
}

__inline int CTime::GetHour() const
{ 
    return GetLocalTm(NULL)->tm_hour; 
}

__inline int CTime::GetMinute() const
{ 
    return GetLocalTm(NULL)->tm_min; 
}

__inline int CTime::GetSecond() const
{ 
    return GetLocalTm(NULL)->tm_sec; 
}

__inline int CTime::GetDayOfWeek() const
{ 
    return GetLocalTm(NULL)->tm_wday + 1; 
}

__inline CTimeSpan CTime::operator-(CTime time) const
{ 
    return CTimeSpan(m_time - time.m_time); 
}

__inline CTime CTime::operator-(CTimeSpan timeSpan) const
{ 
    return CTime(m_time - timeSpan.m_timeSpan); 
}

__inline CTime CTime::operator+(CTimeSpan timeSpan) const
{ 
    return CTime(m_time + timeSpan.m_timeSpan); 
}

__inline const CTime& CTime::operator+=(CTimeSpan timeSpan)
{ 
    m_time += timeSpan.m_timeSpan; return *this; 
}

__inline const CTime& CTime::operator-=(CTimeSpan timeSpan)
{ 
    m_time -= timeSpan.m_timeSpan; return *this; 
}

__inline BOOL CTime::operator==(CTime time) const
{ 
    return m_time == time.m_time; 
}

__inline BOOL CTime::operator!=(CTime time) const
{ 
    return m_time != time.m_time; 
}

__inline BOOL CTime::operator<(CTime time) const
{ 
    return m_time < time.m_time; 
}

__inline BOOL CTime::operator>(CTime time) const
{ 
    return m_time > time.m_time; 
}

__inline BOOL CTime::operator<=(CTime time) const
{ 
    return m_time <= time.m_time; 
}

__inline BOOL CTime::operator>=(CTime time) const
{ 
    return m_time >= time.m_time; 
}

#endif

#endif //#define __CTIME_H_


