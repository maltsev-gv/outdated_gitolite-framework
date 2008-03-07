# Microsoft Developer Studio Project File - Name="stlibmfc" - Package Owner=<4>
# Microsoft Developer Studio Generated Build File, Format Version 6.00
# ** DO NOT EDIT **

# TARGTYPE "Win32 (x86) Static Library" 0x0104

CFG=stlibmfc - Win32 Debug Unicode
!MESSAGE This is not a valid makefile. To build this project using NMAKE,
!MESSAGE use the Export Makefile command and run
!MESSAGE 
!MESSAGE NMAKE /f "stlibmfc.mak".
!MESSAGE 
!MESSAGE You can specify a configuration when running NMAKE
!MESSAGE by defining the macro CFG on the command line. For example:
!MESSAGE 
!MESSAGE NMAKE /f "stlibmfc.mak" CFG="stlibmfc - Win32 Debug Unicode"
!MESSAGE 
!MESSAGE Possible choices for configuration are:
!MESSAGE 
!MESSAGE "stlibmfc - Win32 Debug" (based on "Win32 (x86) Static Library")
!MESSAGE "stlibmfc - Win32 Release" (based on "Win32 (x86) Static Library")
!MESSAGE "stlibmfc - Win32 Debug Unicode" (based on "Win32 (x86) Static Library")
!MESSAGE "stlibmfc - Win32 Release Unicode" (based on "Win32 (x86) Static Library")
!MESSAGE "stlibmfc - Win32 Debug Shared" (based on "Win32 (x86) Static Library")
!MESSAGE "stlibmfc - Win32 Release Shared" (based on "Win32 (x86) Static Library")
!MESSAGE "stlibmfc - Win32 Debug Unicode Shared" (based on "Win32 (x86) Static Library")
!MESSAGE "stlibmfc - Win32 Release Unicode Shared" (based on "Win32 (x86) Static Library")
!MESSAGE 

# Begin Project
# PROP AllowPerConfigDependencies 0
# PROP Scc_ProjName ""$/StLib/Source", IRGAAAAA"
# PROP Scc_LocalPath "."
CPP=cl.exe
RSC=rc.exe

!IF  "$(CFG)" == "stlibmfc - Win32 Debug"

# PROP BASE Use_MFC 2
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "Debug"
# PROP BASE Intermediate_Dir "Debug"
# PROP BASE Target_Dir ""
# PROP Use_MFC 1
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "..\bin\mfc\Debug"
# PROP Intermediate_Dir "..\bin\mfc\Debug"
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MDd /W3 /Gm /GX /ZI /Od /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_AFXDLL" /Yu"stdafx.h" /FD /GZ /c
# ADD CPP /nologo /MTd /W4 /WX /Gm /GX /ZI /Od /I ".\mfc" /I ".\common" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_STLIB_MFC" /FR /Yu"stdafx.h" /FD /GZ /c
# ADD BASE RSC /l 0x409 /d "_DEBUG" /d "_AFXDLL"
# ADD RSC /l 0x409 /d "_DEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LIB32=link.exe -lib
# ADD BASE LIB32 /nologo
# ADD LIB32 /nologo /out:"..\..\libs\mfc\stlibd.lib"
# Begin Special Build Tool
SOURCE="$(InputPath)"
PostBuild_Desc=copy
PostBuild_Cmds=mkdir ..\pdb\mfc\Debug	copy ..\bin\mfc\Debug\vc60.* ..\pdb\mfc\Debug
# End Special Build Tool

!ELSEIF  "$(CFG)" == "stlibmfc - Win32 Release"

# PROP BASE Use_MFC 2
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "Release"
# PROP BASE Intermediate_Dir "Release"
# PROP BASE Target_Dir ""
# PROP Use_MFC 1
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "..\bin\mfc\Release"
# PROP Intermediate_Dir "..\bin\mfc\Release"
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MD /W3 /GX /O2 /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_AFXDLL" /Yu"stdafx.h" /FD /c
# ADD CPP /nologo /MT /W4 /WX /GX /O1 /I ".\mfc" /I ".\common" /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_MBCS" /D "_STLIB_MFC" /Yu"stdafx.h" /FD /c
# ADD BASE RSC /l 0x409 /d "NDEBUG" /d "_AFXDLL"
# ADD RSC /l 0x409 /d "NDEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LIB32=link.exe -lib
# ADD BASE LIB32 /nologo
# ADD LIB32 /nologo /out:"..\..\libs\mfc\stlib.lib"
# Begin Special Build Tool
SOURCE="$(InputPath)"
PostBuild_Desc=copy
PostBuild_Cmds=mkdir ..\pdb\mfc\Release	copy ..\bin\mfc\Release\vc60.* ..\pdb\mfc\Release
# End Special Build Tool

