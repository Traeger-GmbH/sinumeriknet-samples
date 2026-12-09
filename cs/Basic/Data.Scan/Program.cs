// Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

namespace Data.Scan
{
    using System;
    using Sinumerik.Advanced;

    public class Program
    {
        /// <summary>
        /// This sample demonstrates how to scan the machine data of the NCK with the low-level
        /// API: it reads the lines of each column until a line cannot be read.
        /// </summary>
        public static void Main()
        {
            var device = new SinumerikDevice("192.168.0.80");
            device.Type = SinumerikDeviceType.SolutionLine;

            using (var connection = device.CreateConnection()) {
                connection.Open();

                for (int column = 1; column < 100; column++) {
                    try {
                        for (int line = 1; line < 100; line++) {
                            var address = new NckAddress(
                                    NckAreas.Nck.MachineData,
                                    new NckRange(unit: 1, column, line, count: 1));

                            var value = connection.ReadInt32(NckInt32Type.Of(address));
                            Console.WriteLine("{0} = {1:X4}", address, value);
                        }
                    }
                    catch (NckException) {
                        // The column has no further lines or does not exist; continue with the
                        // next column.
                    }
                }
            }
        }
    }
}
