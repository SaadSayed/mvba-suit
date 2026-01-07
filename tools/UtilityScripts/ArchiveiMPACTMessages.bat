
@echo off
echo Archiving iMPACT Messages from yesterday...

rem Runs every morning at 2:00am using Windows Task Scheduler to create
rem a 7z archive of the SuitSystem.Messages/Archive folder and verify
rem the contents by unzipping the archive and comparing those files to
rem the original.

rem Start in C:\WebSites\SuitSystem.Messages

%SystemRoot%\system32\WindowsPowerShell\v1.0\powershell.exe ..\SuitSystem.DeployTools\tools\UtilityScripts\copy-to-daily-folder.ps1 -move -appendDate .\Archive ..\temp\Backups\iMPACT.Messages\iMPACT.Messages.Archive >> ..\SuitSystem.Logs\ArchiveDailyiMPACTMessages.log

echo ...done.