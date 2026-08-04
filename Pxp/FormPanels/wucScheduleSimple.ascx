<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucScheduleSimple.ascx.cs"
    Inherits="pxp.FormPanels.wucScheduleSimple" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<style type="text/css">
    #RPTable
    {
        width: 650px;
    }

        #RPTable td
        {
            vertical-align: top;
        }

        #RPTable .RPdesc
        {
            width: 250px;
            text-align: right;
        }

        #RPTable .RPschedlist
        {
            width: 140px;
            background-color: #FFFACD; /* lemon chiffon */
            padding-top: 10px;
        }

            #RPTable .RPschedlist .inner
            {
                padding: 10px;
            }

            #RPTable .RPschedlist ul
            {
                margin: 0;
                padding: 0;
            }

            #RPTable .RPschedlist li
            {
                margin: 0 0 0 20px;
                padding: 0px;
            }


        #RPTable .logicblock
        {
            padding: 10px 0px;
        }

        #RPTable .clsMonthlyDisplayAdvanced .bigdiv
        {
            margin: 0px 0px 20px 0px;
        }
</style>
<asp:UpdatePanel ID="UpdatePanel2" runat="server">
    <contenttemplate>
        <div class="pageheader">
            &nbsp; <a href="#" class="tooltipclean">SCHEDULE INFORMATION:<span>Enter rules to process
                recurring transactions</span></a>
            <hr class="line">
        </div>
        <table id="RPTable">
            <tr>
                <td>
                    <asp:Panel runat="server" ID="pnlRPSchedule" OnPreRender="pnlRPPreRender">
                        <table>
                            <tr>
                                <td class="RPdesc">Enable this Recurring Rule:
                                </td>
                                <td class="RPinput">
                                    <asp:LinkButton runat="server" ID="lnkBtnEnable" CssClass="fxpslideron" CausesValidation="false" OnClick="lnkBtnEnable_Click">Enable</asp:LinkButton>
                                </td>
                            </tr>
                        </table>
                        <asp:Panel runat="server" ID="pnlRPEnable" CssClass="logicblock">
                            <table>
                                <tr>
                                    <td class="RPdesc">How often do you want to charge?
                                    </td>
                                    <td class="RPinput">
                                        <asp:RadioButtonList ID="rblOccuranceOption" RepeatLayout="Flow" OnSelectedIndexChanged="rblOccuranceOption_SelectedIndexChanged"
                                            AutoPostBack="true" runat="server">
                                            <asp:ListItem Value="Monthly">Monthly</asp:ListItem>
                                            <asp:ListItem Value="Daily">Daily</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                            </table>
                            <asp:Panel runat="server" ID="pnlRPDaily" CssClass="logicblock">
                                <table id="DailyDisplaySimple" runat="server">
                                    <tr>
                                        <td class="RPdesc">Days apart between each charge:
                                        </td>
                                        <td class="RPinput">
                                            <asp:DropDownList runat="server" AutoPostBack="true" ID="ddlDaily_DaysBetween">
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
                                                <asp:ListItem Selected="True" Value="30">30</asp:ListItem>
                                                <asp:ListItem Value="31">31</asp:ListItem>
                                            </asp:DropDownList>&nbsp;<asp:LinkButton runat="server" CausesValidation="false" ID="lbDayAdvancedOptions" OnClick="lbDayAdvancedOptions_Click" Visible="false">Advanced Options</asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>
                                <table id="DailyDisplayAdvanced" runat="server" class="clsMonthlyDisplayAdvanced" visible="false">
                                    <tr>
                                        <td class="RPdesc">
                                            Set Option:
                                        </td>
                                        <td class="RPinput">
                                            <div class="bigdiv">
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <asp:RadioButton ID="rdoDaysApart" runat="server" GroupName="optDay" AutoPostBack="true" OnCheckedChanged="rdoDaysApart_CheckedChanged" />
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList runat="server" AutoPostBack="true" ID="ddlDailyDaysApart">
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
                                                                <asp:ListItem Selected="True" Value="30">30</asp:ListItem>
                                                                <asp:ListItem Value="31">31</asp:ListItem> 
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td>days apart between each charge</td>
                                                    </tr>
                                                </table>
                                            </div>
                                            <div class="bigdiv">
                                                <table>
                                                    <tr>
                                                        <td><asp:RadioButton ID="rdoDaySelect" runat="server" GroupName="optDay" AutoPostBack="true" OnCheckedChanged="rdoDaysApart_CheckedChanged" /></td>
                                                        <td colspan="2">Select Week Days to Charge</td>
                                                    </tr>
                                                    <tr>
                                                        <td>&nbsp;</td>
                                                        <td colspan="2">
                                                            <asp:CheckBoxList runat="server" ID="chkDailyDaySelect" AutoPostBack="true" RepeatColumns="3" RepeatDirection="Horizontal" Enabled="false">
                                                                <asp:ListItem Value="MON" Selected="True">MON</asp:ListItem>
                                                                <asp:ListItem Value="TUE" Selected="True">TUE</asp:ListItem>
                                                                <asp:ListItem Value="WED" Selected="True">WED</asp:ListItem>
                                                                <asp:ListItem Value="THU" Selected="True">THU</asp:ListItem>
                                                                <asp:ListItem Value="FRI" Selected="True">FRI</asp:ListItem>
                                                                <asp:ListItem Value="SAT">SAT</asp:ListItem>
                                                                <asp:ListItem Value="SUN">SUN</asp:ListItem>
                                                            </asp:CheckBoxList>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <asp:Panel runat="server" ID="pnlRPMonthly" CssClass="logicblock">
                                <table id="MonthlyDisplaySimple" runat="server">
                                    <tr>
                                        <td class="RPdesc">Charge on which day of the month?
                                        </td>
                                        <td class="RPinput">
                                            <asp:DropDownList runat="server" AutoPostBack="true" ID="ddlMonthly_MonthsBetween"
                                                OnSelectedIndexChanged="ddlMonthly_MonthsBetween_SelectedIndexChanged">
                                                <asp:ListItem Value="1">1st</asp:ListItem>
                                                <asp:ListItem Value="2">2nd</asp:ListItem>
                                                <asp:ListItem Value="3">3rd</asp:ListItem>
                                                <asp:ListItem Value="4">4th</asp:ListItem>
                                                <asp:ListItem Value="5">5th</asp:ListItem>
                                                <asp:ListItem Value="6">6th</asp:ListItem>
                                                <asp:ListItem Value="7">7th</asp:ListItem>
                                                <asp:ListItem Value="8">8th</asp:ListItem>
                                                <asp:ListItem Value="9">9th</asp:ListItem>
                                                <asp:ListItem Value="10">10th</asp:ListItem>
                                                <asp:ListItem Value="11">11th</asp:ListItem>
                                                <asp:ListItem Value="12">12th</asp:ListItem>
                                                <asp:ListItem Value="13">13th</asp:ListItem>
                                                <asp:ListItem Value="14">14th</asp:ListItem>
                                                <asp:ListItem Value="15">15th</asp:ListItem>
                                                <asp:ListItem Value="16">16th</asp:ListItem>
                                                <asp:ListItem Value="17">17th</asp:ListItem>
                                                <asp:ListItem Value="18">18th</asp:ListItem>
                                                <asp:ListItem Value="19">19th</asp:ListItem>
                                                <asp:ListItem Value="20">20th</asp:ListItem>
                                                <asp:ListItem Value="21">21st</asp:ListItem>
                                                <asp:ListItem Value="22">22nd</asp:ListItem>
                                                <asp:ListItem Value="23">23rd</asp:ListItem>
                                                <asp:ListItem Value="24">24th</asp:ListItem>
                                                <asp:ListItem Value="25">25th</asp:ListItem>
                                                <asp:ListItem Value="26">26th</asp:ListItem>
                                                <asp:ListItem Value="27">27th</asp:ListItem>
                                                <asp:ListItem Value="28">28th</asp:ListItem>
                                                <asp:ListItem Value="29">29th</asp:ListItem>
                                                <asp:ListItem Value="30">30th</asp:ListItem>
                                                <asp:ListItem Value="31">31st</asp:ListItem>
                                            </asp:DropDownList>
                                            Day of the month.
                                            <div style="text-align: right;">
                                                <asp:LinkButton runat="server" CausesValidation="false" ID="lbAdvancedOptions" OnClick="lbAdvancedOptions_Click">Advanced Options</asp:LinkButton>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                                <table id="MonthlyDisplayAdvanced" runat="server" class="clsMonthlyDisplayAdvanced"
                                    visible="false">
                                    <tr>
                                        <td class="RPdesc">Set Option:
                                        </td>
                                        <td class="RPinput">
                                            <div class="bigdiv">
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <asp:RadioButton ID="rdOptMonthDay" runat="server" GroupName="optMonth"
                                                            AutoPostBack="true" Checked="true" OnCheckedChanged="rdOptMonthDay_CheckedChanged" />
                                                        </td>
                                                        <td>
                                                            Day
                                                            <asp:DropDownList ID="cboMontylyDay" runat="server" Width="47px" BackColor="#EEEAF4"
                                                                AutoPostBack="true"
                                                                OnSelectedIndexChanged="cboMontylyDay_SelectedIndexChanged">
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
                                                            of every&nbsp;<asp:DropDownList ID="cboMontylyMonth" runat="server" BackColor="#EEEAF4"
                                                                AutoPostBack="true"
                                                                OnSelectedIndexChanged="cboMontylyMonth_SelectedIndexChanged">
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
                                            </div>
                                            <div class="bigdiv">
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <asp:RadioButton ID="rdOptMonthlyWeekDay" runat="server" GroupName="optMonth"
                                                                AutoPostBack="true" OnCheckedChanged="rdOptMonthlyWeekDay_CheckedChanged" />
                                                        </td>
                                                        <td>
                                                            The 
                                                            <asp:DropDownList ID="cboMonthlyWeekDay" runat="server" BackColor="#EEEAF4"
                                                                AutoPostBack="true"
                                                                OnSelectedIndexChanged="cboMonthlyWeekDay_SelectedIndexChanged">
                                                                <asp:ListItem Value="1">1st</asp:ListItem>
                                                                <asp:ListItem Value="2">2nd</asp:ListItem>
                                                                <asp:ListItem Value="3">3rd</asp:ListItem>
                                                                <asp:ListItem Value="4">4th</asp:ListItem>
                                                                <asp:ListItem Value="5">Last</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:DropDownList ID="cboMonthlyWeek" runat="server" BackColor="#EEEAF4"
                                                                AutoPostBack="true"
                                                                OnSelectedIndexChanged="cboMonthlyWeek_SelectedIndexChanged">
                                                                <asp:ListItem Value="1">Monday</asp:ListItem>
                                                                <asp:ListItem Value="2">Tuesday</asp:ListItem>
                                                                <asp:ListItem Value="3">Wendesday</asp:ListItem>
                                                                <asp:ListItem Value="4">Thursday</asp:ListItem>
                                                                <asp:ListItem Value="5">Friday</asp:ListItem>
                                                                <asp:ListItem Value="6">Saturday</asp:ListItem>
                                                                <asp:ListItem Value="7">Sunday</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>&nbsp;</td>
                                                        <td>
                                                            of every&nbsp;
                                                            <asp:DropDownList ID="cboMontlyMonthDay" runat="server" BackColor="#EEEAF4"
                                                                AutoPostBack="true"
                                                                OnSelectedIndexChanged="cboMontlyMonthDay_SelectedIndexChanged">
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
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <asp:Panel runat="server" ID="pnlRPStartDate" CssClass="logicblock">
                                <table>
                                    <tr>
                                        <td class="RPdesc">First day for this rule to take effect:
                                        </td>
                                        <td class="RPinput">
                                            <asp:TextBox ID="tbStartDate" runat="server" AutoPostBack="true" Width="120px"></asp:TextBox>
                                            <cc1:CalendarExtender ID="tbStartDateCal" runat="server" Enabled="True" PopupButtonID="ibStartDate"
                                                TargetControlID="tbStartDate">
                                            </cc1:CalendarExtender>
                                            <asp:ImageButton ID="ibStartDate" runat="Server" AlternateText="Click to show calendar"
                                                CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                            <asp:CustomValidator ID="cvStartDate" runat="server"
                                                ControlToValidate="tbStartDate" ErrorMessage="Invalid Start Date"
                                                OnServerValidate="cvStartDate_ServerValidate"></asp:CustomValidator>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <asp:Panel runat="server" ID="pnlBillingCycles" CssClass="logicblock">
                                <table>
                                    <tr>
                                        <td class="RPdesc">Biling Cycles:
                                        </td>
                                        <td class="RPinput">
                                            <asp:RadioButtonList ID="rblBillingCycles" RepeatLayout="Flow" AutoPostBack="true"
                                                runat="server" OnSelectedIndexChanged="rblBillingCycles_SelectedIndexChanged">
                                                <asp:ListItem Value="Auto">Auto renew until canceled</asp:ListItem>
                                                <asp:ListItem Value="Fixed">Fixed number of billing cycles</asp:ListItem>
                                                <asp:ListItem Value="EndDate">Continue billing until End Date</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <asp:Panel runat="server" ID="pnlRPInstallments" CssClass="logicblock">
                                <table>
                                    <tr>
                                        <td class="RPdesc">Number of payments to charge:
                                        </td>
                                        <td class="RPinput">
                                            <asp:TextBox runat="server" ID="tbInstallments_Count" AutoPostBack="true" Width="60px"
                                                Text="4"></asp:TextBox>
                                            <asp:CustomValidator ID="cvInstallment" runat="server"
                                                ErrorMessage="Invalid Number" OnServerValidate="cvInstallment_ServerValidate"></asp:CustomValidator>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <asp:Panel runat="server" ID="pnlRPEndDate" CssClass="logicblock">
                                <table>
                                    <tr>
                                        <td class="RPdesc">Last day for this rule to take effect:
                                        </td>
                                        <td class="RPinput">
                                            <asp:TextBox ID="tbEndDate" runat="server" Width="120px" AutoPostBack="True"></asp:TextBox>
                                            <cc1:CalendarExtender ID="tbEndDateCal" runat="server" Enabled="True" PopupButtonID="ibEndDate"
                                                TargetControlID="tbEndDate">
                                            </cc1:CalendarExtender>
                                            <asp:ImageButton ID="ibEndDate" runat="Server" AlternateText="Click to show calendar"
                                                CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                            <asp:CustomValidator ID="cvEndDate" runat="server"
                                                ControlToValidate="tbEndDate" ErrorMessage="Invalid End Date"
                                                OnServerValidate="cvEndDate_ServerValidate"></asp:CustomValidator>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <asp:Panel runat="server" ID="pnlSubscriptionFixed" CssClass="logicblock">
                                <table>
                                    <tr>
                                        <td class="RPdesc">Fixed Subscription Amount:
                                        </td>
                                        <td class="RPinput">
                                            <asp:CheckBox ID="SubscriptionAmtFixed" runat="server" />
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </asp:Panel>
                    </asp:Panel>
                </td>
                <td>
                    <asp:Panel runat="server" class="RPschedlist" ID="pnlList">
                        <div class="inner">
                            <b>Payment Schedule</b>
                            <asp:BulletedList runat="server" ID="blList">
                            </asp:BulletedList>
                            <br />
                            <asp:Label runat="server" ID="lblTotalPayments"></asp:Label>
                        </div>
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <span class="rednotes">Note: Recurring orders are processed at 6PM (PST).</span>
    </contenttemplate>
</asp:UpdatePanel>
