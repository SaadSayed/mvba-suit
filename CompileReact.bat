@ECHO OFF

cd src\SuitSystem.UI
echo clearing node_modules
del /f /s /q node_modules 1>nul
echo done clearing node_modules
cd ..\..

tools\Builder\bin\Debug\Builder.exe compile_react_and_update_index environment='developer'
GOTO:EOF

