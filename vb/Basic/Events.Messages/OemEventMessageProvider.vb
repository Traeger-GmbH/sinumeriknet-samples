' Copyright (c) Traeger Industry Components GmbH. All Rights Reserved.

Imports System.Globalization
Imports Sinumerik.Advanced

Namespace Events.Messages
    ''' <summary>
    ''' Provides the messages of custom OEM events. For all other events, it returns Nothing, so
    ''' that the messages of the other registered providers or the default messages are used.
    ''' </summary>
    Public Class OemEventMessageProvider
        Inherits NcuEventMessageProvider

#Region "---------- Public constructors ----------"

        Public Sub New()
            MyBase.New()
        End Sub

        Public Sub New(ByVal culture As CultureInfo)
            MyBase.New(culture)
        End Sub

#End Region

#Region "---------- Protected methods ----------"

        Protected Overrides Function GetMessageCore(ByVal eventId As NcuEventId, ByVal ParamArray arguments As Object()) As String
            If eventId.Value = 220000 Then
                Return "Your OEM message without arguments."
            End If

            If eventId.Value = 220001 Then
                Return String.Format(Me.Culture, "Your OEM message with three arguments: {0}, {1} and {2}", arguments)
            End If

            Return Nothing
        End Function

#End Region
    End Class
End Namespace
