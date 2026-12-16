// Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

namespace Position
{
    using System;
    using System.Threading;

    using Sinumerik.Advanced;

    public class Program
    {
        /// <summary>
        /// This sample demonstrates how to implement an app which monitors the position.
        /// </summary>
        public static void Main()
        {
            // The following setup connects to a SINUMERIK 840D sl. Replace "s840d.sl" with
            // "s840d.pl" for a SINUMERIK 840D pl, or with "one" for a SINUMERIK ONE.
            using (var client = new SinumerikClient("s840d.sl://192.168.0.80")) {
                client.Connect();

                while (true) {
                    var position = client.ReadValue("/Channel/MachineAxis/measPos1[u1, 1]");
                    Console.WriteLine($"Current Position of Axis 1 is {position} mm");

                    Thread.Sleep(1000);
                }
            }
        }
    }
}
