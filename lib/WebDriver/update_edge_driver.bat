@echo off

cd C:\projects\mvba-suit\lib\WebDriver\
bitsadmin.exe /transfer "JobName" https://msedgewebdriverstorage.blob.core.windows.net/edgewebdriver/LATEST_STABLE C:\projects\mvba-suit\lib\WebDriver\latest_edge_version.txt
for /f %%a in ('type latest_edge_version.txt') do set "Version=%%a" & Goto :fetch
:fetch
bitsadmin.exe /transfer "JobName" https://msedgewebdriverstorage.blob.core.windows.net/edgewebdriver/%Version%/edgedriver_win64.zip C:\projects\mvba-suit\lib\WebDriver\edgedriver_win64.zip
rem cls
"c:\Program Files\7-Zip\7z.exe" x -y edgedriver_win64.zip msedgedriver.exe > nul
del edgedriver_win64.zip
echo.
echo.
echo.
echo          downloaded EdgeDriver version %Version%
echo.
echo.
echo.
@pause