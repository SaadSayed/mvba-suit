robocopy C:\WebSites\SuitSystem.DeployTools\tools\UtilityScripts\messages\ C:\WebSites\SuitSystem.Messages *UpdateRavenDbTaxes*.data /R:5 /W:10
rem .request files must be moved after the data files exist, otherwise message processor can throw
robocopy C:\WebSites\SuitSystem.DeployTools\tools\UtilityScripts\messages\ C:\WebSites\SuitSystem.Messages *UpdateRavenDbTaxes*.request /R:5 /W:10