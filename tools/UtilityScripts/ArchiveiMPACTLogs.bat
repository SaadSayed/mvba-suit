
@echo off
echo Archiving iMPACT Logs from yesterday...

rem Runs every morning at 2:30am using Windows Task Scheduler to create
rem a 7z archive of the SuitSystem.Logs folder and verify the contents
rem by unzipping the archive and comparing those files to the original.

rem Start in c:\WebSites\SuitSystem.Logs

%SystemRoot%\system32\WindowsPowerShell\v1.0\powershell.exe ..\SuitSystem.DeployTools\tools\UtilityScripts\copy-to-daily-folder.ps1 -move -appendDate . ..\temp\Backups\iMPACT.Logs\iMPACT.Logs.Archive >> ..\SuitSystem.Logs\ArchiveDailyiMPACTLogs.log

echo ...done.