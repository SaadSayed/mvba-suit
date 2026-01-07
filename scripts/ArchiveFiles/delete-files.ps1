##############################################################################
##
## Delete-Files.ps1
##
## This script deletes all the files in a given folder (and, possibly, 
## subfolders).  It uses the get-childitem to get a list of files and
## passes the list to the remove-item cmdlet.
##
## In order to run this or any other PowerShell script, you will need to
## configure your PoSh environment to run scripts.  Type Help
## Set-ExecutionPolicy at a PoSh prompt to learn more.
##
## SYNTAX
##   Delete-Files [[-days] <double>, [[-path] <string[]>],
##                [-recurse], [-force] [-confirm] [-whatif] [-verbose]
##   
##  PARAMETERS
##  -days <double>
##      Specifies the number of days back from the current date/time
##      to delete files.  It will accept partial (e.g. 2.5) days.
##
##  -path <string[]>
##      Specifies a path to one or more locations. Wildcards are
##      permitted. The default location is the current directory (.).
##
##  -recurse <SwitchParameter>
##      Gets the items in the specified locations and in all child items
##      of the locations.
##
##      Recurse works only when the path points to a container that has
##      child items, such as C:\Windows or C:\Windows\*, and not when it
##      points to items that do not have child items, such as
##      C:\Windows\*.exe.
##
##  -force <SwitchParameter>
##      Overrides restrictions that prevent the command from succeeding,
##      just so the changes do not compromise security. For example, force
##      will override the read-only attribute or create directories to
##      complete a file path, but it will not attempt to change file
##      permissions.
##
##  -whatIf <SwitchParameter>
##      Describes what would happen if you executed the command without
##      actually executing the command.
##
##  -confirm <SwitchParameter>
##      Prompts you for confirmation before executing the delete on each
##      file.
##      
##      Note: While the confirmation will prompt you with Yes, Yes to All,
##            etc., the confirmation will apply to the current file only
##            because the confirm flag is being passed to the remove-item
##            cmdlet which is processing one file at a time.            
##
##  -verbose <SwitchParameter>
##      Generates detailed information about the operation, much like
##      tracing or a transaction log.
## 
##############################################################################

Param ($days = 7, [string[]] $path, [switch] $recurse, [switch] $force,
       [switch] $confirm, [switch] $whatif, [switch] $verbose  )

$today = get-date

if ($verbose)
{
  ""
  "Deleting files older than {0} in the following folder(s):" -f $today.AddDays(-$days)
  foreach ( $item in $path)
  {
    if (!$item) { "  current folder" }
    else { "  {0}" -f $item }
  }
  if ($recurse)
  {
    "(recursively)."
  }
  ""
}

get-childItem -path:$path -include:$include -recurse:$recurse  |
  foreach ($_) {
      if ($_.LastWriteTime -lt $today.AddDays(-$days)) { remove-item $_.fullname -recurse:$recurse -force:$force -confirm:$confirm -whatif:$whatif}
  }