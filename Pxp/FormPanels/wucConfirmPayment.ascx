<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="FormPanels_ConfirmPayment" Codebehind="wucConfirmPayment.ascx.cs" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<ig:WebDialogWindow ID="WebDialogWindow1" runat="server" Height="420px" Width="520px"
    InitialLocation="centered" Modal="true" WindowState="Hidden">    
    <ContentPane>
        <Template>
            <div class="dialog">
                <br />
                <table><tr><td><asp:Label runat="Server" ID="lblText"> Below are possible duplicate transactions. Click Continue to process transaction or Cancel to cancel transaction.</asp:Label></td></tr>
                <tr><td>
                <asp:Panel runat="server" ID="pnlTransactions" Height="260px" Width="480px" ScrollBars="vertical"
                    Style="text-align: left;">
                    <asp:GridView ID="grd" runat="server" AutoGenerateColumns="False" CssClass="mGrid"
                        Width="99%" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt" DataSourceID="odsTransactions"
                        OnRowDataBound="grd_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="TransID" HeaderText="Trans ID" SortExpression="TransID">
                                <ItemStyle Width="40px" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Acct. #">
                                <ItemStyle Width="60px" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Amount" DataFormatString="{0:N}">
                                <ItemStyle Width="45px" HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Status">
                                <ItemStyle Width="45px" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Date" DataFormatString="{0:MM/dd/yyyy hh:mm tt}">
                                <ItemStyle Width="30px" />
                            </asp:BoundField>
                        </Columns>
                        <PagerSettings Mode="NumericFirstLast" />
                    </asp:GridView>
                    <asp:ObjectDataSource ID="odsTransactions" runat="server" OnSelecting="odsTransactions_Selecting"
                        SelectMethod="GetCCTransactionsPaging" TypeName="DataGridPaging" EnablePaging="True"
                        MaximumRowsParameterName="PageSize" StartRowIndexParameterName="CurrentPage">
                        <SelectParameters>
                            <asp:Parameter Name="prms" Type="Object" />
                            <asp:Parameter Name="PageSize" Type="Int32" />
                            <asp:Parameter Name="CurrentPage" Type="Int32" />
                            <asp:Parameter Name="ControlID" Type="String" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                </asp:Panel>
                </td></tr>
                </table>
                <br />
                <center>
                    <asp:Button ID="btnSave" runat="server" Text="Continue" OnClick="btnSave_Click" CausesValidation="False" />
                    &nbsp;
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click"
                        CausesValidation="False" />
                </center>
            </div>
        </Template>
    </ContentPane>
    <Header CaptionText="Confirm Payment">
    </Header>
</ig:WebDialogWindow>
