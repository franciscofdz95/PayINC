<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" EnableEventValidation="false"
    AutoEventWireup="true" Inherits="frmAddLevelData" Title="Level 2/3 Data" CodeBehind="frmAddLevelData.aspx.cs" %>

<%@ Register Src="~/FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc3" %>
<%@ Register Src="~/FormPanels/wucTransactionSale.ascx" TagName="wucTransactionSale"
    TagPrefix="uc1" %>
<%@ Register Src="~/FormPanels/Level2nLevel3Data/wucAddEditLevelData.ascx" TagName="wucLevelData"
    TagPrefix="uc4" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language="javascript">
        function showButtons(istrue) { }
    </script>
       
    <asp:UpdatePanel runat="server" ID="pnl2">
        <ContentTemplate>
             <uc3:wucMessage runat="server" ID="wucMessage1" DisplayMessages="true" />
            <asp:Panel runat="server" ID="defaultSearch">
                <table>
                 <tr>
                        <td>
                           <%-- <uc4:wucLevelData ID="pnlLevelData" runat="server" ReadOnly="false" />--%>
                         <uc1:wucTransactionSale runat="server" Id="pnlCC" SetReadOnly="true" />
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                                <asp:Button runat="server" Text="Back to Search" ID="btnSearch" CausesValidation="false" CssClass="button" TabIndex="700" PostBackUrl="~/FormTransaction/frmLevelDataTrans.aspx" />
                                &nbsp;                              
                        <asp:Button runat="server" Text="Save" ID="btnSave" OnClick="btnSave_Click" CssClass="button" TabIndex="720" />
                                &nbsp;
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="False" CssClass="button" TabIndex="730"
                            OnClick="btnCancel_Click" />&nbsp;
                         &nbsp;
                        <asp:Button ID="btnCalculate" runat="server" Text="ReCalculate" CausesValidation="False" CssClass="button" TabIndex="740"
                            OnClick="btnCalculate_Click" />&nbsp;  
                        <asp:Button runat="server" Text="Add Item" ID="btnAdd" CausesValidation="false" CssClass="button" TabIndex="710" OnClick="btnAdd_Click" />
                            &nbsp;
                        </td>
                    </tr>
                </table>
                <hr class="line" />
                <br />

            </asp:Panel>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
            <asp:PostBackTrigger ControlID="btnSave" />
            <asp:AsyncPostBackTrigger ControlID="btnCancel" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="btnCalculate" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
