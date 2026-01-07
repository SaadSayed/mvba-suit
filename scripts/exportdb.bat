
@echo off

rem *******************************************************************
rem * ExportDB.bat
rem *
rem * Created by:  Weston Binford
rem *
rem * Created on:  03.10.2005
rem *
rem *
rem * Modification History:
rem *
rem *   Modified by:  Weston Binford
rem *
rem *   Modified on:  
rem *
rem *   Modification
rem *     Desc:	  	* 
rem *
rem *
rem *******************************************************************


if {%1} == {} goto Usage
if {%1} == {/?} goto Usage

exp %1/%2 file=%1_%3_%4.dmp log=%1_%3_%4.log owner=%1 consistent=y STATISTICS=NONE

rem zip %1_%3_%4.zip %1_%3_%4.*

rem xcopy %1_%3_%4.zip "\\entfilesvr\backups\Database Exports\"

rem del %1_%3_%4.dmp

rem del %1_%3_%4.log

goto End

:Usage

echo Creates an Oracle export using the exp utility:
echo.
echo EXPORTDB schema password datetimestamp machine_name


:End