/////////////////////////////////////////////////////////////////////////////////////////
// perfmon.cpp
//
// perfomance monitor implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "perfmon.h"

// WARNING: phd.dll must be in your or system path (pdh stuff comes with Win NT Resource Kit)
#include <pdhmsg.h>
#pragma comment(lib, "pdh.lib")

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

using namespace QPerfomance;

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// helper functions
//

inline void VRF_PDH_STATUS(PDH_STATUS pdhStatus){ VRF_OS_ERROR(pdhStatus); } // exception

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CMonitor class
//

// constructor/desturctor
CMonitor::CMonitor() : m_hQuery(NULL), m_pca(NULL)
{
}

CMonitor::~CMonitor()
{
    PdhCloseQuery(m_hQuery);
    GlobalFree(m_pca);
}

// second level initialization
void CMonitor::Init(LPCTSTR lpcszCounterName) // exception
{
    ASSERT(m_hQuery == NULL); // init only once
    ASSERT_STRING(lpcszCounterName);

    // create and initialize a unique query structure that is used to manage the collection
    // of performance data.
    PDH_STATUS pdhStatus = PdhOpenQuery(0, 0, &m_hQuery);
    VRF_PDH_STATUS(pdhStatus); // exception

    m_pca = (HCOUNTER *)GlobalAlloc(GPTR, sizeof(HCOUNTER)); 
    ASSERT(m_pca != NULL);

    // add required counter, can be add several counters
    pdhStatus = PdhAddCounter(m_hQuery, lpcszCounterName, 0, m_pca);
    VRF_PDH_STATUS(pdhStatus); // exception

    pdhStatus = PdhCollectQueryData(m_hQuery); // must prime the pump
    VRF_PDH_STATUS(pdhStatus); // exception
}

// selectors
long CMonitor::GetLong() // exception
{
    PDH_FMT_COUNTERVALUE fmtValue = _GetValue(PDH_FMT_LONG); // exception
    return fmtValue.longValue;
}

INT64 CMonitor::GetINT64() // exception
{
    PDH_FMT_COUNTERVALUE fmtValue = _GetValue(PDH_FMT_LARGE); // exception
    return fmtValue.largeValue;
}

double CMonitor::GetDouble() // exception
{
    PDH_FMT_COUNTERVALUE fmtValue = _GetValue(PDH_FMT_DOUBLE); // exception
    return fmtValue.doubleValue;
}

LPCTSTR CMonitor::GetString() // exception
{
    NOT_TESTED1(_PAVEL_); // never tested

#ifdef UNICODE
    PDH_FMT_COUNTERVALUE fmtValue = _GetValue(PDH_FMT_UNICODE); // exception
    return fmtValue.WideStringValue;

#else // ANSI
    PDH_FMT_COUNTERVALUE fmtValue = _GetValue(PDH_FMT_ANSI); // exception
    return fmtValue.AnsiStringValue;

#endif // ANSI
}

// helpers
PDH_FMT_COUNTERVALUE CMonitor::_GetValue(DWORD dwFlag) // exception
{
    ASSERT(m_hQuery != NULL); // call init the first
    ASSERT(m_pca != NULL); // init had to allocated counter pointer
    ASSERT(*m_pca);

    // collect the current raw data value for our counter and updates the status code of 
    // the counter
    PDH_STATUS pdhStatus = PdhCollectQueryData(m_hQuery); // get the current data
    VRF_PDH_STATUS(pdhStatus); // exception

    DWORD dummy;
    PDH_FMT_COUNTERVALUE fmtValue;

    // format it
    pdhStatus = PdhGetFormattedCounterValue(*m_pca, dwFlag, &dummy, &fmtValue);
    VRF_PDH_STATUS(pdhStatus); // exception

    return fmtValue;
}

namespace
{
struct SUsedPdhStatus
{
    PDH_STATUS m_pdhStatus;
    LPCTSTR m_lpcszDesc; // description of the error
};
} // namespace

