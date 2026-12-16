// Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

namespace Plc.Data
{
    using System;
    using Sinumerik.Advanced;

    public class Program
    {
        /// <summary>
        /// This sample demonstrates how to read a value of a data block of the integrated PLC. It
        /// requires a license which includes the S7+ add-on.
        /// </summary>
        public static void Main()
        {
            // The following setup connects to a SINUMERIK 840D sl. Replace "s840d.sl" with
            // "s840d.pl" for a SINUMERIK 840D pl, or with "one" for a SINUMERIK ONE.
            using (var client = new SinumerikClient("s840d.sl://192.168.0.80")) {
                client.Connect();

                // A data block word (DBW) is read as short.
                var value = client.ReadValue("DB10.DBW 4");
                Console.WriteLine($"DB10.DBW 4 = {value}");
            }
        }
    }
}
