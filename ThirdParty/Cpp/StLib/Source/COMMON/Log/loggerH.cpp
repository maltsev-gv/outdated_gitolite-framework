/////////////////////////////////////////////////////////////////////////////////////////
// loggerH.cpp
//
// log helper functions implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "loggerH.h"
#include "VerInfo.h"
#include "OsVerInfo.h"
#include "Logger.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// helpers
//


//
// helper functions
//


bool LogOsInfo(ELogLevel enLevel)
{
    bool bIsDone = false;
    TRY
    {
        COsVerInfo OsVerInfo;
        OsVerInfo.Init(); // exception
        
        CString strOsDescr;
        OsVerInfo.GetDescription( &strOsDescr); // exception
        
        bIsDone = CLogger::Log(enLevel, strOsDescr);
        VRF_USER(bIsDone); // exception
        bIsDone = CLogger::Log(enLevel, _T("\r\n"));
        VRF_USER(bIsDone); // exception
    }
    END_TRY
    
    return bIsDone;
}

bool LogVersionInfo(ELogLevel enLevel)
{
    bool bIsDone = false;
    TRY
    {
        CVerInfo VerInfo;
        
        // take version of current process
        VerInfo.Init(NULL); // exception
        
        CString strVersionDescr;

        strVersionDescr.Format(
            _T("    Ver: %d.%d \r\n"),
            VerInfo.GetProductVersionMS(),
            VerInfo.GetProductVersionLS()
            );

        bIsDone = CLogger::Log(enLevel, strVersionDescr);
        VRF_USER(bIsDone); // exception
    }
    END_TRY
	return bIsDone;
}
bool DoLogTitle(ELogLevel enLevel)
{
    bool bIsDone = LogOsInfo(enLevel);
    if (!bIsDone)
        return false;
    bIsDone = LogVersionInfo(enLevel);
    return bIsDone;
}
