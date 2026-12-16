' Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

Imports System
Imports System.Text
Imports Sinumerik.Advanced

Namespace FileSystem.Transfer
    Public Class Program
        ''' <summary>
        ''' This sample demonstrates how to list the part programs, transfer a program to the
        ''' controller and back, and delete it again. It requires a license which includes the
        ''' file system (Automation+).
        ''' </summary>
        Public Shared Sub Main()
            Const programPath As String = "/_N_MPF_DIR/_N_SDK_SAMPLE_MPF"

            ' The following setup connects to a SINUMERIK 840D sl. Replace "s840d.sl" with
            ' "s840d.pl" for a SINUMERIK 840D pl, or with "one" for a SINUMERIK ONE.
            Using client = New SinumerikClient("s840d.sl://192.168.0.80")
                client.Connect()

                Dim partPrograms = client.GetDirectory(NckSystemDirectory.PartPrograms)

                For Each file In partPrograms.GetFiles()
                    Console.WriteLine($"{file.Name}: {file.Length} bytes")
                Next

                ' A program which only ends itself.
                Dim data = Encoding.ASCII.GetBytes("; Sample program of the SDK" & vbLf & "M30" & vbLf)
                client.Download(programPath, NckFile.Create(programPath, data))

                Dim uploaded = client.Upload(programPath)
                Console.WriteLine(Encoding.ASCII.GetString(uploaded.Data.Value.ToArray()))

                client.DeleteFile(programPath)
            End Using
        End Sub
    End Class
End Namespace
