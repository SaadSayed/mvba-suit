@ECHO OFF
echo cleaning %TEMP%
rem get rid of files like mat-debug-1996.log
del /f /q %TEMP%\mat-debug*.log 1>nul 2>nul
rem get rid of files like tmp9D90.tmp
del /f /q %TEMP%\tmp*.tmp 1>nul 2>nul

rem get rid of directories like chrome_BITS_21776_114207998
echo removing chrome_BITS_*
for /f "usebackq" %%i in (`dir /a:d /b "%TEMP%\crome_BITS_*" 2^>nul`) do rmdir /s /q "%TEMP%\%%i"  1>nul 2>nul
for /f "usebackq" %%i in (`dir /a:d /b "C:\Windows\SystemTemp\crome_BITS_*" 2^>nul`) do rmdir /s /q "C:\Windows\SystemTemp\%%i"  1>nul 2>nul

echo removing chrome_url_fetcher_*
rem get rid of directories like chrome_url_fetcher_18536_998692404
for /f "usebackq" %%i in (`dir /a:d /b "%TEMP%\chrome_url_fetcher_*" 2^>nul`) do rmdir /s /q "%TEMP%\%%i"  1>nul 2>nul

echo removing edge_BITS_*
rem get rid of directories like edge_BITS_2616_1849311173
for /f "usebackq" %%i in (`dir /a:d /b "%TEMP%\edge_BITS_*" 2^>nul`) do rmdir /s /q "%TEMP%\%%i"  1>nul 2>nul
for /f "usebackq" %%i in (`dir /a:d /b "C:\Windows\SystemTemp\edge_BITS_*" 2^>nul`) do rmdir /s /q "C:\Windows\SystemTemp\%%i" 1>nul 2>nul

echo removing scoped_dir*
rem get rid of directories like scoped_dir8_1329172111
for /f "usebackq" %%i in (`dir /a:d /b "C:\Windows\SystemTemp\scoped_dir*" 2^>nul`) do rmdir /s /q "C:\Windows\SystemTemp\%%i"  1>nul 2>nul

echo done cleaning %TEMP%
tools\Builder\bin\Debug\Builder.exe default_nodist environment='developer' --quiet %*

echo removing nunit log files
if exist "nunit-agent_*.log" del nunit-agent_*.log