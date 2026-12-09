' Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

Imports System
Imports Sinumerik.Advanced

Namespace Plc.Data
    Public Class Program
        ''' <summary>
        ''' This sample demonstrates how to read a value of a data block of the integrated PLC. It
        ''' requires a license which includes the S7+ add-on.
        ''' </summary>
        Public Shared Sub Main()
            ' The following setup connects to a SINUMERIK 840D sl. Replace "s840d.sl" with
            ' "s840d.pl" for a SINUMERIK 840D pl, or with "one" for a SINUMERIK ONE.
            Using client = New SinumerikClient("s840d.sl://192.168.0.80")
                client.Connect()

                ' A data block word (DBW) is read as Short.
                Dim value = client.ReadValue("DB10.DBW 4")
                Console.WriteLine($"DB10.DBW 4 = {value}")
            End Using
        End Sub
    End Class
End Namespace
