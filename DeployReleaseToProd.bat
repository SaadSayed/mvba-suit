Builder\Builder.exe deploy_and_copydist environment=prod compile_mode=Release --quiet %*
net start mvbamessageprocessor
