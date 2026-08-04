<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true"
    Inherits="frmBasicFilters" Title="AVS/CVV Filters" CodeBehind="frmBasicFilters.aspx.cs" %>

<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <div style="text-align: left;">
        <asp:Panel ID="pnlSettings" runat="server" Height="" Width="">
            <div class="pageheader">
                &nbsp;CVV2 Filters
                <hr class="line" />
            </div>
            <div style="padding-left: 5px;">
                <b>Note: </b><i>Transactions which are declined due to non-match of CVV information
                    are still authorized by the credit card network, but the sale amount will NOT be
                    charged to the credit card holder's account and will not be deposited to your bank
                    account.</i><br />
                <br />
                <asp:Panel ID="pnlCVV2" runat="server" Height="" Width="">
                    <asp:Panel ID="pnlCVV2N" runat="server" Height="" Width="">
                        <div>
                            <asp:LinkButton runat="server" ID="lbCVV2N" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlCVV2N">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            N - Transactions If CVV2 does not match
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlCVV2P" runat="server" Height="" Width="">
                        <div style="margin-top: 4px;">
                            <asp:LinkButton runat="server" ID="lbCVV2P" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlCVV2P">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            P - Transactions If CVV2 value not processed
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlCVV2S" runat="server" Height="" Width="">
                        <div style="margin-top: 4px;">
                            <asp:LinkButton runat="server" ID="lbCVV2S" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlCVV2S">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            S - Transactions If CVV2 value is on the card but not provided
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlCVV2U" runat="server" Height="" Width="">
                        <div style="margin-top: 4px;">
                            <asp:LinkButton runat="server" ID="lbCVV2U" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlCVV2U">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            U - Transactions If CVV2 Issuer is not certified by Visa or Discover or CVV2 is
                            not provided
                        </div>
                    </asp:Panel>
                </asp:Panel>
            </div>
            <br />
            <br />
            <div class="pageheader">
                &nbsp;AVS Filters
                <hr class="line" />
            </div>
            <div style="padding-left: 5px;">
                <b>Note: </b><i>Transactions which are declined due to non-match of AVS information
                    are still authorized by the credit card network, but the sale amount will NOT be
                    charged to the credit card holder's account and will not be deposited to your bank
                    account.</i><br />
                <br />
                <asp:Panel ID="pnlAVS" runat="server" Height="" Width="">
                    <asp:Panel ID="pnlAVSA" runat="server" Height="" Width="">
                        <div>
                            <asp:LinkButton runat="server" ID="lblAVSA" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlAVSA">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            A - Address matches; ZIP code does not match
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAVSW" runat="server" Height="" Width="">
                        <div style="margin-top: 4px;">
                            <asp:LinkButton runat="server" ID="lblAVSW" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlAVSW">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            W - Nine-digit ZIP code matches; address does not match
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAVSZ" runat="server" Height="" Width="">
                        <div style="margin-top: 4px;">
                            <asp:LinkButton runat="server" ID="lblAVSZ" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlAVSZ">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            Z - Five-digit zip match, Address does not match
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAVSN" runat="server" Height="" Width="">
                        <div style="margin-top: 4px;">
                            <asp:LinkButton runat="server" ID="lblAVSN" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlAVSN">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            N - Neither address nor ZIP code matches
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAVSU" runat="server" Height="" Width="">
                        <div style="margin-top: 4px;">
                            <asp:LinkButton runat="server" ID="lblAVSU" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlAVSU">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            U - Address information not verified for domestic transaction
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAVSR" runat="server" Height="" Width="">
                        <div style="margin-top: 4px;">
                            <asp:LinkButton runat="server" ID="lblAVSR" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlAVSR">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            R - Reenter; AVS unavailable
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAVSE" runat="server" Height="" Width="">
                        <div style="margin-top: 4px;">
                            <asp:LinkButton runat="server" ID="lblAVSE" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlAVSE">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            E - Transaction ineligible for AVS
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAVSS" runat="server" Height="" Width="">
                        <div style="margin-top: 4px;">
                            <asp:LinkButton runat="server" ID="lblAVSS" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlAVSS">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            S - AVS is not supported
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAVSD" runat="server" Height="" Width="">
                        <div style="margin-top: 4px;">
                            <asp:LinkButton runat="server" ID="lblAVSD" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlAVSD">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            D - Exact match (postal code and address) for international transaction
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAVSB" runat="server" Height="" Width="">
                        <div style="margin-top: 4px;">
                            <asp:LinkButton runat="server" ID="lblAVSB" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlAVSB">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            B - Street address match for international transaction, postal code not verified
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAVSP" runat="server" Height="" Width="">
                        <div style="margin-top: 4px;">
                            <asp:LinkButton runat="server" ID="lblAVSP" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlAVSP">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            P - Postal code only match on international transaction
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAVSC" runat="server" Height="" Width="">
                        <div style="margin-top: 4px;">
                            <asp:LinkButton runat="server" ID="lblAVSC" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlAVSC">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            C - Street address and postal code not verified for international transaction
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAVSI" runat="server" Height="" Width="">
                        <div style="margin-top: 4px;">
                            <asp:LinkButton runat="server" ID="lblAVSI" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlAVSI">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            I - Address Information not verified by International issuer
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAVSG" runat="server" Height="" Width="">
                        <div style="margin-top: 4px;">
                            <asp:LinkButton runat="server" ID="lblAVSG" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                            <asp:DropDownList runat="server" ID="ddlAVSG">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList>
                            G - Non-US. Issuer does not participate
                        </div>
                    </asp:Panel>
                </asp:Panel>
            </div>
            <br />
            <br />
            <asp:Panel ID="pnlDup" runat="server" Height="" Width="">
                <div class="pageheader">
                    &nbsp;Duplicate Velocity Controls
                    <hr class="line" />
                </div>
                <div style="padding-left: 5px;">
                    <b>Note:</b> <i>The settings below allow you to prevent duplicate transactions when
                        enabled. </i>
                    <br />
                    <br />
                    <div style="margin-top: 4px;">
                        <asp:LinkButton runat="server" ID="lbDuplicateCheck" CssClass="fxpslideron" Enabled="false"
                            OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                        <asp:DropDownList runat="server" ID="ddlDuplicateCheck">
                            <asp:ListItem Value="19">Decline</asp:ListItem>
                        </asp:DropDownList>
                        Transactions with the same card number and amount that occurs within
                        <asp:TextBox ID="DuplicateThreshold" runat="server" Text="0" MaxLength="5" Width="45px"></asp:TextBox>&nbsp;seconds
                    </div>
                    <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="DuplicateThreshold"
                        Display="Dynamic" ErrorMessage="Duplicate threshold must be between 1 and 99999."
                        MaximumValue="99999" MinimumValue="0" Type="Integer"></asp:RangeValidator>
                </div>
            </asp:Panel>
            <br />
        </asp:Panel>
        <br />
        <div align="right">
            <table>
                <tr>
                    <td>
                        <asp:Image ID="Image7" runat="server" SkinID="Required" Visible="False" />
                    </td>
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="Required field" ForeColor="Red" Visible="False"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <asp:Panel ID="pnlTools" runat="server" Height="" Width="">
        <center>
            <p>
                <asp:Button ID="btnEdit" runat="server" CssClass="button" Text="Edit" CausesValidation="False"
                    OnClick="btnEdit_Click" />
                &nbsp;
                <asp:Button ID="btnSave" runat="server" CssClass="button" Text="Save" Enabled="False"
                    OnClick="btnSave_Click" />
                &nbsp;
                <asp:Button ID="btnCancel" runat="server" CssClass="button" Text="Cancel" CausesValidation="False"
                    Enabled="False" OnClick="btnCancel_Click" />&nbsp;
            </p>
        </center>
    </asp:Panel>
</asp:Content>
