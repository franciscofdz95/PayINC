<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="ucontrol_wucCBDocumentGrid" Codebehind="wucCBDocumentGrid.ascx.cs" %>
<asp:GridView OnPageIndexChanging="GridView1_PageIndexChanging" OnRowDataBound="GridView1_RowDataBound"
    OnSorting="GridView1_Sorting" ID="GridView1" AutoGenerateColumns="False" runat="server"
    AllowPaging="True" OnRowCommand="GridView1_RowCommand" CssClass="mGrid" Font-Names="Verdana"
    CellPadding="3">
    <AlternatingRowStyle CssClass="alt" />
    <Columns>
        <asp:TemplateField Visible="False" HeaderText="ID" SortExpression="ID">
            <ItemTemplate>
                <asp:Label ID="Label1" runat="server" Text='<%# Bind("DocID") %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField Visible="False" HeaderText="CaseID" SortExpression="PrimaryKeyID">
            <ItemTemplate>
                <asp:HyperLink ID="hypCaseID" runat="server"></asp:HyperLink>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Filename" SortExpression="OrigName">
            <ItemTemplate>
                <asp:LinkButton ID="lbFileName" CommandName="ViewDoc" CommandArgument='<%# Bind("DocID") %>'
                    runat="server" Text='<%# Bind("OrigName") %>'></asp:LinkButton>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Date Uploaded" SortExpression="DocDate">
            <EditItemTemplate>
                <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("DocDate") %>'></asp:TextBox>
            </EditItemTemplate>
            <ItemTemplate>
                <asp:Label ID="Label2" runat="server" Text='<%# Bind("DocDate", "{0:MM/dd/yyyy}") %>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Document Notes" Visible="False" SortExpression="Description">
            <ItemTemplate>
                <div style="width: 300px; overflow: auto;">
                    <asp:Label ID="lblDocumentNotes" runat="server" Text='<%# Bind("Description") %>'></asp:Label>
                </div>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Document Type" SortExpression="MDocTypeName">
            <ItemTemplate>
                <asp:Label ID="Label3" runat="server" Text='<%# Bind("DocTypeName") %>'></asp:Label>
                <asp:HiddenField ID="hFieldContentSize" runat="server" Value='<%# Bind("ContentSize") %>' />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField>
            <ItemTemplate>
                <asp:LinkButton runat="server" ID="lbDeleteFile" Text="Delete" CommandArgument='<%# Bind("DocID") %>'
                    OnClientClick="return DeleteDocConfirmation()"
                    CommandName="DeleteFile"></asp:LinkButton>
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>
<asp:Label runat="server" ID="lblRecordCount"></asp:Label>
<asp:HiddenField runat="server" ID="hidFileCount" />
<asp:ObjectDataSource ID="odsDocument" runat="server" SelectMethod="GetDocumentPaging"
    EnablePaging="True" MaximumRowsParameterName="PageSize" SelectCountMethod="GetDocumentPagingCount"
    StartRowIndexParameterName="CurrentPage" OldValuesParameterFormatString="original_{0}"
    OnSelecting="odsDocument_Selecting" TypeName="DataGridPaging">
    <SelectParameters>
        <asp:Parameter Name="prms" Type="Object" />
        <asp:Parameter Name="PageSize" Type="Int32" />
        <asp:Parameter Name="CurrentPage" Type="Int32" />
    </SelectParameters>
</asp:ObjectDataSource>
<div id="divProcessingImg" style="display: none; overflow: scroll; border: 1px solid #808080;">
    <div id="divProcessingImgFixed" style="position: fixed; top: 0%; left: 0%; width: 100%; height: 400%; overflow: hidden; background-color: Black; z-index: 100; -moz-opacity: 0.6; opacity: .60; filter: alpha(opacity=60);">
    </div>
    <div id="divProcessingImgOverLay" align="center" style="position: fixed; top: 50%; height: auto; margin: -90px 0 0 -90px; width: auto; left: 50%; padding: auto; z-index: 100; overflow: hidden;">
        <img id="imgProcessing" alt="loading" src="../../images/ajax-loader4.gif" />

    </div>
</div>
<script type="text/javascript">

    function DeleteDocConfirmation() {

        if (confirm('Are you sure you want to delete that document?')) {
            $('#divProcessingImg').show();
            return true;
        }
        else {
            $('#divProcessingImg').hide();
            return false;
        }
    }

    document.onreadystatechange = function (event) {
        var state = document.readyState;
        var IsSupportingDocDeleted = '<%= IsSupportingDocDeleted %>';
        if (IsSupportingDocDeleted.toLowerCase() == 'true') {
            $('#divProcessingImg').show();
            if (state == 'complete') {
                $('#divProcessingImg').hide();
                '<%Session["IsSupportingDocDeleted"] = false; %>'
            }
        }
        else {
            $('#divProcessingImg').hide();
        }
    }

</script>
