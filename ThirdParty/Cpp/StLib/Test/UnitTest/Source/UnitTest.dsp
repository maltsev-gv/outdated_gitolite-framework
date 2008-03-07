# Microsoft Developer Studio Project File - Name="UnitTest" - Package Owner=<4>
# Microsoft Developer Studio Generated Build File, Format Version 6.00
# ** DO NOT EDIT **

# TARGTYPE "Win32 (x86) Console Application" 0x0103

CFG=UnitTest - Win32 Unicode Debug
!MESSAGE This is not a valid makefile. To build this project using NMAKE,
!MESSAGE use the Export Makefile command and run
!MESSAGE 
!MESSAGE NMAKE /f "UnitTest.mak".
!MESSAGE 
!MESSAGE You can specify a configuration when running NMAKE
!MESSAGE by defining the macro CFG on the command line. For example:
!MESSAGE 
!MESSAGE NMAKE /f "UnitTest.mak" CFG="UnitTest - Win32 Unicode Debug"
!MESSAGE 
!MESSAGE Possible choices for configuration are:
!MESSAGE 
!MESSAGE "UnitTest - Win32 Release" (based on "Win32 (x86) Console Application")
!MESSAGE "UnitTest - Win32 Debug" (based on "Win32 (x86) Console Application")
!MESSAGE "UnitTest - Win32 Unicode Debug" (based on "Win32 (x86) Console Application")
!MESSAGE "UnitTest - Win32 Unicode Release" (based on "Win32 (x86) Console Application")
!MESSAGE 

# Begin Project
# PROP AllowPerConfigDependencies 0
# PROP Scc_ProjName ""$/StLib/Test/UnitTest", GNFBAAAA"
# PROP Scc_LocalPath "."
CPP=cl.exe
RSC=rc.exe

!IF  "$(CFG)" == "UnitTest - Win32 Release"

# PROP BASE Use_MFC 0
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "Release"
# PROP BASE Intermediate_Dir "Release"
# PROP BASE Target_Dir ""
# PROP Use_MFC 0
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "Release"
# PROP Intermediate_Dir "Release"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /W3 /GX /O2 /D "WIN32" /D "NDEBUG" /D "_CONSOLE" /D "_MBCS" /Yu"stdafx.h" /FD /c
# ADD CPP /nologo /MT /W4 /WX /GX /O2 /I "..\\..\\source\\Api" /I "..\..\..\Stlib\source\common\\" /I "..\..\..\Stlib\source\Api" /I "..\..\..\xUnit\CppUnit\Include" /I "..\..\..\..\Stlib\source\common\\" /I "..\..\..\..\Stlib\source\Api" /I "..\..\..\..\xUnit\CppUnit\Include" /D "WIN32" /D "NDEBUG" /D "_CONSOLE" /D "_MBCS" /Yu"stdafx.h" /FD /c
# ADD BASE RSC /l 0x419 /d "NDEBUG"
# ADD RSC /l 0x419 /d "NDEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib /nologo /subsystem:console /machine:I386
# ADD LINK32 kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib cppunit.lib /nologo /subsystem:console /map /machine:I386 /libpath:"..\..\..\Libs\api" /libpath:"..\..\..\xUnit\CppUnit\lib" /libpath:"..\..\..\..\Libs\api" /libpath:"..\..\..\..\xUnit\CppUnit\lib"
# Begin Special Build Tool
OutDir=.\Release
TargetPath=.\Release\UnitTest.exe
SOURCE="$(InputPath)"
PostBuild_Desc=copy
PostBuild_Cmds=mkdir ..\build\$(OutDir)	copy $(TargetPath) ..\build\$(OutDir)	mkdir ..\pdb\$(OutDir)	copy $(OutDir)\vc60.* ..\pdb\$(OutDir)	if exist $(OutDir)\*.pdb copy $(OutDir)\*.pdb ..\pdb\$(OutDir)	mkdir ..\map\$(OutDir)	copy $(OutDir)\*.map ..\map\$(OutDir)	echo. > ..\build\$(OutDir)\_ant.ini
# End Special Build Tool

!ELSEIF  "$(CFG)" == "UnitTest - Win32 Debug"

