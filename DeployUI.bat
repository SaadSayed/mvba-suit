@ECHO OFF

Builder\Builder.exe set_up_deploy_files environment='developer'
Builder\Builder.exe deploy_uitests_dist environment='developer'
GOTO:EOF

IF %ERRORLEVEL%==9009 GOTO:failed
GOTO:EOF

:failed
echo did you run SetupMaster.bat first?
GOTO :EOF