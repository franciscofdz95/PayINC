Imports System.Drawing
Imports System.Drawing.Imaging
Imports Aspose.BarCode
Imports System.Threading
Module BarCodeConsole

    Sub Main()
        SelectMode()
    End Sub
    ''''
    'Main Menu
    '''
    Private Sub SelectMode()
        Dim mode As String
        Console.WriteLine()
        Console.WriteLine("Welcome to Aspose.BarCode Demo!")
        mode = GetChoice(prompt(0), desiredMode)
        Select Case mode
            Case "3"    'Exit application
                Console.WriteLine("Thank you for using Aspose.BarCode!")
                Thread.Sleep(1000)
                Console.WriteLine("Byebye!")
            Case "2"    'Advanced mode
                DoAdvMode()
            Case Else   'Quick mode
                DoQuickMode()
        End Select
    End Sub
    ''''
    'Process QuickMode
    ''''
    Private Sub DoQuickMode()
        SaveBarCodeImage(defaultSymbology, defaultCodeText, defaultFormat, defaultPath)
        SelectMode()
    End Sub
    ''''
    'Process Advanced Mode
    ''''
    Private Sub DoAdvMode()
        Dim promptSym, promptFormat As String
        Dim sym, codeText, fpath, imgFormat As String
        Dim desiredSym As String() = New String(symbologies.Length - 1) {}
        Dim desiredFormat As String() = New String(formats.Length - 1) {}

        Console.WriteLine("Advanced Setting:")
        'Reading Symbology
        promptSym = "   Select Symbology:" & ChrW(10) & "       "
        Dim i As Integer
        For i = 0 To symbologies.Length - 1
            promptSym = promptSym & i & "." & symbologies(i).ToString() & ChrW(10) & "       "
            desiredSym(i) = i.ToString()
        Next i

        sym = GetChoice(promptSym & "Input your chioce here:", desiredSym)
        'Enter CodeText
        codeText = GetChoice(prompt(1))
        If (codeText = "") Then
            codeText = defaultCodeText
        End If
        'Export Path
        fpath = GetChoice("Please enter the path to save the barcode image, default is " + defaultPath + ChrW(10) + "Please just press ENTER if you don't want to change it." & ChrW(10) & "    Enter new path here:")
        If (fpath = "") Then
            fpath = defaultPath
            Console.WriteLine()
        End If
        'Format
        promptFormat = "	Select image format:" & ChrW(10) & "		"
        For i = 0 To formats.Length - 1
            promptFormat = promptFormat & i.ToString & "." & formats(i).ToString() & ChrW(10) & "		"
            desiredFormat(i) = i.ToString()
        Next i
        imgFormat = GetChoice(promptFormat + "Input your chioce here:", desiredFormat)
        ' Save Image
        SaveBarCodeImage(symbologies(Integer.Parse(sym)), codeText, formats(Integer.Parse(imgFormat)), fpath)
        'Back to main menu
        SelectMode()

    End Sub

    ''''
    'Generate and save barcode image using Aspose.BarCode by specified values
    ''''
    Private Sub SaveBarCodeImage(ByVal sym As Symbology, ByVal codeText As String, ByVal imgFormat As ImageFormat, ByVal fpath As String)
        fpath = (fpath & "." & imgFormat.ToString())
        Dim desConfirm As String() = New String() {"y", "Y", "n", "N"}
        Dim confirm As String = GetChoice(("Do you want to save the BarCode image to " & fpath & "?(Y/N):"), desConfirm)
        If confirm.ToUpper.Equals("Y") Then
            Dim barcode As New BarCodeBuilder(codeText, sym)
            Try
                barcode.Save(fpath, imgFormat)
                Console.WriteLine(("The Aspose.BarCode generate the BarCode image as " & fpath & "." & ChrW(10)))
                Console.WriteLine("Symbology :" & sym.ToString & "; CodeText:" & codeText & ";   ")
            Catch exception1 As Exception
                Console.WriteLine("Exception occured while trying to save image,Exception is :" & ChrW(10))
                Console.WriteLine(exception1.StackTrace)
            End Try
        Else
            Console.WriteLine("BarCode Image Not Save!")
        End If
    End Sub
    ''''
    'Get user input
    '''
    Private Function GetChoice(ByVal prompt As String) As String
        Console.Write(prompt)
        Return Console.ReadLine
    End Function
    Private Function GetChoice(ByVal prompt As String, ByVal desiredString As String()) As String
        Dim selectMode As String = Nothing
        Dim ret As String = Nothing
        Do While (ret Is Nothing)
            Console.Write(prompt)
            selectMode = Console.ReadLine
            Console.WriteLine()

            Dim i As Integer
            For i = 0 To desiredString.Length - 1

                If desiredString(i).Equals(selectMode) Then
                    ret = selectMode
                    Exit For
                End If
            Next i
            If (ret Is Nothing) Then
                Console.Write("Invalid Selection!" & ChrW(10))
            End If
        Loop
        Return ret
    End Function





    ' Fields
    Private defaultCodeText As String = "123456"
    Private defaultFormat As ImageFormat = ImageFormat.Jpeg
    Private defaultPath As String = "C:\BarCode"
    Private defaultSymbology As Symbology = Symbology.Code128
    Private desiredMode As String() = New String() {"1", "2", "3"}
    Private formats As ImageFormat() = New ImageFormat() {ImageFormat.Bmp, ImageFormat.Emf, ImageFormat.Exif, ImageFormat.Gif, ImageFormat.Icon, ImageFormat.Jpeg, ImageFormat.Png, ImageFormat.Tiff, ImageFormat.Wmf}
    Private prompt As String() = New String() {"Please select mode:" & ChrW(10) & "    1.Quick mode" & ChrW(10) & "    2.Advanced Setting Mode" & ChrW(10) & "    3.Exit" & ChrW(10) & "  Enter your choice here:", "CodeText:"}
    Private symbologies As Symbology() = New Symbology() {Symbology.Codabar, Symbology.Code11, Symbology.Code128, Symbology.Code39Standard, Symbology.Code93Standard, Symbology.EAN13, Symbology.EAN8, Symbology.Interleaved2of5, Symbology.MSI, Symbology.Standard2of5, Symbology.UPCA, Symbology.UPCE}
End Module
