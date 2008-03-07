/////////////////////////////////////////////////////////////////////////////////////////
// loglvli.h
//
// log level interface definitions
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __LOGLVLI_H_
#define __LOGLVLI_H_

//
// ELogLevel enumerator
//

enum ELogLevel
{
    LOG_LEVEL__NONE = 0,
    LOG_LEVEL__RELEASE,
    LOG_LEVEL__DEBUG,
    LOG_LEVEL__TOTAL,
	LOG_LEVEL__UNKNOWN = -1, // for error detection...
};

//
// helper macros
//

#define LOG_LEVEL__MIN_PRIORITY LOG_LEVEL__NONE
#define LOG_LEVEL__MAX_PRIORITY LOG_LEVEL__TOTAL

//
// CLogLevelI class
//

class CLogLevelI
{
public:
    // main interface
    virtual NOTW ELogLevel GetLogLevel() const = 0;
};

#endif // __LOGLVLI_H_
