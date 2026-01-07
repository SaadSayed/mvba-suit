@echo off

net stop w3svc

cd .\EnterpriseWeb

del *.* /f /q > ..\DeployEnterpriseWeb.bat.log

del Administration /f /q >> ..\DeployEnterpriseWeb.bat.log
rd Administration /s /q

del bin /f /q >> ..\DeployEnterpriseWeb.bat.log
rd bin /s /q

del App_Browsers /f /q >> ..\DeployEnterpriseWeb.bat.log
rd App_Browsers /s /q

del Controls /f /q >> ..\DeployEnterpriseWeb.bat.log
rd Controls /s /q

del Help /f /q >> ..\DeployEnterpriseWeb.bat.log
rd Help /s /q

del PetersDatePackage /s /f /q >> ..\DeployEnterpriseWeb.bat.log
rd PetersDatePackage /s /q

del Views /s /f /q >> ..\DeployEnterpriseWeb.bat.log
rd Views /s /q

del WorkOrder /s /f /q >> ..\DeployEnterpriseWeb.bat.log
rd WorkOrder /s /q

del Dataload /f /q >> ..\DeployEnterpriseWeb.bat.log
rd Dataload /s /q

del ManualEntry /f /q >> ..\DeployEnterpriseWeb.bat.log
rd ManualEntry /s /q

del Public /f /q >> ..\DeployEnterpriseWeb.bat.log
rd Public /s /q

del Reference /f /q >> ..\DeployEnterpriseWeb.bat.log
rd Reference /s /q

del Reports /f /q  >> ..\DeployEnterpriseWeb.bat.log
rd Reports /s /q

del Templates /f /s /q >> ..\DeployEnterpriseWeb.bat.log
rd Templates /s /q 

cd ..

"c:\Program Files\7-Zip\7z.exe" x -y -oEnterpriseWeb %1 >> DeployEnterpriseWeb.bat.log

Call Deploy %2

net start w3svc

