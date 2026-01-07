rem @echo off
rem SubVersion -> FogBugz post-commit hook file
rem Put this into the Hooks directory in your subversion repository
rem along with the logBugDataSVN.vbs/pl file
rem Subversion calls this file with args <repos path> <revision number>

setlocal 

rem Remove forward slashes
set dirRepo=%1
call set dirRepo=%dirRepo:/=\%

rem Change to hooks dir
cd /d %dirRepo%
cd /d hooks

set LogBugDataScript=logBugDataSVN.pl
set ScriptCommand=perl

rem Grab the last two digits of the revision number
rem and append them to the log of svn changes
rem to avoid simultaneous commit scenarios causing overwrites

set ChangeFileSuffix=%2
set LogSvnChangeFile=svn%ChangeFileSuffix:~-2,2%.txt

if exist logBugDataSVN.vbs (set LogBugDataScript=logBugDataSVN.vbs)
if exist logBugDataSVN.vbs (set ScriptCommand=cscript)

svnlook changed -r %2 %1 > %temp%\%LogSvnChangeFile%
svnlook log -r %2 %1 | %ScriptCommand% %LogBugDataScript% %2 %temp%\%LogSvnChangeFile%

del %temp%\%LogSvnChangeFile%
endlocal