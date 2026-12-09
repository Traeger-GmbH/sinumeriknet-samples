' Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

Imports System
Imports Sinumerik.Advanced

Namespace Data
    Public Class Program
        ''' <summary>
        ''' This sample demonstrates how to implement an app which reads a single value.
        ''' </summary>
        Public Shared Sub Main()
            ' The following setup connects to a SINUMERIK 840D sl. Replace "s840d.sl" with
            ' "s840d.pl" for a SINUMERIK 840D pl, or with "one" for a SINUMERIK ONE.
            Using client = New SinumerikClient("s840d.sl://192.168.0.80")
                client.Connect()

                Dim position = client.ReadValue("/Channel/MachineAxis/measPos1[u1, 1]")
                Console.WriteLine($"Current Position of Axis 1 is {position} mm")
            End Using
        End Sub
    End Class
End Namespace
