@ECHO OFF

IF %2==test GOTO :CHECKQUEUETYPE
IF %2==prod GOTO :CHECKQUEUETYPE
IF %2==dev GOTO :CHECKQUEUETYPE

echo please provide an environment (dev, test, prod)
GOTO :USAGE

:CHECKQUEUETYPE

IF %3==dataload GOTO :INSTALL
IF %3==massmail GOTO :INSTALL
IF %3==report GOTO :INSTALL

echo please provide a queue_type (dataload, massmail, report)

:USAGE

ECHO.
ECHO.
ECHO usage: 
ECHO DeployMvbaQueuedCommand.bat zip_file_name environment queue_type
ECHO.
ECHO setting        legal values 
ECHO --------------------------------------------
ECHO environment    dev, test, OR prod
ECHO queue_type     dataload, massmail, OR report
ECHO.
ECHO example: 
ECHO DeployMvbaQueuedCommand.bat QueuedCommandService_1.19.0.0000.Debug.zip test dataload
ECHO.
ECHO.

GOTO :EOF

:INSTALL

for /F "skip=6 tokens=1" %%i in ('WHOAMI /PRIV') do SET %%i=1
if not defined SeImpersonatePrivilege (
rem See %systemroot%\system32\Config.nt
	echo.
	echo.
	echo This script must be run as an administrator
	goto :USAGE
)

echo doing settings

if %2==test (
   SET ServiceStartMode=autostart
) else if %2==prod (
   SET ServiceStartMode=autostart
) else if %2==dev (
   SET ServiceStartMode=manualstart
)   

echo Service Start Mode is %ServiceStartMode%

if %3==dataload (
   SET ServiceName=MvbaQueuedCommand
   SET ServiceDesc=Mvba Data Load Service
   SET ServiceExeName=QueuedCommandService
) else if %3==massmail (
   SET ServiceName=MvbaMassMailService
   SET ServiceDesc=Mvba Mass Mail Service
   SET ServiceExeName=MvbaMassMailService
) else if %3==report (
   SET ServiceName=MvbaReportService
   SET ServiceDesc=Mvba Report Service
   SET ServiceExeName=MvbaReportService
)

echo Service Name is '%ServiceName%'
echo Service Description is '%ServiceDesc%'
   
echo stopping %ServiceDesc%
@echo on
net stop %ServiceName%
@echo off
echo uninstalling %ServiceDesc%

cd ..
@echo on
queuedcommandservice /uninstall "/name=%ServiceName%"
@echo off

echo removing old files

del *.exe /f /q
del *.dll /f /q
del *.pdb /f /q
del *.xml /f /q
del *.config /f /q

cd installs

echo extracting new files

unzip -o -qq %1 -d ..

echo updating config file

%SystemRoot%\Microsoft.NET\Framework\v2.0.50727\MSBuild.exe "%CD%\UpdateConfigFile.proj" /nologo /target:UpdateConfigFile /p:TargetEnvironment="%2" /p:TargetQueue="%3" /p:TargetServiceName="%ServiceName%" /l:FileLogger,Microsoft.Build.Engine

cd ..

echo installing %ServiceDesc% with start mode set to %ServiceStartMode%

if %3==massmail (
   copy queuedcommandservice.exe %ServiceExeName%.exe
   copy queuedcommandservice.exe.config %ServiceExeName%.exe.config
   copy queuedcommandservice.pdb %ServiceExeName%.pdb
   copy queuedcommandservice.suo %ServiceExeName%.suo
) else if %3==report (
   copy queuedcommandservice.exe %ServiceExeName%.exe
   copy queuedcommandservice.exe.config %ServiceExeName%.exe.config
   copy queuedcommandservice.pdb %ServiceExeName%.pdb
   copy queuedcommandservice.suo %ServiceExeName%.suo
)


@echo on
%ServiceExeName% /install "/name=%ServiceName%" "/desc=%ServiceDesc%" "/%ServiceStartMode%"
@echo off

cd installs

echo starting %ServiceDesc%

net start %ServiceName%

echo done!

:EOF