!ELSEIF  "$(CFG)" == "stlibmfc - Win32 Debug Unicode"

# PROP BASE Use_MFC 1
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "stlibmfc___Win32_Debug_Unicode"
# PROP BASE Intermediate_Dir "stlibmfc___Win32_Debug_Unicode"
# PROP BASE Target_Dir ""
# PROP Use_MFC 1
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "..\bin\mfc\DebugU"
# PROP Intermediate_Dir "..\bin\mfc\DebugU"
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MTd /W3 /Gm /GX /ZI /Od /I ".\mfc" /I ".\common" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /FR /Yu"stdafx.h" /FD /GZ /c
# ADD CPP /nologo /MTd /W4 /WX /Gm /GX /ZI /Od /I ".\mfc" /I ".\common" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_UNICODE" /D "_STLIB_MFC" /FR /Yu"stdafx.h" /FD /GZ /c
# ADD BASE RSC /l 0x409 /d "_DEBUG"
# ADD RSC /l 0x409 /d "_DEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LIB32=link.exe -lib
# ADD BASE LIB32 /nologo /out:"..\bin\mfc\Debug\stlibd.lib"
# ADD LIB32 /nologo /out:"..\..\libs\mfc\stlibdu.lib"
# Begin Special Build Tool
SOURCE="$(InputPath)"
PostBuild_Cmds=mkdir ..\pdb\mfc\DebugU	copy ..\bin\mfc\DebugU\vc60.* ..\pdb\mfc\DebugU
# End Special Build Tool

!ELSEIF  "$(CFG)" == "stlibmfc - Win32 Release Unicode"

# PROP BASE Use_MFC 1
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "stlibmfc___Win32_Release_Unicode"
# PROP BASE Intermediate_Dir "stlibmfc___Win32_Release_Unicode"
# PROP BASE Target_Dir ""
# PROP Use_MFC 1
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "..\bin\mfc\ReleaseU"
# PROP Intermediate_Dir "..\bin\mfc\ReleaseU"
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MT /W3 /GX /O2 /I ".\mfc" /I ".\common" /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_MBCS" /Yu"stdafx.h" /FD /c
# ADD CPP /nologo /MT /W4 /WX /GX /O1 /I ".\mfc" /I ".\common" /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_UNICODE" /D "_STLIB_MFC" /Yu"stdafx.h" /FD /c
# ADD BASE RSC /l 0x409 /d "NDEBUG"
# ADD RSC /l 0x409 /d "NDEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LIB32=link.exe -lib
# ADD BASE LIB32 /nologo /out:"..\bin\mfc\Release\stlib.lib"
# ADD LIB32 /nologo /out:"..\..\libs\mfc\stlibu.lib"
# Begin Special Build Tool
SOURCE="$(InputPath)"
PostBuild_Cmds=mkdir ..\pdb\mfc\ReleaseU	copy ..\bin\mfc\ReleaseU\vc60.* ..\pdb\mfc\ReleaseU
# End Special Build Tool

!ELSEIF  "$(CFG)" == "stlibmfc - Win32 Debug Shared"

