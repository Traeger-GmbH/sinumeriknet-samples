// Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

namespace FileSystem.Transfer
{
    using System;
    using System.Text;
    using Sinumerik.Advanced;

    public class Program
    {
        /// <summary>
        /// This sample demonstrates how to list the part programs, transfer a program to the
        /// controller and back, and delete it again. It requires a license which includes the
        /// file system (Automation+).
        /// </summary>
        public static void Main()
        {
            const string programPath = "/_N_MPF_DIR/_N_SDK_SAMPLE_MPF";

            // The following setup connects to a SINUMERIK 840D sl. Replace "s840d.sl" with
            // "s840d.pl" for a SINUMERIK 840D pl, or with "one" for a SINUMERIK ONE.
            using (var client = new SinumerikClient("s840d.sl://192.168.0.80")) {
                client.Connect();

                var partPrograms = client.GetDirectory(NckSystemDirectory.PartPrograms);

                foreach (var file in partPrograms.GetFiles())
                    Console.WriteLine($"{file.Name}: {file.Length} bytes");

                // A program which only ends itself.
                var data = Encoding.ASCII.GetBytes("; Sample program of the SDK\nM30\n");
                client.Download(programPath, NckFile.Create(programPath, data));

                var uploaded = client.Upload(programPath);
                Console.WriteLine(Encoding.ASCII.GetString(uploaded.Data.Value.ToArray()));

                client.DeleteFile(programPath);
            }
        }
    }
}
