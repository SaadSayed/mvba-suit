@ECHO OFF
SET TargetEnvironment=%1
IF "%TargetEnvironment%" == "test" GOTO CMDCONTINUE
IF "%TargetEnvironment%" == "stage" GOTO CMDCONTINUE
IF "%TargetEnvironment%" == "prod" GOTO CMDCONTINUE
IF "%TargetEnvironment%" == "build" GOTO CMDCONTINUE
GOTO NOARGS

:CMDCONTINUE

%SystemRoot%\Microsoft.NET\Framework\v2.0.50727\MSBuild Deploy.proj /target:Deploy /p:TargetEnvironment=%TargetEnvironment% /l:FileLogger,Microsoft.Build.Engine;
GOTO :EOF

:NOARGS

%SystemRoot%\Microsoft.NET\Framework\v2.0.50727\MSBuild Deploy.proj /target:Deploy /p:TargetEnvironment=test /l:FileLogger,Microsoft.Build.Engine;

ECHO -------------------------------------------------------------------------------
ECHO You must specify the target environment: build test or prod
ECHO (NOTE: Use all lowercase letters)
ECHO -------------------------------------------------------------------------------
