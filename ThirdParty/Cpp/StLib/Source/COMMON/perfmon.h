/////////////////////////////////////////////////////////////////////////////////////////
// perfmon.h
//
// perfomance monitor implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __PERFMON_H_
#define __PERFMON_H_

// system
#pragma warning(push)
#pragma warning(disable: 4201) // disable warning of nonstandard extension used
#include <pdh.h> 
#pragma warning(pop)

namespace QPerfomance
{
//
// CMonitor class
//
// implementation of this class based on R. Anderson's class from MSDN: [Finding Leaks 
// and Bottlenecks with a Windows NT PerfMon COM Object, January 1999]

// forward declaration
class CQuery;

class CMonitor
{
public:
    // constructor/desturctor
    NOTW CMonitor();
    NOTW ~CMonitor();

    // second level initialization. Can't be called several times, asserts if it isn't so
    void Init(LPCTSTR lpcszCounterName); // exception. Add given counter, call selectors
        // to know the current value of the counter. Name of the counter must be formed 
        // in following way: \\\\Computer\\Object(Instance)\\Counter, (computer name is
        // optinal), for example: \\\\PC3\\process(PaintBrush)\\private bytes. If you
        // misspell a name, mess up the backslashes, or omit the space then exception
        // will be thrown

    // selector. Returns current value for required counter in required format
    long GetLong(); // exception
    INT64 GetINT64(); // exception
    double GetDouble(); // exception
    LPCTSTR GetString(); // exception

    // helpers
    NOTW LPCTSTR GetStatusDesc(PDH_STATUS pdhStatus); // returns description of the pdh
        // status. If status code is unknown then general desription is returned

private:
    // helpers
    PDH_FMT_COUNTERVALUE _GetValue(DWORD dwFlag); // exception

private:
   HQUERY m_hQuery; 
   HCOUNTER* m_pca; // pointer to counter
};

} // namespace QPerfomance

#endif // __PERFMON_H_