# PROP BASE Use_MFC 0
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "Debug"
# PROP BASE Intermediate_Dir "Debug"
# PROP BASE Target_Dir ""
# PROP Use_MFC 0
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "Debug"
# PROP Intermediate_Dir "Debug"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /W3 /Gm /GX /ZI /Od /D "WIN32" /D "_DEBUG" /D "_CONSOLE" /D "_MBCS" /Yu"stdafx.h" /FD /GZ /c
# ADD CPP /nologo /MTd /W4 /WX /Gm /GX /ZI /Od /I "..\..\..\Stlib\source\common\\" /I "..\..\..\Stlib\source\Api" /I "..\..\..\xUnit\CppUnit\Include" /I "..\..\..\..\Stlib\source\common\\" /I "..\..\..\..\Stlib\source\Api" /I "..\..\..\..\xUnit\CppUnit\Include" /D "WIN32" /D "_DEBUG" /D "_CONSOLE" /D "_MBCS" /FR /Yu"stdafx.h" /FD /GZ /c
# ADD BASE RSC /l 0x419 /d "_DEBUG"
# ADD RSC /l 0x419 /d "_DEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib /nologo /subsystem:console /debug /machine:I386 /pdbtype:sept
# ADD LINK32 kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib uuid.lib cppunitd.lib /nologo /subsystem:console /map /debug /machine:I386 /pdbtype:sept /libpath:"..\..\..\..\Libs\api" /libpath:"..\..\..\..\xUnit\CppUnit\lib"
# Begin Special Build Tool
OutDir=.\Debug
TargetPath=.\Debug\UnitTest.exe
SOURCE="$(InputPath)"
PostBuild_Desc=copy
PostBuild_Cmds=mkdir ..\build\$(OutDir)	copy $(TargetPath) ..\build\$(OutDir)	mkdir ..\pdb\$(OutDir)	copy $(OutDir)\vc60.* ..\pdb\$(OutDir)	if exist $(OutDir)\*.pdb copy $(OutDir)\*.pdb ..\pdb\$(OutDir)	mkdir ..\map\$(OutDir)	copy $(OutDir)\*.map ..\map\$(OutDir)
# End Special Build Tool

!ELSEIF  "$(CFG)" == "UnitTest - Win32 Unicode Debug"

# PROP BASE Use_MFC 0
# PROP BASE Use_Debug_Libraries 1
# PROP BASE Output_Dir "UnitTest___Win32_Unicode_Debug"
# PROP BASE Intermediate_Dir "UnitTest___Win32_Unicode_Debug"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 0
# PROP Use_Debug_Libraries 1
# PROP Output_Dir "DebugU"
# PROP Intermediate_Dir "DebugU"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MTd /W4 /WX /Gm /GX /ZI /Od /I "..\..\..\Stlib\source\common\\" /I "..\..\..\Stlib\source\Api" /I "..\..\..\xUnit\CppUnit\Include" /D "WIN32" /D "_DEBUG" /D "_CONSOLE" /D "_MBCS" /FR /Yu"stdafx.h" /FD /GZ /c
# ADD CPP /nologo /MTd /W4 /WX /Gm /GX /ZI /Od /I "..\..\..\Stlib\source\common\\" /I "..\..\..\Stlib\source\Api" /I "..\..\..\xUnit\CppUnit\Include" /I "..\..\..\..\Stlib\source\common\\" /I "..\..\..\..\Stlib\source\Api" /I "..\..\..\..\xUnit\CppUnit\Include" /D "WIN32" /D "_DEBUG" /D "_CONSOLE" /D "_UNICODE" /D "UNICODE" /FR /Yu"stdafx.h" /FD /GZ /c
# ADD BASE RSC /l 0x419 /d "_DEBUG"
# ADD RSC /l 0x419 /d "_DEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib uuid.lib cppunitd.lib /nologo /subsystem:console /debug /machine:I386 /pdbtype:sept /libpath:"..\..\..\Libs\api" /libpath:"..\..\..\xUnit\CppUnit\lib"
# ADD LINK32 kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib uuid.lib cppunitd.lib /nologo /subsystem:console /map /debug /machine:I386 /pdbtype:sept /libpath:"..\..\..\Libs\api" /libpath:"..\..\..\xUnit\CppUnit\lib" /libpath:"..\..\..\..\Libs\api" /libpath:"..\..\..\..\xUnit\CppUnit\lib"
# Begin Special Build Tool
OutDir=.\DebugU
TargetPath=.\DebugU\UnitTest.exe
SOURCE="$(InputPath)"
PostBuild_Desc=copy
PostBuild_Cmds=mkdir ..\build\$(OutDir)	copy $(TargetPath) ..\build\$(OutDir)	mkdir ..\pdb\$(OutDir)	copy $(OutDir)\vc60.* ..\pdb\$(OutDir)	if exist $(OutDir)\*.pdb copy $(OutDir)\*.pdb ..\pdb\$(OutDir)	mkdir ..\map\$(OutDir)	copy $(OutDir)\*.map ..\map\$(OutDir)
# End Special Build Tool

