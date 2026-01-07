net stop mvbamessageprocessor

robocopy C:\WebSites\SuitSystem.Messages\archive C:\WebSites\SuitSystem.Messages *UpdateCaseEventRecordAsync*.data /mov /R:5 /W:10
robocopy C:\WebSites\SuitSystem.Messages\archive C:\WebSites\SuitSystem.Messages *UpdateCaseEventRecordAsync*.request /mov /R:5 /W:10

net start mvbamessageprocessor

