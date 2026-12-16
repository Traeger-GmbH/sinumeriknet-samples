' Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

Imports System
Imports Sinumerik.Advanced

Namespace Trace.PowerLine
    Public Class Program
        ''' <summary>
        ''' This sample demonstrates how to record a servo trace on a SINUMERIK 840D pl. It
        ''' requires a license which includes the monitoring feature (Monitoring+).
        ''' </summary>
        Public Shared Sub Main()
            ' A SINUMERIK ONE does not support traces.
            Using client = New SinumerikClient("s840d.pl://192.168.0.80")
                client.Connect()

                Dim setup = New NckPowerLineTraceSetup()
                setup.Trace1.Enable(
                        axis:=NckPowerLineTrace.TraceAxis.X1,
                        signal:=NckPowerLineTrace.TraceSignal.ActualValueMeasuringSystem1)
                setup.Duration = 3000

                Dim data = client.RecordTrace(setup)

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
