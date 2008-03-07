/////////////////////////////////////////////////////////////////////////////////////////
// OleTimeH.h
//
// COleDateTime helpers
/////////////////////////////////////////////////////////////////////////////////////////


NOTW bool Time2OleTime(const CTime& tmSrc, COleDateTime* pDesc);
NOTW bool OleTime2Time(const COleDateTime& tmSrc, CTime* pDesc);

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// inline helpers
//

inline bool Time2OleTime(const CTime& tmSrc, COleDateTime* pDesc)
{
    ASSERT_ADDRESS(pDesc, COleDateTime);

    time_t tt = tmSrc.GetTime();
    COleDateTime tmOle = tt;

    if ( tmOle.GetStatus() == COleDateTime::invalid )
        return false;

    *pDesc = tmOle;
    return true;
}

inline bool OleTime2Time(const COleDateTime& tmSrc, CTime* pDesc)
{
    ASSERT(tmSrc.GetStatus() == COleDateTime::valid);
    ASSERT_ADDRESS(pDesc, CTime);

    SYSTEMTIME tmSys;
    if ( !tmSrc.GetAsSystemTime(tmSys) )
        return false; // it seems tmSrc is invalid

    *pDesc = tmSys;
    return true;
}


