<%@ Page language="c#" Codebehind="OpenFile.aspx.cs" AutoEventWireup="false" Inherits="perrmissionTest.OpenFile" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>OpenFile</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
	</HEAD>
	<body MS_POSITIONING="GridLayout">
		<form id="Form1" method="post" runat="server">
			<asp:Button id="Bopen" style="Z-INDEX: 101; LEFT: 96px; POSITION: absolute; TOP: 8px" runat="server"
				Text="Write to File" Width="152px"></asp:Button>
			<asp:Label id="Lstatus" style="Z-INDEX: 102; LEFT: 56px; POSITION: absolute; TOP: 80px" runat="server"
				Width="120px" Visible="False"> File Closed</asp:Label>
			<asp:Label id="Lcount" style="Z-INDEX: 103; LEFT: 272px; POSITION: absolute; TOP: 16px" runat="server"
				Width="456px" Height="320px">Count of lines</asp:Label></form>
	</body>
</HTML>
