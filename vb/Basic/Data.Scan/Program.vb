' Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

Imports System
Imports Sinumerik.Advanced

Namespace Data.Scan
    Public Class Program
        ''' <summary>
        ''' This sample demonstrates how to scan the machine data of the NCK with the low-level
        ''' API: it reads the lines of each column until a line cannot be read.
        ''' </summary>
        Public Shared Sub Main()
            Dim device = New SinumerikDevice("192.168.0.80")
            device.Type = SinumerikDeviceType.SolutionLine

            Using connection = device.CreateConnection()
                connection.Open()

                For column As Integer = 1 To 99
                    Try
                        For line As Integer = 1 To 99
                            Dim address = New NckAddress(
                                    NckAreas.Nck.MachineData,
                                    New NckRange(unit:=1, column, line, count:=1))

                            Dim value = connection.ReadInt32(NckInt32Type.Of(address))
                            Console.WriteLine("{0} = {1:X4}", address, value)
                        Next
                    Catch ex As NckException
                        ' The column has no further lines or does not exist; continue with the
                        ' next column.
                    End Try
                Next
            End Using
        End Sub
    End Class
End Namespace
