<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmBatchUpload" Title="Batch Upload" Codebehind="frmBatchUpload.aspx.cs" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        Our program polls the upload directories every fifteen minutes to look for files
        that have been uploaded for processing. A response file will be generated after
        the file has been processed.
    </asp:Panel>
    &nbsp; <a href="#" onclick="btnDialogWindow_onClick()">View Import Instructions</a>
    <div style="text-align: left;">
        <asp:Panel ID="pnlSetup" runat="server" Visible="false">
            <b>Your upload directory is being created. Please try back in an hour.</b>
        </asp:Panel>
        <asp:Panel ID="pnlSettings" runat="server" Height="" Width="">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <p>
                        <br />
                        &nbsp;&nbsp;Download template
                        <asp:DropDownList ID="lstTemplates" runat="server" AutoPostBack="True" OnSelectedIndexChanged="lstTemplates_SelectedIndexChanged">
                            <asp:ListItem Value="CC">Credit Card Batch File</asp:ListItem>
                            <asp:ListItem Value="ACH">ACH Batch File</asp:ListItem>
                        </asp:DropDownList>
                        &nbsp;<asp:HyperLink ID="lnkDownload" runat="server" NavigateUrl="~/Resources/Batch_CC_V2.xls">Download</asp:HyperLink><br />
                        <br />
                        <%--                <asp:HyperLink ID="lnkTemplateCC" Target="_blank" NavigateUrl="~/Resources/Batch_CC_V2.xls" runat="server">Credit Card Batch Template</asp:HyperLink><br />
                
>> Download template 
                <asp:HyperLink ID="lnkTemplateACH" Target="_blank" NavigateUrl="~/Resources/Batch_ACH.xls" runat="server">ACH Batch Template</asp:HyperLink><br />
--%>
                    </p>
                </ContentTemplate>
            </asp:UpdatePanel>
            <table>
                <tr>
                    <td>
                        File:</td>
                    <td>
                        <asp:FileUpload ID="FileUpload1" runat="server" /></td>
                    <td>
                        <asp:Button ID="btnUpload" runat="server" Width="90px" Text="Upload" OnClick="btnUpload_Click"
                            CausesValidation="false" /></td>
                </tr>
            </table>
            <br />
            <br />
            <br />
            <fieldset>
                <legend>Files:</legend>
                <asp:Panel ID="pnlFiles" runat="server">
                    <asp:GridView ID="grdFiles" runat="server" AutoGenerateColumns="False" CssClass="mGrid"
                        AlternatingRowStyle-CssClass="alt" PagerStyle-CssClass="pgr" FooterStyle-CssClass="footer"
                        Font-Names="verdana" Font-Size="X-Small" OnRowDataBound="grdFiles_RowDataBound"
                        OnRowCommand="grdFiles_RowCommand">
                        <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                        <Columns>
                            <asp:TemplateField HeaderText="File Name">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkFileName" runat="server"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="FileDate" HeaderText="File Date" />
                            <asp:BoundField DataField="FileSize" HeaderText="File Size" />
                        </Columns>
                        <FooterStyle CssClass="footer" />
                        <PagerStyle CssClass="pgr" />
                        <AlternatingRowStyle CssClass="alt" />
                    </asp:GridView>
                    <br />
                </asp:Panel>
                
                <p><asp:Label ID="lblNoFiles" runat="server" Text="No files..."></asp:Label></p>
                
                <center>
                    <asp:Button ID="btnRefresh" CssClass="button" runat="server" OnClick="btnRefresh_Click"
                        Text="Refresh" /></center>
            </fieldset>
        </asp:Panel>
        <br />
    </div>
    <ig:WebDialogWindow ID="dlgMessage" runat="server" Height="600px" Width="600px" Modal="True"
        InitialLocation="Centered" WindowState="Hidden">
        <ContentPane ScrollBars="Hidden">
            <Template>
                <div class="dialog">
                    <p>
                        Batch Import Instructions:
                    </p>
                    <ul>
                        <li>Select the correct batch template for either Credit Card batch or ACH batch. Download</li>
                        <li>Organize your data into rows, with one row per client matching the sample upload
                            sheet. Comments are included to help describe the fields.</li>
                        <li>Once data is ready, go to the "File" menu, and click "Save As.."</li>
                        <li>Click the dropdown box at the bottom labeled "Save as type" and select "Text (Tab
                            delimited)</li>
                        <li>For Credit Card Batch, name the file "YYYYMMDDXX.CCB"
                            <ul>
                                <li>You must include the "quotation marks".</li>
                                <li>XX is your own defined number. Ex. 01, 02, 03, etc... </li>
                            </ul>
                        </li>
                        <li>For ACH Batch, name the file "YYYYMMDDXX.ACH"
                            <ul>
                                <li>You must include the "quotation marks". </li>
                                <li>XX is your own defined number. Ex. 01, 02, 03, etc�.</li>
                            </ul>
                        </li>
                        <li>Save your file. If asked about formatting, click "Yes". </li>
                    </ul>
                    <p>
                        Additional Import Notes:
                    </p>
                    <ul>
                        <li>Excel will often take 16 digit numbers, such as a credit card number and round the
                            last digit. You can get around this by changing the format to "Text". </li>
                        <li>Hover your mouse over the data field to display detailed information. </li>
                        <li>Pay special attention to the naming convention and file format. </li>
                    </ul>
                </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Batch Upload Instructions">
        </Header>
    </ig:WebDialogWindow>

    <script type="text/javascript">
          
        function btnDialogWindow_onClick() {
            var webDialogWindow = $find('<%= dlgMessage.ClientID %>');
            webDialogWindow.show();
        }
    </script>
</asp:Content>
