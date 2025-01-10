Namespace Classes.GoogleAPIs.YouTube.VideoAnnouncements.CustomEventArgs

    ''' <summary>
    ''' Provides data for subscription-related events in the YouTube video announcement system.
    ''' </summary>
    ''' <remarks>
    ''' This class is used to encapsulate the details of a subscription event, including
    ''' the verification token and the lease duration. It inherits from <see cref="EventArgs"/> 
    ''' to provide additional information about the subscription event.
    ''' </remarks>
    Public Class SubscriptionEventArgs
        Inherits EventArgs

        ''' <summary>
        ''' Gets the verification token associated with the subscription event.
        ''' </summary>
        ''' <value>
        ''' A <see cref="String"/> representing the verification token.
        ''' </value>
        ''' <remarks>
        ''' The verification token is used to validate the authenticity of the subscription request.
        ''' </remarks>
        Public ReadOnly Property VerifyToken As String

        ''' <summary>
        ''' Gets the lease duration, in seconds, associated with the subscription event.
        ''' </summary>
        ''' <value>
        ''' An <see cref="Int32"/> representing the lease duration in seconds.
        ''' </value>
        ''' <remarks>
        ''' The lease duration specifies the period for which the subscription is valid.
        ''' </remarks>
        Public ReadOnly Property LeaseSeconds As Integer

        ''' <summary>
        ''' Initializes a new instance of the <see cref="SubscriptionEventArgs"/> class.
        ''' </summary>
        ''' <param name="verifyToken">
        ''' The verification token for the subscription event.
        ''' </param>
        ''' <param name="leaseSeconds">
        ''' The lease duration in seconds for the subscription.
        ''' </param>
        ''' <remarks>
        ''' The constructor initializes a new instance of the <see cref="SubscriptionEventArgs"/> class
        ''' with the provided verification token and lease duration.
        ''' </remarks>
        Public Sub New(verifyToken As String, leaseSeconds As Integer)
            Me.VerifyToken = verifyToken
            Me.LeaseSeconds = leaseSeconds
        End Sub
    End Class
End Namespace
