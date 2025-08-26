<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="home.aspx.cs" Inherits="alumniWebsite.redirect" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Alumni Network</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body {
            padding-top: 70px;
        }
        .navbar {
            background-color: #800000;
        }
        .navbar-nav .nav-link {
            color: white !important;
        }
        .register-box {
            background: #f8d7da;
            padding: 20px;
            border-radius: 10px;
        }
    </style>
</head>
<body>
    <!-- NAVBAR -->
    <nav class="navbar fixed-top navbar-expand-lg">
        <div class="container-fluid">
            <a class="navbar-brand text-white">Alumni Network</a>
            <div class="collapse navbar-collapse">
                <ul class="navbar-nav mx-auto">
                    <li class="nav-item"><a class="nav-link" href="home.aspx">HOME</a></li>
                    <li class="nav-item"><a class="nav-link" href="members.aspx">MEMBERS</a></li>
                    <li class="nav-item"><a class="nav-link" href="#">EVENTS</a></li>
                    <li class="nav-item"><a class="nav-link" href="#">GALLERY</a></li>
                    <li class="nav-item"><a class="nav-link" href="#">NEWSROOM</a></li>
                    <li class="nav-item"><a class="nav-link" href="#">ENGAGE</a></li>
                    <li class="nav-item"><a class="nav-link" href="#">CONTACT US</a></li>
                </ul>
            </div>
        </div>
    </nav>

    <!-- MAIN CONTENT -->
    <div class="container">
        <div class="row">
            <!-- Carousel -->
            <div class="col-md-8">
                <div id="alumniCarousel" class="carousel slide" data-bs-ride="carousel">
                    <div class="carousel-inner">
                        <div class="carousel-item active">
                            <img src="Images/alumni1.jpg" class="d-block w-100" alt="..."/>
                        </div>
                        <div class="carousel-item">
                            <img src="Images/alumni2.jpg" class="d-block w-100" alt="..."/>
                        </div>
                        <div class="carousel-item">
                            <img src="Images/alumni3.jpg" class="d-block w-100" alt="..."/>
                        </div>
                    </div>
                    <button class="carousel-control-prev" type="button" data-bs-target="#alumniCarousel" data-bs-slide="prev">
                        <span class="carousel-control-prev-icon"></span>
                    </button>
                    <button class="carousel-control-next" type="button" data-bs-target="#alumniCarousel" data-bs-slide="next">
                        <span class="carousel-control-next-icon"></span>
                    </button>
                </div>
            </div>

            <!-- Right Box -->
            <div class="col-md-4">
                <div class="register-box">
                    <h5><b>Connect with your classmates on the all new alumni portal</b></h5>
                    
                    <ul>
                        <li>Create your profile</li>
                        <li>Browse members by Company, Industry and Location</li>
                        <li>Post Jobs and Internships</li>
                        <li>Share Memories</li>
                        <li>Exchange Opportunities</li>
                    </ul>
                    <a href="registration.aspx" class="btn btn-danger">REGISTER</a>
                </div>
            </div>
        </div>
    </div>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
