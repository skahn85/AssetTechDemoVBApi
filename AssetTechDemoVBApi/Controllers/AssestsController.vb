Imports System.Net
Imports System.Web.Http

Public Class AssetsController
    Inherits ApiController

    Private repo As New AssetRepository()

    ' GET api/assets
    <HttpGet>
    Public Function GetAssets() As IHttpActionResult
        Dim items = repo.GetAll()
        Return Ok(items)
    End Function

End Class
