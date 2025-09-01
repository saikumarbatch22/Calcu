<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CheckboxData.aspx.cs" Inherits="Calcu.CheckboxData" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div>
                <asp:Label ID="lblHobby" runat="server" Text="Please select your Hobbies"></asp:Label><br />
                <asp:CheckBox ID="chkReading" runat="server" Text="Reading" AutoPostBack="True" OnCheckedChanged="chkReading_CheckedChanged" /><br />
                <asp:CheckBox ID="chkTraveling" runat="server" Text="Traveling" /><br />
                <asp:CheckBox ID="chkCooking" runat="server" Text="Cooking" /><br />
                <asp:CheckBox ID="chkSports" runat="server" Text="Sports" /><br />
                <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click"  /><br />
                <asp:Label ID="lblSelectedHobbies" runat="server"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>
