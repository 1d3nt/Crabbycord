Imports System.Threading

Namespace Classes

    ''' <summary>
    ''' Provides a mechanism to safely share state about whether the bot is deleting a message across multiple threads.
    ''' </summary>
    Friend MustInherit Class SharedResources

#Disable Warning BC42309
        ''' <summary>
        ''' A boolean field indicating whether the bot is currently deleting a message.
        ''' </summary>
        ''' <remarks>
        ''' This field is accessed through the <see cref="BotIsDeletingMessage"/> property.
        ''' Access to this field is thread-safe, with reads and writes managed via the <see cref="Volatile.Read"/> and <see cref="Volatile.Write"/> methods.
        ''' </remarks>
#Enable Warning BC42309
        Private Shared _botIsDeletingMessage As Boolean

        ''' <summary>
        ''' Gets or sets a value indicating whether the bot is currently deleting a message.
        ''' </summary>
        ''' <value>
        ''' True if the bot is in the process of deleting a message; otherwise, false.
        ''' </value>
        ''' <remarks>
        ''' Access to this property is thread-safe. 
        ''' Reads and writes to the underlying field are performed using boolean
        ''' and boolean, ensuring that the most recent value is always read 
        ''' and that updates are immediately visible to all threads.
        ''' </remarks>
        Public Shared Property BotIsDeletingMessage As Boolean
            Get
                Return Volatile.Read(_botIsDeletingMessage)
            End Get
            Set
                Volatile.Write(_botIsDeletingMessage, value)
            End Set
        End Property
    End Class
End Namespace