# PROP BASE Use_MFC 1
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "stlibmfc___Win32_Debug_Shared"
# PROP BASE Intermediate_Dir "stlibmfc___Win32_Debug_Shared"
# PROP BASE Target_Dir ""
# PROP Use_MFC 2
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "..\bin\mfc\DebugS"
# PROP Intermediate_Dir "..\bin\mfc\DebugS"
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MTd /W3 /Gm /GX /ZI /Od /I ".\mfc" /I ".\common" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /FR /Yu"stdafx.h" /FD /GZ /c
# ADD CPP /nologo /MDd /W4 /WX /Gm /GX /ZI /Od /I ".\mfc" /I ".\common" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_AFXDLL" /D "_STLIB_MFC" /FR /Yu"stdafx.h" /FD /GZ /c
# ADD BASE RSC /l 0x409 /d "_DEBUG"
# ADD RSC /l 0x409 /d "_DEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LIB32=link.exe -lib
# ADD BASE LIB32 /nologo /out:"..\bin\mfc\Debug\stlibd.lib"
# ADD LIB32 /nologo /out:"..\..\libs\mfc\stlibds.lib"
# Begin Special Build Tool
SOURCE="$(InputPath)"
PostBuild_Desc=copy
PostBuild_Cmds=mkdir ..\pdb\mfc\DebugS	copy ..\bin\mfc\DebugS\vc60.* ..\pdb\mfc\DebugS
# End Special Build Tool

!ELSEIF  "$(CFG)" == "stlibmfc - Win32 Release Shared"

# PROP BASE Use_MFC 1
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "stlibmfc___Win32_Release_Shared"
# PROP BASE Intermediate_Dir "stlibmfc___Win32_Release_Shared"
# PROP BASE Target_Dir ""
# PROP Use_MFC 2
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "..\bin\mfc\ReleaseS"
# PROP Intermediate_Dir "..\bin\mfc\ReleaseS"
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MT /W3 /GX /O2 /I ".\mfc" /I ".\common" /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_MBCS" /Yu"stdafx.h" /FD /c
# ADD CPP /nologo /MD /W4 /WX /GX /O1 /I ".\mfc" /I ".\common" /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_MBCS" /D "_AFXDLL" /D "_STLIB_MFC" /Yu"stdafx.h" /FD /c
# ADD BASE RSC /l 0x409 /d "NDEBUG"
# ADD RSC /l 0x409 /d "NDEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LIB32=link.exe -lib
# ADD BASE LIB32 /nologo /out:"..\bin\mfc\Release\stlib.lib"
# ADD LIB32 /nologo /out:"..\..\libs\mfc\stlibs.lib"
# Begin Special Build Tool
SOURCE="$(InputPath)"
PostBuild_Desc=copy
PostBuild_Cmds=mkdir ..\pdb\mfc\ReleaseS	copy ..\bin\mfc\ReleaseS\vc60.* ..\pdb\mfc\ReleaseS
# End Special Build Tool

!ELSEIF  "$(CFG)" == "stlibmfc - Win32 Debug Unicode Shared"

# PROP BASE Use_MFC 1
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "stlibmfc___Win32_Debug_Shared_Unicode"
# PROP BASE Intermediate_Dir "stlibmfc___Win32_Debug_Shared_Unicode"
# PROP BASE Target_Dir ""
# PROP Use_MFC 2
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "..\bin\mfc\DebugUS"
# PROP Intermediate_Dir "..\bin\mfc\DebugUS"
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MTd /W3 /Gm /GX /ZI /Od /I ".\mfc" /I ".\common" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /FR /Yu"stdafx.h" /FD /GZ /c
# ADD CPP /nologo /MDd /W4 /WX /Gm /GX /ZI /Od /I ".\mfc" /I ".\common" /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_UNICODE" /D "_AFXDLL" /D "_STLIB_MFC" /FR /Yu"stdafx.h" /FD /GZ /c
# ADD BASE RSC /l 0x409 /d "_DEBUG"
# ADD RSC /l 0x409 /d "_DEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LIB32=link.exe -lib
# ADD BASE LIB32 /nologo /out:"..\bin\mfc\Debug\stlibd.lib"
# ADD LIB32 /nologo /out:"..\..\libs\mfc\stlibdus.lib"
# Begin Special Build Tool
SOURCE="$(InputPath)"
PostBuild_Desc=copy
PostBuild_Cmds=mkdir ..\pdb\mfc\DebugUS	copy ..\bin\mfc\DebugUS\vc60.* ..\pdb\mfc\DebugUS
# End Special Build Tool

!ELSEIF  "$(CFG)" == "stlibmfc - Win32 Release Unicode Shared"

