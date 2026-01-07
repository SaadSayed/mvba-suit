
iisweb /stop "Default Web Site"

d:

cd d:\websites\EnterpriseWeb

del *.* /f /q

del Administration /f /q
rd Administration

del bin /f /q
rd bin

del App_Browsers /f /q
rd App_Browsers

del Controls /f /q
rd Controls

del Help /f /q
rd Help

del JavaScript /f /q
rd JavaScript

del PetersDatePackage /s /f /q
rd PetersDatePackage /s /q

del Views /s /f /q
rd Views /s /q

del WorkOrder /s /f /q
rd WorkOrder /s /q

del CSS /f /s /q
rd CSS /s /q

del Dataload /f /q
rd Dataload

del Images /f /q
rd Images /s /q

del ManualEntry /f /q
rd ManualEntry

del Public /f /q
rd Public

del Reference /f /q
rd Reference

del Reports /f /q
rd Reports

del Templates /f /s /q
rd Templates /s /q

cd ..

unzip %1 -d EnterpriseWeb

Call Deploy %2

iisweb /start "Default Web Site"