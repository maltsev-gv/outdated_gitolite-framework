/////////////////////////////////////////////////////////////////////////////////////////
// stlib.h
//
// include standard system files, or project specific include files that are used frequently,
// but are changed infrequently
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __STLIB_H_
#define __STLIB_H_

// system
#include <tchar.h>
#include <wtypes.h>

#include <cstdlib>
#include <new.h>

#ifndef ALL_WARNINGS
// Turn off warnings for /W4. To resume any of these warning: #pragma warning(default: 4xxx)
// warnings generated with common STLib/Windows code
#pragma warning(disable: 4127)  // constant expression for TRACE/ASSERT
#pragma warning(disable: 4134)  // message map member fxn casts
#pragma warning(disable: 4201)  // nameless unions are part of C++
#pragma warning(disable: 4284)  // allow not UDT for 'UDT::operator ->'
#pragma warning(disable: 4511)  // private copy constructors are good to have
#pragma warning(disable: 4512)  // private operator= are good to have
#pragma warning(disable: 4514)  // unreferenced inlines are common
#pragma warning(disable: 4705)  // statement has no effect in optimized code
#pragma warning(disable: 4710)  // private constructors are disallowed
#pragma warning(disable: 4191)  // pointer-to-function casting
// warnings caused by normal optimizations
#ifndef _DEBUG
#pragma warning(disable: 4189)  // initialized but unused variable
#pragma warning(disable: 4390)  // empty controlled statement
#pragma warning(disable: 4701)  // local variable *may* be used without init
#pragma warning(disable: 4702)  // unreachable code caused by optimizations
#pragma warning(disable: 4791)  // loss of debugging info in release version
#endif // !_DEBUG
#endif //!ALL_WARNINGS

#include "stmem.h"
#include "cspecs.h"
#include "stassert.h"
#include "assertex.h"
#include "notested.h"
#include "excepth.h"

// MFC's user data types. Must be included before our UDT because we can use some of MFC's
// classes at defintion of our types
#include ".\mfc\cstring.h"
#include ".\mfc\carray.h"
#include ".\mfc\clist.h"
#include ".\mfc\cmap.h"

// stlib's user data type
#include "ctypes.h" // compatible types
#include "inctypes.h" // incompatible types
#include "maptypes.h" // map types

// MFC's classes
#include ".\mfc\csection.h"
#include ".\mfc\ctime.h"
#include ".\mfc\cfile.h"
#include ".\mfc\cfilefind.h"
#include ".\mfc\coletime.h"

// control pointers
#include "autodel.h"
#include "cp.h"

// MFC's gdi objects
#include ".\mfc\cdc.h"
#include ".\mfc\cwindowdc.h"
#include ".\mfc\cbitmap.h"
#include ".\mfc\cpalette.h"
#include ".\mfc\cbrush.h"
#include ".\mfc\cpen.h"
/*
#if _MSC_VER >= 1300
using namespace ATL;
#endif
*/

#ifdef _DEBUG
// DEBUG configuraion
    #ifndef _UNICODE
        // none UNICODE
        
        #if _MSC_VER >= 1300
            //#pragma comment(linker, "/NODEFAULTLIB:libcpmtd.lib")
            //#pragma comment(lib,"stlibd.lib") // static link vc 7.0
            
        #else
            #pragma comment(lib,"stlibd.lib") // static link
        #endif
        
    #else
        // UNICODE      
        #if _MSC_VER >= 1300
            //#pragma comment(linker, "/NODEFAULTLIB:libcpmtd.lib")
            //#pragma comment(lib,"stlib7du.lib") // static link vc 7.0
            
        #else
            #pragma comment(lib,"stlibdu.lib") // static link
        #endif
  
    #endif
#else
// RELEASE configuraion
    #ifndef _UNICODE
        // none UNICODE
        
        #if _MSC_VER >= 1300
            //#pragma comment(linker, "/NODEFAULTLIB:libcpmt.lib")
            //#pragma comment(lib,"stlib.lib") // static link vc 7.0
            
        #else
            #pragma comment(lib,"stlib.lib") // static link
        #endif
        
    #else
        // UNICODE
        
        #if _MSC_VER >= 1300
            //#pragma comment(linker, "/NODEFAULTLIB:libcpmt.lib")
            //#pragma comment(lib,"stlibu.lib") // static link vc 7.0
            
        #else
            #pragma comment(lib,"stlibu.lib") // static link
        #endif
    #endif
#endif


#endif //__STLIB_H_