# PROP BASE Use_MFC 1
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "stlibmfc___Win32_Release_Shared_Unicode"
# PROP BASE Intermediate_Dir "stlibmfc___Win32_Release_Shared_Unicode"
# PROP BASE Target_Dir ""
# PROP Use_MFC 2
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "..\bin\mfc\ReleaseUS"
# PROP Intermediate_Dir "..\bin\mfc\ReleaseUS"
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MT /W3 /GX /O2 /I ".\mfc" /I ".\common" /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_MBCS" /Yu"stdafx.h" /FD /c
# ADD CPP /nologo /MD /W4 /WX /GX /O1 /I ".\mfc" /I ".\common" /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_UNICODE" /D "_AFXDLL" /D "_STLIB_MFC" /Yu"stdafx.h" /FD /c
# SUBTRACT CPP /Fr
# ADD BASE RSC /l 0x409 /d "NDEBUG"
# ADD RSC /l 0x409 /d "NDEBUG" /d "_AFXDLL"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LIB32=link.exe -lib
# ADD BASE LIB32 /nologo /out:"..\bin\mfc\Release\stlib.lib"
# ADD LIB32 /nologo /out:"..\..\libs\mfc\stlibus.lib"
# Begin Special Build Tool
SOURCE="$(InputPath)"
PostBuild_Desc=copy
PostBuild_Cmds=mkdir ..\pdb\mfc\ReleaseUS	copy ..\bin\mfc\ReleaseUS\vc60.* ..\pdb\mfc\ReleaseUS
# End Special Build Tool

!ENDIF 

# Begin Target

# Name "stlibmfc - Win32 Debug"
# Name "stlibmfc - Win32 Release"
# Name "stlibmfc - Win32 Debug Unicode"
# Name "stlibmfc - Win32 Release Unicode"
# Name "stlibmfc - Win32 Debug Shared"
# Name "stlibmfc - Win32 Release Shared"
# Name "stlibmfc - Win32 Debug Unicode Shared"
# Name "stlibmfc - Win32 Release Unicode Shared"
# Begin Group "Source Files"

# PROP Default_Filter "cpp;c;cxx;rc;def;r;odl;idl;hpj;bat"
# Begin Source File

SOURCE=.\MFC\fileh.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\UI\ProgressPartPathed.cpp
# End Source File
# Begin Source File

SOURCE=.\MFC\StdAfx.cpp
# ADD CPP /Yc"stdafx.h"
# End Source File
# End Group
# Begin Group "Header Files"

# PROP Default_Filter "h;hpp;hxx;hm;inl"
# Begin Source File

SOURCE=.\MFC\dbghelp.h
# End Source File
# Begin Source File

SOURCE=.\MFC\except.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\UI\ProgressPartPathed.h
# End Source File
# Begin Source File

SOURCE=.\MFC\StdAfx.h
# End Source File
# Begin Source File

SOURCE=.\MFC\stlib.h
# End Source File
# Begin Source File

SOURCE=.\MFC\validadrs.h
# End Source File
# End Group
# Begin Group "Common Files"

# PROP Default_Filter ""
# Begin Group "Source Files No. 1"

# PROP Default_Filter "cpp;c;cxx;rc;def;r;odl;idl;hpj;bat"
# Begin Source File

SOURCE=.\COMMON\AclCopyRemoteHelper.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\appsingle.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\archelp.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\arcim.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\autodel.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\autolock.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\UI\autouiobj.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\bitmaph.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\boolhelp.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\byteorder.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\byteswap.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\cmdlnparse.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\secure\CoderIm.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\connpt.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\coreurlim.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\cp.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\secure\crc.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\CTimeH.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Threads\CycleProc.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\datagrid.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\secure\des.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\filefindr.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\filelog.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\fileutil.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\FloatH.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\fuzzydataim.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\geometry.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\guidh.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\imexcept.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\integerh.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\keydecodim.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\logcntx.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\logcntxim.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\logger.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\loglvlim.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\LogNmChng.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\LogProvider.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\mapshapeh.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\mapshpim.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\maptypecnv.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\maptypes.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\mathex.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\MemArcIm.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\mtmap.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\mtobj.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\mtqueue.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\namedlst.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\notested.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\osverinfo.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\perfmon.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\prflcntx.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\prjhelp.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\prjim.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\prjref.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\prjzones.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\profiler.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\UI\progpart.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\secure\RandValue.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\RegKeyWriterIm.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\RwController.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\safearray.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\secure\sd.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\seh.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\ServiceEvt.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Shape\shapeim.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Shape\shpdb.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Shape\shpdbh.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Shape\shpdbll.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\secure\SID.CPP
# End Source File
# Begin Source File

