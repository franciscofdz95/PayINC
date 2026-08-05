<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    Trace="false" Inherits="web_SecureChargebackForms_frmChargebackDispute"
    Title="Dispute Details" Codebehind="frmChargebackDispute.aspx.cs" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<%@ Register Src="../../ucontrol/wucCBInfoBlock.ascx" TagName="wucCBInfoBlock" TagPrefix="uc2" %>
<%@ Register Src="../../ucontrol/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<%@ Register Src="../../ucontrol/wucCBDocumentGrid.ascx" TagName="wucCBDocumentGrid"
    TagPrefix="uc3" %>
<asp:Content ID="Content2" ContentPlaceHolderID="cphHead" runat="Server">
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript">
        //PXP-13908
        $().ready(function ()
        {
            if ($('#ctl00_ContentPlaceHolder1_CBDocumentTypeID option:selected').val() == "18065" || $('#ctl00_ContentPlaceHolder1_CBDocumentTypeID option:selected').val() == "18094")
            {
                $("#ctl00_ContentPlaceHolder1_txtCompellingOther").val('');
                $("#ctl00_ContentPlaceHolder1_txtCompellingOther").attr('maxlength', '50');
            }
            else if ($('#ctl00_ContentPlaceHolder1_CBDocumentTypeID option:selected').val() == "-1")
            {
                $("#ctl00_ContentPlaceHolder1_txtCompellingOther").val('');
                $("#ctl00_ContentPlaceHolder1_DocumentNotes").val('');
                $("#ctl00_ContentPlaceHolder1_lblDocTypeDesc").val('');
            }
        });

        function clearFU()
        {
         var fu = $('#<%= FileUpload1.ClientID %>');

        var fustyle = $(fu).attr('style');
        var fuid = $(fu).attr('id');
        var funame = $(fu).attr('name');

        var mine = "<input type='file' name='" + funame + "' id='" + fuid + "' style='" + fustyle + "' >";

        $(fu).replaceWith(mine);
    }

    </script>

    <uc1:wucMessage ID="WucMessage1" runat="server" />
    <div class="pageheader">
        <asp:Label runat="server" ID="lblTitle"></asp:Label>
    </div>
    <div style="padding: 0px 0px 10px 10px;">
        <uc2:wucCBInfoBlock ID="WucCBInfoBlock1" runat="server" />
        <br />
        <asp:Panel runat="server" ID="pnlDetails" CssClass="infoblockfs">
            <asp:HiddenField ID="CBCaseUID" runat="server" />
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <fieldset>
                        <legend>
                            <asp:Literal runat="server" ID="litResponseIntro"></asp:Literal>
                        </legend>
                        <div style="padding: 15px;">
                            <asp:TextBox TextMode="MultiLine" Width="100%" Height="150px" runat="server" ID="DisputeBody"></asp:TextBox>
                        </div>
                        <div style="text-align: right" id="DivResponse" runat="server">
                            <asp:Button runat="server" ID="btnAppendAutoResponse" Text="Insert Default Response"
                                OnClick="btnAppendAutoResponse_Click" /><br />
                            (Insert your own custom response or use the default response provided)
                        </div>
                    </fieldset>
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
        <div class="infoblockfs">
            <fieldset id="fsDocGrid" visible="false" runat="server">
                <legend>Supporting Documents</legend>
                <uc3:wucCBDocumentGrid ID="WucCBDocumentGrid1" runat="server" />
            </fieldset>
        </div>
        <div class="infoblockfs">
            <fieldset>
                <legend>Upload Supporting Documents</legend>
                <div style="padding: 0px 15px;">
                    <table>
                        <tr id="trCompallingCodeMessage" runat="server" visible="false">
                            <td colspan="2">
                                <span>Please select at least one compelling evidence category for this dispute. If you feel there is more than one compelling category, select all that apply.</span>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Document Type: <span class="required">*</span></td>
                            <td>
                                <asp:DropDownList runat="server" ID="CBDocumentTypeID" AutoPostBack="True" onselectedindexchanged="CBDocumentTypeID_SelectedIndexChanged" Width="700px">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr id="trDocTypDescLabel" visible="false" runat="server">
                                <td>
                                    Document Type Description: <span></span>
                                </td>
                                <td>
                                    <asp:Label id="lblDocTypeDesc" runat="server" AssociatedControlID="lblDocTypeDesc"></asp:Label>
                                </td>
                        </tr>
                        <tr id="trDocTypPlsDescLabel" visible="false" runat="server">
                                <td>
                                    Please Describe: <span class="required">*</span>
                                </td>
                                <td>
                                    <asp:TextBox runat="server" ID="txtCompellingOther" Width="500px" Height="30px" TextMode="MultiLine"></asp:TextBox>

                                   <span id="spnCompellingOther" class="required" style="display:none;">Required</span>
                                </td>                                
                            </tr>
                        <tr>
                            <td>
                                Document Notes:</td>
                            <td>
                                <asp:TextBox runat="server" ID="DocumentNotes" Width="500px" Height="30px" TextMode="MultiLine"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                            <td>
                                <asp:FileUpload ID="FileUpload1" runat="server" />&nbsp;<span onclick="clearFU()"
                                    class="fakea">Clear File</span>
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                            <td>
                                <br />
                                <asp:Button runat="server" ID="btnUploadFile" Text="Upload File" OnClick="btnUploadFile_Click" />
                                <br />
                                <asp:Label ID="lblValidMIME" runat="server"></asp:Label>
                                <br />
                                <br />
                                Note: When uploading PDF documents, please make sure they are not password protected.
                            </td>
                        </tr>
                    </table>
                </div>
            </fieldset>
        </div>
        <br />
        <div style="text-align: center; padding: 30px 0px 5px 0px;">

            <asp:Button runat="server" ID="btnReview" Text="Preview Document" OnClick="btnReview_Click" />
            <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
            <asp:Button runat="server" ID="btnSubmit" Text="Submit Dispute" OnClientClick="return CheckFileCount()"
                OnClick="btnSubmit_Click" />
        </div>
        <asp:Button runat="server" ID="btnBack" Text="Back" OnClick="btnBack_Click" ValidationGroup="ValidateBack" />

        <script type="text/javascript" language="javascript">

            function CheckFileCount() {
                var filecount = '<%= SupportingDocumentFileCount %>';
                    var IsEResponseEnabled = '<%= IsEResponseEnabled %>';
                    if (IsEResponseEnabled.toLowerCase() == 'true' && filecount == '0') {

                        alert('You have not attached any supporting documents to this dispute. Please upload at least one supporting document.');
                        return false;
                    }
                    else if (filecount == '0') {
                        return confirm('Warning, you have not attached any supporting documents to this dispute. Do you still want to proceed?')
                    }
                    else if (document.getElementById('<%=FileUpload1.ClientID %>').files.length > 0 && !ValidateCompellingOther()) {
                        return false;
                    }
                    else {
                        return true;
                    }

            }
            function ValidateCompellingOther() {

                if ($('#ctl00_ContentPlaceHolder1_CBDocumentTypeID option:selected').val() == "18065" || $('#ctl00_ContentPlaceHolder1_CBDocumentTypeID option:selected').val() == "18094") {

                    if ($("#ctl00_ContentPlaceHolder1_txtCompellingOther").val().length > 0) {
                        $('#spnCompellingOther').hide();
                        return true;
                    }
                    else {
                        $('#spnCompellingOther').show();
                        return false;
                    }
                }
                else {
                    $('#spnCompellingOther').hide();
                    return true;
                }
            }

            $('#ctl00_ContentPlaceHolder1_btnUploadFile').click(function () {

                if (!ValidateCompellingOther()) {
                    return false;
                }
                else {
                    return true;
                }
            });

            $('#ctl00_ContentPlaceHolder1_btnSave').click(function () {

                if (document.getElementById('<%=FileUpload1.ClientID %>').files.length > 0 && !ValidateCompellingOther()) {
                    return false;
                }
                else {

                    return true;
                }
            });

            </script>

    </div>
</asp:Content>
