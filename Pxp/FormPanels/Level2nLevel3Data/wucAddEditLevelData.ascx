<%@ Control Language="C#" AutoEventWireup="true" Inherits="pxp.FormPanels.wucAddEditLevelData"
    CodeBehind="wucAddEditLevelData.ascx.cs" %>
<%@ Register Src="~/FormPanels/Level2nLevel3Data/wucTransOrderInfo.ascx" TagName="wucTransOrder"
    TagPrefix="uc5" %>
<div style="padding: 5px;">
    <div runat="server" id="divLevel2">
        <br />
        <div class="pageheader">
            &nbsp;LEVEL 2 DATA:           
            <hr class="line" />
        </div>
        <table>
            <tr id="pnlRefNumber" runat="server">
                <td class="lblEditInd">
                    <asp:Image ID="ReferenceNumberImg" runat="server" SkinID="Required" TabIndex="580" Visible="false" />
                    Reference Number:
                </td>
                <td>
                    <asp:TextBox ID="ReferenceNumber1" runat="server" MaxLength="17" Width="140px" TabIndex="500"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="ReferenceNumberRequired" runat="server" ControlToValidate="ReferenceNumber1"
                        Display="None" ErrorMessage="Please enter Reference Number">
                    </asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RegularReferenceNumber" runat="server" Display="None"
                        ErrorMessage="Reference Number needs to be in the correct format" ControlToValidate="ReferenceNumber1"
                        ValidationExpression="^([a-zA-Z0-9 ]){1,17}$"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr id="pnlTaxAmount" runat="server">
                <td class="lblEditInd">
                    <asp:Image ID="TaxAmountImg" runat="server" SkinID="Required" TabIndex="580" Visible="false" />Tax Amount:
                </td>
                <td>
                    <asp:TextBox ID="TaxAmount1" runat="server" Width="140px" TabIndex="510" MaxLength="12">
                    </asp:TextBox>
                    <asp:RequiredFieldValidator ID="TaxAmountRequired" runat="server" ControlToValidate="TaxAmount1"
                        Display="None" ErrorMessage="Please enter Tax Amount">
                    </asp:RequiredFieldValidator>
                </td>
            </tr>
        </table>
    </div>
    <div runat="server" id="divLevel3">
        <br />
        <div class="pageheader">
            &nbsp;LEVEL 3 DATA:
           
            <hr class="line" />
        </div>
        <table>
            <%-- <asp:Panel runat="server" ID="pnlMC" Visible="false">            
                <tr id="pnlAltTax" runat="server">
                    <td class="lblEditInd">
                        <asp:Image ID="AlternateTaxAmountImg" runat="server" SkinID="Required" TabIndex="580" Visible="false" />
                        MC – Alternate Tax Amount:
                    </td>
                    <td>
                        <asp:TextBox ID="AlternateTaxAmount" Width="140px" runat="server" MaxLength="9"
                            TabIndex="520">
                        </asp:TextBox>
                        <asp:RequiredFieldValidator ID="AlternateTaxAmountRequired" runat="server" ControlToValidate="AlternateTaxAmount"
                            Display="None" ErrorMessage="Please enter Alternate Tax Amount">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>
            </asp:Panel>--%>
            <tr id="pnlDestZip" runat="server">
                <td class="lblEditInd">
                    <asp:Image ID="ShipToPostalCodeImg" runat="server" SkinID="Required" TabIndex="580" Visible="false" />Destination
                    Zip Code:
                </td>
                <td>
                    <asp:TextBox ID="ShipToPostalCode" Width="140px" runat="server" MaxLength="10"
                        TabIndex="530">
                    </asp:TextBox>
                    <asp:RequiredFieldValidator ID="ShipToPostalCodeRequired" runat="server" ControlToValidate="ShipToPostalCode"
                        Display="None" ErrorMessage="Please enter Destination Zip Code">
                    </asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RegularShipToPostalCode" runat="server" Display="None"
                        ErrorMessage="Destination Zip Code needs to be in the correct format"
                        ControlToValidate="ShipToPostalCode" ValidationExpression="^(\d{5}-\d{4}|\d{5}|\d{9})$|^([a-zA-Z]\d[a-zA-Z] \d[a-zA-Z]\d)$"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr id="pnlFromZip" runat="server">
                <td class="lblEditInd">
                    <asp:Image ID="ShipFromPostalCodeImg" runat="server" SkinID="Required" TabIndex="580" Visible="false" />
                    Ship From Zip Code:
                </td>
                <td>
                    <asp:TextBox ID="ShipFromPostalCode" Width="140px" runat="server" MaxLength="10"
                        TabIndex="540">
                    </asp:TextBox>
                    <asp:RequiredFieldValidator ID="ShipFromPostalCodeRequired" runat="server" ControlToValidate="ShipFromPostalCode"
                        Display="None" ErrorMessage="Please enter Ship From Zip Code">
                    </asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RegularShipFromPostalCode" runat="server" Display="None"
                        ErrorMessage="Ship From Zip Code needs to be in the correct format" ControlToValidate="ShipFromPostalCode"
                        ValidationExpression="^(\d{5}-\d{4}|\d{5}|\d{9})$|^([a-zA-Z]\d[a-zA-Z] \d[a-zA-Z]\d)$"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr id="pnlCountry" runat="server">
                <td class="lblEditInd">
                    <asp:Image ID="ShipToCountryCodeImg" runat="server" SkinID="Required" TabIndex="580" Visible="false" />
                    Destination Country:
                </td>
                <td>
                    <asp:DropDownList ID="ShipToCountryCode" Width="145px" runat="server" TabIndex="545">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="ShipToCountryCodeRequired" runat="server" ControlToValidate="ShipToCountryCode"
                        Display="None" ErrorMessage="Please enter Destination Country">
                    </asp:RequiredFieldValidator>
                </td>
            </tr>
        </table>
        <asp:Panel runat="server" ID="pnlOrder">
            <br />
            <uc5:wucTransOrder ID="pnlTransOrder" runat="server" ReadOnly="false" />
        </asp:Panel>
    </div>
</div>
