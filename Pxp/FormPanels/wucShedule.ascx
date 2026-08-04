<%@ Control Language="C#" AutoEventWireup="true" Inherits="wucShedule" Codebehind="wucShedule.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
        <div class="pageheader">
            &nbsp;Schedule Information
            <hr class="line" />
        </div>
        <table>
            <tr>
                <td class="lblEditInd">
                    <b>
                        <asp:Label ID="lblEnableSchedule" runat="server" Text="Enable:" ForeColor="Green"></asp:Label></b></td>
                <td>
                    <asp:CheckBox ID="IsEnabled" runat="server" Checked="True" AutoPostBack="True" OnCheckedChanged="IsEnabled_CheckedChanged" /></td>
            </tr>
            <tr>
                <td class="lblEditInd">
                    Select Occurrence:</td>
                <td>
                    <asp:DropDownList ID="cboOccurenceOption" runat="server" BackColor="#EEEAF4" AutoPostBack="True"
                        OnSelectedIndexChanged="Occurrence_Selected">
                        <asp:ListItem Value="1">Daily</asp:ListItem>
                        <asp:ListItem Value="2">Monthly</asp:ListItem>
                    </asp:DropDownList></td>
            </tr>
            <tr>
                <td class="lblEditInd">
                </td>
                <td>
                </td>
            </tr>
        </table>
        <asp:Panel ID="pnOptDayly" runat="server" Visible="true">
            <table>
                <tr class="cal">
                    <td align="left" class="lblEditInd">
                        Set Option:</td>
                    <td align="left" class="normal">
                        Every
                        <asp:DropDownList ID="cboDayly" runat="server" BackColor="#EEEAF4">
                            <asp:ListItem Value="1">1</asp:ListItem>
                            <asp:ListItem Value="2">2</asp:ListItem>
                            <asp:ListItem Value="3">3</asp:ListItem>
                            <asp:ListItem Value="4">4</asp:ListItem>
                            <asp:ListItem Value="5">5</asp:ListItem>
                            <asp:ListItem Value="6">6</asp:ListItem>
                            <asp:ListItem Value="7">7</asp:ListItem>
                            <asp:ListItem Value="8">8</asp:ListItem>
                            <asp:ListItem Value="9">9</asp:ListItem>
                            <asp:ListItem Value="10">10</asp:ListItem>
                            <asp:ListItem Value="11">11</asp:ListItem>
                            <asp:ListItem Value="12">12</asp:ListItem>
                            <asp:ListItem Value="13">13</asp:ListItem>
                            <asp:ListItem Value="14">14</asp:ListItem>
                            <asp:ListItem Value="15">15</asp:ListItem>
                            <asp:ListItem Value="16">16</asp:ListItem>
                            <asp:ListItem Value="17">17</asp:ListItem>
                            <asp:ListItem Value="18">18</asp:ListItem>
                            <asp:ListItem Value="19">19</asp:ListItem>
                            <asp:ListItem Value="20">20</asp:ListItem>
                            <asp:ListItem Value="21">21</asp:ListItem>
                            <asp:ListItem Value="22">22</asp:ListItem>
                            <asp:ListItem Value="23">23</asp:ListItem>
                            <asp:ListItem Value="24">24</asp:ListItem>
                            <asp:ListItem Value="25">25</asp:ListItem>
                            <asp:ListItem Value="26">26</asp:ListItem>
                            <asp:ListItem Value="27">27</asp:ListItem>
                            <asp:ListItem Value="28">28</asp:ListItem>
                            <asp:ListItem Value="29">29</asp:ListItem>
                            <asp:ListItem Value="30" Selected="true">30</asp:ListItem>
                            <asp:ListItem Value="31">31</asp:ListItem>
                        </asp:DropDownList>
                        day(s)</td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnOptMonthly" runat="server" Visible="false">
            <table>
                <tr class="cal">
                    <td align="left" class="lblEditInd">
                        Set Option:</td>
                    <td align="left" class="normal" colspan="2">
                        <asp:RadioButton ID="rdOptMonthDay" runat="server" Text="Day" GroupName="optMonth"
                            Checked="true" />
                        <asp:DropDownList ID="cboMontylyDay" runat="server" Width="47px" BackColor="#EEEAF4">
                            <asp:ListItem Value="1">1</asp:ListItem>
                            <asp:ListItem Value="2">2</asp:ListItem>
                            <asp:ListItem Value="3">3</asp:ListItem>
                            <asp:ListItem Value="4">4</asp:ListItem>
                            <asp:ListItem Value="5">5</asp:ListItem>
                            <asp:ListItem Value="6">6</asp:ListItem>
                            <asp:ListItem Value="7">7</asp:ListItem>
                            <asp:ListItem Value="8">8</asp:ListItem>
                            <asp:ListItem Value="9">9</asp:ListItem>
                            <asp:ListItem Value="10">10</asp:ListItem>
                            <asp:ListItem Value="11">11</asp:ListItem>
                            <asp:ListItem Value="12">12</asp:ListItem>
                            <asp:ListItem Value="13">13</asp:ListItem>
                            <asp:ListItem Value="14">14</asp:ListItem>
                            <asp:ListItem Value="15">15</asp:ListItem>
                            <asp:ListItem Value="16">16</asp:ListItem>
                            <asp:ListItem Value="17">17</asp:ListItem>
                            <asp:ListItem Value="18">18</asp:ListItem>
                            <asp:ListItem Value="19">19</asp:ListItem>
                            <asp:ListItem Value="20">20</asp:ListItem>
                            <asp:ListItem Value="21">21</asp:ListItem>
                            <asp:ListItem Value="22">22</asp:ListItem>
                            <asp:ListItem Value="23">23</asp:ListItem>
                            <asp:ListItem Value="24">24</asp:ListItem>
                            <asp:ListItem Value="25">25</asp:ListItem>
                            <asp:ListItem Value="26">26</asp:ListItem>
                            <asp:ListItem Value="27">27</asp:ListItem>
                            <asp:ListItem Value="28">28</asp:ListItem>
                            <asp:ListItem Value="29">29</asp:ListItem>
                            <asp:ListItem Value="30">30</asp:ListItem>
                            <asp:ListItem Value="31">31</asp:ListItem>
                        </asp:DropDownList>
                        of every&nbsp;<asp:DropDownList ID="cboMontylyMonth" runat="server" BackColor="#EEEAF4">
                            <asp:ListItem Value="1">1</asp:ListItem>
                            <asp:ListItem Value="2">2</asp:ListItem>
                            <asp:ListItem Value="3">3</asp:ListItem>
                            <asp:ListItem Value="4">4</asp:ListItem>
                            <asp:ListItem Value="5">5</asp:ListItem>
                            <asp:ListItem Value="6">6</asp:ListItem>
                            <asp:ListItem Value="7">7</asp:ListItem>
                            <asp:ListItem Value="8">8</asp:ListItem>
                            <asp:ListItem Value="9">9</asp:ListItem>
                            <asp:ListItem Value="10">10</asp:ListItem>
                            <asp:ListItem Value="11">11</asp:ListItem>
                            <asp:ListItem Value="12">12</asp:ListItem>
                        </asp:DropDownList>
                        month(s)
                    </td>
                </tr>
                <tr class="cal">
                    <td>
                    </td>
                    <td align="left" class="normal" colspan="2">
                        <asp:RadioButton ID="rdOptMonthlyWeekDay" runat="server" Text="The" GroupName="optMonth" />
                        <asp:DropDownList ID="cboMonthlyWeekDay" runat="server" BackColor="#EEEAF4">
                            <asp:ListItem Value="1">1st</asp:ListItem>
                            <asp:ListItem Value="2">2nd</asp:ListItem>
                            <asp:ListItem Value="3">3rd</asp:ListItem>
                            <asp:ListItem Value="4">4th</asp:ListItem>
                            <asp:ListItem Value="5">Last</asp:ListItem>
                        </asp:DropDownList>
                        <asp:DropDownList ID="cboMonthlyWeek" runat="server" BackColor="#EEEAF4">
                            <asp:ListItem Value="1">Monday</asp:ListItem>
                            <asp:ListItem Value="2">Tuesday</asp:ListItem>
                            <asp:ListItem Value="3">Wendesday</asp:ListItem>
                            <asp:ListItem Value="4">Thursday</asp:ListItem>
                            <asp:ListItem Value="5">Friday</asp:ListItem>
                            <asp:ListItem Value="6">Saturday</asp:ListItem>
                            <asp:ListItem Value="7">Sunday</asp:ListItem>
                        </asp:DropDownList>
                        of every&nbsp;
                        <asp:DropDownList ID="cboMontlyMonthDay" runat="server" BackColor="#EEEAF4">
                            <asp:ListItem Value="1">1</asp:ListItem>
                            <asp:ListItem Value="2">2</asp:ListItem>
                            <asp:ListItem Value="3">3</asp:ListItem>
                            <asp:ListItem Value="4">4</asp:ListItem>
                            <asp:ListItem Value="5">5</asp:ListItem>
                            <asp:ListItem Value="6">6</asp:ListItem>
                            <asp:ListItem Value="7">7</asp:ListItem>
                            <asp:ListItem Value="8">8</asp:ListItem>
                            <asp:ListItem Value="9">9</asp:ListItem>
                            <asp:ListItem Value="10">10</asp:ListItem>
                            <asp:ListItem Value="11">11</asp:ListItem>
                            <asp:ListItem Value="12">12</asp:ListItem>
                        </asp:DropDownList>
                        month(s)
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnDurationDayly" runat="server" Visible="true">
            <table>
                <tr class="cal">
                    <td class="lblEditInd" align="left">
                        Duration:</td>
                    <td align="left" class="normal">
                        <table>
                            <tr>
                                <td>
                                    Start Date</td>
                                <td>
                                    <asp:TextBox ID="txtStart" runat="server" Width="120px"></asp:TextBox>
                                    <cc1:CalendarExtender ID="caltxtStart" runat="server" Enabled="True" PopupButtonID="imgtxtStart"
                                        TargetControlID="txtStart">
                                    </cc1:CalendarExtender>
                                    <asp:ImageButton ID="imgtxtStart" runat="Server" AlternateText="Click to show calendar"
                                        CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                    &nbsp;
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td align="left" class="fieldnote">
                    </td>
                    <td align="left" class="fieldnote">
                     
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtStart"
                            Display="dynamic" ErrorMessage="Please enter start date."></asp:RequiredFieldValidator></td>
                </tr>
                <tr class="cal">
                    <td align="left" class="normal">
                    </td>
                    <td align="left" class="normal">
                        <asp:RadioButton ID="rdDurationNoEnd" GroupName="durDayly" runat="server" Text="No End Date"
                            Checked="true" OnCheckedChanged="EndDate_CheckedChanged" AutoPostBack="True"></asp:RadioButton></td>
                    <td align="left" class="fieldnote">
                    </td>
                    <td align="left" class="fieldnote">
                    </td>
                </tr>
                <tr class="cal">
                    <td align="left" class="normal">
                    </td>
                    <td align="left" class="normal">
                        <asp:RadioButton ID="optdDurationEnd" GroupName="durDayly" runat="server" Text="End Date"
                            OnCheckedChanged="EndDate_CheckedChanged" AutoPostBack="True" /></td>
                    <td align="left" class="fieldnote">
                    </td>
                    <td align="left" class="fieldnote">
                    </td>
                </tr>
            </table>
            <asp:Panel ID="pnlEndDate" runat="server" Height="" Width="" Visible="false">
                <table>
                    <tr>
                        <td class="lblEditInd">
                            &nbsp;</td>
                        <td>
                            <asp:TextBox ID="txtEnd" runat="server" Width="120px" AutoPostBack="True"></asp:TextBox>
                            <cc1:CalendarExtender ID="caltxtEnd" runat="server" Enabled="True" PopupButtonID="imgtxtEnd"
                                TargetControlID="txtEnd">
                            </cc1:CalendarExtender>
                            <asp:ImageButton ID="imgtxtEnd" runat="Server" AlternateText="Click to show calendar"
                                CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />&nbsp;
                        </td>
                       
                    </tr>
                </table>
            </asp:Panel>
        </asp:Panel>
        <!-- -->
        <asp:Panel ID="pnDurationMonthly" runat="server" Visible="false">
            <table>
                <tr class="cal">
                    <td class="lblEditInd" align="left">
                        Duration:</td>
                    <td align="left" class="normal">
                        <table>
                            <tr>
                                <td>
                                    Start Date</td>
                                <td>
                                    <asp:DropDownList ID="cboMonthlyDurMonth" runat="server" BackColor="#EEEAF4">
                                        <asp:ListItem Value="1">Jan (01)</asp:ListItem>
                                        <asp:ListItem Value="2">Feb (02)</asp:ListItem>
                                        <asp:ListItem Value="3">Mar (03)</asp:ListItem>
                                        <asp:ListItem Value="4">Apr (04)</asp:ListItem>
                                        <asp:ListItem Value="5">May (05)</asp:ListItem>
                                        <asp:ListItem Value="6">Jun (06)</asp:ListItem>
                                        <asp:ListItem Value="7">Jul (07)</asp:ListItem>
                                        <asp:ListItem Value="8">Aug (08)</asp:ListItem>
                                        <asp:ListItem Value="9">Sep (09)</asp:ListItem>
                                        <asp:ListItem Value="10">Oct (10)</asp:ListItem>
                                        <asp:ListItem Value="11">Nov (11)</asp:ListItem>
                                        <asp:ListItem Value="12">Dec (12)</asp:ListItem>
                                    </asp:DropDownList></td>
                                <td>
                                    <asp:DropDownList ID="cboMonthlyDurYear" runat="server" BackColor="#EEEAF4">
                                        <asp:ListItem Value="2007">2007</asp:ListItem>
                                        <asp:ListItem Value="2008">2008</asp:ListItem>
                                        <asp:ListItem Value="2009">2009</asp:ListItem>
                                        <asp:ListItem Value="2010">2010</asp:ListItem>
                                        <asp:ListItem Value="2011">2011</asp:ListItem>
                                        <asp:ListItem Value="2012">2012</asp:ListItem>
                                        <asp:ListItem Value="2013">2013</asp:ListItem>
                                        <asp:ListItem Value="2014">2014</asp:ListItem>
                                        <asp:ListItem Value="2015">2015</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr class="cal">
                    <td>
                    </td>
                    <td align="left" class="normal">
                        <table>
                            <tr>
                                <td>
                                    <asp:RadioButton ID="rdMonthlyDurEnd" runat="server" Text="End Date" GroupName="durEnd" /></td>
                                <td>
                                    <asp:DropDownList ID="cboMonthlyDurMonthEnd" runat="server" BackColor="#EEEAF4" AutoPostBack="True"
                                        OnSelectedIndexChanged="cboMonthlyDurMonthEnd_SelectedIndexChanged">
                                        <asp:ListItem Value="1">Jan (01)</asp:ListItem>
                                        <asp:ListItem Value="2">Feb (02)</asp:ListItem>
                                        <asp:ListItem Value="3">Mar (03)</asp:ListItem>
                                        <asp:ListItem Value="4">Apr (04)</asp:ListItem>
                                        <asp:ListItem Value="5">May (05)</asp:ListItem>
                                        <asp:ListItem Value="6">Jun (06)</asp:ListItem>
                                        <asp:ListItem Value="7">Jul (07)</asp:ListItem>
                                        <asp:ListItem Value="8">Aug (08)</asp:ListItem>
                                        <asp:ListItem Value="9">Sep (09)</asp:ListItem>
                                        <asp:ListItem Value="10">Oct (10)</asp:ListItem>
                                        <asp:ListItem Value="11">Nov (11)</asp:ListItem>
                                        <asp:ListItem Value="12">Dec (12)</asp:ListItem>
                                    </asp:DropDownList></td>
                                <td>
                                    <asp:DropDownList ID="cboMonthlyDurYearEnd" runat="server" BackColor="#EEEAF4">
                                        <asp:ListItem Value="2007">2007</asp:ListItem>
                                        <asp:ListItem Value="2008">2008</asp:ListItem>
                                        <asp:ListItem Value="2009">2009</asp:ListItem>
                                        <asp:ListItem Value="2010">2010</asp:ListItem>
                                        <asp:ListItem Value="2011">2011</asp:ListItem>
                                        <asp:ListItem Value="2012">2012</asp:ListItem>
                                        <asp:ListItem Value="2013">2013</asp:ListItem>
                                        <asp:ListItem Value="2014">2014</asp:ListItem>
                                        <asp:ListItem Value="2015">2015</asp:ListItem>
                                    </asp:DropDownList></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr class="cal">
                    <td>
                    </td>
                    <td align="left" class="normal">
                        <asp:RadioButton ID="rdMonthlyDurNoEnd" runat="server" GroupName="durEnd" Text="No End Date"
                            Checked="true" /></td>
                </tr>
            </table>
        </asp:Panel>
    </ContentTemplate>
</asp:UpdatePanel>
<br />
<span class="rednotes">Note: Recurring orders are processed at 6PM (PST).</span>
<br />
