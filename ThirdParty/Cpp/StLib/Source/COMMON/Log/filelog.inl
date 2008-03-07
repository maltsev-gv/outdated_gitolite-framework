/////////////////////////////////////////////////////////////////////////////////////////
// filelog.inl
//
// CFileLog's inline functions definition
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __FILELOG_INL_
#define __FILELOG_INL_


template <class T>
__inline NOTW bool Log(const T& obj, CFileLog& rFileLog)
{
    return rFileLog.Log( &rObj, sizeof(rObj));
}

template <>
__inline NOTW bool Log<LPCTSTR>(const LPCTSTR& rszInfo, CFileLog& rFileLog)
{
    return rFileLog.Log(rszInfo);
}   

template <>
__inline NOTW bool Log<CTime>(const CTime& rTime, CFileLog& rFileLog)
{
    return rFileLog.Log(rTime);
}


#endif // __FILELOG_INL_

