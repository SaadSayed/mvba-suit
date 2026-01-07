
@echo off

rem *******************************************************************
rem * ImportDB.bat
rem *
rem * Created by:  Weston Binford
rem *
rem * Created on:  03.15.2005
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

sqlplus %1/%2 @RecreateSchema %5

imp %1/%2 file=%3.dmp log=%3_import.log fromuser=%4 touser=%5 STATISTICS=NONE

goto End

:Usage

echo Recreates a user and imports a schema using the imp utility:
echo.
echo IMPORTDB user password filename originalSchema newSchema
echo.
echo Detailed Description:
echo This batch file calls a sqlplus script to drop 
echo 


:End