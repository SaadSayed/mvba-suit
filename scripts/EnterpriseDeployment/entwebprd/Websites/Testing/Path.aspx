<script language="vb" runat="server">
   Sub Page_Load(source as Object, e as EventArgs)
      ltlEnvPath.Text = Environment.GetEnvironmentVariable("PATH")
      ltlEnvOracleHome.Text = Environment.GetEnvironmentVariable("ORACLE_HOME")

   End Sub
</script>

<asp:literal id="ltlEnvPath" runat="server" /><br>

The oracle path is:<br>
<asp:literal id="ltlEnvOracleHome" runat="server" />

