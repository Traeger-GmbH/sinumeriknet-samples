' Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

Imports System
Imports Sinumerik.Advanced

Namespace Events.Messages
    Public Class Program
        ''' <summary>
        ''' This sample demonstrates how to provide the texts of custom OEM alarms and messages
        ''' with a message provider of your own.
        ''' </summary>
        Public Shared Sub Main()
            ' Register a custom OEM message provider for the current UI culture (see
            ' NcuEventMessage.Culture). Events for which no registered provider returns a
            ' message use the default messages.
            NcuEventMessage.RegisterProvider(New OemEventMessageProvider())

            ' The following setup connects to a SINUMERIK 840D sl. Replace "s840d.sl" with
            ' "s840d.pl" for a SINUMERIK 840D pl, or with "one" for a SINUMERIK ONE.
            Using client = New SinumerikClient("s840d.sl://192.168.0.80")
                client.Connect()
                client.SubscribeEvents(AddressOf HandleEvents)

                Console.WriteLine("Subscribed!")
                Console.ReadLine()
            End Using
        End Sub

        ''' <summary>
        ''' Handles the <see cref="NcuEventSubscription.EventReceived"/> event using NCU events.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The event data.</param>
        Private Shared Sub HandleEvents(ByVal sender As Object, ByVal e As NcuEventReceivedEventArgs)
            Console.WriteLine(
                    "{0}: ({1}) {2} ({3})",
                    e.Event.Area,
                    e.Event.EventId,
                    If(e.Event.Message, "[no message available]"),
                    e.Event.SourceTimestamp)
        End Sub
    End Class
End Namespace
