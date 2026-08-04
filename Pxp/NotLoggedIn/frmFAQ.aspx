<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="NotLoggedIn_frmFAQ" Title="Frequently Asked Questions" Codebehind="frmFAQ.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
	<span class="mps-label">Frequently Asked Questions</span>
	<p style="font-size: 13px;">
		<div style="text-align: left;">
			<table cellpadding="3" style="font-size: 13px;">
				<tr>
					<td class="lblRight" valign="top">
						<b>Question:</b></td>
					<td valign="top">
						What is the cut-off time for ACH?</td>
				</tr>
				<tr>
					<td class="lblRight lblAnswer" valign="top">
						<b>Answer:</b></td>
					<td valign="top" >
						01:00PM (PST). Any orders created after this time may be processed the same day
						or the following day.<br />
						<br />
					</td>
				</tr>
				<tr>
					<td class="lblRight" valign="top">
						<b>Question:</b></td>
					<td valign="top">
						Can I create a batch file and upload it for processing?</td>
				</tr>
				<tr>
					<td class="lblRight lblAnswer" valign="top">
						<b>Answer:</b></td>
					<td valign="top" >
						We provides 2 batch file formats (comma-delimited and NACHA). Please contact us
						for details.<br />
						<br />
					</td>
				</tr>
				<tr>
					<td class="lblRight" valign="top">
						<b>Question:</b></td>
					<td valign="top">
						Can system generate a response file?</td>
				</tr>
				<tr>
					<td class="lblRight lblAnswer" valign="top">
						<b>Answer:</b></td>
					<td valign="top">
						Upon request, a merchant can be setup to receive a response file daily on our FTP
						server.<br />
						<br />
					</td>
				</tr>
				<tr>
					<td class="lblRight" valign="top">
						<b>Question:</b></td>
					<td valign="top">
						Can system generate a return file?</td>
				</tr>
				<tr>
					<td class="lblRight lblAnswer" valign="top">
						<b>Answer:</b>
					</td>
					<td valign="top">
						Upon request, a merchant can be setup to receive a return file daily on our FTP
						server.</td>
				</tr>
			</table>
		</div>
	</p>
</asp:Content>
