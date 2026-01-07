robocopy \\eFile-Prod\EndPoint$\Prod\%computername% C:\WebSites\SuitSystem.Messages *.data /mov /R:5 /W:10
rem .request files must be moved after the data files exist, otherwise message processor can throw
robocopy \\eFile-Prod\EndPoint$\Prod\%computername% C:\WebSites\SuitSystem.Messages *.request /mov /R:5 /W:10
rem .raw.xml files are the original message xml files in case we need to refer to them
robocopy \\eFile-Prod\EndPoint$\Prod\rawlog C:\WebSites\SuitSystem.Messages\Archive *.xml /mov /R:5 /W:10