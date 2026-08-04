<%@ Control Language="C#" AutoEventWireup="true" Inherits="wucTransaction" Codebehind="wucTransaction.ascx.cs" %>


<div class="dialog">

<div style="text-align:right;width:95%;padding-right:5px"><a href="#" onclick="javascript:PrintReceipt('WebDialogWindow2_tmpl_WucTransaction1_TransID');"><span style="height:25px;vertical-align:middle;"><asp:Image ID="Image1" runat="server" SkinID="PrintReceipt" /></span><span style="margin-left:5px;">Print Receipt</span></a></div>
<br />

<div class="bucket">
	<div class="buckethdr">
	    <b>Transaction Information</b></div>
	<div class="bucketbdy">
 <table>
     <tr>
         <td style="width: 130px">
             Trans ID:</td>
         <td>
             
             <asp:TextBox ID="TransID" runat="server" BackColor="gainsboro" ReadOnly="True" ></asp:TextBox>
             </td>
     </tr>
     <tr>
         <td style="width: 130px">
             Payment Type:</td>
         <td><asp:TextBox ID="PaymentType" runat="server" ReadOnly="true" BackColor="gainsboro" ></asp:TextBox>
             
         </td>
     </tr>
    <tr>
        <td style="width: 130px">Account Type:</td>
        <td><asp:TextBox ID="BankAccountType" runat="server" ReadOnly="true" BackColor="gainsboro" ></asp:TextBox></td> 
            
    </tr>
    <tr>
        <td style="width: 130px">Routing Number:</td>
        <td><asp:TextBox ID="RoutingNumber" runat="server" ReadOnly="true" BackColor="gainsboro" ></asp:TextBox>
        
            
        </td>
    </tr>
    <tr>
        <td style="width: 130px">Account Number:</td>
        <td>
        <asp:TextBox ID="MaskedAccountNumber" runat="server" ReadOnly="true" BackColor="gainsboro" ></asp:TextBox>
        
           
        </td>
    </tr>
    <tr>
        <td style="width: 130px">Name on Account:</td>
        <td><asp:TextBox ID="AccountName" runat="server" ReadOnly="true" BackColor="gainsboro" Width="300px" ></asp:TextBox>
        
            </td>
    </tr>
     <tr>
         <td style="width: 130px">Merchant Name:
         </td>
         <td><asp:TextBox ID="MerchantName" runat="server" ReadOnly="true" BackColor="gainsboro" Width="300px"  ></asp:TextBox>
         
         </td>
     </tr>
     <tr>
         <td style="width: 130px">
             Trans Date:</td>
         <td><asp:TextBox ID="TransDate" runat="server" ReadOnly="true" BackColor="gainsboro" ></asp:TextBox>
             
         </td>
     </tr>
     <tr>
         <td style="width: 130px">
             Process Date:</td>
         <td>
             <asp:TextBox ID="NextProcessDate" runat="server" BackColor="gainsboro" ReadOnly="true"></asp:TextBox>
         </td>
     </tr>
    <tr>
        <td style="width: 130px">Date Processed:</td>
        <td><asp:TextBox ID="DateProcessed" runat="server" ReadOnly="true" BackColor="gainsboro" ></asp:TextBox>
        
            
        </td>
    </tr>
</table>
	</div> 
</div> 

<br />
<div class="bucket">
	<div class="buckethdr">
	    <b>Order Information</b></div>
	<div class="bucketbdy">
<table>  
    <tr>
        <td style="width: 130px">Amount:</td>
        <td><asp:TextBox ID="Amount" runat="server" ReadOnly="true" BackColor="gainsboro" ></asp:TextBox>
        
            
        </td>
    </tr>  
    <tr>
        <td style="width: 130px">Reference Number:</td>
        <td><asp:TextBox ID="ReferenceNumber" runat="server" ReadOnly="true" BackColor="gainsboro" ></asp:TextBox>
        
            </td>
    </tr>
    <tr>
        <td style="width: 130px">Description:</td>
        <td><asp:TextBox ID="Description" runat="server" ReadOnly="true" BackColor="gainsboro" ></asp:TextBox>
        
            </td>
    </tr>
    <tr>
        <td style="width: 130px">Email:</td>
        <td><asp:TextBox ID="Email" runat="server" ReadOnly="true" BackColor="gainsboro" Width="400px" ></asp:TextBox>
        
            </td>
    </tr>
</table>


<br />


    
    
</div>



      	</div> 
</div> 
<br />
<center>  

    <div style="width:95%;padding-right:5px">
        <input id="Button1" type="button"OnClick="javascript:CloseDialog('WebDialogWindow2');" value="Close" />&nbsp;
        <input id="btnAddRecurring" type="button" OnClick="javascript:AddRecurring('<%=TransID.ClientID %>');CloseDialog('WebDialogWindow2');" value="Add Recurring" />
        
        
        </div>


</center>


