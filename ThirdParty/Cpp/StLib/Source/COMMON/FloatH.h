/////////////////////////////////////////////////////////////////////////////////////////
// FloatH.h
//
// Helpers function to compare, round and other double values...
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __FLOATH_H_
#define __FLOATH_H_

// rounds double value with 'unSignificantDigitsAfterDot' precision
NOTW double RoundDoubleValue( double dVal, UINT32 unSignificantDigitsAfterDot);
// compares (equal/not equal) two double values with 'unSignificantDigitsAfterDot' precision
NOTW bool IsEqualDoubleValues(double dVal1, double dVal2, UINT32 unSignificantDigitsAfterDot);

// put SQL query into 'pstrSqlQuery'  to compare double values with DB's column named 
// 'szFieldName' with 'unSignificantDigitsAfterDot' precision
void GetEqualDoubleValuesSqlQuery(
    LPCTSTR szFieldName, 
    double dValToCompare, 
    UINT32 unSignificantDigitsAfterDot,
    CString* pstrSqlQuery); // exception


#endif // __FLOATH_H_
