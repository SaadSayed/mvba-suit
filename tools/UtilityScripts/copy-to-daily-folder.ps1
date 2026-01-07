##############################################################################
##
## Copy-To-Daily-Folder.ps1
##
##
## This script copies files from the source folder to the destination (dest)
## folder using robocopy for a particular file date or a range of file dates.
##
## In order to run this or any other PowerShell script, you will need to
## configure your PoSh environment to run scripts.  Type Help 
## Set-ExecutionPolicy at a PoSh prompt to learn more.
##
## The script is a wrapper around robocopy with some validation.
##
## It validates that the source is a valid directory and that the startDate
## and optional endDate can be parsed as dates.
##
## Then, it calls robocopy in a loop for each day between startDate and
## endDate passing each day as the /maxage:n parameter (in YYYYMMDD format)
## and the following day as the /minage:n parameter. For each day, it sets
## robocopy's destination parameter to the dest parameter passed in with the
## date in YYYYMMDD format appended (e.g. dest.20120227).
##
##
## SYNTAX 
##  Copy-To-Daily-Folder [-move] [-appendDate] source dest startDate [endDate]
##
##
## PARAMETERS
##
##  -move <SwitchParameter>
##       If included, moves the files instead of copying them. Adds the
##       /mov switch to the underlying call to robocopy.
##
##  -appendDate <SwitchParameter>
##       If included, appends the date to the destination folder for each
##       day in YYYYMMDD format.
##
##  source <string>
##       Source folder passed directly to robocopy. If the source string
##       is not a valid directory, the script stops with an error to the
##       user.
## 
##  dest <string>
##       Destination folder passed to robocopy. If the appendDate switch
##       is included, this script appends the date (in YYYYMMDD format)
##       to the end of the dest value before passing it to robocopy.
##       (e.g. output folders have the format dest.YYYYMMDD. Otherwise,
##       the files are copied directly to the dest folder.
##
##  startDate <string>
##       Optional parameter. If not sent, today's date is used for the
##       start date. If a single date is passed, then the script copies 
##       the files with a last modified date equal to date into a single
##       output folder. If there is an endDate, then the script copies the
##       files for each day between startDate and endDate inclusively to
##       individual output folders. Any string that PowerShell can convert
##       convert to a date using <date> -as [DateTime] will work.
##       Otherwise, the script stops with an error to the user.
##
##  endDate <string>
##       Optional parameter. If not included, it is set to the value of
##       startDate. Files are copied into individual output folders for
##       everyday between startDate and endDate, inclusively.
##
##      
##############################################################################

Param ( [switch] $move, [switch] $appendDate, [string] $source, [string] $dest, [string] $startDate = (Get-Date).AddDays(-1), [string] $endDate)
#Param ( [switch] $move, [switch] $appendDate, [string] $source, [string] $dest, [string] $startDate = (Get-Date).AddYears(-3), [string] $endDate = (Get-Date))

#
# This code copy and pasted from the url uses an unsupported work-around to handle a Powershell bug when
# redirecting output to a file. It will probably break with a future version of Powershell.
#
# See http://www.leeholmes.com/blog/2008/07/30/workaround-the-os-handles-position-is-not-what-filestream-expected/
#

$bindingFlags = [Reflection.BindingFlags] “Instance,NonPublic,GetField”
$objectRef = $host.GetType().GetField(“externalHostRef”, $bindingFlags).GetValue($host)
$bindingFlags = [Reflection.BindingFlags] “Instance,NonPublic,GetProperty”
$consoleHost = $objectRef.GetType().GetProperty(“Value”, $bindingFlags).GetValue($objectRef, @())
[void] $consoleHost.GetType().GetProperty(“IsStandardOutputRedirected”, $bindingFlags).GetValue($consoleHost, @())
$bindingFlags = [Reflection.BindingFlags] “Instance,NonPublic,GetField”
$field = $consoleHost.GetType().GetField(“standardOutputWriter”, $bindingFlags)
$field.SetValue($consoleHost, [Console]::Out)
$field2 = $consoleHost.GetType().GetField(“standardErrorWriter”, $bindingFlags)
$field2.SetValue($consoleHost, [Console]::Out)

Write-Debug "Param move $move"
Write-Debug "Param appendDate $appendDate"
Write-Debug "Param source $source"
Write-Debug "Param dest $dest"
Write-Debug "Param startDate $startDate"
Write-Debug "Param endDate $endDate"

$validationFailed = 0

if (!$source)
{
  Write-Output "Source is a required paramter"
  $validationFailed = 1
}

if (($source) -and !(Test-Path $source -pathType container))
{  
  Write-Output "Source, $source, is not a valid directory"
  $validationFailed = 1
}

if (!$dest)
{  
  Write-Output "Dest is a required parameter"
  $validationFailed = 1
}

$startWorkDate = $startDate -as [DateTime];

if (!$startWorkDate)
{
  Write-Output "startDate: $startDate is not a valid date"
  $validationFailed = 1
}

