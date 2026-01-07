@echo off
ECHO Running npm security scans...
ECHO.

ECHO Changing directory to the script's location...
CD /D "%~dp0"
ECHO.

ECHO Downloading the latest vulnerability list from GitHub...
curl -sSL "https://api.github.com/advisories?per_page=100&ecosystem=npm" -o vulnerabilities.json
IF %ERRORLEVEL% NEQ 0 (
    ECHO.
    ECHO ERROR: Failed to download the vulnerability list using curl.
    ECHO Please check your internet connection or firewall settings.
    ECHO.
    pause
) ELSE (
    ECHO Download successful.
    ECHO.
)


ECHO Checking for known vulnerable package versions...
python check_compromised.py
ECHO.

ECHO Deleting temporary files...
IF EXIST "vulnerabilities.json" (
    DEL "vulnerabilities.json"
    ECHO Deleted vulnerabilities.json
)
ECHO.

ECHO Scan complete. Press any key to close this window.
pause