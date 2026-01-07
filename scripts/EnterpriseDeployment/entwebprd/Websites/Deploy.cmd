@ECHO OFF
SET TargetEnvironment=%1
IF "%TargetEnvironment%" == "test" GOTO CMDCONTINUE
IF "%TargetEnvironment%" == "prod" GOTO CMDCONTINUE
GOTO NOARGS

:CMDCONTINUE

%SystemRoot%\Microsoft.NET\Framework\v2.0.50727\MSBuild Deploy.proj /target:Deploy /p:TargetEnvironment=%TargetEnvironment% /l:FileLogger,Microsoft.Build.Engine;
GOTO :EOF

:NOARGS
ECHO You must specify the target environment: test or prod
ECHO (NOTE: Use all lowercase letters)
ECHO -------------------------------------------------------------------------------
ECHO The Web Server is not running, please check the Web.Config file for any errors before starting the web server
ECHO -------------------------------------------------------------------------------