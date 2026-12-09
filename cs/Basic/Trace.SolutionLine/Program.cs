// Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

namespace Trace.SolutionLine
{
    using System;
    using Sinumerik.Advanced;

    public class Program
    {
        /// <summary>
        /// This sample demonstrates how to record a trace session on a SINUMERIK 840D sl. It
        /// requires a license which includes the monitoring feature (Monitoring+).
        /// </summary>
        public static void Main()
        {
            // A SINUMERIK ONE does not support traces.
            using (var client = new SinumerikClient("s840d.sl://192.168.0.80")) {
                client.Connect();

                var session = new NckSolutionLineTraceSetup();
                session.Capture.SampleRate.Ipo1SampleRate = 0.004;
                session.Capture.Signals.Add(new NckSolutionLineTraceCapture.SignalSettings {
                    Name = "/Channel/MachineAxis/measPos1[u1, 1]",
                    DataType = "double"
                });

                var data = client.RecordTrace(session, duration: TimeSpan.FromSeconds(3));

                foreach (var signal in data.Signals) {
                    Console.WriteLine($"{signal.Name} ({signal.SamplePeriod.TotalMilliseconds} ms)");

                    foreach (var sample in signal.Samples)
                        Console.WriteLine($"{sample.Time}: {sample.Value}");
                }
            }
        }
    }
}
