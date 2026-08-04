<asp:TextBox Style="display: none;" ID="hdnCSS" CssClass="hiddenCSS" runat="server" />
<asp:TextBox Style="display: none;" ID="hdnColor" CssClass="hiddenColor" runat="server" />
<div id="editorDialog" title="Customize CSS">
    <div class="css-editor-dialog-label">
        CSS</div>
    <div>
        <textarea id="cssBox" rows="10" cols="50"></textarea>
    </div>
    <div class="css-editor-dialog-label">
        Preview</div>
    <div id="previewBox">
    </div>
</div>
<div id="css-editor-wrapper">
    <table>
        <asp:PlaceHolder ID="phLogoUpload" runat="server">
            <tr>
                <td>
                    Logo:
                </td>
                <td>
                    <div>
                        <asp:FileUpload ID="fuLogo" runat="server" /><asp:Button ID="btnUpload" CausesValidation="false"
                            Text="Upload" runat="server" /><asp:Button ID="btnDelete" CausesValidation="false"
                                Text="Delete Logo" runat="server" /></div>
                    <div>
                        (.jpg, .jpeg, .gif. png) (Recommended size: 300 x 40)</div>
                </td>
            </tr>
        </asp:PlaceHolder>
        <asp:Repeater ID="rptInterface" runat="server">
            <ItemTemplate>
                <tr>
                    <td>
                        <asp:Literal ID="ltlLabel" runat="server" />:
                    </td>
                    <asp:Panel runat="server" ID="pnlImages">
                        <td>
                            <asp:Literal ID="ltlImages" runat="server" />
                        </td>
                    </asp:Panel>
                    <td>
                        <asp:Literal ID="ltlValue" runat="server" />
                    </td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
</div>