// TODO: write more user friendly status description
static const SUsedPdhStatus s_aPdhStatus[] =
{
    { ERROR_SUCCESS,                  _T("Success") },
    { PDH_INVALID_ARGUMENT,           _T("PDH_INVALID_ARGUMENT") },
    { PDH_INVALID_HANDLE,             _T("PDH_INVALID_HANDLE") },
    { PDH_INVALID_DATA,               _T("PDH_INVALID_DATA") },
    { PDH_CSTATUS_VALID_DATA,         _T("PDH_CSTATUS_VALID_DATA") },
    { PDH_CSTATUS_NEW_DATA,           _T("PDH_CSTATUS_NEW_DATA") },
    { PDH_CSTATUS_NO_MACHINE,         _T("PDH_CSTATUS_NO_MACHINE") },
    { PDH_CSTATUS_NO_INSTANCE,        _T("PDH_CSTATUS_NO_INSTANCE") },
    { PDH_MORE_DATA,                  _T("PDH_MORE_DATA") },
    { PDH_CSTATUS_ITEM_NOT_VALIDATED, _T("PDH_CSTATUS_ITEM_NOT_VALIDATED") },
    { PDH_RETRY,                      _T("PDH_RETRY") },
    { PDH_NO_DATA,                    _T("PDH_NO_DATA") },
    { PDH_CALC_NEGATIVE_DENOMINATOR,  _T("PDH_CALC_NEGATIVE_DENOMINATOR") },
    { PDH_CALC_NEGATIVE_TIMEBASE,     _T("PDH_CALC_NEGATIVE_TIMEBASE") },
    { PDH_CALC_NEGATIVE_VALUE,        _T("PDH_CALC_NEGATIVE_VALUE") },
    { PDH_DIALOG_CANCELLED,           _T("PDH_DIALOG_CANCELLED") },
    { PDH_END_OF_LOG_FILE,            _T("PDH_END_OF_LOG_FILE") },
    { PDH_CSTATUS_NO_OBJECT,          _T("PDH_CSTATUS_NO_OBJECT") },
    { PDH_CSTATUS_NO_COUNTER,         _T("PDH_CSTATUS_NO_COUNTER") },
    { PDH_CSTATUS_INVALID_DATA,       _T("PDH_CSTATUS_INVALID_DATA") },
    { PDH_MEMORY_ALLOCATION_FAILURE,  _T("PDH_MEMORY_ALLOCATION_FAILURE") },
    { PDH_INVALID_HANDLE,             _T("PDH_INVALID_HANDLE") },
    { PDH_INVALID_ARGUMENT,           _T("PDH_INVALID_ARGUMENT") },
    { PDH_FUNCTION_NOT_FOUND,         _T("PDH_FUNCTION_NOT_FOUND") },
    { PDH_CSTATUS_NO_COUNTERNAME,     _T("PDH_CSTATUS_NO_COUNTERNAME") },
    { PDH_CSTATUS_BAD_COUNTERNAME,    _T("PDH_CSTATUS_BAD_COUNTERNAME") },
    { PDH_INVALID_BUFFER,             _T("PDH_INVALID_BUFFER") },
    { PDH_INSUFFICIENT_BUFFER,        _T("PDH_INSUFFICIENT_BUFFER") },
    { PDH_CANNOT_CONNECT_MACHINE,     _T("PDH_CANNOT_CONNECT_MACHINE") },
    { PDH_INVALID_PATH,               _T("PDH_INVALID_PATH") },
    { PDH_INVALID_INSTANCE,           _T("PDH_INVALID_INSTANCE") },
    { PDH_INVALID_DATA,               _T("PDH_INVALID_DATA") },
    { PDH_NO_DIALOG_DATA,             _T("PDH_NO_DIALOG_DATA") },
    { PDH_CANNOT_READ_NAME_STRINGS,   _T("PDH_CANNOT_READ_NAME_STRINGS") },
    { PDH_LOG_FILE_CREATE_ERROR,      _T("PDH_LOG_FILE_CREATE_ERROR") },
    { PDH_LOG_FILE_OPEN_ERROR,        _T("PDH_LOG_FILE_OPEN_ERROR") },
    { PDH_LOG_TYPE_NOT_FOUND,         _T("PDH_LOG_TYPE_NOT_FOUND") },
    { PDH_NO_MORE_DATA,               _T("PDH_NO_MORE_DATA") },
    { PDH_ENTRY_NOT_IN_LOG_FILE,      _T("PDH_ENTRY_NOT_IN_LOG_FILE") },
    { PDH_DATA_SOURCE_IS_LOG_FILE,    _T("PDH_DATA_SOURCE_IS_LOG_FILE") },
    { PDH_DATA_SOURCE_IS_REAL_TIME,   _T("PDH_DATA_SOURCE_IS_REAL_TIME") },
    { PDH_UNABLE_READ_LOG_HEADER,     _T("PDH_UNABLE_READ_LOG_HEADER") },
    { PDH_FILE_NOT_FOUND,             _T("PDH_FILE_NOT_FOUND") },
    { PDH_FILE_ALREADY_EXISTS,        _T("PDH_FILE_ALREADY_EXISTS") },
    { PDH_NOT_IMPLEMENTED,            _T("PDH_NOT_IMPLEMENTED") },
    { PDH_STRING_NOT_FOUND,           _T("PDH_STRING_NOT_FOUND") },
    { PDH_UNABLE_MAP_NAME_FILES,      _T("PDH_UNABLE_MAP_NAME_FILES") },
    { PDH_UNKNOWN_LOG_FORMAT,         _T("PDH_UNKNOWN_LOG_FORMAT") },
    { PDH_UNKNOWN_LOGSVC_COMMAND,     _T("PDH_UNKNOWN_LOGSVC_COMMAND") },
    { PDH_LOGSVC_QUERY_NOT_FOUND,     _T("PDH_LOGSVC_QUERY_NOT_FOUND") },
    { PDH_LOGSVC_NOT_OPENED,          _T("PDH_LOGSVC_NOT_OPENED") }
};

// consts
static const TCHAR s_szUnknownStatus[] = _T("Unknown status code");

// helpers
LPCTSTR CMonitor::GetStatusDesc(PDH_STATUS pdhStatus)
{
    for ( UINT32 nI = 0; nI < COUNTOF(s_aPdhStatus); nI++)
    {
        // TODO: use FormatMessage API to get more friendly description of the status code

        if ( s_aPdhStatus[nI].m_pdhStatus == pdhStatus )
            return s_aPdhStatus[nI].m_lpcszDesc;
    }

    return s_szUnknownStatus; // return general description of unknown status code
}

