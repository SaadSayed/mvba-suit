@ECHO OFF

echo.
echo ---------------------------------------------------------------
echo RavenDB Backup Job started at %TIME% on %DATE%
echo. 
echo Parameters:
echo. 
echo     URL: %1
echo     Database: %2
echo     Destination: %3
echo.
echo ---------------------------------------------------------------
echo.

@FOR /F %%s IN ('powershell -command "(get-item env:'COMPUTERNAME').Value.ToLower()"') DO @set SERVERNAME=%%s

REM DATE & TIME STAMP

For /f "tokens=2-4 delims=/: " %%a in ('date /t') do (set DateStamp=%%c%%a%%b)
For /f "tokens=1-3 delims=/:." %%a in ("%TIME%") do (set TimeStamp=%%a%%b%%c)

set DateTimeStamp=%DateStamp%_%TimeStamp%

REM SET PATHS

set RavenTemp=c:\RavenDB\backups
set BackupFileNameRoot=%SERVERNAME%_%DateTimeStamp%

echo.
echo Backing up the RavenDB System database...
echo.
Raven.Backup.exe --url=%1 --dest=%RavenTemp%\System

echo.
echo Backing up the RavenDB %2 database...
echo.
Raven.Backup.exe --url=%1 --database=%2 --dest=%RavenTemp%\%2

echo.
echo Zipping up the files...
echo.
7z a -mx1 -sdel -stl -bt %RavenTemp%\%BackupFileNameRoot%_System %RavenTemp%\System
7z a -mx1 -sdel -stl -bt %RavenTemp%\%BackupFileNameRoot%_%2 %RavenTemp%\%2


echo Copying the files to %3...
echo.
robocopy %RavenTemp% %3 /NDL /NFL /MOV /NP /R:10 /XF do_not_delete_this_folder.txt *.log

echo.
echo ---------------------------------------------------------------
echo RavenDB Backup Job finished at %TIME% on %DATE%
echo ---------------------------------------------------------------
echo.