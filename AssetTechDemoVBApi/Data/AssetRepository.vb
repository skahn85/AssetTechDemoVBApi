Imports System.Data.SqlClient
Imports System.Configuration

Public Class AssetRepository
    Private ReadOnly _connString As String =
        ConfigurationManager.ConnectionStrings("AssetDb").ConnectionString

    Public Function GetAll() As List(Of Asset)
        Dim results As New List(Of Asset)

        Using conn As New SqlConnection(_connString)
            conn.Open()

            Dim cmd As New SqlCommand("SELECT Id, Name, Category, Region FROM Assets", conn)
            Dim reader = cmd.ExecuteReader()

            While reader.Read()
                results.Add(New Asset With {
                    .Id = CInt(reader("Id")),
                    .Name = reader("Name").ToString(),
                    .Category = reader("Category").ToString(),
                    .Region = reader("Region").ToString()
                })
            End While
        End Using

        Return results
    End Function

End Class

