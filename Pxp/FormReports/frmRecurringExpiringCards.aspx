<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" EnableEventValidation="false"
	AutoEventWireup="true" Inherits="frmRecurringExpiringCards"
	Title="Credit Card Expiration Report" Codebehind="frmRecurringExpiringCards.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
	<asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
		The credit card expiration report will display every credit card that is nearing
		expiration or expired.
	</asp:Panel>
	<asp:ValidationSummary ID="ValidationSummary1" runat="server"></asp:ValidationSummary>
	<asp:Panel ID="pnlSearch" runat="server" Height="" Width="">
		<table width="100%">
			<tr>
				<td valign="top">
					<table>
						<tr>
							<td class="lblEdit">
								Cards Expiring in:</td>
							<td>
								<asp:DropDownList ID="cboMonths" runat="server" Width="125px">
									<asp:ListItem Value="0">Expired</asp:ListItem>
									<asp:ListItem Value="1">1 Month</asp:ListItem>
									<asp:ListItem Value="2">2 Months</asp:ListItem>
									<asp:ListItem Value="3">3 Months</asp:ListItem>
									<asp:ListItem Value="4">4 Months</asp:ListItem>
									<asp:ListItem Value="5">5 Months</asp:ListItem>
									<asp:ListItem Value="6">6 Months</asp:ListItem>
								</asp:DropDownList>
							</td>
						</tr>
					</table>
				</td>
				<td valign="top" style="width: 50%">
				</td>
			</tr>
		</table>
		<div class="pagefooter">
			<table width="100%">
				<tr>
					<td style="width: 43%">
						<center>
							<asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"
								CssClass="button" TabIndex="140" />&nbsp;<asp:Button ID="btnReset" CssClass="button"
									runat="server" Text="Reset" OnClick="btnReset_Click" CausesValidation="False"
									TabIndex="150" />
						</center>
					</td>
					<td align="right">
						&nbsp;</td>
				</tr>
			</table>
		</div>
	</asp:Panel>
	<br />
	<asp:Panel runat="server" ID="pnlDetail">
		<table width="100%">
			<tr>
				<td class="lblLeft">
					Page Size:
					<asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
						<asp:ListItem Selected="True" Value="10">10</asp:ListItem>
						<asp:ListItem Value="25">25</asp:ListItem>
						<asp:ListItem Value="50">50</asp:ListItem>
						<asp:ListItem Value="100">100</asp:ListItem>
						<asp:ListItem Value="250">250</asp:ListItem>
						<asp:ListItem Value="500">500</asp:ListItem>
					</asp:DropDownList></td>
				<td class="lblRight">
					<asp:Label ID="lblRecordCount" runat="server" Text=""></asp:Label></td>
			</tr>
			<tr>
				<td colspan="2">
					<asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
						CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
						OnPageIndexChanging="grd_PageIndexChanging" DataSourceID="odsTransactions" AllowSorting="True"
						ShowFooter="True" OnRowCommand="grd_RowCommand" OnRowDataBound="grd_RowDataBound"
						OnSorting="grd_Sorting" DataKeyNames="IsCustomer">
						<Columns>
							<asp:TemplateField HeaderText="Select">
								<ItemTemplate>
									<asp:LinkButton ID="lnkTransID" runat="server" Text="Select" CommandName="Select"
										CausesValidation="false"></asp:LinkButton>
								</ItemTemplate>
								<ItemStyle Width="30px" />
							</asp:TemplateField>
							<asp:BoundField DataField="CustomerID" HeaderText="CustomerID" SortExpression="CustomerID">
								<ItemStyle Width="50px" />
							</asp:BoundField>
							<asp:BoundField HeaderText="Customer Name" SortExpression="CustomerName" DataField="CustomerName" />
							<asp:BoundField DataField="FirstName" HeaderText="First Name" SortExpression="FirstName">
								<ItemStyle Width="80px" />
							</asp:BoundField>
							<asp:BoundField DataField="LastName" HeaderText="Last Name" SortExpression="LastName">
								<ItemStyle Width="80px" />
							</asp:BoundField>
							<%-- <asp:BoundField DataField="Email" HeaderText="Email" SortExpression="Email">
                                <ItemStyle Width="80px" />
                            </asp:BoundField>
                          --%>
							<asp:BoundField DataField="AcctNo" HeaderText="Acct. #" SortExpression="AcctNo">
								<ItemStyle Width="55px" />
							</asp:BoundField>
							<asp:BoundField DataField="ExpDate" HeaderText="Exp. Date" SortExpression="ExpDate">
								<ItemStyle Width="50px" />
							</asp:BoundField>
							<asp:BoundField DataField="ScheduleDescription" HeaderText="Schedule Description"
								SortExpression="ScheduleDescription">
								<ItemStyle Width="100px" />
							</asp:BoundField>
							<asp:BoundField DataField="NextChargeDate" HeaderText="Next Charge" SortExpression="NextChargeDate">
								<ItemStyle Width="50px" />
							</asp:BoundField>
							<asp:BoundField DataField="BillingAddress" HeaderText="Billing Address" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="BillingCity" HeaderText="Billing City" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="BillingState" HeaderText="Billing State" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="BillingZip" HeaderText="Billing Zip" Visible="False" ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="PhoneNo" HeaderText="Billing Phone" Visible="False" ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="BillingFax" HeaderText="Billing Fax" Visible="False" ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="Email" HeaderText="Billing Email" Visible="False" ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="BillingCountry" HeaderText="Billing Country" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N}" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo1" HeaderText="Custom Info 1" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo2" HeaderText="Custom Info 2" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo3" HeaderText="Custom Info 3" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo4" HeaderText="Custom Info 4" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo5" HeaderText="Custom Info 5" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo6" HeaderText="Custom Info 6" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo7" HeaderText="Custom Info 7" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo8" HeaderText="Custom Info 8" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo9" HeaderText="Custom Info 9" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo10" HeaderText="Custom Info 10" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo11" HeaderText="Custom Info 11" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo12" HeaderText="Custom Info 12" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo13" HeaderText="Custom Info 13" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo14" HeaderText="Custom Info 14" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo15" HeaderText="Custom Info 15" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo16" HeaderText="Custom Info 16" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo17" HeaderText="Custom Info 17" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo18" HeaderText="Custom Info 18" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo19" HeaderText="Custom Info 19" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
							<asp:BoundField DataField="CustomInfo20" HeaderText="Custom Info 20" Visible="False"
								ItemStyle-CssClass="togglehiddenfields" />
						</Columns>
						<PagerStyle CssClass="pgr" />
						<FooterStyle CssClass="footer" />
						<AlternatingRowStyle CssClass="alt" />
						<PagerSettings Mode="NumericFirstLast" />
					</asp:GridView>
					<asp:ObjectDataSource ID="odsTransactions" runat="server" MaximumRowsParameterName="PageSize"
						StartRowIndexParameterName="CurrentPage" EnablePaging="true" TypeName="DataGridPaging"
						OnSelecting="odsTransactions_Selecting">
						<SelectParameters>
							<asp:Parameter Name="prms" Type="Object" />
							<asp:Parameter Name="PageSize" Type="int32" />
							<asp:Parameter Name="CurrentPage" Type="int32" />
							<asp:Parameter Name="ControlID" Type="String" />
						</SelectParameters>
					</asp:ObjectDataSource>
				</td>
			</tr>
			<tr>
				<td colspan="2">
					<div class="bucketfooter">
						<table width="100%">
							<tr>
								<td align="left">
									<asp:DropDownList ID="ddlRange" runat="server">
										<asp:ListItem Value="Current">Export Current Page</asp:ListItem>
										<asp:ListItem Value="All">Export All Pages</asp:ListItem>
									</asp:DropDownList>
									<asp:DropDownList ID="ddlSelectExportFormat" runat="server">
										<asp:ListItem Value="excel">in Excel Format</asp:ListItem>
										<asp:ListItem Value="pdf">in PDF Format</asp:ListItem>
										<asp:ListItem Value="csv">in CSV Format</asp:ListItem>
										<asp:ListItem Value="tab">in Tab Delimited Format</asp:ListItem>
									</asp:DropDownList>
									<asp:Button ID="btnExport" runat="server" CssClass="button" Text="Begin Export" OnClick="btnExport_Click" />
								</td>
								<td align="right">
									Note: Export contains additional fields.</td>
							</tr>
						</table>	
					</div>
				</td>
			</tr>
		</table>
	</asp:Panel>
	<asp:Panel runat="server" ID="pnlNoData" Visible="false">
		No Data.....
	</asp:Panel>
</asp:Content>
