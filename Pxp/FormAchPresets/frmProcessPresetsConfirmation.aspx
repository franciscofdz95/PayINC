<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmProcessPresetsConfirmation"
    Title="Preset Confirmation" Codebehind="frmProcessPresetsConfirmation.aspx.cs" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <fieldset>
        <legend><span class="processpresets">Process Presets</span></legend>
        <div class="buckethdrright" align="right">
            <asp:Label ID="lblSalesCount" runat="server" Text=""></asp:Label>&nbsp;</div>
        <asp:Panel ID="pnlGrid" runat="server" Height="" Width="">
            <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                DataSourceID="odsTransactions" AllowSorting="True">
                <Columns>
                    <asp:BoundField DataField="DateAdded" HeaderText="Date" DataFormatString="{0:MM/dd/yyyy}"
                        SortExpression="DateAdded" />
                    <asp:BoundField DataField="CustomerID" HeaderText="Customer ID" SortExpression="CustomerID" />
                    <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" SortExpression="CustomerName" />
                    <asp:BoundField DataField="MaskedAccountNo" HeaderText="Acct. #" SortExpression="MaskedAccountNo" />
                    <asp:BoundField DataField="NameOnAccount" HeaderText="Acct. Name" SortExpression="NameOnAccount" />
                    <asp:BoundField DataField="Amount" HeaderText="Amount" />
                    <asp:BoundField DataField="NextProcessDate" HeaderText="NextProcessDate" />
                    <asp:BoundField DataField="TransactionType" HeaderText="Pymt Method" SortExpression="TransactionType" />
                </Columns>
                <PagerStyle CssClass="pgr" />
                <FooterStyle CssClass="footer" />
                <AlternatingRowStyle CssClass="alt" />
            </asp:GridView>
            <asp:ObjectDataSource ID="odsTransactions" runat="server" MaximumRowsParameterName=""
                OnSelecting="odsTransactions_Selecting" StartRowIndexParameterName="" TypeName="DataGridPaging"
                SelectMethod="GetPendingACHPresets">
                <SelectParameters>
                    <asp:Parameter Name="prms" Type="Object" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </asp:Panel>
    </fieldset>
    <center>
        <p>
            <asp:Button ID="btnConfirm" runat="server" Text="Confirm Amount and Create ACH Transaction(s)"
                OnClick="btnConfirm_Click" />&nbsp;<asp:Button ID="btnCancel" runat="server" Text="Cancel"
                    OnClick="btnCancel_Click" /></p>
    </center>
    <p>
        
        <ig:WebDialogWindow ID="wdwMessage" runat="server" Height="150px" Width="300px" Modal="True"
            Left="250px" Top="100px" WindowState="Hidden" InitialLocation="Centered">
            <ContentPane>
                <Template>
                    <div style="margin-top: 15px; margin-left: 10px">
                        <span style="vertical-align: middle">
                            <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/information.png" /></span>
                        <span style="margin-left: 10px; vertical-align: middle">
                            <asp:Label ID="lblMessage" runat="server" Font-Bold="true" Text="Presets processed successfully..."></asp:Label></span>
                    </div>
                    <div style="text-align: right; margin-right: 15px; margin-top: 10px">
                        <asp:Button ID="btnOK" runat="server" Width="75px" Text="Ok" OnClick="btnOK_Click" /></div>
                </Template>
            </ContentPane>
            <Header CaptionText="Payment XP" Font-Bold="True" Font-Size="Medium">
                <CloseBox Visible="False" />
            </Header>
        </ig:WebDialogWindow>
    </p>
</asp:Content>
