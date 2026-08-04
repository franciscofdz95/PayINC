'------------------------------------------------------------------------------
'/ <copyright company='Aspose Pty Ltd'>
'/    Copyright (c) Aspose Pty Ltd. All Rights Reserved.
'/
'/    This source code is intended as a supplement to Aspose.BarCode
'/    controls and/or on-line documentation.
'/
'/ </copyright>
'------------------------------------------------------------------------------

Imports System
Imports System.Collections
Imports System.ComponentModel
Imports System.Data
Imports System.Drawing
Imports System.Web
Imports System.Web.SessionState
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.HtmlControls

Namespace Asposebarcode

    Public Class OnlineDemo
        Inherits System.Web.UI.Page
        Protected ddlSymbology As System.Web.UI.WebControls.DropDownList
        Protected txtCodeText As System.Web.UI.WebControls.TextBox
        Protected ddlRotationAngle As System.Web.UI.WebControls.DropDownList
        Protected txtSupplement As System.Web.UI.WebControls.TextBox
        Protected TextBox2 As System.Web.UI.WebControls.TextBox
        Protected ddlCodeLocation As System.Web.UI.WebControls.DropDownList
        Protected ddlImageQuality As System.Web.UI.WebControls.DropDownList

        Protected Label1 As System.Web.UI.WebControls.Label
        Protected BarCodeControl2 As Aspose.BarCode.Web.UI.BarCodeWebControl
        Protected WithEvents ddlCaptionStyle As System.Web.UI.WebControls.DropDownList
        Protected WithEvents dllBorderStyle As System.Web.UI.WebControls.DropDownList

        Protected WithEvents btnImageUpdate As System.Web.UI.WebControls.Button

        Private Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs)
            ' Put user code to initialize the page here
        End Sub

        Protected Overrides Sub OnInit(ByVal e As EventArgs)
            '
            ' CODEGEN: This call is required by the ASP.NET Web Form Designer.
            '
            InitializeComponent()
            MyBase.OnInit(e)
        End Sub

        '/ <summary>
        '/ Required method for Designer support - do not modify
        '/ the contents of this method with the code editor.
        '/ </summary>
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Private Sub SetCaptions(ByVal barCodeWebControl As Aspose.BarCode.Web.UI.BarCodeWebControl)
            barCodeWebControl.CaptionAbove.Visible = True
            barCodeWebControl.CaptionAbove.Font = Me.BarCodeControl2.Font
            barCodeWebControl.CaptionAbove.Text = "AboveCaption"
            barCodeWebControl.CaptionAbove.TextAlign = StringAlignment.Center
            barCodeWebControl.CaptionBelow.Visible = True
            barCodeWebControl.CaptionBelow.Font = Me.BarCodeControl2.Font
            barCodeWebControl.CaptionBelow.Text = "AboveCaption"
            barCodeWebControl.CaptionBelow.TextAlign = StringAlignment.Center
        End Sub


        Private Sub SetCaptionStyle(ByVal barCodeWebControl As Aspose.BarCode.Web.UI.BarCodeWebControl, ByVal captionStyle As String)
            If Not captionStyle.Equals("Compact") Then
                Me.SetCaptions(barCodeWebControl)
                If captionStyle.Equals("Above") Then
                    barCodeWebControl.CaptionAbove.Visible = True
                    barCodeWebControl.CaptionBelow.Visible = False
                Else
                    If captionStyle.Equals("Below") Then
                        barCodeWebControl.CaptionBelow.Visible = True
                        barCodeWebControl.CaptionAbove.Visible = False
                    Else
                        If Not captionStyle.Equals("All") Then
                            Return
                        End If
                        barCodeWebControl.CaptionBelow.Visible = True
                        barCodeWebControl.CaptionAbove.Visible = True
                    End If
                End If
            Else
                barCodeWebControl.CaptionAbove.Visible = False
                barCodeWebControl.CaptionBelow.Visible = False
            End If
        End Sub



        Private Sub btnImageUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImageUpdate.Click
            ' get the symbology type of the barcode
            Me.BarCodeControl2.SymbologyType = CType(System.Enum.Parse(GetType(Aspose.BarCode.Symbology), Me.ddlSymbology.SelectedValue.Trim(), True), Aspose.BarCode.Symbology)

            'if the user input data is illegal, show error message
            If Me.BarCodeControl2.SymbologyType = Aspose.BarCode.Symbology.EAN13 Then
                If Me.txtCodeText.Text.Length <> 12 Then
                    Me.Label1.Visible = True
                    Me.Label1.Text = "Not supported characters were met. The valid characters set of EAN13 Standard Specification is limited to 0-9, and contains 13 digits (12 data, 1 check sum digit) only."
                End If
            ElseIf Me.BarCodeControl2.SymbologyType = Aspose.BarCode.Symbology.EAN8 Then
                If Me.txtCodeText.Text.Length <> 7 Then
                    Me.Label1.Visible = True
                    Me.Label1.Text = "Not supported characters were met. The valid characters set of EAN8 Standard Specification is limited to 0-9, and contains 8 digits (7 for data, 1 check sum digit) only."
                End If
            ElseIf Me.BarCodeControl2.SymbologyType = Aspose.BarCode.Symbology.UPCA Then
                If Me.txtCodeText.Text.Length <> 10 Then
                    Me.Label1.Visible = True
                    Me.Label1.Text = "Not supported characters were met. The valid characters set of UPCA Standard Specification is limited to 0-9, and contains 11 digits (10 for data, 1 check sum digits) only."
                End If
            ElseIf Me.BarCodeControl2.SymbologyType = Aspose.BarCode.Symbology.UPCE Then
                If Me.txtCodeText.Text.Length <> 10 Then
                    Me.Label1.Visible = True
                    Me.Label1.Text = "Not supported characters were met. The valid characters set of UPCA Standard Specification is limited to 0-9, and contains 11 digits (10 for data, 1 check sum digits) only."
                End If
            Else
                Me.Label1.Visible = False
            End If

            'set the data to be encode in barcode image
            Me.BarCodeControl2.CodeText = Me.txtCodeText.Text

            'set the barcode text location
            Me.BarCodeControl2.CodeLocation = CType(System.Enum.Parse(GetType(Aspose.BarCode.CodeLocation), Me.ddlCodeLocation.SelectedValue.Trim(), True), Aspose.BarCode.CodeLocation)

            'set the rotation angle of the barcode image
            Me.BarCodeControl2.RotationAngleF = CType(System.Enum.Parse(GetType(Aspose.BarCode.RotationAngle), Me.ddlRotationAngle.SelectedValue.Trim(), True), Aspose.BarCode.RotationAngle)

            'set the captions
            Me.SetCaptionStyle(Me.BarCodeControl2, Me.ddlCaptionStyle.SelectedValue.Trim)

            'set the borders
            If Me.dllBorderStyle.SelectedValue.Trim.Equals("None") Then
                Me.BarCodeControl2.BorderVisible = False
            Else
                Me.BarCodeControl2.BorderDashStyle = CType(System.Enum.Parse(GetType(Aspose.BarCode.BorderDashStyle), Me.dllBorderStyle.SelectedValue.Trim, True), Aspose.BarCode.BorderDashStyle)
                Me.BarCodeControl2.BorderVisible = True
            End If

            'set the image quality of the image
            Me.BarCodeControl2.ImageQuality = CType(System.Enum.Parse(GetType(Aspose.BarCode.ImageQualityMode), Me.ddlImageQuality.SelectedValue.Trim(), True), Aspose.BarCode.ImageQualityMode)

        End Sub
    End Class
End Namespace
