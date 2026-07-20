Public Class Jugador
    Public Property Nombre As String
    Public Property Apellido As String
    Public Property AnioNacimiento As Integer
    Public Property Casaca As Integer
    Public Property Rol As String
    Public Property EsCapitan As Boolean
    Public Property EsLibero As Boolean
    Public Property Genero As String
    Public Property EquipoID As Integer?
    Public Property Equipo As Equipo

    Public ReadOnly Property Edad As Integer
        Get
            Return DateTime.Now.Year - AnioNacimiento
        End Get
    End Property
    Public ReadOnly Property NombreCompleto As String
        Get
            Return $"{Nombre} {Apellido}"
        End Get
    End Property
    Public Sub New(nombre As String, apellido As String, anioNacimiento As Integer, casaca As Integer, rol As String, esCapitan As Boolean, esLibero As Boolean, genero As String, equipoID As Integer?)
        ' Constructor vacío requerido por Entity Framework
    End Sub
End Class
