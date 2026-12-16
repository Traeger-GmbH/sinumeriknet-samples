' Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

Imports System
Imports Sinumerik.Advanced

Namespace Tools.Manage
    Public Class Program
        ''' <summary>
        ''' This sample demonstrates how to create a tool, list the tools of a channel with their
        ''' edges, and delete the tool again. It requires a license which includes the tool
        ''' management (Production Pro).
        ''' </summary>
        Public Shared Sub Main()
            ' The following setup connects to a SINUMERIK 840D sl. Replace "s840d.sl" with
            ' "s840d.pl" for a SINUMERIK 840D pl, or with "one" for a SINUMERIK ONE.
            Using client = New SinumerikClient("s840d.sl://192.168.0.80")
                client.Connect()

                Dim drill = client.CreateTool(
                        channel:=1,
                        type:=NckToolType.TwistDrill,
                        name:="SDK_SAMPLE_DRILL")

                Console.WriteLine($"Created T{drill.Number}")

                For Each tool In client.GetTools(channel:=1)
                    Console.WriteLine($"T{tool.Number} {tool.Name} ({tool.Type})")

                    For Each edge In tool.Edges.Values
                        Console.WriteLine($"  D{edge.Number}: length {edge.Data.GeoLength1}, radius {edge.Data.GeoRadius}")
                    Next
                Next

                client.DeleteTool(channel:=1, number:=drill.Number)
            End Using
        End Sub
    End Class
End Namespace
