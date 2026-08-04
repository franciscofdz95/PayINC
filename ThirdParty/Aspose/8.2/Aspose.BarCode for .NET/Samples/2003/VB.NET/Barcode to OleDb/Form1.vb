Imports System.IO
Imports System.Drawing.Imaging
Imports System.Data.OleDb
Public Class Form1
    Inherits System.Windows.Forms.Form

#Region " Windows 窗体设计器生成的代码 "

    Public Sub New()
        MyBase.New()

        '该调用是 Windows 窗体设计器所必需的。
        InitializeComponent()

        '在 InitializeComponent() 调用之后添加任何初始化

    End Sub

    '窗体重写 dispose 以清理组件列表。
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Windows 窗体设计器所必需的
    Private components As System.ComponentModel.IContainer

    '注意: 以下过程是 Windows 窗体设计器所必需的
    '可以使用 Windows 窗体设计器修改此过程。
    '不要使用代码编辑器修改它。
    Friend WithEvents groupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents label2 As System.Windows.Forms.Label
    Friend WithEvents pictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents lblCode As System.Windows.Forms.Label
    Friend WithEvents groupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnSet As System.Windows.Forms.Button
    Friend WithEvents label1 As System.Windows.Forms.Label
    Friend WithEvents txtCode As System.Windows.Forms.TextBox
    Friend WithEvents dataGrid1 As System.Windows.Forms.DataGrid
    Friend WithEvents BarCodeControl1 As Aspose.BarCode.Windows.Forms.BarCodeControl
    Friend WithEvents oleDbConnection1 As System.Data.OleDb.OleDbConnection
    Friend WithEvents oleDbDataAdapter1 As System.Data.OleDb.OleDbDataAdapter
    Friend WithEvents oleDbDeleteCommand1 As System.Data.OleDb.OleDbCommand
    Friend WithEvents oleDbInsertCommand1 As System.Data.OleDb.OleDbCommand
    Friend WithEvents oleDbSelectCommand1 As System.Data.OleDb.OleDbCommand
    Friend WithEvents oleDbUpdateCommand1 As System.Data.OleDb.OleDbCommand
    Friend WithEvents ds As New DataSet
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.groupBox2 = New System.Windows.Forms.GroupBox
        Me.label2 = New System.Windows.Forms.Label
        Me.pictureBox1 = New System.Windows.Forms.PictureBox
        Me.lblCode = New System.Windows.Forms.Label
        Me.groupBox1 = New System.Windows.Forms.GroupBox
        Me.BarCodeControl1 = New Aspose.BarCode.Windows.Forms.BarCodeControl
        Me.btnSave = New System.Windows.Forms.Button
        Me.btnSet = New System.Windows.Forms.Button
        Me.label1 = New System.Windows.Forms.Label
        Me.txtCode = New System.Windows.Forms.TextBox
        Me.dataGrid1 = New System.Windows.Forms.DataGrid
        Me.oleDbConnection1 = New System.Data.OleDb.OleDbConnection
        Me.oleDbDataAdapter1 = New System.Data.OleDb.OleDbDataAdapter
        Me.oleDbDeleteCommand1 = New System.Data.OleDb.OleDbCommand
        Me.oleDbInsertCommand1 = New System.Data.OleDb.OleDbCommand
        Me.oleDbSelectCommand1 = New System.Data.OleDb.OleDbCommand
        Me.oleDbUpdateCommand1 = New System.Data.OleDb.OleDbCommand
        Me.groupBox2.SuspendLayout()
        Me.groupBox1.SuspendLayout()
        CType(Me.dataGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'groupBox2
        '
        Me.groupBox2.Controls.Add(Me.label2)
        Me.groupBox2.Controls.Add(Me.pictureBox1)
        Me.groupBox2.Controls.Add(Me.lblCode)
        Me.groupBox2.Location = New System.Drawing.Point(213, 7)
        Me.groupBox2.Name = "groupBox2"
        Me.groupBox2.Size = New System.Drawing.Size(234, 265)
        Me.groupBox2.TabIndex = 21
        Me.groupBox2.TabStop = False
        Me.groupBox2.Text = "Retrieves from Database"
        '
        'label2
        '
        Me.label2.Location = New System.Drawing.Point(20, 22)
        Me.label2.Name = "label2"
        Me.label2.Size = New System.Drawing.Size(60, 23)
        Me.label2.TabIndex = 20
        Me.label2.Text = "CodeText"
        '
        'pictureBox1
        '
        Me.pictureBox1.Location = New System.Drawing.Point(32, 80)
        Me.pictureBox1.Name = "pictureBox1"
        Me.pictureBox1.Size = New System.Drawing.Size(173, 144)
        Me.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pictureBox1.TabIndex = 19
        Me.pictureBox1.TabStop = False
        '
        'lblCode
        '
        Me.lblCode.Location = New System.Drawing.Point(88, 22)
        Me.lblCode.Name = "lblCode"
        Me.lblCode.Size = New System.Drawing.Size(133, 23)
        Me.lblCode.TabIndex = 18
        '
        'groupBox1
        '
        Me.groupBox1.Controls.Add(Me.BarCodeControl1)
        Me.groupBox1.Controls.Add(Me.btnSave)
        Me.groupBox1.Controls.Add(Me.btnSet)
        Me.groupBox1.Controls.Add(Me.label1)
        Me.groupBox1.Controls.Add(Me.txtCode)
        Me.groupBox1.Location = New System.Drawing.Point(7, 15)
        Me.groupBox1.Name = "groupBox1"
        Me.groupBox1.Size = New System.Drawing.Size(193, 257)
        Me.groupBox1.TabIndex = 20
        Me.groupBox1.TabStop = False
        Me.groupBox1.Text = "Setting"
        '
        'BarCodeControl1
        '
        Me.BarCodeControl1.AspectRatio = 0.0!
        Me.BarCodeControl1.AutoSize = True
        Me.BarCodeControl1.BarHeight = 10.0!
        Me.BarCodeControl1.BorderColor = System.Drawing.Color.Black
        Me.BarCodeControl1.BorderDashStyle = Aspose.BarCode.BorderDashStyle.Solid
        Me.BarCodeControl1.BorderMargins = New Aspose.BarCode.MarginsF(1.0!, 1.0!, 1.0!, 1.0!)
        Me.BarCodeControl1.BorderVisible = True
        Me.BarCodeControl1.BorderWidth = 0.1!
        Me.BarCodeControl1.CaptionAbove = New Aspose.BarCode.Caption("Aspose.Demo", True, System.Drawing.StringAlignment.Near, 0.0!, System.Drawing.Color.Black, New System.Drawing.Font("Verdana", 14.0!))
        Me.BarCodeControl1.CaptionBelow = New Aspose.BarCode.Caption("", False, System.Drawing.StringAlignment.Center, 0.0!, System.Drawing.Color.Black, New System.Drawing.Font("Microsoft Sans Serif", 3.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Millimeter))
        Me.BarCodeControl1.CheckSumVisible = False
        Me.BarCodeControl1.CodabarStartSymbol = Aspose.BarCode.CodabarSymbol.A
        Me.BarCodeControl1.CodabarStopSymbol = Aspose.BarCode.CodabarSymbol.A
        Me.BarCodeControl1.Code128CodeSet = Aspose.BarCode.Code128CodeSet.Auto
        Me.BarCodeControl1.CodeAlignment = System.Drawing.StringAlignment.Center
        Me.BarCodeControl1.CodeColor = System.Drawing.Color.Black
        Me.BarCodeControl1.CodeLocation = Aspose.BarCode.CodeLocation.Below
        Me.BarCodeControl1.CodeText = "12345678"
        Me.BarCodeControl1.CodeTextAlignment = System.Drawing.StringAlignment.Center
        Me.BarCodeControl1.CodeTextColor = System.Drawing.Color.Black
        Me.BarCodeControl1.CodeTextFont = New System.Drawing.Font("Arial", 8.0!)
        Me.BarCodeControl1.CodeTextSpace = 0.0!
        Me.BarCodeControl1.Columns = 0
        Me.BarCodeControl1.EnableChecksum = False
        Me.BarCodeControl1.EnableEscape = False
        Me.BarCodeControl1.GraphicsUnit = System.Drawing.GraphicsUnit.Millimeter
        Me.BarCodeControl1.ImageHeight = 28.04583!
        Me.BarCodeControl1.ImageMargins = New Aspose.BarCode.MarginsF(1.0!, 1.0!, 1.0!, 1.0!)
        Me.BarCodeControl1.ImageQuality = Aspose.BarCode.ImageQualityMode.Default
        Me.BarCodeControl1.ImageUnit = System.Drawing.GraphicsUnit.Millimeter
        Me.BarCodeControl1.ImageWidth = 23.01875!
        Me.BarCodeControl1.Location = New System.Drawing.Point(8, 16)
        Me.BarCodeControl1.Margins = New Aspose.BarCode.MarginsF(1.0!, 1.0!, 1.0!, 1.0!)
        Me.BarCodeControl1.Name = "BarCodeControl1"
        Me.BarCodeControl1.Pdf417CompactionMode = Aspose.BarCode.Pdf417CompactionMode.Auto
        Me.BarCodeControl1.Pdf417ErrorLevel = Aspose.BarCode.Pdf417ErrorLevel.Level0
        Me.BarCodeControl1.Pdf417Truncate = False
        Me.BarCodeControl1.PrinterName = ""
        Me.BarCodeControl1.Resolution = New Aspose.BarCode.Resolution(96.0!, 96.0!, Aspose.BarCode.ResolutionMode.Customized)
        Me.BarCodeControl1.ResolutionPrinter = ""
        Me.BarCodeControl1.RotationAngle = Aspose.BarCode.RotationAngle.ZeroDegree
        Me.BarCodeControl1.RotationAngleF = 0.0!
        Me.BarCodeControl1.Rows = 0
        Me.BarCodeControl1.ShowBorder = True
        Me.BarCodeControl1.Size = New System.Drawing.Size(87, 106)
        Me.BarCodeControl1.StartSymbolOfCodabar = Aspose.BarCode.CodabarSymbol.A
        Me.BarCodeControl1.StopSymbolOfCodabar = Aspose.BarCode.CodabarSymbol.A
        Me.BarCodeControl1.SupplementData = ""
        Me.BarCodeControl1.SupplementSpace = 1.0!
        Me.BarCodeControl1.SymbologyType = Aspose.BarCode.Symbology.Code128
        Me.BarCodeControl1.TabIndex = 18
        Me.BarCodeControl1.UPCNumberSystem = 0
        Me.BarCodeControl1.WideNarrowRatio = 3.0!
        Me.BarCodeControl1.Width2NarrowRatio = 3.0!
        Me.BarCodeControl1.xDimension = 0.3!
        Me.BarCodeControl1.yDimension = 2.0!
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(88, 216)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(63, 21)
        Me.btnSave.TabIndex = 17
        Me.btnSave.Text = "Save"
        '
        'btnSet
        '
        Me.btnSet.Location = New System.Drawing.Point(8, 216)
        Me.btnSet.Name = "btnSet"
        Me.btnSet.Size = New System.Drawing.Size(63, 21)
        Me.btnSet.TabIndex = 16
        Me.btnSet.Text = "Set"
        '
        'label1
        '
        Me.label1.Location = New System.Drawing.Point(8, 176)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(54, 21)
        Me.label1.TabIndex = 15
        Me.label1.Text = "CodeText:"
        '
        'txtCode
        '
        Me.txtCode.Location = New System.Drawing.Point(72, 176)
        Me.txtCode.Name = "txtCode"
        Me.txtCode.Size = New System.Drawing.Size(84, 20)
        Me.txtCode.TabIndex = 14
        Me.txtCode.Text = "12345678"
        '
        'dataGrid1
        '
        Me.dataGrid1.DataMember = ""
        Me.dataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.dataGrid1.Location = New System.Drawing.Point(7, 288)
        Me.dataGrid1.Name = "dataGrid1"
        Me.dataGrid1.ReadOnly = True
        Me.dataGrid1.Size = New System.Drawing.Size(453, 193)
        Me.dataGrid1.TabIndex = 19
        '
        'oleDbConnection1
        '
        Me.oleDbConnection1.ConnectionString = "Jet OLEDB:Global Partial Bulk Ops=2;Jet OLEDB:Registry Path=;Jet OLEDB:Database L" & _
        "ocking Mode=1;Jet OLEDB:Database Password=;Data Source="".\..\barcodeImages.mdb"";" & _
        "Password=;Jet OLEDB:Engine Type=5;Jet OLEDB:Global Bulk Transactions=1;Provider=" & _
        """Microsoft.Jet.OLEDB.4.0"";Jet OLEDB:System database=;Jet OLEDB:SFP=False;Extende" & _
        "d Properties=;Mode=Share Deny None;Jet OLEDB:New Database Password=;Jet OLEDB:Cr" & _
        "eate System Database=False;Jet OLEDB:Don't Copy Locale on Compact=False;Jet OLED" & _
        "B:Compact Without Replica Repair=False;User ID=Admin;Jet OLEDB:Encrypt Database=" & _
        "False"
        '
        'oleDbDataAdapter1
        '
        Me.oleDbDataAdapter1.DeleteCommand = Me.oleDbDeleteCommand1
        Me.oleDbDataAdapter1.InsertCommand = Me.oleDbInsertCommand1
        Me.oleDbDataAdapter1.SelectCommand = Me.oleDbSelectCommand1
        Me.oleDbDataAdapter1.TableMappings.AddRange(New System.Data.Common.DataTableMapping() {New System.Data.Common.DataTableMapping("Table", "barcodes", New System.Data.Common.DataColumnMapping() {New System.Data.Common.DataColumnMapping("id", "id"), New System.Data.Common.DataColumnMapping("picture", "picture"), New System.Data.Common.DataColumnMapping("codetext", "codetext")})})
        Me.oleDbDataAdapter1.UpdateCommand = Me.oleDbUpdateCommand1
        '
        'oleDbDeleteCommand1
        '
        Me.oleDbDeleteCommand1.CommandText = "DELETE FROM barcodes WHERE (id = ?) AND (codetext = ?)"
        Me.oleDbDeleteCommand1.Connection = Me.oleDbConnection1
        Me.oleDbDeleteCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_id", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(10, Byte), CType(0, Byte), "id", System.Data.DataRowVersion.Original, Nothing))
        Me.oleDbDeleteCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_codetext", System.Data.OleDb.OleDbType.VarWChar, 20, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "codetext", System.Data.DataRowVersion.Original, Nothing))
        '
        'oleDbInsertCommand1
        '
        Me.oleDbInsertCommand1.CommandText = "INSERT INTO barcodes(picture, codetext) VALUES (?, ?)"
        Me.oleDbInsertCommand1.Connection = Me.oleDbConnection1
        Me.oleDbInsertCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("picture", System.Data.OleDb.OleDbType.VarBinary, 0, "picture"))
        Me.oleDbInsertCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("codetext", System.Data.OleDb.OleDbType.VarWChar, 20, "codetext"))
        '
        'oleDbSelectCommand1
        '
        Me.oleDbSelectCommand1.CommandText = "SELECT id, codetext,picture FROM barcodes"
        Me.oleDbSelectCommand1.Connection = Me.oleDbConnection1
        '
        'oleDbUpdateCommand1
        '
        Me.oleDbUpdateCommand1.CommandText = "UPDATE barcodes SET id = ?, picture = ?, codetext = ? WHERE (id = ?) AND (codetex" & _
        "t = ?)"
        Me.oleDbUpdateCommand1.Connection = Me.oleDbConnection1
        Me.oleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("id", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(10, Byte), CType(0, Byte), "id", System.Data.DataRowVersion.Current, Nothing))
        Me.oleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("picture", System.Data.OleDb.OleDbType.VarBinary, 0, "picture"))
        Me.oleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("codetext", System.Data.OleDb.OleDbType.VarWChar, 20, "codetext"))
        Me.oleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_id", System.Data.OleDb.OleDbType.Decimal, 0, System.Data.ParameterDirection.Input, False, CType(10, Byte), CType(0, Byte), "id", System.Data.DataRowVersion.Original, Nothing))
        Me.oleDbUpdateCommand1.Parameters.Add(New System.Data.OleDb.OleDbParameter("Original_codetext", System.Data.OleDb.OleDbType.VarWChar, 20, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "codetext", System.Data.DataRowVersion.Original, Nothing))
        '
        'Form1
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(466, 494)
        Me.Controls.Add(Me.dataGrid1)
        Me.Controls.Add(Me.groupBox2)
        Me.Controls.Add(Me.groupBox1)
        Me.Name = "Form1"
        Me.Text = "BarCode To OleDb"
        Me.groupBox2.ResumeLayout(False)
        Me.groupBox1.ResumeLayout(False)
        CType(Me.dataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.oleDbDataAdapter1.Fill(Me.ds)
        Me.dataGrid1.DataSource = Me.ds.Tables.Item("barcodes")
    End Sub

    Private Sub btnSet_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSet.Click
        Me.BarCodeControl1.CodeText = Me.txtCode.Text
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim stream1 As New MemoryStream
        Me.BarCodeControl1.BitmapImage.Save(stream1, ImageFormat.Bmp)
        Me.oleDbDataAdapter1.InsertCommand.Parameters.Item("codetext").Value = Me.BarCodeControl1.CodeText
        Me.oleDbDataAdapter1.InsertCommand.Parameters.Item("picture").OleDbType = OleDbType.VarBinary
        Me.oleDbDataAdapter1.InsertCommand.Parameters.Item("picture").Size = stream1.GetBuffer.Length
        Me.oleDbDataAdapter1.InsertCommand.Parameters.Item("picture").Value = stream1.GetBuffer
        If (Me.oleDbConnection1.State = ConnectionState.Closed) Then
            Me.oleDbConnection1.Open()
        End If
        Me.oleDbDataAdapter1.InsertCommand.ExecuteNonQuery()
        Me.ds.Dispose()
        Me.ds = New DataSet
        Me.oleDbDataAdapter1.Fill(Me.ds)
        Me.dataGrid1.DataSource = Me.ds.Tables.Item("barcodes")
    End Sub

    Private Sub dataGrid1_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dataGrid1.CurrentCellChanged
        Dim table1 As DataTable = Me.dataGrid1.DataSource
        Me.lblCode.Text = table1.Rows.Item(Me.dataGrid1.CurrentCell.RowNumber).Item(1)
        Dim command1 As New OleDbCommand(("select picture from barcodes where id=" & table1.Rows.Item(Me.dataGrid1.CurrentCell.RowNumber).Item(0)), Me.oleDbConnection1)
        If (Me.oleDbConnection1.State = ConnectionState.Closed) Then
            Me.oleDbConnection1.Open()
        End If
        Dim reader1 As OleDbDataReader = command1.ExecuteReader
        reader1.Read()
        Dim stream1 As New MemoryStream(CType(reader1.Item(0), Byte()))
        Dim image1 As Image = Image.FromStream(stream1, True)
        Me.pictureBox1.Image = image1
        reader1.Close()

    End Sub
End Class
