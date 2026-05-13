@Code
    ViewBag.Title = "Assets"
End Code

<div class="container" style="margin-top:30px;">

    <div class="row">
        <div class="col-md-12 text-center">
            <h2 class="mb-3">Asset Inventory</h2>
            <p class="text-muted">
                This page demonstrates a VB.NET MVC front-end consuming a VB.NET Web API.
            </p>
        </div>
    </div>

    <div class="row mt-4">
        <div class="col-md-12 text-center">
            <button id="loadBtn" class="btn btn-primary btn-lg">
                Load Assets
            </button>

            <div id="loading" class="mt-3" style="display:none;">
                <div class="spinner-border text-primary" role="status">
                    <span class="visually-hidden">Loading...</span>
                </div>
                <p class="text-muted mt-2">Fetching data...</p>
            </div>
        </div>
    </div>

    <div class="row mt-4">
        <div class="col-md-12">

            <div class="card shadow-sm">
                <div class="card-body">

                    <table id="assetTable" class="table table-striped table-hover table-bordered">
                        <thead class="table-dark">
                            <tr>
                                <th style="width: 60px;">Id</th>
                                <th>Name</th>
                                <th>Category</th>
                                <th>Region</th>
                            </tr>
                        </thead>
                        <tbody></tbody>
                    </table>

                </div>
            </div>

        </div>
    </div>

</div>

<script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

<script>
    $("#loadBtn").click(function () {

        $("#loading").show();
        $("#assetTable tbody").html("");

        $.get("/api/assets", function (data) {

            var rows = "";
            data.forEach(function (a) {
                rows += "<tr>" +
                    "<td>" + a.Id + "</td>" +
                    "<td>" + a.Name + "</td>" +
                    "<td>" + a.Category + "</td>" +
                    "<td>" + a.Region + "</td>" +
                    "</tr>";
            });

            $("#assetTable tbody").html(rows);
            $("#loading").hide();
        });
    });
</script>
