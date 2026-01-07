
@echo off
echo Archiving eFileTexasCodeCache files from yesterday...

rem Runs every morning at 2:45am using Windows Task Scheduler to create
rem a 7z archive of the eFileTexasCodeCache folder and verify the
rem contents by unzipping the archive and comparing those files to the
rem original.

rem Start in C:\WebSites\temp\eFileTexasCodeCache

%SystemRoot%\system32\WindowsPowerShell\v1.0\powershell.exe ..\..\SuitSystem.DeployTools\tools\UtilityScripts\copy-to-daily-folder.ps1 -move -appendDate . ..\..\temp\Backups\iMPACT.EfileCache\iMPACT.EfileCache.Archive >> ..\..\SuitSystem.Logs\ArchiveDailyEfileCache.log

echo ...done.