SOURCE=.\COMMON\secure\SignProcIm.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\srvprms.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\stackcntx.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\stackmem.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\stacktrace.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\strparse.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\strutil.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\testex.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Threads\thrdisp.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Threads\thrdpool.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Threads\thread.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Threads\threadim.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\Threads\timer.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\tmperiod.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\tmrange.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\UI\uihelp.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\urlim.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\verinfo.cpp
# End Source File
# Begin Source File

SOURCE=.\COMMON\UI\WndIter.cpp
# End Source File
# End Group
# Begin Group "Header Files No. 1"

# PROP Default_Filter "h;hpp;hxx;hm;inl"
# Begin Source File

SOURCE=.\COMMON\AclCopyRemoteHelper.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\appsingle.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\archelp.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\arci.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\arcim.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\assertex.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\autodel.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\autolock.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\autoptr.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\UI\autouiobj.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\bitmaph.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\boolhelp.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\UI\breakeri.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\byteorder.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\byteswap.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\cmdlnparse.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\secure\CoderI.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\secure\CoderIm.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\connpt.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\coreurl.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\coreurlim.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\cp.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\secure\crc.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\cspecs.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\CTimeH.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\ctypes.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\ctypes.inl
# End Source File
# Begin Source File

SOURCE=.\COMMON\Threads\CycleProc.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\datagrid.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\secure\des.H
# End Source File
# Begin Source File

SOURCE=.\COMMON\detacher.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\errbufi.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\excepth.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\filefindr.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\fileh.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\filelog.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\filelog.inl
# End Source File
# Begin Source File

SOURCE=.\COMMON\fileutil.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\FloatH.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\fuzzydata.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\fuzzydataim.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\geometry.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\guidh.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\guidh.inl
# End Source File
# Begin Source File

SOURCE=.\COMMON\imexcept.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\integerh.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\keydecodi.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\keydecodim.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\KeyWriterI.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\logcntx.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\logcntxim.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\logger.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\logger.inl
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\loglvli.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\loglvlim.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\LogNmChng.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Log\LogProvider.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\mapshapeh.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\mapshapes.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\mapshpim.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\maptypecnv.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\maptypes.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\maptypes.inl
# End Source File
# Begin Source File

SOURCE=.\COMMON\mathex.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\MemArcIm.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\memex.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\msgi.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\mtmap.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\mtobj.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\mtqueue.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\myunki.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\myunkim.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\namedlst.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\notested.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\UI\nullprog.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\OleTimeH.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\osverinfo.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\perfmon.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\prflcntx.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\prjhelp.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\prji.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\prjim.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\prjref.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\prjzones.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\profiler.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\UI\progpart.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\UI\progressi.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\secure\RandValue.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\RegKeyWriterIm.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Threads\runnablei.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\RwController.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\safearray.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\secure\sd.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\seh.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\ServiceEvt.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Shape\shapei.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Shape\shapeim.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Shape\shpdb.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Shape\shpdbh.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Shape\shpdbll.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Shape\shpdbll.inl
# End Source File
# Begin Source File

SOURCE=.\COMMON\Shape\shptypes.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\secure\SID.H
# End Source File
# Begin Source File

SOURCE=.\COMMON\secure\SignProcI.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\secure\SignProcIm.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\srvprms.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\stackcntx.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\stackmem.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\stacktrace.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\strparse.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\strutil.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\testex.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Threads\thrdisp.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Threads\thrdpool.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Threads\thread.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Threads\threadi.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Threads\threadim.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\Threads\timer.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\tmperiod.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\tmrange.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\UI\uicntxi.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\UI\uihelp.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\urli.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\urlim.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\validfunc.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\verinfo.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\UI\WndIter.h
# End Source File
# Begin Source File

SOURCE=.\COMMON\UI\WndIter.inl
# End Source File
# End Group
# End Group
# End Target
# End Project