if ((!$endDate) -or ($endDate -eq ""))
{
    $endWorkDate = $startWorkDate
}
else
{
  $endWorkDate = $endDate -as [DateTime];
  if (!$endWorkDate)
  {
    Write-Output "endDate: $endDate is not a valid date"
    $validationFailed = 1
  }
}

if ($validationFailed)
{
    exit 1
}

$workDate = $startWorkDate

$includeMov = ""

if ($move)
{
    $includeMov = "/mov"    
}

while ($workDate -le $endWorkDate)
{
    Write-Output "Starting file processing for workDate $workDate at $(get-date)"
    
    $nextDay = $workDate.AddDays(1)
#    $nextDay = $endWorkDate

    $formattedDate = $workDate.ToString('yyyyMMdd')
    $formattedNextDay = $nextDay.ToString('yyyyMMdd')

    $maxAge = [string]::Format("/maxage:{0}", $formattedDate)
    $minAge = [string]::Format("/minage:{0}", $formattedNextDay)
    
    $outputFileBase = Split-Path $dest -Leaf
    $outputFilePath = Split-Path $dest -Parent
    
    if ($appendDate)
    {
        $outputFile = "$outputFileBase.$formattedDate"
    }
    else
    {
        $outputFile = $outputFileBase
    }
    
    if ($outputFilePath)
    {
        $destination = Join-Path $outputFilePath -childPath $outputFile
    }
    else 
    {
        $destination = $outputFile
    }

#    robocopy $source $destination $includeMov /ndl /nfl /np $maxAge $minAge /r:5 /w:2 "/log+:$destination.robocopy.log"
    Write-Output "robocopy $source $destination $includeMov /ndl /nfl /np $minAge /r:5 /w:2 /log+:$destination.robocopy.log"
    robocopy $source $destination $includeMov /ndl /nfl /np $minAge /r:5 /w:2 "/log+:$destination.robocopy.log"
	
	if ( ($LASTEXITCODE -eq 0) -or ($LASTEXITCODE -eq 1) ) 
    {
        if (Test-Path "$destination.robocopy.log")
		{
			Remove-Item "$destination.robocopy.log"
		}
    }
    else
    { 
        Write-Output ""
        Write-Output " Error copying the files using robocopy" 
        Write-Output " The robocopy log file $destination.robocopy.log will not be deleted." 
    } 
    
    if ((Get-Item $destination).GetFiles().Count -ne 0)
    {
        Write-Output ""
        Write-Output " Archiving files using 7-zip from:"
        Write-Output "     $destination folder"
        Write-Output "   to:"
        Write-Output "     $destination.7z file..."

        &7z.exe a -t7z "$destination.7z" "$destination\*" -y -mmt4 > "$destination.7z.log"
    	
	    $ArchiveFileSucceeded = ($LASTEXITCODE -eq 0)
        
        if ( $ArchiveFileSucceeded ) 
        {
            $extractionFolder = "$destination.extracted"
            $outputOption = "-o$extractionFolder"
        
            Write-Output ""
            Write-Output " Extracting files from:"
            Write-Output "     $destination.7z folder"
            Write-Output "   to compare to:"
            Write-Output "     $destination folder..."
        
            &7z.exe e "$destination.7z"	$outputOption -y > "$destination.7z.extracted.log"
            if ($LASTEXITCODE -eq 0)
            {
                Write-Output ""
                Write-Output " Extraction complete."
                if (Test-Path "$destination.7z.log")
                {
                    Remove-Item "$destination.7z.extracted.log"
        		}		
            }
            else
            {
                Write-Output ""               
                Write-Output " Error extracting from the 7-zip archive $destination.7z" 
                Write-Output " The 7-zip log file $destination.7z.extracted.log will not be deleted."
            }
        
            Write-Output ""
            Write-Output " Comparing extracted files in $extractionFolder folder"
            Write-Output "   to original files in $destination folder..."
        
            $originalFileList = get-childItem -path $destination -recurse | sort-object name
            $restoredFileList = get-childItem -path $extractionFolder -recurse | sort-object name
            $fileComparision = compare-object $originalFileList $restoredFileList -property name,lastwritetime	   
		
            if (($fileComparision) -and ($fileComparison.Count -ne 0))
            {
                Write-Output ""
                Write-Output " The files extracted from the archive for $workDate did not match the files archived."
                Write-Output " See below. The SideIndicator for original files is <= and for restored files is =>"
                Write-Output " $fileComparison"
            }
            else
            {
                Write-Output ""
                Write-Output " Comparison of extracted files to original files complete. All files match."
            }
            remove-item $extractionFolder -recurse
		
            if (Test-Path "$destination.7z.log")
            {
                Remove-Item "$destination.7z.log"
            }       
        }
        else
        { 
            Write-Output ""
            Write-Output " Error creating the 7-zip archive" 
            Write-Output " The 7-zip log file $destination.7z.log will not be deleted."
        } 

    }
	
    remove-item "$destination" -recurse
    
    $workDate = $nextDay
}