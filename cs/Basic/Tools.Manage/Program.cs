// Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

namespace Tools.Manage
{
    using System;
    using Sinumerik.Advanced;

    public class Program
    {
        /// <summary>
        /// This sample demonstrates how to create a tool, list the tools of a channel with their
        /// edges, and delete the tool again. It requires a license which includes the tool
        /// management (Production Pro).
        /// </summary>
        public static void Main()
        {
            // The following setup connects to a SINUMERIK 840D sl. Replace "s840d.sl" with
            // "s840d.pl" for a SINUMERIK 840D pl, or with "one" for a SINUMERIK ONE.
            using (var client = new SinumerikClient("s840d.sl://192.168.0.80")) {
                client.Connect();

                var drill = client.CreateTool(
                        channel: 1,
                        type: NckToolType.TwistDrill,
                        name: "SDK_SAMPLE_DRILL");

                Console.WriteLine($"Created T{drill.Number}");

                foreach (var tool in client.GetTools(channel: 1)) {
                    Console.WriteLine($"T{tool.Number} {tool.Name} ({tool.Type})");

                    foreach (var edge in tool.Edges.Values)
                        Console.WriteLine($"  D{edge.Number}: length {edge.Data.GeoLength1}, radius {edge.Data.GeoRadius}");
                }

                client.DeleteTool(channel: 1, number: drill.Number);
            }
        }
    }
}
