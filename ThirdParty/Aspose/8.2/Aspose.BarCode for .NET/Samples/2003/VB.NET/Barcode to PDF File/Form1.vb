Public Class Form1
    Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub

    'Form overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents SaveFileDialog1 As System.Windows.Forms.SaveFileDialog
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents BarCodeControl1 As Aspose.BarCode.Windows.Forms.BarCodeControl
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.Button1 = New System.Windows.Forms.Button
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog
        Me.Label1 = New System.Windows.Forms.Label
        Me.TextBox1 = New System.Windows.Forms.TextBox
        Me.BarCodeControl1 = New Aspose.BarCode.Windows.Forms.BarCodeControl
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Button1.Location = New System.Drawing.Point(168, 8)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(106, 24)
        Me.Button1.TabIndex = 3
        Me.Button1.Text = "Insert to PDF"
        '
        'SaveFileDialog1
        '
        Me.SaveFileDialog1.FileName = "BarCode.pdf"
        Me.SaveFileDialog1.Filter = "PDF File|*.pdf"
        '
        'Label1
        '
        Me.Label1.Location = New System.Drawing.Point(0, 8)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(54, 21)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "CodeText:"
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(64, 8)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(96, 20)
        Me.TextBox1.TabIndex = 2
        Me.TextBox1.Text = "12345678"
        '
        'BarCodeControl1
        '
        Me.BarCodeControl1.AspectRatio = 0.0!
        Me.BarCodeControl1.AutoSize = True
        Me.BarCodeControl1.BarHeight = 10.0!
        Me.BarCodeControl1.BorderColor = System.Drawing.Color.Black
        Me.BarCodeControl1.BorderDashStyle = Aspose.BarCode.BorderDashStyle.Solid
        Me.BarCodeControl1.BorderVisible = True
        Me.BarCodeControl1.BorderWidth = 0.1!
        Me.BarCodeControl1.CaptionAbove = New Aspose.BarCode.Caption("", False, System.Drawing.StringAlignment.Center, 0.0!, System.Drawing.Color.Black, New System.Drawing.Font("Microsoft Sans Serif", 3.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Millimeter))
        Me.BarCodeControl1.CaptionBelow = New Aspose.BarCode.Caption("", False, System.Drawing.StringAlignment.Center, 0.0!, System.Drawing.Color.Black, New System.Drawing.Font("Microsoft Sans Serif", 3.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Millimeter))
        Me.BarCodeControl1.CodabarStartSymbol = Aspose.BarCode.CodabarSymbol.A
        Me.BarCodeControl1.CodabarStopSymbol = Aspose.BarCode.CodabarSymbol.A
        Me.BarCodeControl1.Code128CodeSet = Aspose.BarCode.Code128CodeSet.Auto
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
        Me.BarCodeControl1.ImageHeight = 27.51667!
        Me.BarCodeControl1.ImageQuality = Aspose.BarCode.ImageQualityMode.Default
        Me.BarCodeControl1.ImageWidth = 23.01875!
        Me.BarCodeControl1.Location = New System.Drawing.Point(8, 40)
        Me.BarCodeControl1.Margins = New Aspose.BarCode.MarginsF(1.0!, 1.0!, 1.0!, 1.0!)
        Me.BarCodeControl1.Name = "BarCodeControl1"
        Me.BarCodeControl1.Pdf417CompactionMode = Aspose.BarCode.Pdf417CompactionMode.Auto
        Me.BarCodeControl1.Pdf417ErrorLevel = Aspose.BarCode.Pdf417ErrorLevel.Level0
        Me.BarCodeControl1.Pdf417Truncate = False
        Me.BarCodeControl1.PostnetShortBarHeight = 5.0!
        Me.BarCodeControl1.PrinterName = ""
        Me.BarCodeControl1.Resolution = New Aspose.BarCode.Resolution(96.0!, 96.0!, Aspose.BarCode.ResolutionMode.Customized)
        Me.BarCodeControl1.RotationAngleF = 0.0!
        Me.BarCodeControl1.Rows = 0
        Me.BarCodeControl1.Size = New System.Drawing.Size(87, 104)
        Me.BarCodeControl1.SupplementData = ""
        Me.BarCodeControl1.SupplementSpace = 1.0!
        Me.BarCodeControl1.SymbologyType = Aspose.BarCode.Symbology.Code128
        Me.BarCodeControl1.TabIndex = 1
        Me.BarCodeControl1.WideNarrowRatio = 3.0!
        Me.BarCodeControl1.xDimension = 0.3!
        Me.BarCodeControl1.yDimension = 2.0!
        '
        'Form1
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(280, 246)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.BarCodeControl1)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "BarCodeToPDFFile"
        Me.ResumeLayout(False)

    End Sub

#End Region


    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged
        Me.BarCodeControl1.CodeText = Me.TextBox1.Text
    End Sub

    
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim result1 As DialogResult = Me.SaveFileDialog1.ShowDialog(Me)
        If (result1 = DialogResult.OK) Then
            Try
                '// Set the resolution for the barcode image
                Me.BarCodeControl1.Resolution.DpiX = 96.0F
                Me.BarCodeControl1.Resolution.DpiY = 96.0F
                '//Save the barcode image to memorystream
                Dim mstream As System.IO.MemoryStream = New System.IO.MemoryStream
                Me.BarCodeControl1.BarCodeImage.Save(mstream, System.Drawing.Imaging.ImageFormat.Bmp)
                '//Create Pdf 
                Dim pdfFile As New Aspose.Pdf.Pdf
                Dim section As Aspose.Pdf.Section = pdfFile.Sections.Add()
                '//Insert BarCode Image into pdf 
                Dim image1 As New Aspose.Pdf.Image
                image1.ImageInfo.ImageFileType = Aspose.Pdf.ImageFileType.MemoryBmp
                image1.ImageInfo.OpenType = Aspose.Pdf.ImageOpenType.Memory
                image1.ImageScale = 0.5

                Dim reader As System.IO.BinaryReader = New System.IO.BinaryReader(mstream)
                mstream.Position = 0
                image1.ImageInfo.MemoryData = reader.ReadBytes(mstream.Length)
                section.Paragraphs.Add(image1)

                '//Save the pdf file
                pdfFile.Save(Me.SaveFileDialog1.FileName)
                MessageBox.Show("Insert to PDF file finished !")
            Catch exception1 As Exception
                MessageBox.Show(("IO Error: " & exception1.Message))
            End Try
        End If

    End Sub
End Class
