'/------------------------------------------------------------------------------
'/ <copyright>
'/    Copyright 2005 Aspose.
'/ </copyright>
'------------------------------------------------------------------------------

Imports Aspose.BarCode
Imports System.Collections
Imports System.Drawing.Printing
Imports System.Drawing.Imaging
Imports System.IO

'/ <summary>
'/    This class demonstrates the Aspose.BarCode control.
'/ </summary>
Public Class Form1
    Inherits System.Windows.Forms.Form

#Region " Windows form designer generated codes "

    Public Sub New()
        MyBase.New()
        InitializeComponent()
    End Sub

    'Clean up any resources being used.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    '
    Private components As System.ComponentModel.IContainer

    'Windows
    '
    '
    Friend WithEvents labelMsg As System.Windows.Forms.Label
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents groupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents numSpace As System.Windows.Forms.NumericUpDown
    Friend WithEvents label8 As System.Windows.Forms.Label
    Friend WithEvents txtSupplement As System.Windows.Forms.TextBox
    Friend WithEvents label6 As System.Windows.Forms.Label
    Friend WithEvents cmbCodeLoc As System.Windows.Forms.ComboBox
    Friend WithEvents label5 As System.Windows.Forms.Label
    Friend WithEvents cmbSym As System.Windows.Forms.ComboBox
    Friend WithEvents label2 As System.Windows.Forms.Label
    Friend WithEvents cmbRotation As System.Windows.Forms.ComboBox
    Friend WithEvents label4 As System.Windows.Forms.Label
    Friend WithEvents label3 As System.Windows.Forms.Label
    Friend WithEvents txtCode As System.Windows.Forms.TextBox
    Friend WithEvents label1 As System.Windows.Forms.Label
    Friend WithEvents cmbStyle As System.Windows.Forms.ComboBox
    Friend WithEvents colorDialog1 As System.Windows.Forms.ColorDialog
    Friend WithEvents groupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents lnkBorderColor As System.Windows.Forms.LinkLabel
    Friend WithEvents lnkCodeColor As System.Windows.Forms.LinkLabel
    Friend WithEvents lnkForeColor As System.Windows.Forms.LinkLabel
    Friend WithEvents lnkBackColor As System.Windows.Forms.LinkLabel
    Friend WithEvents cmbImgQuality As System.Windows.Forms.ComboBox
    Friend WithEvents label7 As System.Windows.Forms.Label
    Friend WithEvents groupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents LinkLabel1 As System.Windows.Forms.LinkLabel
    Friend WithEvents btnReset As System.Windows.Forms.Button
    Friend WithEvents saveFileDialog1 As System.Windows.Forms.SaveFileDialog
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents BarCodeControl2 As Aspose.BarCode.Windows.Forms.BarCodeControl
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.labelMsg = New System.Windows.Forms.Label
        Me.btnSave = New System.Windows.Forms.Button
        Me.groupBox1 = New System.Windows.Forms.GroupBox
        Me.numSpace = New System.Windows.Forms.NumericUpDown
        Me.label8 = New System.Windows.Forms.Label
        Me.txtSupplement = New System.Windows.Forms.TextBox
        Me.label6 = New System.Windows.Forms.Label
        Me.cmbCodeLoc = New System.Windows.Forms.ComboBox
        Me.label5 = New System.Windows.Forms.Label
        Me.cmbSym = New System.Windows.Forms.ComboBox
        Me.label2 = New System.Windows.Forms.Label
        Me.cmbRotation = New System.Windows.Forms.ComboBox
        Me.label4 = New System.Windows.Forms.Label
        Me.label3 = New System.Windows.Forms.Label
        Me.txtCode = New System.Windows.Forms.TextBox
        Me.label1 = New System.Windows.Forms.Label
        Me.cmbStyle = New System.Windows.Forms.ComboBox
        Me.colorDialog1 = New System.Windows.Forms.ColorDialog
        Me.groupBox3 = New System.Windows.Forms.GroupBox
        Me.lnkBorderColor = New System.Windows.Forms.LinkLabel
        Me.lnkCodeColor = New System.Windows.Forms.LinkLabel
        Me.lnkForeColor = New System.Windows.Forms.LinkLabel
        Me.lnkBackColor = New System.Windows.Forms.LinkLabel
        Me.cmbImgQuality = New System.Windows.Forms.ComboBox
        Me.label7 = New System.Windows.Forms.Label
        Me.groupBox2 = New System.Windows.Forms.GroupBox
        Me.BarCodeControl2 = New Aspose.BarCode.Windows.Forms.BarCodeControl
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel
        Me.btnReset = New System.Windows.Forms.Button
        Me.saveFileDialog1 = New System.Windows.Forms.SaveFileDialog
        Me.btnPrint = New System.Windows.Forms.Button
        Me.groupBox1.SuspendLayout()
        CType(Me.numSpace, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.groupBox3.SuspendLayout()
        Me.groupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'labelMsg
        '
        Me.labelMsg.ForeColor = System.Drawing.Color.Red
        Me.labelMsg.Location = New System.Drawing.Point(7, 334)
        Me.labelMsg.Name = "labelMsg"
        Me.labelMsg.Size = New System.Drawing.Size(513, 37)
        Me.labelMsg.TabIndex = 43
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(420, 290)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(53, 23)
        Me.btnSave.TabIndex = 41
        Me.btnSave.Text = "&Save"
        '
        'groupBox1
        '
        Me.groupBox1.Controls.Add(Me.numSpace)
        Me.groupBox1.Controls.Add(Me.label8)
        Me.groupBox1.Controls.Add(Me.txtSupplement)
        Me.groupBox1.Controls.Add(Me.label6)
        Me.groupBox1.Controls.Add(Me.cmbCodeLoc)
        Me.groupBox1.Controls.Add(Me.label5)
        Me.groupBox1.Controls.Add(Me.cmbSym)
        Me.groupBox1.Controls.Add(Me.label2)
        Me.groupBox1.Controls.Add(Me.cmbRotation)
        Me.groupBox1.Controls.Add(Me.label4)
        Me.groupBox1.Controls.Add(Me.label3)
        Me.groupBox1.Controls.Add(Me.txtCode)
        Me.groupBox1.Controls.Add(Me.label1)
        Me.groupBox1.Controls.Add(Me.cmbStyle)
        Me.groupBox1.Location = New System.Drawing.Point(7, 7)
        Me.groupBox1.Name = "groupBox1"
        Me.groupBox1.Size = New System.Drawing.Size(265, 208)
        Me.groupBox1.TabIndex = 39
        Me.groupBox1.TabStop = False
        Me.groupBox1.Text = "Setting"
        '
        'numSpace
        '
        Me.numSpace.DecimalPlaces = 1
        Me.numSpace.Enabled = False
        Me.numSpace.Location = New System.Drawing.Point(208, 89)
        Me.numSpace.Name = "numSpace"
        Me.numSpace.Size = New System.Drawing.Size(46, 20)
        Me.numSpace.TabIndex = 38
        Me.numSpace.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.numSpace.Value = New Decimal(New Integer() {10, 0, 0, 65536})
        '
        'label8
        '
        Me.label8.Location = New System.Drawing.Point(168, 88)
        Me.label8.Name = "label8"
        Me.label8.Size = New System.Drawing.Size(37, 21)
        Me.label8.TabIndex = 37
        Me.label8.Text = "Space"
        '
        'txtSupplement
        '
        Me.txtSupplement.Enabled = False
        Me.txtSupplement.Location = New System.Drawing.Point(96, 89)
        Me.txtSupplement.Name = "txtSupplement"
        Me.txtSupplement.Size = New System.Drawing.Size(60, 20)
        Me.txtSupplement.TabIndex = 2
        Me.txtSupplement.Text = ""
        '
        'label6
        '
        Me.label6.Location = New System.Drawing.Point(13, 89)
        Me.label6.Name = "label6"
        Me.label6.Size = New System.Drawing.Size(75, 21)
        Me.label6.TabIndex = 33
        Me.label6.Text = "Supplement"
        '
        'cmbCodeLoc
        '
        Me.cmbCodeLoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCodeLoc.Items.AddRange(New Object() {"Above", "Below", "None"})
        Me.cmbCodeLoc.Location = New System.Drawing.Point(96, 119)
        Me.cmbCodeLoc.Name = "cmbCodeLoc"
        Me.cmbCodeLoc.Size = New System.Drawing.Size(101, 21)
        Me.cmbCodeLoc.TabIndex = 3
        '
        'label5
        '
        Me.label5.Location = New System.Drawing.Point(7, 119)
        Me.label5.Name = "label5"
        Me.label5.Size = New System.Drawing.Size(81, 21)
        Me.label5.TabIndex = 31
        Me.label5.Text = "Code Location"
        '
        'cmbSym
        '
        Me.cmbSym.DisplayMember = "a"
        Me.cmbSym.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSym.Items.AddRange(New Object() {"PDF417", "Code128", "Code39Extended", "Code39Standard", "Code93Extended", "Code93Standard", "Code11", "Codabar", "EAN13", "EAN8", "Interleaved2of5", "MSI", "Standard2of5", "UPCA", "UPCE"})
        Me.cmbSym.Location = New System.Drawing.Point(96, 30)
        Me.cmbSym.Name = "cmbSym"
        Me.cmbSym.Size = New System.Drawing.Size(101, 21)
        Me.cmbSym.TabIndex = 1
        '
        'label2
        '
        Me.label2.Location = New System.Drawing.Point(7, 30)
        Me.label2.Name = "label2"
        Me.label2.Size = New System.Drawing.Size(81, 21)
        Me.label2.TabIndex = 28
        Me.label2.Text = "SymboloyType"
        '
        'cmbRotation
        '
        Me.cmbRotation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRotation.Items.AddRange(New Object() {"Zero_Degree", "90_Degree", "180_Degree", "270_Degree"})
        Me.cmbRotation.Location = New System.Drawing.Point(96, 178)
        Me.cmbRotation.Name = "cmbRotation"
        Me.cmbRotation.Size = New System.Drawing.Size(153, 21)
        Me.cmbRotation.TabIndex = 5
        '
        'label4
        '
        Me.label4.Location = New System.Drawing.Point(13, 59)
        Me.label4.Name = "label4"
        Me.label4.Size = New System.Drawing.Size(56, 22)
        Me.label4.TabIndex = 8
        Me.label4.Text = "Code Text"
        '
        'label3
        '
        Me.label3.Location = New System.Drawing.Point(16, 178)
        Me.label3.Name = "label3"
        Me.label3.Size = New System.Drawing.Size(47, 22)
        Me.label3.TabIndex = 7
        Me.label3.Text = "Rotation"
        '
        'txtCode
        '
        Me.txtCode.Location = New System.Drawing.Point(96, 59)
        Me.txtCode.MaxLength = 20
        Me.txtCode.Name = "txtCode"
        Me.txtCode.Size = New System.Drawing.Size(153, 20)
        Me.txtCode.TabIndex = 0
        Me.txtCode.Text = "12345678"
        '
        'label1
        '
        Me.label1.Location = New System.Drawing.Point(20, 149)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(40, 21)
        Me.label1.TabIndex = 3
        Me.label1.Text = "Style"
        '
        'cmbStyle
        '
        Me.cmbStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStyle.Items.AddRange(New Object() {"Compact", "Show CaptionAbove", "Show CaptionBelow", "Show All"})
        Me.cmbStyle.Location = New System.Drawing.Point(96, 144)
        Me.cmbStyle.Name = "cmbStyle"
        Me.cmbStyle.Size = New System.Drawing.Size(153, 21)
        Me.cmbStyle.TabIndex = 4
        '
        'groupBox3
        '
        Me.groupBox3.Controls.Add(Me.lnkBorderColor)
        Me.groupBox3.Controls.Add(Me.lnkCodeColor)
        Me.groupBox3.Controls.Add(Me.lnkForeColor)
        Me.groupBox3.Controls.Add(Me.lnkBackColor)
        Me.groupBox3.Controls.Add(Me.cmbImgQuality)
        Me.groupBox3.Controls.Add(Me.label7)
        Me.groupBox3.Location = New System.Drawing.Point(7, 223)
        Me.groupBox3.Name = "groupBox3"
        Me.groupBox3.Size = New System.Drawing.Size(265, 93)
        Me.groupBox3.TabIndex = 44
        Me.groupBox3.TabStop = False
        Me.groupBox3.Text = "Image Setting"
        '
        'lnkBorderColor
        '
        Me.lnkBorderColor.Location = New System.Drawing.Point(173, 59)
        Me.lnkBorderColor.Name = "lnkBorderColor"
        Me.lnkBorderColor.Size = New System.Drawing.Size(67, 15)
        Me.lnkBorderColor.TabIndex = 46
        Me.lnkBorderColor.TabStop = True
        Me.lnkBorderColor.Text = "BorderColor"
        '
        'lnkCodeColor
        '
        Me.lnkCodeColor.Location = New System.Drawing.Point(115, 59)
        Me.lnkCodeColor.Name = "lnkCodeColor"
        Me.lnkCodeColor.Size = New System.Drawing.Size(64, 15)
        Me.lnkCodeColor.TabIndex = 45
        Me.lnkCodeColor.TabStop = True
        Me.lnkCodeColor.Text = "CodeColor"
        '
        'lnkForeColor
        '
        Me.lnkForeColor.Location = New System.Drawing.Point(64, 59)
        Me.lnkForeColor.Name = "lnkForeColor"
        Me.lnkForeColor.Size = New System.Drawing.Size(60, 15)
        Me.lnkForeColor.TabIndex = 44
        Me.lnkForeColor.TabStop = True
        Me.lnkForeColor.Text = "ForeColor"
        '
        'lnkBackColor
        '
        Me.lnkBackColor.Location = New System.Drawing.Point(7, 59)
        Me.lnkBackColor.Name = "lnkBackColor"
        Me.lnkBackColor.Size = New System.Drawing.Size(57, 15)
        Me.lnkBackColor.TabIndex = 43
        Me.lnkBackColor.TabStop = True
        Me.lnkBackColor.Text = "BackColor"
        '
        'cmbImgQuality
        '
        Me.cmbImgQuality.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbImgQuality.Items.AddRange(New Object() {"Default", "AntiAlias"})
        Me.cmbImgQuality.Location = New System.Drawing.Point(96, 24)
        Me.cmbImgQuality.Name = "cmbImgQuality"
        Me.cmbImgQuality.Size = New System.Drawing.Size(100, 21)
        Me.cmbImgQuality.TabIndex = 42
        '
        'label7
        '
        Me.label7.Location = New System.Drawing.Point(13, 24)
        Me.label7.Name = "label7"
        Me.label7.Size = New System.Drawing.Size(67, 21)
        Me.label7.TabIndex = 41
        Me.label7.Text = "ImageQality"
        '
        'groupBox2
        '
        Me.groupBox2.Controls.Add(Me.BarCodeControl2)
        Me.groupBox2.Controls.Add(Me.LinkLabel1)
        Me.groupBox2.Location = New System.Drawing.Point(280, 7)
        Me.groupBox2.Name = "groupBox2"
        Me.groupBox2.Size = New System.Drawing.Size(256, 268)
        Me.groupBox2.TabIndex = 42
        Me.groupBox2.TabStop = False
        Me.groupBox2.Text = "Bar Code"
        '
        'BarCodeControl2
        '
        Me.BarCodeControl2.AspectRatio = 0.5!
        Me.BarCodeControl2.AutoSize = True
        Me.BarCodeControl2.BarHeight = 10.0!
        Me.BarCodeControl2.BorderColor = System.Drawing.Color.Black
        Me.BarCodeControl2.BorderDashStyle = Aspose.BarCode.BorderDashStyle.Solid
        Me.BarCodeControl2.BorderVisible = False
        Me.BarCodeControl2.BorderWidth = 0.1!
        Me.BarCodeControl2.CaptionAbove = New Aspose.BarCode.Caption("", False, System.Drawing.StringAlignment.Center, 0.0!, System.Drawing.Color.Black, New System.Drawing.Font("Microsoft Sans Serif", 3.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Millimeter))
        Me.BarCodeControl2.CaptionBelow = New Aspose.BarCode.Caption("Aspose.Demo", True, System.Drawing.StringAlignment.Center, 0.0!, System.Drawing.Color.OrangeRed, New System.Drawing.Font("Microsoft Sans Serif", 3.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Millimeter))
        Me.BarCodeControl2.CodabarStartSymbol = Aspose.BarCode.CodabarSymbol.A
        Me.BarCodeControl2.CodabarStopSymbol = Aspose.BarCode.CodabarSymbol.A
        Me.BarCodeControl2.Code128CodeSet = Aspose.BarCode.Code128CodeSet.Auto
        Me.BarCodeControl2.CodeLocation = Aspose.BarCode.CodeLocation.Below
        Me.BarCodeControl2.CodeText = "12345678"
        Me.BarCodeControl2.CodeTextAlignment = System.Drawing.StringAlignment.Center
        Me.BarCodeControl2.CodeTextColor = System.Drawing.Color.Black
        Me.BarCodeControl2.CodeTextFont = New System.Drawing.Font("Microsoft Sans Serif", 3.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Millimeter)
        Me.BarCodeControl2.CodeTextSpace = 0.0!
        Me.BarCodeControl2.Columns = 0
        Me.BarCodeControl2.EnableChecksum = False
        Me.BarCodeControl2.EnableEscape = False
        Me.BarCodeControl2.GraphicsUnit = System.Drawing.GraphicsUnit.Millimeter
        Me.BarCodeControl2.ImageHeight = 29.89792!
        Me.BarCodeControl2.ImageQuality = Aspose.BarCode.ImageQualityMode.Default
        Me.BarCodeControl2.ImageWidth = 47.625!
        Me.BarCodeControl2.Location = New System.Drawing.Point(16, 16)
        Me.BarCodeControl2.Margins = New Aspose.BarCode.MarginsF(1.0!, 1.0!, 1.0!, 1.0!)
        Me.BarCodeControl2.Name = "BarCodeControl2"
        Me.BarCodeControl2.Pdf417CompactionMode = Aspose.BarCode.Pdf417CompactionMode.Auto
        Me.BarCodeControl2.Pdf417ErrorLevel = Aspose.BarCode.Pdf417ErrorLevel.Level0
        Me.BarCodeControl2.Pdf417Truncate = False
        Me.BarCodeControl2.PostnetShortBarHeight = 5.0!
        Me.BarCodeControl2.PrinterName = ""
        Me.BarCodeControl2.Resolution = New Aspose.BarCode.Resolution(96.0!, 96.0!, Aspose.BarCode.ResolutionMode.Customized)
        Me.BarCodeControl2.RotationAngleF = 0.0!
        Me.BarCodeControl2.Rows = 0
        Me.BarCodeControl2.Size = New System.Drawing.Size(180, 113)
        Me.BarCodeControl2.SupplementData = ""
        Me.BarCodeControl2.SupplementSpace = 1.0!
        Me.BarCodeControl2.SymbologyType = Aspose.BarCode.Symbology.Pdf417
        Me.BarCodeControl2.TabIndex = 11
        Me.BarCodeControl2.WideNarrowRatio = 3.0!
        Me.BarCodeControl2.xDimension = 0.3!
        Me.BarCodeControl2.yDimension = 2.0!
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.Location = New System.Drawing.Point(160, 245)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(94, 16)
        Me.LinkLabel1.TabIndex = 10
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "www.Aspose.com"
        '
        'btnReset
        '
        Me.btnReset.Location = New System.Drawing.Point(287, 290)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(53, 23)
        Me.btnReset.TabIndex = 38
        Me.btnReset.Text = "&Reset"
        '
        'saveFileDialog1
        '
        Me.saveFileDialog1.Filter = "Bitmap(*.bmp)| *.bmp|Jpeg(*.jpg)|*.jpg|Gif(*.gif)|*.gif|Png(*.png)|*.png|Tiff(*.t" & _
        "if)|*.tif"
        '
        'btnPrint
        '
        Me.btnPrint.Location = New System.Drawing.Point(353, 290)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(54, 23)
        Me.btnPrint.TabIndex = 40
        Me.btnPrint.Text = "&Print"
        '
        'Form1
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(544, 376)
        Me.Controls.Add(Me.groupBox1)
        Me.Controls.Add(Me.groupBox3)
        Me.Controls.Add(Me.groupBox2)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.labelMsg)
        Me.Controls.Add(Me.btnSave)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.groupBox1.ResumeLayout(False)
        CType(Me.numSpace, System.ComponentModel.ISupportInitialize).EndInit()
        Me.groupBox3.ResumeLayout(False)
        Me.groupBox2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    '/ <summary>
    '/ Set the componets to default status when the form is loaded.
    '/ </summary>
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.ResetAll()
        Me.SetDefaultBarCode()
    End Sub

    '/ <summary>
    '/ Sets the appearance of above caption.
    '/ </summary>
    '/ <param name="caption">The caption reference to BarCode.CaptionAbove</param>
    Private Sub SetCaptionAbove(ByVal caption As Caption)
        Dim font1 As New Font(FontFamily.GenericSerif, 8.0!)
        caption.Visible = True
        caption.Font = font1
        caption.Text = "AboveCaption"
        caption.TextAlign = StringAlignment.Center
    End Sub

    '/ <summary>
    '/ Sets the appearance of below caption.
    '/ </summary>
    '/ <param name="caption">The caption reference to BarCode.CaptionBelow</param>
    Private Sub SetCaptionBelow(ByVal caption As Caption)
        Dim font1 As New Font(FontFamily.GenericSerif, 8.0!)
        caption.Visible = True
        caption.Font = font1
        caption.Text = "BelowCaption"
        caption.TextAlign = StringAlignment.Center
    End Sub

    '/ <summary>
    '/ Initialize or reset the appearance of the barcode.
    '/ </summary>
    Private Sub SetDefaultBarCode()
        Me.BarCodeControl2.CaptionAbove.Visible = False
        Me.BarCodeControl2.CaptionBelow.Visible = False
        Me.BarCodeControl2.BorderVisible = False
        Dim font1 As New Font(FontFamily.GenericSerif, 8.0!)
        Me.BarCodeControl2.Font = font1
        Me.BarCodeControl2.BackColor = Color.White
        Me.BarCodeControl2.ForeColor = Color.Black
        Me.BarCodeControl2.CodeColor = Color.Black
        Me.BarCodeControl2.BorderColor = Color.Black
        Me.BarCodeControl2.SymbologyType = Symbology.Pdf417
        Me.BarCodeControl2.CodeText = "12345678"
        Me.BarCodeControl2.RotationAngle = RotationAngle.ZeroDegree
        Me.BarCodeControl2.CodeLocation = CodeLocation.Below
        Me.BarCodeControl2.ImageQuality = ImageQualityMode.Default
    End Sub

    '/ <summary>
    '/ Reset the components status.
    '/ </summary>
    Private Sub ResetAll()
        Me.cmbSym.SelectedIndex = 0
        Me.cmbCodeLoc.SelectedIndex = 1
        Me.cmbRotation.SelectedIndex = 0
        Me.cmbStyle.SelectedIndex = 0
        Me.cmbImgQuality.SelectedIndex = 0
        Me.txtCode.Text = "12345678"
    End Sub

    '/ <summary>
    '/ When a symbology type was selected,check if the code text is valid code to the specify,
    '/ if the specify include supplemental barcode,allow input the supplement data and space.
    '/ </summary>
    '/ <returns>True if code text is valid,else return false and display error message on the bottom of form.</returns>
    Private Function CheckCodeText() As Boolean
        Dim symbology1 As Symbology
        If (Me.cmbSym.SelectedItem Is Nothing) Then
            symbology1 = Symbology.Code128
            Me.cmbSym.SelectedIndex = 0
        Else
            symbology1 = CType([Enum].Parse(GetType(Symbology), Me.cmbSym.SelectedItem.ToString, True), Symbology)
        End If
        If (symbology1 = Symbology.EAN13) Then
            If (Me.txtCode.Text.Length <> 12) Then
                Me.labelMsg.Visible = True
                Me.labelMsg.Text = "The valid characters set of EAN13 Standard Specification is limited to 0-9, and contains 13 digits (12 data, 1 check sum digit) only."
                Return False
            End If
            Me.txtSupplement.Enabled = True
            Me.numSpace.Enabled = True
        Else
            If (symbology1 = Symbology.EAN8) Then
                If (Me.txtCode.Text.Length <> 7) Then
                    Me.labelMsg.Visible = True
                    Me.labelMsg.Text = "The valid characters set of EAN8 Standard Specification is limited to 0-9, and contains 8 digits (7 for data, 1 check sum digit) only."
                    Return False
                End If
                Me.txtSupplement.Enabled = True
                Me.numSpace.Enabled = True
            Else
                If (symbology1 = Symbology.UPCA) Then
                    If (Me.txtCode.Text.Length <> 10) Then
                        Me.labelMsg.Visible = True
                        Me.labelMsg.Text = "The valid characters set of UPCA Standard Specification is limited to 0-9, and contains 11 digits (10 for data, 1 check sum digits) only."
                        Return False
                    End If
                    Me.txtSupplement.Enabled = True
                    Me.numSpace.Enabled = True
                Else
                    If (symbology1 = Symbology.UPCE) Then
                        If (Me.txtCode.Text.Length <> 10) Then
                            Me.labelMsg.Visible = True
                            Me.labelMsg.Text = "The valid characters set of UPCE Standard Specification is limited to 0-9, and contains 11 digits (10 for data, 1 check sum digits) only."
                            Return False
                        End If
                        Me.txtSupplement.Enabled = False
                        Me.numSpace.Enabled = False
                    Else
                        Me.txtSupplement.Enabled = False
                        Me.numSpace.Enabled = False
                        Me.labelMsg.Visible = False
                    End If
                End If
            End If
        End If
        Return True
    End Function

    '/ <summary>
    '/ Check if the string can be cast to positive float value.
    '/ </summary>
    '/ <param name="data">string contain the value to be casted to float.</param>
    '/ <returns>True if the given string can be cast to float,else false.</returns>
    Private Function PositiveFloatCastable(ByVal data As String) As Boolean
        Dim flag1 As Boolean = False
        Try
            If (Single.Parse(data) > 0.0!) Then
                flag1 = True
            End If
        Catch exception1 As FormatException
        End Try
        Return flag1
    End Function

    '/ <summary>
    '/ Handle cmbSym.SelectedIndexChanged.
    '/ </summary>
    Private Sub cmbSym_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbSym.SelectedIndexChanged
        Dim box1 As ComboBox = CType(sender, ComboBox)
        If Me.CheckCodeText Then
            Me.BarCodeControl2.SymbologyType = CType([Enum].Parse(GetType(Symbology), box1.SelectedItem.ToString, True), Symbology)
        End If
    End Sub

    '/ <summary>
    '/ Handle txtSupplement.TextChanged.
    '/ </summary>
    Private Sub txtSupplement_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSupplement.TextChanged
        Dim text1 As String = CType(sender, TextBox).Text.Trim
        If (((text1.Length <> 2) AndAlso (text1.Length <> 5)) OrElse Not Me.PositiveFloatCastable(text1)) Then
            Me.labelMsg.Visible = True
            Me.labelMsg.Text = "The supplement data should be 2 or 5 digits."
        Else
            Me.labelMsg.Visible = False
            Me.BarCodeControl2.SupplementData = text1
            Me.BarCodeControl2.SupplementSpace = CType(Me.numSpace.Value, Single)
        End If
    End Sub

    '/ <summary>
    '/ Handle numSpace.ValueChanged.
    '/ </summary>
    Private Sub numSpace_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles numSpace.ValueChanged
        Me.BarCodeControl2.SupplementSpace = CType(Me.numSpace.Value, Single)
    End Sub

    '/ <summary>
    '/ Handle cmbCodeLoc.SelectedIndexChanged.
    '/ </summary>
    Private Sub cmbCodeLoc_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbCodeLoc.SelectedIndexChanged
        Dim box1 As ComboBox = CType(sender, ComboBox)
        Select Case box1.SelectedIndex
            Case 0
                Me.BarCodeControl2.CodeLocation = CodeLocation.Above
                Return
            Case 1
                Me.BarCodeControl2.CodeLocation = CodeLocation.Below
                Return
            Case 2
                Me.BarCodeControl2.CodeLocation = CodeLocation.None
                Return
        End Select
        Me.BarCodeControl2.CodeLocation = CodeLocation.Above
    End Sub

    '/ <summary>
    '/ Handle cmbStyle.SelectedIndexChanged.
    '/ </summary>
    Private Sub cmbStyle_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbStyle.SelectedIndexChanged
        Dim box1 As ComboBox = CType(sender, ComboBox)
        Select Case box1.SelectedIndex
            Case 0
                Me.SetCaptionAbove(Me.BarCodeControl2.CaptionAbove)
                Me.SetCaptionBelow(Me.BarCodeControl2.CaptionBelow)
                Me.BarCodeControl2.CaptionAbove.Visible = False
                Me.BarCodeControl2.CaptionBelow.Visible = False
                Exit Select
            Case 1
                Me.SetCaptionAbove(Me.BarCodeControl2.CaptionAbove)
                Me.SetCaptionBelow(Me.BarCodeControl2.CaptionBelow)
                Me.BarCodeControl2.CaptionAbove.Visible = True
                Me.BarCodeControl2.CaptionBelow.Visible = False
                Exit Select
            Case 2
                Me.SetCaptionAbove(Me.BarCodeControl2.CaptionAbove)
                Me.SetCaptionBelow(Me.BarCodeControl2.CaptionBelow)
                Me.BarCodeControl2.CaptionAbove.Visible = False
                Me.BarCodeControl2.CaptionBelow.Visible = True
                Exit Select
            Case 3
                Me.SetCaptionAbove(Me.BarCodeControl2.CaptionAbove)
                Me.SetCaptionBelow(Me.BarCodeControl2.CaptionBelow)
                Me.BarCodeControl2.CaptionAbove.Visible = True
                Me.BarCodeControl2.CaptionBelow.Visible = True
                Exit Select
        End Select
        Me.Refresh()
    End Sub

    '/ <summary>
    '/ Handle cmbRotation.SelectedIndexChanged.
    '/ </summary>
    Private Sub cmbRotation_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbRotation.SelectedIndexChanged
        Dim box1 As ComboBox = CType(sender, ComboBox)
        Select Case box1.SelectedIndex
            Case 0
                Me.BarCodeControl2.RotationAngle = RotationAngle.ZeroDegree
                Return
            Case 1
                Me.BarCodeControl2.RotationAngle = RotationAngle.NinetyDegree
                Return
            Case 2
                Me.BarCodeControl2.RotationAngle = RotationAngle.OneHundredEightyDegree
                Return
            Case 3
                Me.BarCodeControl2.RotationAngle = RotationAngle.TwoHundredSeventyDegree
                Return
        End Select
        Me.BarCodeControl2.RotationAngle = RotationAngle.ZeroDegree
    End Sub

    '/ <summary>
    '/ Handle cmbImgQuality.SelectedIndexChanged to set the barcode image quality.
    '/ </summary>
    Private Sub cmbImgQuality_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbImgQuality.SelectedIndexChanged
        Dim box1 As ComboBox = CType(sender, ComboBox)
        Select Case box1.SelectedIndex
            Case 0
                Me.BarCodeControl2.ImageQuality = ImageQualityMode.Default
                Return
            Case 1
                Me.BarCodeControl2.ImageQuality = ImageQualityMode.AntiAlias
                Return
        End Select
        Me.BarCodeControl2.ImageQuality = ImageQualityMode.Default
    End Sub

    '/ <summary>
    '/ Handle lnkBackColor.LinkClicked.
    '/ Set the barcode's backcolor.
    '/ </summary>
    Private Sub lnkBackColor_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkBackColor.LinkClicked
        Dim result1 As DialogResult = Me.colorDialog1.ShowDialog
        If (result1 = DialogResult.OK) Then
            Me.BarCodeControl2.BackColor = Me.colorDialog1.Color
        End If
    End Sub

    '/ <summary>
    '/ Handle lnkForeColor.LinkClicked.
    '/ Set the barcode's forecolor.
    '/ </summary>
    Private Sub lnkForeColor_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkForeColor.LinkClicked
        Dim result1 As DialogResult = Me.colorDialog1.ShowDialog
        If (result1 = DialogResult.OK) Then
            Me.BarCodeControl2.ForeColor = Me.colorDialog1.Color
        End If
    End Sub

    '/ <summary>
    '/ Handle lnkCodeColor.LinkClicked.
    '/ Set the barcode's codecolor.
    '/ </summary>
    Private Sub lnkCodeColor_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkCodeColor.LinkClicked
        Dim result1 As DialogResult = Me.colorDialog1.ShowDialog
        If (result1 = DialogResult.OK) Then
            Me.BarCodeControl2.CodeColor = Me.colorDialog1.Color
        End If
    End Sub

    '/ <summary>
    '/ Handle lnkBorderColor.LinkClicked.
    '/ Set the barcode's bordercolor.
    '/ </summary>
    Private Sub lnkBorderColor_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkBorderColor.LinkClicked
        Dim result1 As DialogResult = Me.colorDialog1.ShowDialog
        If (result1 = DialogResult.OK) Then
            Me.BarCodeControl2.BorderVisible = True
            Me.BarCodeControl2.BorderColor = Me.colorDialog1.Color
        End If
    End Sub

    '/ <summary>
    '/ Handle btnReset.Click.
    '/ Reset the components status to default.
    '/ </summary>
    Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click
        Me.ResetAll()
        Me.SetDefaultBarCode()
    End Sub

    '/ <summary>
    '/ Handle btnPrint.Click.
    '/ </summary>
    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Dim document1 As New PrintDocument
        AddHandler document1.PrintPage, New PrintPageEventHandler(AddressOf Me.printDoc_PrintPage)
        Try
            document1.Print()
        Catch exception1 As InvalidPrinterException
            MessageBox.Show("Invalid printer or printer not found!", "Printer Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    '/ <summary>
    '/ Print the barcode image.
    '/ </summary>
    Private Sub printDoc_PrintPage(ByVal sender As Object, ByVal e As PrintPageEventArgs)
        e.Graphics.DrawImage(Me.BarCodeControl2.BitmapImage, 0, 0)
    End Sub

    '/ <summary>
    '/ Handle btnSave.Click.Save the barcode with the specified filename.
    '/ </summary>
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result1 As DialogResult = Me.saveFileDialog1.ShowDialog(Me)
        If (result1 = DialogResult.OK) Then
            Try
                Dim info1 As New FileInfo(Me.saveFileDialog1.FileName)
                If info1.Exists Then
                    info1.Delete()
                End If
                Select Case Me.saveFileDialog1.FilterIndex
                    Case 1
                        Me.BarCodeControl2.Save(Me.saveFileDialog1.FileName, ImageFormat.Bmp)
                        Return
                    Case 2
                        Me.BarCodeControl2.Save(Me.saveFileDialog1.FileName, ImageFormat.Jpeg)
                        Return
                    Case 3
                        Me.BarCodeControl2.Save(Me.saveFileDialog1.FileName, ImageFormat.Gif)
                        Return
                    Case 4
                        Me.BarCodeControl2.Save(Me.saveFileDialog1.FileName, ImageFormat.Png)
                        Return
                    Case 5
                        Me.BarCodeControl2.Save(Me.saveFileDialog1.FileName, ImageFormat.Tiff)
                        Return
                End Select
                Me.BarCodeControl2.Save(Me.saveFileDialog1.FileName, ImageFormat.Bmp)
            Catch exception1 As Exception
                MessageBox.Show(("IO Error: " & exception1.Message))
            End Try
        End If
    End Sub
    '/<summary>
    '/  Handle txtCode.TextChanged.
    '/</summary>
    Private Sub txtCode_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCode.TextChanged

        If Me.CheckCodeText() Then
            Me.labelMsg.Visible = False
            Me.BarCodeControl2.SymbologyType = CType([Enum].Parse(GetType(Symbology), Me.cmbSym.SelectedItem.ToString, True), Symbology)
            Try
                Me.BarCodeControl2.CodeText = CType(sender, TextBox).Text.Trim
            Catch exception1 As Exception
                MessageBox.Show(exception1.Message)
            End Try
        End If

    End Sub
End Class
