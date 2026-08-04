<%@ Control Language="C#" AutoEventWireup="true"
	Inherits="wucMerchants" Codebehind="wucMerchants.ascx.cs" %>
<%--<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
	Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>--%>
<fieldset>
	<legend>
		<asp:Label ID="lblGridTitle" runat="server" Text="Label"></asp:Label></legend>
	<table width="100%">
		<tr>
			<td class="lblLeft">
				<asp:UpdateProgress ID="UpdateProgress1" runat="server" DisplayAfter="1">
					<ProgressTemplate>
						<b>Loading...</b>&nbsp;&nbsp;<asp:Image ID="aspImg1" runat="server" ImageUrl="~/images/ajax-loader4.GIF" />
					</ProgressTemplate>
				</asp:UpdateProgress>
			</td>
			<td class="lblRight">
				Total Records Found: <asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label></td>
		</tr>
	</table>
	<asp:Panel ID="pnlRecords" runat="server" Height="" Width="" Visible="false">
		<asp:UpdatePanel ID="UpdatePanel1" runat="server">
			<ContentTemplate>
				<asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
					CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
					OnPageIndexChanging="grd_PageIndexChanging" OnRowDataBound="grd_RowDataBound"
					DataSourceID="odsTransactions" OnRowCommand="grd_RowCommand" AllowSorting="True"
					OnSorting="grd_Sorting">
					<Columns>
						<asp:TemplateField HeaderText="ZID" SortExpression="ID">
							<ItemTemplate>
								<asp:LinkButton ID="lnkZID" runat="server" CommandName="ZID" CausesValidation="false"></asp:LinkButton>
							</ItemTemplate>
							<ItemStyle Width="45px" />
						</asp:TemplateField>
						<asp:BoundField DataField="BusinessDBAName" HeaderText="DBA Name" SortExpression="BusinessDBAName">
							<ItemStyle Width="50px" />
						</asp:BoundField>
						<asp:BoundField DataField="BusinessLegalName" HeaderText="Legal Name" SortExpression="BusinessLegalName">
							<ItemStyle Width="50px" />
						</asp:BoundField>
						<asp:BoundField DataField="SettlePlatformMid" HeaderText="MID" SortExpression="SettlePlatformMid">
							<ItemStyle Width="50px" />
						</asp:BoundField>
						<asp:BoundField DataField="AgentFullName" HeaderText="Agent Name" SortExpression="AgentFullName">
							<ItemStyle Width="50px" />
						</asp:BoundField>
						<asp:BoundField DataField="Status" HeaderText="Status" SortExpression="Status">
							<ItemStyle Width="50px" />
						</asp:BoundField>
						<asp:BoundField DataField="DateCreated" HeaderText="Date" DataFormatString="{0:MM-dd-yy}"
							SortExpression="DateCreated" Visible="false">
							<ItemStyle Width="50px" />
						</asp:BoundField>
					</Columns>
					<PagerStyle CssClass="pgr" />
					<FooterStyle CssClass="footer" />
					<AlternatingRowStyle CssClass="alt" />
					<PagerSettings Mode="NumericFirstLast" />
				</asp:GridView>
				<asp:ObjectDataSource ID="odsTransactions" runat="server" EnablePaging="True" MaximumRowsParameterName="PageSize"
					OnSelecting="odsTransactions_Selecting" StartRowIndexParameterName="CurrentPage"
					TypeName="DataGridPaging">
					<SelectParameters>
						<asp:Parameter Name="prms" Type="Object" />
						<asp:Parameter Name="PageSize" Type="Int32" />
						<asp:Parameter Name="CurrentPage" Type="Int32" />
						<asp:Parameter Name="ControlID" Type="String" />
					</SelectParameters>
				</asp:ObjectDataSource>
			</ContentTemplate>
		</asp:UpdatePanel>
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
				</tr><tr>
				<td>
					Note: Export contains additional fields.</td>
			</tr>
		</table>
	</asp:Panel>
	<asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
		No data...
	</asp:Panel>
</fieldset>
