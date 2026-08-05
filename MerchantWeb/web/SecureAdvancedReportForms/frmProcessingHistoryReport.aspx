<%@ Page Title="Processing History Report" Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" CodeBehind="frmProcessingHistoryReport.aspx.cs" Inherits="frmProcessingHistoryReport" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Data" tagprefix="igchartdata" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igchart" %>
<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Resources.Appearance" tagprefix="igchartprop" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <div class="outer13">
         <div class="pageheader13">
             Processing History Report
         </div>
         <asp:Panel ID="pnlDetail" runat="server" Width="100%">
              <table width="100%">
                  <tr>
                      <td valign="top" colspan="4">
                            <table cellpadding="4" cellspacing="2" border="0" style="text-align: left">
                                <tr>
                                    <td colspan="4">
                                         <br />
                                    This Report was pulled as of
                                    <% =DateTime.Now %>
                                    <br />
                                    </td>
                                </tr>
                                <tr>
                                     <th class="lblEdit" colspan="2">
                                          From Date:
                                     </th>
                                    <td>
                                        <ig:WebDatePicker ID="wdcFromDate" runat="server" ToolTip="From Date" Width="130px"
                                        Nullable="False" SelectionOnFocus="CaretToBeginning">
                                    </ig:WebDatePicker>
                                        <%-- <asp:DropDownList ID="ddpRunFrom" runat="server" OnTextChanged="ddpRunFrom_TextChanged">
                                    </asp:DropDownList>--%>
                                    </td>
                                      <th class="lblEdit" colspan="2">
                                          To Date:
                                     </th>
                                    <td>
                                         <ig:WebDatePicker ID="wdcToDate" runat="server" ToolTip="End Date" Width="130px"
                                        Nullable="False">
                                    </ig:WebDatePicker>
                                        <%-- <asp:DropDownList ID="ddpRunTo" runat="server" OnTextChanged="ddpRunTo_TextChanged">
                                        </asp:DropDownList>--%>
                                    </td>
                                </tr>
                                <tr>
                                     <th class="lblEdit"></th>
                                     <td colspan="2">
                                         <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
                                     </td>
                                    <td  colspan="2">
                                        <asp:Button ID="btnReset" runat="server" Text="Clear" CausesValidation="False" OnClick="btnReset_Click" />
                                    </td>
                                </tr>
                            </table>
                      </td>
                  </tr>
                  
              </table>
         </asp:Panel>
         <br />
           <ig:WebTab runat="server" ID="TabControl" Enabled="true" Width="810px" OnSelectedIndexChanged="TabControl_SelectedIndexChanged">
               <Tabs>
                    <ig:ContentTabItem Text="Processing by MID">
                        <Template>
                            <br />
                            <asp:Panel runat="server" ID="pnlByMID">
                                <div class="graphsinglegrid">
                                    <fieldset>
                                        <legend>Merchant Processing History By MID</legend>
                                        <div id ="MIDReportDates" class="lblLeft">
                                            <label id="MIDFromDate">Report From Date: </label>
                                            <asp:TextBox ID="MIDFromDt" runat="server" Enabled="false"></asp:TextBox>
                                            <label id="MIDToDate">Report To Date: </label>
                                            <asp:TextBox ID="MIDToDt" runat="server" Enabled="false"></asp:TextBox>
                                        </div>
                                            <asp:GridView width="100%" HorizontalAlign="center" ID="grvByMID" runat="server"
                                            AutoGenerateColumns="false" AllowSorting="false"  CssClass="mGrid"
                                            Font-Names="Verdana"  Font-Size="x-small" CellPadding="3" ShowFooter="false">
                                            <%--<FooterStyle CssClass="footer" />--%>
                                            <PagerStyle CssClass="pgr" />
                                            <AlternatingRowStyle CssClass="alt" />
                                            <RowStyle HorizontalAlign="right" />
                                            <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                             <Columns>
                                                 <asp:BoundField DataField="Merchant ID" HeaderText="Merchant ID" />
                                                 <asp:BoundField DataField="DBA Name" HeaderText="DBA Name" SortExpression="DBAName"/>
                                                 <asp:BoundField DataField="Legal Name" HeaderText="Legal Name" SortExpression="LegalName"/>
                                                 <asp:BoundField DataField="Bank" HeaderText="Bank" SortExpression="Bank"/>
                                                 <asp:BoundField DataField="Month" HeaderText="Month" SortExpression="Month"/>
                                                 <asp:BoundField DataField="AMV" HeaderText="AMV" SortExpression="AMV" DataFormatString="{0:c}"/>
                                                 <asp:BoundField DataField="Sale Cnt" HeaderText="Sale Cnt" SortExpression="SaleCnt"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="Sale Vol" HeaderText="Sale Vol" SortExpression="SaleVol" DataFormatString="{0:c}"/>
                                                 <asp:BoundField DataField="Refund Cnt" HeaderText="Refund Cnt" SortExpression="RefundCnt"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="Refund Vol" HeaderText="Refund Vol" SortExpression="RefundVol" DataFormatString="{0:c}"/>
                                                 <asp:BoundField DataField="CB Cnt" HeaderText="CB Cnt" SortExpression="CBCnt"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="CB Vol" HeaderText="CB Vol" SortExpression="CBVol" DataFormatString="{0:c}"/>
                                                 <asp:BoundField DataField="Ref Vol Ratio" HeaderText="Ref Vol Ratio" SortExpression="RefVolRatio"   ControlStyle-CssClass="perValue" DataFormatString="{0:#0.00%}"/>
                                                 <asp:BoundField DataField="CB Cnt Ratio" HeaderText="CB Cnt Ratio" SortExpression="CBCntRatio"  ControlStyle-CssClass="perValue" DataFormatString="{0:#0.00%}"/>
                                                 <asp:BoundField DataField="CB Vol Ratio" HeaderText="CB Vol Ratio" SortExpression="CBVolRatio"   ControlStyle-CssClass="perValue" DataFormatString="{0:#0.00%}"/>
                                                 <asp:BoundField DataField="Avg Ticket" HeaderText="Avg Ticketl" SortExpression="AvgTicket" DataFormatString="{0:c}"/>
                                                 <asp:BoundField DataField="Cumulative CB Cnt Ratio" HeaderText="Cumulative CB Cnt Ratio" SortExpression="CumulativeCBCntRatio"  ControlStyle-CssClass="perValue" DataFormatString="{0:#0.00%}"/>
                                                 <asp:BoundField DataField="Visa Sale Cnt" HeaderText="Visa Sale Cnt" SortExpression="VisaSaleCnt"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="Visa Sale Vol" HeaderText="Visa Sale Vol" SortExpression="VisaSaleVol" DataFormatString="{0:c}"/>
                                                 <asp:BoundField DataField="Visa CB Cnt" HeaderText="Visa CB Cnt" SortExpression="VisaCBCnt"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="Visa CB Vol" HeaderText="Visa CB Vol" SortExpression="VisaCBVol" DataFormatString="{0:c}"/>
                                                  <asp:BoundField DataField="MC Sale Cnt" HeaderText="MC Sale Cnt" SortExpression="MCSaleCnt"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="MC Sale Vol" HeaderText="MC Sale Vol" SortExpression="MCSaleVol" DataFormatString="{0:c}"/>
                                                 <asp:BoundField DataField="MC CB Cnt" HeaderText="MC CB Cnt" SortExpression="MCCBCnt"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="MC CB Vol" HeaderText="MC CB Vol" SortExpression="MCCBVol" DataFormatString="{0:c}"/>
                                                 <asp:BoundField DataField="Disc Sale Cnt" HeaderText="Disc Sale Cnt" SortExpression="DiscSaleCnt"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="Disc Sale Vol" HeaderText="Disc Sale Vol" SortExpression="DiscSaleVol" DataFormatString="{0:c}"/>
                                                 <asp:BoundField DataField="Disc CB Cnt" HeaderText="Disc CB Cnt" SortExpression="DiscCBCnt"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="Disc CB Vol" HeaderText="Disc CB Vol" SortExpression="DiscCBVol" DataFormatString="{0:c}"/>
                                                 <asp:BoundField DataField="Amex Sale Cnt" HeaderText="Amex Sale Cnt" SortExpression="AmexSaleCnt"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="Amex Sale Vol" HeaderText="Amex Sale Vol" SortExpression="AmexSaleVol" DataFormatString="{0:c}"/>
                                                 <asp:BoundField DataField="Amex CB Cnt" HeaderText="Amex CB Cnt" SortExpression="AmexCBCnt"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="Amex CB Vol" HeaderText="Amex CB Vol" SortExpression="AmexCBVol" DataFormatString="{0:c}"/>
                                                  <asp:BoundField DataField="Amex ESA Sale Cnt" HeaderText="Amex ESA Sale Cnt" SortExpression="AmexESASaleCnt"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="Amex ESA Sale Vol" HeaderText="Amex ESA Sale Vol" SortExpression="AmexESASaleVol" DataFormatString="{0:c}"/>
                                                  <asp:BoundField DataField="Amex ESA Refund Cnt" HeaderText="Amex ESA Refund Cnt" SortExpression="AmexESARefundCnt"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="Amex ESA Refund Vol" HeaderText="Amex ESA Refund Vol" SortExpression="AmexESARefundVol" DataFormatString="{0:c}"/>
                                                  <asp:BoundField DataField="CB Cnt by Month Sold" HeaderText="CB Cnt by Month Sold" SortExpression="CBCntbyMonthSold"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="CB Vol by Month Sold" HeaderText="CB Vol by Month Sold" SortExpression="CBVolbyMonthSold" DataFormatString="{0:c}"/>
                                                 <asp:BoundField DataField="CB Cnt by Month Sold Ratio" HeaderText="CB Cnt by Month Sold Ratio" SortExpression="CBCntbyMonthSoldRatio"   ControlStyle-CssClass="perValue" DataFormatString="{0:#0.00%}"/> 
                                                 <asp:BoundField DataField="TC40 Fraud Count" HeaderText="TC40 Fraud Count" SortExpression="TC40FraudCount"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="TC40 Fraud Volume" HeaderText="TC40 Fraud Volume" SortExpression="TC40FraudVolume" DataFormatString="{0:c}"/>
                                                  <asp:BoundField DataField="TC40 Fraud Volume Ratio" HeaderText="TC40 Fraud Volume Ratio" SortExpression="TC40FraudVolumeRatio"   ControlStyle-CssClass="perValue" DataFormatString="{0:#0.00%}"/> 
                                                 <asp:BoundField DataField="SAFE Fraud Count" HeaderText="SAFE Fraud Count" SortExpression="SAFEFraudCount"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="SAFE Fraud Volume" HeaderText="SAFE Fraud Volume" SortExpression="SAFEFraudVolume" DataFormatString="{0:c}"/>
                                                  <asp:BoundField DataField="SAFE Fraud Volume Ratio" HeaderText="SAFE Fraud Volume Ratio" SortExpression="SAFEFraudVolumeRatio"   ControlStyle-CssClass="perValue" DataFormatString="{0:#0.00%}"/> 
                                             </Columns>
                                      </asp:GridView>
                                        <div class="bucketfooter">
                                          <asp:LinkButton ID="btnExpExcelProcessbyMID" runat="server" OnClick="btnExpExcelProcessbyMID_Click" >
                                              <span style="height: 25px; vertical-align: middle;">
                                               <asp:Image ID="Image6" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">
                                              Save Excel</asp:LinkButton>
                                      </div>
                                       </fieldset>
                                </div>
                            </asp:Panel>
                             <label id="lblMIDMsg" runat="server" visible ="false" style="font:bold; font-size:medium">Retrieval request timed out. Try with different or shorter date range..</label>
                            <asp:Panel ID="pnlNoRecordsMID" runat="server" Height="" Width="100%" Visible="false" Font-Bold="true"
                            Font-Size="Medium">
                            &nbsp; No Records Found...
                        </asp:Panel>
                        </Template>
                    </ig:ContentTabItem>
                    <ig:ContentTabItem runat="server" Text="Processing by Legal"><Template>
                           <br />
                             <asp:Panel runat="server" ID="pnlByLegal">
                                <div class="graphsinglegrid">
                                    <fieldset>
                                    <legend>Merchant Processing History By Legal</legend>
                                        <div id ="LegalReportDates" class="lblLeft">
                                            <label id="FromDtLegal">Report From Date: </label>
                                            <asp:TextBox ID="LegalFromDt" runat="server" Enabled="false"></asp:TextBox>
                                            <label id="ToDtLegal">Report To Date: </label>
                                            <asp:TextBox ID="LegalToDt" runat="server" Enabled="false"></asp:TextBox>
                                        </div>
                                        <asp:GridView width="100%" HorizontalAlign="center" ID="grvByLegal" runat="server"
                                          AutoGenerateColumns="false" AllowSorting="false"  CssClass="mGrid"
                                           Font-Names="Verdana"  Font-Size="x-small" CellPadding="3" ShowFooter="false">
                                            <FooterStyle CssClass="footer" />
                                            <PagerStyle CssClass="pgr" />
                                            <AlternatingRowStyle CssClass="alt" />
                                            <RowStyle HorizontalAlign="right" />
                                            <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                             <Columns>
                                                 <asp:BoundField DataField="Month" HeaderText="Month" SortExpression="Month"/>
                                                 <asp:BoundField DataField="Bank" HeaderText="Bank" SortExpression="Bank"/>
                                                 <asp:BoundField DataField="Sale Cnt" HeaderText="Sale Cnt" SortExpression="SaleCnt"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="Sale Vol" HeaderText="Sale Vol" SortExpression="SaleVol" DataFormatString="{0:c}"/>  
                                                 <asp:BoundField DataField="Refund Cnt" HeaderText="Refund Cnt" SortExpression="RefundCnt"  ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="Refund Vol" HeaderText="Refund Vol" SortExpression="RefundVol" DataFormatString="{0:c}"/>  
                                                 <asp:BoundField DataField="CB Cnt" HeaderText="CB Cnt" SortExpression="CBCnt" ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="CB Vol" HeaderText="CB Vol" SortExpression="CBVol" DataFormatString="{0:c}"/>  
                                                 <asp:BoundField DataField="CB Cnt Ratio" HeaderText="CB Cnt Ratio" SortExpression="CBCntRatio" ControlStyle-CssClass="perValue" DataFormatString="{0:#0.00%}"/> 
                                                 <asp:BoundField DataField="CB Cnt by Month Sold Ratio" HeaderText="CB Cnt by Month Sold Ratio" SortExpression="CBCntbyMonthSoldRatio" ControlStyle-CssClass="perValue" DataFormatString="{0:#0.00%}"/> 
                                                 <asp:BoundField DataField="CB Cnt by Month Sold" HeaderText="CB Cnt by Month Sold" SortExpression="CBCntbyMonthSold" ControlStyle-CssClass="intValue" DataFormatString="{0:N0}"/>
                                                 <asp:BoundField DataField="CB Per K by Month Sold" HeaderText="CBs Per $1K by Month Sold"  ControlStyle-CssClass="decValue" DataFormatString="{0:#0.00}"/>
                                             </Columns>
                                    </asp:GridView>
                                    <div class="bucketfooter">
                                          <asp:LinkButton ID="btnExpExcelProcessbyLegal" runat="server" OnClick="btnExpExcelProcessbyLegal_Click">
                                              <span style="height: 25px; vertical-align: middle;">
                                               <asp:Image ID="Image1" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">
                                              Save Excel</asp:LinkButton>
                                     </div>
                                    </fieldset>                        
                                </div>
                            </asp:Panel>
                            <label id="lblLegalMsg" runat="server" visible ="false" style="font:bold; font-size:medium">Retrieval request timed out. Try with different or shorter date range..</label>
                            <asp:Panel ID="pnlNoRecordsLegal" runat="server" Height="" Width="100%" Visible="false" Font-Bold="true"
                            Font-Size="Medium">
                            &nbsp; No Records Found...
                        </asp:Panel>
                       
                </Template>
            </ig:ContentTabItem>
          </Tabs>
               
         </ig:WebTab>
     </div>
</asp:Content>
