' Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

Imports System
Imports Sinumerik.Advanced

Namespace Trace.SolutionLine
    Public Class Program
        ''' <summary>
        ''' This sample demonstrates how to record a trace session on a SINUMERIK 840D sl. It
        ''' requires a license which includes the monitoring feature (Monitoring+).
        ''' </summary>
        Public Shared Sub Main()
            ' A SINUMERIK ONE does not support traces.
            Using client = New SinumerikClient("s840d.sl://192.168.0.80")
                client.Connect()

                Dim session = New NckSolutionLineTraceSetup()
                session.Capture.SampleRate.Ipo1SampleRate = 0.004
                session.Capture.Signals.Add(New NckSolutionLineTraceCapture.SignalSettings With {
                    .Name = "/Channel/MachineAxis/measPos1[u1, 1]",
                    .DataType = "double"
                })

                Dim data = client.RecordTrace(session, duration:=TimeSpan.FromSeconds(3))

                For Each signal In data.Signals
                    Console.WriteLine($"{signal.Name} ({signal.SamplePeriod.TotalMilliseconds} ms)")

                    For Each sample In signal.Samples
                        Console.WriteLine($"{sample.Time}: {sample.Value}")
                    Next
                Next
            End Using
        End Sub
    End Class
End Namespace
