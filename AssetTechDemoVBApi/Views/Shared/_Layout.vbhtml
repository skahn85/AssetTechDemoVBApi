<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width" />
    <title>@ViewBag.Title - AssetTech Demo</title>

    @Styles.Render("~/Content/css")
    @Scripts.Render("~/bundles/modernizr")
</head>

<body>
    <nav class="navbar navbar-expand-sm navbar-dark bg-dark">
        <div class="container">

            @Html.ActionLink("AssetTech Demo", "Index", "AssetUi",
                New With {.area = ""},
                New With {.class = "navbar-brand"})

            <button class="navbar-toggler" type="button" data-bs-toggle="collapse"
                    data-bs-target="#mainNav" aria-controls="mainNav"
                    aria-expanded="false" aria-label="Toggle navigation">
                <span class="navbar-toggler-icon"></span>
            </button>

            <div class="collapse navbar-collapse" id="mainNav">
                <ul class="navbar-nav me-auto mb-2 mb-sm-0">

                    <li class="nav-item">
                        @Html.ActionLink("Home", "Index", "Home",
                            New With {.area = ""},
                            New With {.class = "nav-link"})
                    </li>

                    <li class="nav-item">
                        @Html.ActionLink("Assets", "Index", "AssetUi",
                            New With {.area = ""},
                            New With {.class = "nav-link"})
                    </li>

                    <li class="nav-item">
                        @Html.ActionLink("API Docs", "Index", "Help",
                            New With {.area = ""},
                            New With {.class = "nav-link"})
                    </li>

                </ul>

                <ul class="navbar-nav">
                    <li class="nav-item">
                        <a class="nav-link" href="https://github.com/skahn85/AssetTechDemoVBApi" target="_blank">
                            GitHub
                        </a>
                    </li>
                </ul>

            </div>
        </div>
    </nav>

    <div class="container body-content" style="margin-top:20px;">
        @RenderBody()
        <hr />
        <footer class="text-muted">
            <p>&copy; @DateTime.Now.Year - AssetTech Demo (VB.NET Web API + MVC)</p>
        </footer>
    </div>

    @Scripts.Render("~/bundles/jquery")
    @Scripts.Render("~/bundles/bootstrap")
    @RenderSection("scripts", required:=False)
</body>
</html>

