' Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

Imports System
Imports Sinumerik.Advanced

Namespace Trace.Servo
    Public Class Program
        ''' <summary>
        ''' This sample demonstrates how to record a servo trace. The servo trace runs on a
        ''' SINUMERIK 840D PowerLine and SolutionLine; the sample connects to a SINUMERIK 840D pl. It
        ''' requires a license which includes the monitoring feature (Monitoring+).
        ''' </summary>
        Public Shared Sub Main()
            ' A SINUMERIK ONE does not support traces.
            Using client = New SinumerikClient("s840d.pl://192.168.0.80")
                client.Connect()

                Dim setup = New NckServoTraceSetup()
                setup.Trace1.Enable(
                        axis:=NckServoTrace.TraceAxis.Axis1,
                        signal:=NckServoTrace.TraceSignal.ActualValueMeasuringSystem1)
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
