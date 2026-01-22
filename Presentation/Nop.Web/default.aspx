<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="Nop.Web._default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
   url: <asp:textbox runat="server" Text="https://www.greenlinehose.com/catalog/shop/Hoses-by-Application/Auto-Truck-Hose-Assemblies/General-Automotive-Service-Hose/dept-1A1N?process=search&pagenum=1&itemsperpage=60&sortby=descriptionAZ&display=thumb&fqall=&fqv=&fq=&sf=&allnstr=&n=1&qdx=0&start=0&narrowby=string&nstr=g103" ID="urlTxt"></asp:textbox>
        <br />
exception: <asp:textbox runat="server" ID="excptionTxt"></asp:textbox>
        <br />
 height: <asp:textbox runat="server" Text="" ID="heighttxt"></asp:textbox>
        <br />
width: <asp:textbox runat="server" Text="" ID="widthtxt"></asp:textbox>
        <br /> 
 length: <asp:textbox runat="server" Text="" ID="lengthtxt"></asp:textbox>
        <br />
small size finder: <asp:textbox runat="server" Text="x50" ID="smallSize"></asp:textbox>
        <br />
big size finder: <asp:textbox runat="server" Text=" 50ft" ID="bigSize"></asp:textbox>
        <br />
 small label: <asp:textbox runat="server" Text=" X 50' " ID="smalllabel"></asp:textbox>
        <br />
 big label: <asp:textbox runat="server" Text=" 50 feet length - " ID="biglabel"></asp:textbox>
        <br />
 unit label: <asp:textbox runat="server" Text="per 50 feet length" ID="unitlabel"></asp:textbox>
        <br />
          <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" />
        <asp:Button ID="Button2" runat="server" Text="Button" OnClick="Button2_Click" />
    </div>
        
    </form>
</body>

