<script language="vb" runat="server">
   Sub Page_Load(source as Object, e as EventArgs)
      Dim ts as TimeSpan = TimeSpan.FromMilliseconds(Environment.TickCount)

      ltlUptime.Text = "The Web server has been running for:<br>" & _
          ts.Days & " days, " & ts.Hours & " hours, " & _
          "and " & ts.Minutes & " minutes."
   End Sub
</script>

<asp:literal id="ltlUptime" runat="server" />

