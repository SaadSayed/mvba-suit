
xcopy /y d:\SHARES\Temp\EnterpriseBackups\Enterprise.Messages.Archive\Archives\*.* d:\SHARES\Archive\EnterpriseSystem\Enterprise.Messages.Archive
del /q d:\SHARES\Temp\EnterpriseBackups\Enterprise.Messages.Archive\Archives\*.*

xcopy /y d:\SHARES\Temp\SuitSystemBackups\SuitSystem.Messages.Archive\Archives\*.* d:\Shares\Archive\SuitSystem\SuitSystem.Messages.Archive
del /q d:\SHARES\Temp\SuitSystemBackups\SuitSystem.Messages.Archive\Archives\*.*

xcopy /y d:\SHARES\Temp\SuitSystemBackups\SuitSystem.Logs\Archives\*.* d:\Shares\Archive\SuitSystem\SuitSystem.Logs.Archive
del /q d:\SHARES\Temp\SuitSystemBackups\SuitSystem.Logs\Archives\*.*