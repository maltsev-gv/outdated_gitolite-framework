'
' API-based implementation of wmic commands:
' wmic baseboard get serialnumber
' wmic cpu get processorid
' wmic bios get serialnumber
'

' Print padded line
Sub writeLine(columnSize, line)
    If IsNull(line) Then
        line = ""
    End If
    WScript.Echo line & String(columnSize - Len(line), " ")
End Sub


Set objLocator = CreateObject("WbemScripting.SWbemLocator")
Set objService = objLocator.ConnectServer(".", "root\cimv2")
objService.Security_.ImpersonationLevel = 3


'
' wmic baseboard get serialnumber
'
Set baseboards = objService.ExecQuery("SELECT * FROM Win32_BaseBoard")

columnName = "SerialNumber"
columnSize = Len(columnName)
For each baseboard in baseboards
    If Len(baseboard.SerialNumber) > columnSize Then columnSize = Len(baseboard.SerialNumber)
Next
columnSize = columnSize + 2

writeLine columnSize, columnName
For each baseboard in baseboards
    writeLine columnSize, baseboard.SerialNumber
Next
WScript.Echo ""


'
' wmic cpu get processorid
'
Set processors = objService.ExecQuery("SELECT * FROM Win32_Processor")

columnName = "ProcessorId"
columnSize = Len(columnName)
For each processor in processors
    If Len(processor.ProcessorId) > columnSize Then columnSize = Len(processor.ProcessorId)
Next
columnSize = columnSize + 2

writeLine columnSize, columnName
For each processor in processors
    writeLine columnSize, processor.ProcessorId
Next
WScript.Echo ""


'
' wmic bios get serialnumber
'
Set bioses = objService.ExecQuery("SELECT * FROM Win32_BIOS")

columnName = "SerialNumber"
columnSize = Len(columnName)
For each bios in bioses
    If Len(bios.SerialNumber) > columnSize Then columnSize = Len(bios.SerialNumber)
Next
columnSize = columnSize + 2

writeLine columnSize, columnName
For each bios in bioses
    writeLine columnSize, bios.SerialNumber
Next
WScript.Echo ""
