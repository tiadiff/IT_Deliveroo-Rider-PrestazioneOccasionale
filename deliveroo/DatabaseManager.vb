Imports System.Data.SQLite
Imports System.IO

Namespace deliveroo
    Public Class DatabaseManager
        Private ReadOnly _dbPath As String
        Private ReadOnly _connectionString As String

        Public Sub New()
            Dim projectRoot = AppDomain.CurrentDomain.BaseDirectory
            _dbPath = Path.Combine(projectRoot, "deliveroo.db")
            _connectionString = $"Data Source={_dbPath};Version=3;"
            InitializeDatabase()
        End Sub

        Private Sub InitializeDatabase()
            If Not File.Exists(_dbPath) Then
                SQLiteConnection.CreateFile(_dbPath)
            End If

            Using conn = New SQLiteConnection(_connectionString)
                conn.Open()
                Dim cmd = conn.CreateCommand()
                cmd.CommandText = "CREATE TABLE IF NOT EXISTS WorkSessions (Id INTEGER PRIMARY KEY AUTOINCREMENT, Date TEXT NOT NULL, TotalEarnings REAL, Deliveries INTEGER, Km REAL, Consumption REAL);"
                cmd.ExecuteNonQuery()

                Try
                    Dim cmdAddCol = conn.CreateCommand()
                    cmdAddCol.CommandText = "ALTER TABLE WorkSessions ADD COLUMN FuelPrice REAL DEFAULT 2.0;"
                    cmdAddCol.ExecuteNonQuery()
                Catch ex As Exception
                    ' Ignore if column already exists
                End Try
            End Using
        End Sub

        Public Sub Insert(session As WorkSessionModel)
            Using conn = New SQLiteConnection(_connectionString)
                conn.Open()
                Dim cmd = conn.CreateCommand()
                cmd.CommandText = "INSERT INTO WorkSessions (Date, TotalEarnings, Deliveries, Km, Consumption, FuelPrice) VALUES (@Date, @TotalEarnings, @Deliveries, @Km, @Consumption, @FuelPrice);"
                cmd.Parameters.AddWithValue("@Date", session.Date.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@TotalEarnings", session.TotalEarnings)
                cmd.Parameters.AddWithValue("@Deliveries", session.Deliveries)
                cmd.Parameters.AddWithValue("@Km", session.Km)
                cmd.Parameters.AddWithValue("@Consumption", session.Consumption)
                cmd.Parameters.AddWithValue("@FuelPrice", session.FuelPrice)
                cmd.ExecuteNonQuery()
            End Using
        End Sub

        Public Function GetAll() As List(Of WorkSessionModel)
            Dim list As New List(Of WorkSessionModel)()
            Dim formats = New String() {"yyyy-MM-dd", "MM/dd/yyyy", "M/d/yyyy", "dd/MM/yyyy", "d/M/yyyy"}

            Using conn = New SQLiteConnection(_connectionString)
                conn.Open()
                Dim cmd = conn.CreateCommand()
                cmd.CommandText = "SELECT Id, Date, TotalEarnings, Deliveries, Km, Consumption, FuelPrice FROM WorkSessions ORDER BY Date DESC;"
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim rawDateStr = reader("Date").ToString()
                        Dim parsedDate As DateTime
                        Dim dateValue As DateTime

                        ' Proviamo prima formati espliciti poi il TryParse generico
                        If DateTime.TryParseExact(rawDateStr, formats, Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, parsedDate) Then
                            dateValue = parsedDate
                        ElseIf DateTime.TryParse(rawDateStr, Globalization.CultureInfo.GetCultureInfo("it-IT"), Globalization.DateTimeStyles.None, parsedDate) Then
                            dateValue = parsedDate
                        ElseIf DateTime.TryParse(rawDateStr, Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, parsedDate) Then
                            dateValue = parsedDate
                        Else
                            ' fallback: ignora la riga se non si riesce a parsare
                            Continue While
                        End If

                        Dim s As New WorkSessionModel() With {
                    .Id = Convert.ToInt32(reader("Id")),
                    .Date = dateValue,
                    .TotalEarnings = Convert.ToDecimal(reader("TotalEarnings")),
                    .Deliveries = Convert.ToInt32(reader("Deliveries")),
                    .Km = Convert.ToDouble(reader("Km")),
                    .Consumption = Convert.ToDouble(reader("Consumption")),
                    .FuelPrice = If(reader("FuelPrice") Is DBNull.Value, 2.0, Convert.ToDouble(reader("FuelPrice")))
                }
                        list.Add(s)
                    End While
                End Using
            End Using
            Return list
        End Function

        Public Sub Update(session As WorkSessionModel)
            Using conn = New SQLiteConnection(_connectionString)
                conn.Open()
                Dim cmd = conn.CreateCommand()
                cmd.CommandText = "UPDATE WorkSessions SET Date=@Date, TotalEarnings=@TotalEarnings, Deliveries=@Deliveries, Km=@Km, Consumption=@Consumption, FuelPrice=@FuelPrice WHERE Id=@Id;"
                cmd.Parameters.AddWithValue("@Id", session.Id)
                cmd.Parameters.AddWithValue("@Date", session.Date.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@TotalEarnings", session.TotalEarnings)
                cmd.Parameters.AddWithValue("@Deliveries", session.Deliveries)
                cmd.Parameters.AddWithValue("@Km", session.Km)
                cmd.Parameters.AddWithValue("@Consumption", session.Consumption)
                cmd.Parameters.AddWithValue("@FuelPrice", session.FuelPrice)
                cmd.ExecuteNonQuery()
            End Using
        End Sub

        Public Sub Delete(id As Integer)
            Using conn = New SQLiteConnection(_connectionString)
                conn.Open()
                Dim cmd = conn.CreateCommand()
                cmd.CommandText = "DELETE FROM WorkSessions WHERE Id=@Id;"
                cmd.Parameters.AddWithValue("@Id", id)
                cmd.ExecuteNonQuery()
            End Using
        End Sub

        Public Function GetMonthlyData(year As Integer, month As Integer) As List(Of WorkSessionModel)
            ' Prendiamo tutte le sessioni già parse correttamente e filtri per anno/mese
            Dim all = GetAll()
            Return all.Where(Function(s) s.Date.Year = year AndAlso s.Date.Month = month).ToList()
        End Function

    End Class
End Namespace
