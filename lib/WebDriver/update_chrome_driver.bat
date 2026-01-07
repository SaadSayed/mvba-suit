@echo off

cd C:\projects\mvba-suit\lib\WebDriver\
bitsadmin.exe /transfer "JobName" https://googlechromelabs.github.io/chrome-for-testing/last-known-good-versions.json C:\projects\mvba-suit\lib\WebDriver\last-known-good-versions.json
..\..\tools\Jq\jq-win64.exe -r < last-known-good-versions.json ".channels.Stable.version" > latest_chromedriver_version.txt
bitsadmin.exe /transfer "JobName" https://googlechromelabs.github.io/chrome-for-testing/last-known-good-versions-with-downloads.json C:\projects\mvba-suit\lib\WebDriver\last-known-good-versions-with-downloads.json
..\..\tools\Jq\jq-win64.exe -r < last-known-good-versions-with-downloads.json ".channels.Stable.downloads.chromedriver[] |select(.platform==\"win32\").url" > latest_chromedriver_url.txt
set /p url=<C:\projects\mvba-suit\lib\WebDriver\latest_chromedriver_url.txt
bitsadmin.exe /transfer "JobName" %url% C:\projects\mvba-suit\lib\WebDriver\chromedriver_win32.zip
cls
"c:\Program Files\7-Zip\7z.exe" e -y chromedriver_win32.zip chromedriver-win32/chromedriver.exe > nul
del chromedriver_win32.zip
del last-known-good-versions.json
del last-known-good-versions-with-downloads.json
del latest_chromedriver_url.txt
set /p Version=<C:\projects\mvba-suit\lib\WebDriver\latest_chromedriver_version.txt
echo.
echo.
echo.
echo          downloaded ChromeDriver version %Version%
echo.
echo.
echo.
@pause