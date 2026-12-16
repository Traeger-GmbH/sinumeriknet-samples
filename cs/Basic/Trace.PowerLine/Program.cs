// Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

namespace Trace.PowerLine
{
    using System;
    using Sinumerik.Advanced;

    public class Program
    {
        /// <summary>
        /// This sample demonstrates how to record a servo trace on a SINUMERIK 840D pl. It
        /// requires a license which includes the monitoring feature (Monitoring+).
        /// </summary>
        public static void Main()
        {
            // A SINUMERIK ONE does not support traces.
            using (var client = new SinumerikClient("s840d.pl://192.168.0.80")) {
                client.Connect();

                var setup = new NckPowerLineTraceSetup();
                setup.Trace1.Enable(
                        axis: NckPowerLineTrace.TraceAxis.X1,
                        signal: NckPowerLineTrace.TraceSignal.ActualValueMeasuringSystem1);
                setup.Duration = 3000;

                var data = client.RecordTrace(setup);

                foreach (var signal in data.Signals) {
                    Console.WriteLine($"{signal.Name} ({signal.SamplePeriod.TotalMilliseconds} ms)");

                    foreach (var sample in signal.Samples)
                        Console.WriteLine($"{sample.Time}: {sample.Value}");
                }
            }
        }
    }
}
