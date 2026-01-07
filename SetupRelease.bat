@echo off
setlocal
if exist \\fs-dev\Build\BuildArtifacts\iMPACT\releaseUITested (
	rem new network
	set "dir=\\fs-dev\Build\BuildArtifacts\iMPACT\releaseUITested"
) else (
	rem old network
	set "dir=\\fsa\Shares2\DEV\Build Artifacts\iMPACT\releaseUITested"
)
echo will get files from: %dir%
copy "%dir%\Setup*.bat" .
set "dest=SuitSystem.DeployTools"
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
	if "%COMPUTERNAME%" == "SUITWEBTST" (
		call DeployReleaseToTest.bat %*
	) else (
		if "%COMPUTERNAME%" == "SUITWEBPRD" (
			call DeployReleaseToProd.bat %*
		) else (
			echo now run a Deploy bat file
		)
	)
) else (
    echo No files found in %dir%
)