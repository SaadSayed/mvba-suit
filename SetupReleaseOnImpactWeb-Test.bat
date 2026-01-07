@echo off
setlocal

:: Define the expected computer name
set "EXPECTED_COMPUTER_NAME=ImpactWeb-Test"
set "CURRENT_COMPUTER_NAME=%COMPUTERNAME%"

if /I "%CURRENT_COMPUTER_NAME%" NEQ "%EXPECTED_COMPUTER_NAME%" (
	echo This batch file must be run on the computer named: %EXPECTED_COMPUTER_NAME%
	echo This computer name is named: %CURRENT_COMPUTER_NAME%
	exit
)

:: Define the expected working directory
set "EXPECTED_DIR=C:\WebSites\impact-test-release"
set "CURRENT_DIR=%CD%"

if /I "%CURRENT_DIR%" NEQ "%EXPECTED_DIR%" (
	echo This batch file must be run from the following directory: %EXPECTED_DIR%
	echo The current directory is: %CURRENT_DIR%
	exit
)

set "dir=\\fs-dev\Build\BuildArtifacts\iMPACT\releaseUITested"
set "SetupBatchFile=SetUpReleaseOnImpactWeb-Test.bat"
set "dest=SuitSystem.DeployTools"

echo will get files from: %dir%
copy "%dir%\%SetupBatchFile%" .

set "latest="
for /f "delims=" %%a in ('dir /B /A:-D /O:D "%dir%\*deploytools*"') do (
    set "latest=%%a"
)

if defined latest (
	echo clearing %dest%
	rmdir "%dest%" /s /q
    mkdir "%dest%"
    echo The most recent file is %latest%
    echo Copying %latest% to %dest%
    copy "%dir%\%latest%" "%dest%"
	echo changing to %dest%
	pushd %dest%
	echo unzipping %latest%
	"c:\Program Files\7-Zip\7z.exe" x -x!DeployMaster*.bat "%latest%"
	if exist DeployReleaseToImpactWeb-Test.bat (
		call DeployReleaseToImpactWeb-Test.bat %*
	) else (
		echo DeployReleaseToImpactWeb-Test.bat does not exist in %dest%
	)
)