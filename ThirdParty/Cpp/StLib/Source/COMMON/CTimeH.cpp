/////////////////////////////////////////////////////////////////////////////////////////
// CTimeH.cpp
//
// implementation CTime helpers
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "CTimeH.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


// error descriptions. TODO: get strings from resource
static const TCHAR gs_szTIME_FORMAT_ERROR[] = _T("Invalid time format");

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// local helpers
//

inline void VRF_TIME_FORMAT(BOOL bRes)
{
    if ( !bRes )
        ThrowException(gs_szTIME_FORMAT_ERROR); // exception
}


/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// helpers implementation...
//
void __GetSubString(TCHAR tcDelim, CString* pStr, CString* pRes) // exception
{
    ASSERT_STRING(*pStr);
    ASSERT_ADDRESS(pStr, CString);
    ASSERT_ADDRESS(pRes, CString);

    int nPos = pStr->Find(tcDelim);
    VRF_TIME_FORMAT(nPos >= 0); // exception

    *pRes = pStr->Left(nPos); // exception
    pRes->TrimLeft();
    pRes->TrimRight();

    *pStr = pStr->Mid(nPos + 1); // exception
    pStr->TrimLeft();
}

// convert string in following format 2004-10-26 12:00:01 in the date format
void __Str2Time(LPCTSTR lpcszTime, CTime* pRes) // exception
{
    ASSERT_STRING(lpcszTime);
    ASSERT_ADDRESS(pRes, CTime);

    CString strTime = lpcszTime; // exception
    strTime.TrimLeft();

    // get year
    CString strYear;
    __GetSubString(_T('-'), &strTime, &strYear); // exception

    // get month
    CString strMonth;
    __GetSubString(_T('-'), &strTime, &strMonth); // exception

    // get day
    CString strDay;
    __GetSubString(_T(' '), &strTime, &strDay); // exception

    // get hour
    CString strHour;
    __GetSubString(_T(':'), &strTime, &strHour); // exception

    // get sec
    CString strMin;
    __GetSubString(_T(':'), &strTime, &strMin); // exception

    CString strSec = strTime; // the rest is sec
    strSec.TrimRight();

    int nYear = _ttoi(strYear);
    VRF_TIME_FORMAT(nYear >= 1900); // exception

    int nMonth = _ttoi(strMonth);
    VRF_TIME_FORMAT(nMonth >= 1 && nMonth <= 12); // exception

    int nDay = _ttoi(strDay);
    VRF_TIME_FORMAT(nDay >= 1 && nDay <= 31); // exception

    int nHour = _ttoi(strHour);
    VRF_TIME_FORMAT(nHour >= 0 && nHour <= 24); // exception

    int nMin = _ttoi(strMin);
    VRF_TIME_FORMAT(nMin >= 0 && nMin <= 60); // exception

    int nSec = _ttoi(strSec);
    VRF_TIME_FORMAT(nSec >= 0 && nSec <= 60); // exception

    CTime tmRes(nYear, nMonth, nDay, nHour, nMin, nSec);
    *pRes = tmRes;
}

