'
' Invoke with command line args like this:
' <newRevNumber> <Filename Of File Containing SVNLOOK CHANGED output>
' Push the commit log info into STDIN
' 

' You'll need to change these to suit
Dim IS_TRIAL : IS_TRIAL = 0
Dim BUGZ_SERVER: BUGZ_SERVER = "entfilesvr"
Dim BUGZ_PORT: BUGZ_PORT = "80"
Dim BUGZ_URL: BUGZ_URL = "/fogbugz/"
Dim CVSSUBMIT: CVSSUBMIT = "cvsSubmit.asp"

' You do NOT need to change these
Dim TRIAL_ID : TRIAL_ID = ""

Dim BUGZ_URL_FINAL
If IS_TRIAL Then
	BUGZ_URL_FINAL = "" ' This line replaced automatically when script is downloaded from trial
Else
	BUGZ_URL_FINAL = "http://" & BUGZ_SERVER & ":" & BUGZ_PORT & BUGZ_URL
End If

Dim sTrialClause : sTrialClause = ""
If IS_TRIAL And Len(TRIAL_ID) > 0 Then
  sTrialClause = "&id=" & TRIAL_ID
End If

Sub LogIt( s )
	' To debug, change False to True on the line below
	If False Then
		Dim fso: Set fso = CreateObject("Scripting.FileSystemObject")
		Dim f: Set f = fso.OpenTextFile("C:\svnlog.txt", 8, True)
		f.WriteLine s
		f.Close
		Set f = Nothing
		Set fso = Nothing
	End If
End Sub

Dim args: Set args = WScript.Arguments.UnNamed
Dim re: Set re = New RegExp
Dim matches, match

Dim sLogInfo
sLogInfo = WScript.StdIn.ReadAll

'
' Look for bug number in the log info
'
re.IgnoreCase = True
re.Pattern = "\s*BUG[ZS]*\s*IDs*\s*[#:; ]+((\d+[ ,:;#]*)+)"

Dim ixBug: ixBug = 0
Dim bugIDString: bugIDString = ""
Set matches = re.Execute(sLogInfo)
If matches.Count > 0 Then
	LogIt("Found id matches in STDIN: " & matches.Count)
   Set match = matches(0)
   bugIDString = match.SubMatches(0)
Else
   WScript.Quit 0
End If

' Read the SVNLOOK CHANGED info from a file specified on the command line
Dim sChangesInfo
Dim fso: Set fso = CreateObject("Scripting.FileSystemObject")
Dim f: Set f = fso.OpenTextFile(args(1), 1, False)
sChangesInfo = f.ReadAll()
f.Close
Set f = Nothing
Set fso = Nothing

' Split the changes info into change type/filename sections
re.Global = True
re.Pattern = "\s*(.)\s+(.+)\s*\n"
Set matches = re.Execute(sChangesInfo)

LogIt("FilesChange matches found: " & matches.Count)

Dim arg, data, sFile, sPrev, sNew
Dim http: Set http = CreateObject("Microsoft.XMLHTTP")
Dim i

Dim bugIDlist
bugIDString = Replace(bugIDString, " ", ",")
bugIDString = Replace(bugIDString, ":", ",")
bugIDString = Replace(bugIDString, ";", ",")
bugIDString = Replace(bugIDString, "#", ",")
bugIDlist = split(bugIDString, ",")

For Each ixBug in bugIDList
  ixBug = CLng(ixBug)
  WScript.Echo "Adding bug info for Bug ID#" & ixBug & "..."
  For i = 0 To matches.Count-1
	sFile = matches(i).SubMatches(1)
	sPrev = 0 ' Subversion diffs only use one revision number
	sNew = args(0)
		If ixBug > 0 Then
			http.Open "GET", BUGZ_URL_FINAL & CVSSUBMIT & _
				"?ixBug=" & ixBug & "&sFile=" & sFile & "&sPrev=" & sPrev & "&sNew=" & sNew & sTrialClause, False
			http.Send
			If http.responseText = "OK" Then
				LogIt "SUCCESS! Bug change entered!"
			Else
				LogIt "FAILURE! Could not submit to server!"
				LogIt "Status Code: " & http.status
				LogIt http.responseText
			End If
		End If
  Next
Next
