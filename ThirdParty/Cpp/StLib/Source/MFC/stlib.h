/////////////////////////////////////////////////////////////////////////////////////////
// stlib.h
//
// include standard system files, or project specific include files that are used frequently,
// but are changed infrequently
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __STLIB_H_
#define __STLIB_H_

#include <afxwin.h>
#include <afxole.h>
#include <afxmt.h>
#include <afxtempl.h>

#ifndef ALL_WARNINGS
// Turn off warnings for /W4. To resume any of these warning: #pragma warning(default: 4xxx)
// warnings generated with common STLib/Windows code
#pragma warning(disable: 4284)  // allow not UDT for 'UDT::operator ->'
#endif //!ALL_WARNINGS

#include "cspecs.h"
#include "assertex.h"
#include "excepth.h"
#include "notested.h"

// stlib's user data type
#include "ctypes.h" // compatible types
#include "maptypes.h" // map types

// control pointers
#include "autodel.h"
#include "cp.h"

#ifdef _DEBUG
// DEBUG configuraion
    #ifndef _UNICODE
        // none UNICODE
        #ifndef _AFXDLL 
            #if _MSC_VER >= 1300 // MS Visual Studio 2003 .NET and higher
                #pragma comment(lib,"stlib7d.lib") // static link vc 7.0
            #else
                #pragma comment(lib,"stlibd.lib") // static link
            #endif
        #else
            #if _MSC_VER >= 1300
                #pragma comment(lib,"stlib7ds.lib") // dynamic link vc 7.0
            #else
                #pragma comment(lib,"stlibds.lib") // dynamic link
            #endif
        #endif
    #else
        // UNICODE
        #ifndef _AFXDLL
            #if _MSC_VER >= 1300
                #pragma comment(lib,"stlib7du.lib") // static link vc 7.0
            #else
                #pragma comment(lib,"stlibdu.lib") // static link
            #endif
        #else
            #if _MSC_VER >= 1300
                #pragma comment(lib,"stlib7dus.lib") // dynamic link vc 7.0
            #else
                #pragma comment(lib,"stlibdus.lib") // dynamic link
            #endif
        #endif
    #endif
#else
// RELEASE configuraion
    #ifndef _UNICODE
        // none UNICODE
        #ifndef _AFXDLL 
            #if _MSC_VER >= 1300
                #pragma comment(lib,"stlib7.lib") // static link vc 7.0
            #else
                #pragma comment(lib,"stlib.lib") // static link
            #endif
        #else
            #if _MSC_VER >= 1300
                #pragma comment(lib,"stlib7s.lib") // dynamic link vc 7.0
            #else
                #pragma comment(lib,"stlibs.lib") // dynamic link
            #endif
        #endif
    #else
        // UNICODE
        #ifndef _AFXDLL
            #if _MSC_VER >= 1300
                #pragma comment(lib,"stlib7u.lib") // static link vc 7.0
            #else
                #pragma comment(lib,"stlibu.lib") // static link
            #endif
        #else
            #if _MSC_VER >= 1300
                #pragma comment(lib,"stlib7us.lib") // dynamic link vc 7.0
            #else
                #pragma comment(lib,"stlibus.lib") // dynamic link
            #endif
        #endif
    #endif
#endif



#endif //__STLIB_H_

