/////////////////////////////////////////////////////////////////////////////////////////
// FloatH.cpp
//
// Helper function to compare double values...
/////////////////////////////////////////////////////////////////////////////////////////
#include "stdafx.h"
#include "FloatH.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// helpers...
//

double RoundDoubleValue(double dVal, UINT32 unSignificantDigitsAfterDot)
{
    ASSERT(unSignificantDigitsAfterDot <= 12);

    double dResult, dAfterDot;
    dAfterDot = modf( dVal, &dResult);
    
    double dBase = pow((double)10.0, (int)unSignificantDigitsAfterDot);

    // preparing to rounding...
    dAfterDot += 5.0/(10.0*dBase);
    
    __int64 qwAfterDot = (__int64)(dAfterDot*dBase);
    
    dResult += qwAfterDot/dBase;

    return dResult;
}


bool IsEqualDoubleValues(double dVal1, double dVal2, UINT32 unSignificantDigitsAfterDot)
{
    return fabs(dVal1 - dVal2) < ::pow((double)0.1, (int)unSignificantDigitsAfterDot);
}


void GetEqualDoubleValuesSqlQuery(
    LPCTSTR szFieldName, 
    double dValToCompare, 
    UINT32 unSignificantDigitsAfterDot,
    CString* pstrSqlQuery) // exception
{

    pstrSqlQuery->Format(
        _T(" (ABS(%s - %lf) < %lf) "),
        szFieldName,
        dValToCompare,
        ::pow((double)0.1, (int)unSignificantDigitsAfterDot)
        );
}