!ELSEIF  "$(CFG)" == "UnitTest - Win32 Unicode Release"

# PROP BASE Use_MFC 0
# PROP BASE Use_Debug_Libraries 0
# PROP BASE Output_Dir "UnitTest___Win32_Unicode_Release"
# PROP BASE Intermediate_Dir "UnitTest___Win32_Unicode_Release"
# PROP BASE Ignore_Export_Lib 0
# PROP BASE Target_Dir ""
# PROP Use_MFC 0
# PROP Use_Debug_Libraries 0
# PROP Output_Dir "ReleaseU"
# PROP Intermediate_Dir "ReleaseU"
# PROP Ignore_Export_Lib 0
# PROP Target_Dir ""
# ADD BASE CPP /nologo /MT /W4 /WX /GX /O2 /I "..\\..\\source\\Api" /I "..\..\..\Stlib\source\common\\" /I "..\..\..\Stlib\source\Api" /I "..\..\..\xUnit\CppUnit\Include" /D "WIN32" /D "NDEBUG" /D "_CONSOLE" /D "_MBCS" /Yu"stdafx.h" /FD /c
# ADD CPP /nologo /MT /W4 /WX /GX /O2 /I "..\..\..\..\Stlib\source\common\\" /I "..\..\..\..\Stlib\source\Api" /I "..\..\..\..\xUnit\CppUnit\Include" /D "WIN32" /D "NDEBUG" /D "_CONSOLE" /D "_UNICODE" /D "UNICODE" /Yu"stdafx.h" /FD /c
# ADD BASE RSC /l 0x419 /d "NDEBUG"
# ADD RSC /l 0x419 /d "NDEBUG"
BSC32=bscmake.exe
# ADD BASE BSC32 /nologo
# ADD BSC32 /nologo
LINK32=link.exe
# ADD BASE LINK32 kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib cppunit.lib /nologo /subsystem:console /machine:I386 /libpath:"..\..\..\Libs\api" /libpath:"..\..\..\xUnit\CppUnit\lib"
# ADD LINK32 kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib cppunit.lib /nologo /subsystem:console /map /machine:I386 /libpath:"..\..\..\..\Libs\api" /libpath:"..\..\..\..\xUnit\CppUnit\lib"
# Begin Special Build Tool
OutDir=.\ReleaseU
TargetPath=.\ReleaseU\UnitTest.exe
SOURCE="$(InputPath)"
PostBuild_Desc=copy
PostBuild_Cmds=mkdir ..\build\$(OutDir)	copy $(TargetPath) ..\build\$(OutDir)	mkdir ..\pdb\$(OutDir)	copy $(OutDir)\vc60.* ..\pdb\$(OutDir)	if exist $(OutDir)\*.pdb copy $(OutDir)\*.pdb ..\pdb\$(OutDir)	mkdir ..\map\$(OutDir)	copy $(OutDir)\*.map ..\map\$(OutDir)	echo. > ..\build\$(OutDir)\_ant.ini
# End Special Build Tool

!ENDIF 

# Begin Target

# Name "UnitTest - Win32 Release"
# Name "UnitTest - Win32 Debug"
# Name "UnitTest - Win32 Unicode Debug"
# Name "UnitTest - Win32 Unicode Release"
# Begin Group "Source Files"

# PROP Default_Filter "cpp;c;cxx;rc;def;r;odl;idl;hpj;bat"
# Begin Source File

SOURCE=.\FSTest.cpp
# End Source File
# Begin Source File

SOURCE=.\StdAfx.cpp
# ADD CPP /Yc"stdafx.h"
# End Source File
# Begin Source File

SOURCE=.\StrTest.cpp
# End Source File
# Begin Source File

SOURCE=.\UnitTest.cpp
# End Source File
# Begin Source File

SOURCE=.\UnitTest.rc
# End Source File
# End Group
# Begin Group "Header Files"

# PROP Default_Filter "h;hpp;hxx;hm;inl"
# Begin Source File

SOURCE=.\FSTest.h
# End Source File
# Begin Source File

SOURCE=.\StdAfx.h
# End Source File
# Begin Source File

SOURCE=.\StrTest.h
# End Source File
# End Group
# Begin Group "Resource Files"

# PROP Default_Filter "ico;cur;bmp;dlg;rc2;rct;bin;rgs;gif;jpg;jpeg;jpe"
# End Group
# Begin Source File

SOURCE=.\ReadMe.txt
# End Source File
# End Target
# End Project
