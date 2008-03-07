/////////////////////////////////////////////////////////////////////////////////////////
// loggerH.h
//
// Helper function definitions to log Version and OS info
/////////////////////////////////////////////////////////////////////////////////////////
#include "loglvli.h"

#pragma once

//
// helper functions
//

// logs OS information (OS's version, name and other)
bool LogOsInfo(ELogLevel enLevel) throw();
// logs version information of executed module
bool LogVersionInfo(ELogLevel enLevel) throw();
// log OS and verion info. May be used as standart 
// log title at the start of logging...
bool DoLogTitle(ELogLevel enLevel) throw();
