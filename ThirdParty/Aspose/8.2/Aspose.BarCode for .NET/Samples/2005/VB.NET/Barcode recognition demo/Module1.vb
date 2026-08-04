Imports Aspose.BarCode
Imports System.Drawing
Imports Aspose.BarCodeRecognition


Module Module1

    Sub Main()
        'Create a code39 image
        Dim bb As Aspose.BarCode.BarCodeBuilder
        bb = New BarCodeBuilder
        bb.SymbologyType = Symbology.Code39Extended
        bb.CodeText = "1234567812345678"
        bb.BarCodeImage.Save("test39.bmp")

        'Read from this image
        Dim br As BarCodeReader
        br = New BarCodeReader("test39.bmp", BarCodeReadType.Code39Extended)
        'Tips: You can use Or "|" operator to read mulitiple types of barcodes.
        'eg. BarCodeReader br = new BarCodeReader("test39.bmp", BarCodeReadType.Code39Extended | BarCodeReadType.Code128);
        While br.Read()
            Console.WriteLine("BarCode Found:" & br.GetCodeText())
        End While
    End Sub

End Module
