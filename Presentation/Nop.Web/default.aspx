<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="Nop.Web._default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
   url: <asp:textbox runat="server" Text="https://www.greenlinehose.com/index.jsp?path=find&ID=%2CHoses.by.Application%2CMarine%2Cdept-30X&ds=dept&process=search&display=thumb&pagenum=1&qdx=0&start=0&itemsperpage=60&sortby=descriptionAZ&fq=&fqv=&fqall=&narrowby=string&nstr=g381&allnstr=&n=1&sf=&ID=,Hoses.by.Application,Marine,dept-30X" ID="urlTxt"></asp:textbox>
        <br />
exception: <asp:textbox runat="server" ID="excptionTxt"></asp:textbox>
        <br />
small size finder: <asp:textbox runat="server" Text="x12.5" ID="smallSize"></asp:textbox>
        <br />
big size finder: <asp:textbox runat="server" Text=" 12ft-6in" ID="bigSize"></asp:textbox>
        <br />
 small label: <asp:textbox runat="server" Text=" X 12.5' " ID="smalllabel"></asp:textbox>
        <br />
 big label: <asp:textbox runat="server" Text=" 12 feet 6 inches length - " ID="biglabel"></asp:textbox>
        <br />
 unit label: <asp:textbox runat="server" Text="per 12.5 feet length" ID="unitlabel"></asp:textbox>
        <br />
          <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" />
        <asp:Button ID="Button2" runat="server" Text="Button" OnClick="Button2_Click" />
    </div>
        
    </form>
</body>

</html>
