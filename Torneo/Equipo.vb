Public Class Equipo
    Public Property id As Integer
    Public Property Nombre As String
    Public Property Categoria As String
    Public Property Jugadores As List(Of Jugador)
    Public Property Activo As Boolean
    Public ReadOnly Property CantidadJugadores As Integer
        Get
            Return If(Jugadores IsNot Nothing, Jugadores.Count, 0)
        End Get
    End Property
    Public Sub New(nombre As String, categoria As String, jugadores As List(Of Jugador), activo As Boolean)
        Me.Nombre = nombre
        Me.Categoria = categoria
        Me.Jugadores = jugadores
        Me.Activo = activo
    End Sub

End Class
