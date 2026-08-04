<%@ Register TagPrefix="cc1" Namespace="Aspose.BarCode.Web.UI" Assembly="Aspose.BarCode" %>
<%@ Page Language="vb" AutoEventWireup="false" Codebehind="OnlineDemo.aspx.vb" Inherits="BarCodeWebVB.Asposebarcode.OnlineDemo"%>
<HTML>
	<HEAD>
		<title>Aspose.BarCode - Aspose Free Download BarCode Dotnet Components </title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<LINK href="http://www.aspose.com/aspose2005.css" type="text/css" rel="stylesheet">
	</HEAD>
	<body background="http://www.aspose.com/images/imgBack.gif">
		<form id="Form1" method="post" runat="server">
			<div class="pageborder" align="left" width="762">
				<table id="Table1" style="BORDER-LEFT-WIDTH: 0px" borderColor="#000080" cellSpacing="0"
					cellPadding="0" width="760" bgColor="#ffffff" border="0">
					<tr>
						<td width="300"><a href="http://www.aspose.com/"><img height="69" src="http://www.aspose.com/images/imgLogo.gif" width="300" border="0"></a>
						</td>
						<td width="460" background="http://www.aspose.com/images/imgPattern.gif">&nbsp;
						</td>
					</tr>
					<tr>
						<td class="topnav" align="center" bgColor="#000080" colSpan="2" height="20"><a href="http://www.aspose.com/">Home</a>&nbsp;&nbsp;
							<a href="http://www.aspose.com/Products/">Products</a>&nbsp;&nbsp; <a href="http://www.aspose.com/Purchase/">
								Purchase</a>&nbsp;&nbsp; <a href="http://www.aspose.com/Downloads/">Downloads</a>&nbsp;&nbsp;
							<a href="http://www.aspose.com/Demos/">Demos</a>&nbsp;&nbsp; <a href="http://www.aspose.com/FAQ/">
								FAQ</a>&nbsp;&nbsp; <a href="http://www.aspose.com/Forums/">Forums</a>&nbsp;&nbsp;
							<a href="http://www.aspose.com/Blogs/">Blogs</a>&nbsp;&nbsp; <a href="http://www.aspose.com/Documentation/">
								Documentation</a>&nbsp;&nbsp; <a href="http://www.aspose.com/Corporate/">Corporate</a>
						</td>
					</tr>
				</table>
				<table cellSpacing="0" cellPadding="0" width="760" bgColor="#ffffff" border="0">
					<tr>
						<td class="subnav" colSpan="3" height="20"><a href="http://www.aspose.com/Products/Aspose.BarCode">Aspose.BarCode</a>
							: Features Demo
						</td>
					</tr>
					<tr>
						<td width="729" colSpan="1" height="363">
							<table style="WIDTH: 744px; HEIGHT: 432px" height="432" width="744">
								<tr>
									<td width="337" style="WIDTH: 337px">
										<table height="444" width="340" border="0" style="WIDTH: 340px; HEIGHT: 444px">
											<tr>
												<td style="BORDER-RIGHT: #808080 1px solid; BORDER-TOP: #808080 1px solid; BORDER-LEFT: #808080 1px solid; BORDER-BOTTOM: #808080 1px solid">
													<table style="MARGIN-BOTTOM: 1px; PADDING-BOTTOM: 1px; WIDTH: 330px; LIST-STYLE-TYPE: none; HEIGHT: 406px"
														height="406" width="330">
														<tr>
															<td style="FONT-WEIGHT: bold; BORDER-BOTTOM: #808080 1px solid" align="center" colSpan="2"
																height="20">barcode control properties
															</td>
														</tr>
														<tr>
															<td style="WIDTH: 162px; BORDER-BOTTOM: #808080 1px solid"><STRONG>SymboloyType:</STRONG>
															</td>
															<td style="BORDER-BOTTOM: #808080 1px solid"><asp:dropdownlist id="ddlSymbology" runat="server">
																	<asp:ListItem Value="Code128">Code128</asp:ListItem>
																	<asp:ListItem Value="Code39Extended">Code39</asp:ListItem>
																	<asp:ListItem Value="Code93Extended">Code93</asp:ListItem>
																	<asp:ListItem Value="Code11">Code11</asp:ListItem>
																	<asp:ListItem Value="Codabar">Codabar</asp:ListItem>
																	<asp:ListItem Value="EAN13">EAN13</asp:ListItem>
																	<asp:ListItem Value="EAN8">EAN8</asp:ListItem>
																	<asp:ListItem Value="Interleaved2of5">Interleaved2of5</asp:ListItem>
																	<asp:ListItem Value="MSI">MSI</asp:ListItem>
																	<asp:ListItem Value="Standard2of5">Standard2of5</asp:ListItem>
																	<asp:ListItem Value="UPCA">UPCA</asp:ListItem>
																	<asp:ListItem Value="UPCE">UPCE</asp:ListItem>
																	<asp:ListItem Value="PDF417" Selected="True">PDF417</asp:ListItem>
																</asp:dropdownlist></td>
														</tr>
														<tr>
															<td style="WIDTH: 162px; BORDER-BOTTOM: #808080 1px solid; HEIGHT: 40px"><STRONG>CodeText:</STRONG></td>
															<td style="BORDER-BOTTOM: #808080 1px solid; HEIGHT: 40px"><asp:textbox id="txtCodeText" runat="server">12354678</asp:textbox></td>
														</tr>
														<tr>
															<td style="WIDTH: 162px; BORDER-BOTTOM: #808080 1px solid; HEIGHT: 38px"><STRONG>Supplement:</STRONG></td>
															<td style="BORDER-BOTTOM: #808080 1px solid; HEIGHT: 38px"><asp:textbox id="txtSupplement" runat="server"></asp:textbox></td>
														</tr>
														<!--<tr>
															<td style="BORDER-BOTTOM: #808080 1px solid"><STRONG>CaptionAbove:</STRONG></td>
															<td style="BORDER-BOTTOM: #808080 1px solid">
																<div>Text:<asp:textbox id="txtAbove" runat="server" Width="107px"></asp:textbox></div>
																<div>Visible:
																	<asp:checkbox id="cbAboveVisible" runat="server"></asp:checkbox></div>
															</td>
														</tr>
														<tr>
															<td style="BORDER-BOTTOM: #808080 1px solid"><STRONG>Captionbelow:</STRONG></td>
															<td style="BORDER-BOTTOM: #808080 1px solid">
																<div>Text:<asp:textbox id="txtBelow" runat="server" Width="107px"></asp:textbox></div>
																<div>Visible:
																	<asp:checkbox id="cbBelowVisible" runat="server"></asp:checkbox></div>
															</td>
														</tr>
														-->
														<tr>
															<td style="WIDTH: 162px; BORDER-BOTTOM: #808080 1px solid"><STRONG>Code Location:</STRONG>
															</td>
															<td style="BORDER-BOTTOM: #808080 1px solid"><asp:dropdownlist id="ddlCodeLocation" runat="server">
																	<asp:ListItem Value="Above">Above</asp:ListItem>
																	<asp:ListItem Value="Below" Selected="True">Below</asp:ListItem>
																	<asp:ListItem Value="None">None</asp:ListItem>
																</asp:dropdownlist></td>
														</tr>
														<tr>
															<td style="WIDTH: 162px; BORDER-BOTTOM: #808080 1px solid"><STRONG>RotationAngle:</STRONG></td>
															<td style="BORDER-BOTTOM: #808080 1px solid"><asp:dropdownlist id="ddlRotationAngle" runat="server">
																	<asp:ListItem Value="ZeroDegree" Selected="True">0</asp:ListItem>
																	<asp:ListItem Value="NinetyDegree">90</asp:ListItem>
																	<asp:ListItem Value="OneHandredEightyDegree">180</asp:ListItem>
																	<asp:ListItem Value="TwoHandredSeventyDegree">270</asp:ListItem>
																</asp:dropdownlist></td>
														</tr>
														<TR>
															<TD style="WIDTH: 162px; BORDER-BOTTOM: #808080 1px solid"><STRONG>Caption Style:</STRONG></TD>
															<TD style="BORDER-BOTTOM: #808080 1px solid"><FONT face="ËÎÌו">
																	<asp:dropdownlist id="ddlCaptionStyle" runat="server">
																		<asp:ListItem Value="Compact">Compact</asp:ListItem>
																		<asp:ListItem Value="Above">Show CaptionAbove</asp:ListItem>
																		<asp:ListItem Value="Below">Show CaptionBelow</asp:ListItem>
																		<asp:ListItem Value="All">Show All</asp:ListItem>
																	</asp:dropdownlist></FONT></TD>
														</TR>
														<TR>
															<TD style="WIDTH: 162px; BORDER-BOTTOM: #808080 1px solid"><STRONG>Border&nbsp;Style:</STRONG></TD>
															<TD style="BORDER-BOTTOM: #808080 1px solid">
																<asp:dropdownlist id="dllBorderStyle" runat="server">
																	<asp:ListItem Value="None">None</asp:ListItem>
																	<asp:ListItem Value="Dash">Dash</asp:ListItem>
																	<asp:ListItem Value="Dot">Dot</asp:ListItem>
																	<asp:ListItem Value="DashDot">DashDot</asp:ListItem>
																	<asp:ListItem Value="DashDotDot">DashDotDot</asp:ListItem>
																	<asp:ListItem Value="Solid">Solid</asp:ListItem>
																</asp:dropdownlist></TD>
														</TR>
														<tr>
															<td style="WIDTH: 162px; BORDER-BOTTOM: #808080 1px solid"><STRONG>ImageQality:</STRONG>
															</td>
															<td style="BORDER-BOTTOM: #808080 1px solid"><asp:dropdownlist id="ddlImageQuality" runat="server">
																	<asp:ListItem Value="Default">Default</asp:ListItem>
																	<asp:ListItem Value="AntiAlias">AntiAlias</asp:ListItem>
																</asp:dropdownlist></td>
														</tr>
														<tr>
															<td align="center" colSpan="2"><asp:button id="btnImageUpdate" runat="server" Text="Image Update"></asp:button></td>
														</tr>
													</table>
												</td>
											</tr>
										</table>
									</td>
									<td>
										<table style="WIDTH: 423px; HEIGHT: 395px" height="395" width="423" border="0">
											<tr valign=top >
												<td style="HEIGHT: 38px" >
													<table height="100%" width="100%" align=left>
														<tr>
														<td align="right" style="FONT-WEIGHT: bold; BORDER-BOTTOM: #808080 1px solid; HEIGHT: 26px"><img src="new.gif">
															</td>
															<td style="FONT-WEIGHT: bold; BORDER-BOTTOM: #808080 1px solid; HEIGHT: 26px" align="left"
																height="26">																
																2D BarCode Available Now!</td>
																
														</tr>
														<tr><td>&nbsp;</td></tr>
														<tr>
															<td colspan=2 style="FONT-WEIGHT: bold" align="center" height="13">
															The barcode image:
															</td>
														</tr>
													</table>
												</td>
												</tr>
											<tr align="center" valign=top >
												<td align="center" >
												<br>
													<cc1:BarCodeWebControl id="BarCodeControl2" runat="server" SymbologyType="Pdf417"></cc1:BarCodeWebControl></td>
											</tr>
										</table>
										<asp:label id="Label1" runat="server" Width="418px" ForeColor="Red"></asp:label></td>
								</tr>
							</table>
						</td>
					</tr>
					<tr>
						<td class="normal" style="BORDER-TOP: #808080 1px solid"><i>&nbsp;&nbsp;<a href="http://www.aspose.com/products/aspose.barcode">
									<STRONG>More details of the barcode controls</STRONG></a></i><STRONG> </FONT><br>
							</STRONG></FONT><br>
						</td>
					</tr>
					<tr>
						<td class="normal">&nbsp;&nbsp;&nbsp;<i><a href="http://www.aspose.com/Corporate/Aspose/Contactaspose.html">We 
									guarantee a prompt response to any inquiry!</a></i>
							<br>
							<br>
						</td>
					</tr>
				</table>
			</div>
		</form>
	</body>
</HTML>
