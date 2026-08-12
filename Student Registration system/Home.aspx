<%@ Page
    Title="Home"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Home.aspx.cs"
    Inherits="Student_Registration_system.Home"
%>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <link
        rel="stylesheet"
        href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <style>

        .home-page {
            width: 100%;
            overflow: hidden;
        }

        /* =====================================================
           BANNER
        ===================================================== */

        .hero-section {
            width: 100%;
            padding-bottom: 15px;
        }

        .hero-carousel {
            position: relative;
            max-width: 1200px;
            margin: auto;
            border-radius: 0 0 22px 22px;
            overflow: hidden;
            box-shadow: 0 12px 35px rgba(0,0,0,.25);
        }

        .hero-slide {
            position: relative;
            height: 460px;
            background: #111827;
        }

        .hero-slide img {
            width: 100%;
            height: 100%;
            object-fit: cover;
        }

        .hero-slide::after {
            content: "";
            position: absolute;
            inset: 0;
            background: linear-gradient(
                90deg,
                rgba(5,15,30,.78),
                rgba(5,15,30,.20)
            );
        }

        .hero-overlay {
            position: absolute;
            z-index: 2;
            left: 0;
            bottom: 0;
            width: 100%;
            padding: 80px 55px 45px;
            color: white;
            background: linear-gradient(
                transparent,
                rgba(0,0,0,.75)
            );
        }

        .hero-title {
            font-size: 38px;
            font-weight: 700;
            margin-bottom: 10px;
        }

        .hero-description {
            font-size: 17px;
            max-width: 650px;
            line-height: 1.6;
        }

        /* =====================================================
           WELCOME
        ===================================================== */

        .welcome-section {
            max-width: 950px;
            margin: auto;
            padding: 65px 20px 35px;
            text-align: center;
        }

        .welcome-badge,
        .candidate-badge {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            padding: 7px 16px;
            border-radius: 50px;
            font-size: 13px;
            font-weight: 600;
            text-transform: uppercase;
            letter-spacing: 1px;
        }

        .welcome-badge {
            background: rgba(37,99,235,.10);
            color: #2563eb;
            margin-bottom: 16px;
        }

        .welcome-section h1 {
            font-size: 38px;
            font-weight: 750;
            color: #0f172a;
            margin-bottom: 15px;
        }

        .section-divider {
            width: 60px;
            height: 4px;
            margin: 0 auto 18px;
            border-radius: 20px;
            background: #2563eb;
        }

        .welcome-section p {
            max-width: 720px;
            margin: auto;
            color: #64748b;
            font-size: 17px;
            line-height: 1.7;
        }

        /* =====================================================
           CANDIDATES
        ===================================================== */

        .candidate-section {
            max-width: 1200px;
            margin: auto;
            padding: 20px 15px 65px;
        }

        .candidate-heading {
            text-align: center;
            margin-bottom: 30px;
        }

        .candidate-badge {
            background: rgba(16,185,129,.10);
            color: #059669;
            margin-bottom: 12px;
        }

        .candidate-heading h2 {
            font-size: 32px;
            font-weight: 750;
            color: #0f172a;
            margin-bottom: 8px;
        }

        .candidate-heading p {
            color: #64748b;
        }

        /* =====================================================
           CANDIDATE CAROUSEL
        ===================================================== */

        .candidate-carousel {
            position: relative;
            border-radius: 22px;
            overflow: hidden;
            padding: 10px 70px 55px;
            background: linear-gradient(
                135deg,
                #f8fafc,
                #eef2ff
            );
            box-shadow:
                0 10px 35px rgba(15,23,42,.08);
        }

        .candidate-card {
            max-width: 430px;
            min-height: 390px;
            margin: 10px auto;
            padding: 30px;
            text-align: center;
            background: white;
            border: 1px solid #e2e8f0;
            border-radius: 20px;
            box-shadow:
                0 8px 25px rgba(15,23,42,.08);
        }

        .candidate-image-wrapper {
            width: 125px;
            height: 125px;
            margin: 0 auto 20px;
            padding: 5px;
            border-radius: 50%;
            background: linear-gradient(
                135deg,
                #2563eb,
                #06b6d4
            );
        }

        .candidate-image {
            width: 100%;
            height: 100%;
            object-fit: cover;
            border-radius: 50%;
            border: 4px solid white;
            background: #f1f5f9;
        }

        .candidate-name {
            font-size: 23px;
            font-weight: 700;
            color: #0f172a;
            margin-bottom: 12px;
        }

        .candidate-info {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 8px;
            margin-bottom: 20px;
        }

        .candidate-tag {
            display: inline-flex;
            align-items: center;
            gap: 5px;
            padding: 6px 11px;
            border-radius: 50px;
            background: #f1f5f9;
            color: #475569;
            font-size: 12px;
            font-weight: 600;
        }

        .candidate-details {
            border-top: 1px solid #e2e8f0;
            padding-top: 18px;
            text-align: left;
        }

        .candidate-detail-row {
            display: flex;
            justify-content: space-between;
            padding: 7px 0;
            font-size: 14px;
        }

        .candidate-detail-label {
            color: #64748b;
        }

        .candidate-detail-value {
            color: #0f172a;
            font-weight: 600;
            text-align: right;
        }

        /* =====================================================
           CANDIDATE CONTROLS
        ===================================================== */

        #candidateCarousel .carousel-control-prev,
        #candidateCarousel .carousel-control-next {

            position: absolute;

            top: 50%;

            width: 50px;
            height: 50px;

            margin-top: -25px;

            border: none;

            border-radius: 50%;

            background: #2563eb;

            opacity: 1;

            z-index: 20;

            cursor: pointer;

            display: flex;

            align-items: center;

            justify-content: center;
        }

        #candidateCarousel .carousel-control-prev {
            left: 15px;
        }

        #candidateCarousel .carousel-control-next {
            right: 15px;
        }

        #candidateCarousel .carousel-control-prev:hover,
        #candidateCarousel .carousel-control-next:hover {
            background: #1d4ed8;
        }

        #candidateCarousel .carousel-control-prev-icon,
        #candidateCarousel .carousel-control-next-icon {
            width: 22px;
            height: 22px;
        }

        /* =====================================================
           CANDIDATE INDICATORS
        ===================================================== */

        #candidateCarousel .carousel-indicators {
            position: absolute;
            bottom: 10px;
            left: 0;
            right: 0;
            z-index: 20;
            display: flex;
            justify-content: center;
            margin: 0;
        }

        #candidateCarousel .carousel-indicators button {
            width: 25px;
            height: 4px;
            border: 0;
            border-radius: 10px;
            margin: 0 4px;
            background: #94a3b8;
        }

        /* =====================================================
           NO CANDIDATES
        ===================================================== */

        .no-candidates {
            min-height: 280px;
            display: flex;
            align-items: center;
            justify-content: center;
            text-align: center;
            border-radius: 22px;
            background: #f8fafc;
        }

        .no-candidates-content {
            padding: 40px;
        }

        .no-candidates-content i {
            font-size: 50px;
            color: #94a3b8;
        }

        .no-candidates-content h3 {
            color: #0f172a;
            font-weight: 700;
        }

        .no-candidates-content p {
            color: #64748b;
        }

        /* =====================================================
           FEATURE CARDS
        ===================================================== */

        .feature-section {
            max-width: 1200px;
            margin: auto;
            padding: 20px 15px 70px;
        }

        .feature-card {
            position: relative;
            height: 100%;
            padding: 35px 28px 30px;
            text-align: center;
            background: white;
            border: 1px solid #e2e8f0;
            border-radius: 20px;
            box-shadow:
                0 8px 25px rgba(15,23,42,.07);
            transition: .3s;
        }

        .feature-card:hover {
            transform: translateY(-8px);
            box-shadow:
                0 18px 40px rgba(15,23,42,.14);
        }

        .feature-icon {
            width: 72px;
            height: 72px;
            margin: 0 auto 20px;
            display: flex;
            align-items: center;
            justify-content: center;
            border-radius: 18px;
            background: #eff6ff;
            color: #2563eb;
            font-size: 30px;
        }

        .feature-card h3 {
            font-size: 20px;
            font-weight: 700;
            color: #0f172a;
        }

        .feature-card p {
            min-height: 52px;
            color: #64748b;
            font-size: 14px;
            line-height: 1.6;
        }

        .feature-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            min-width: 145px;
            padding: 10px 20px;
            border-radius: 9px;
            font-weight: 600;
        }

        /* =====================================================
           RESPONSIVE
        ===================================================== */

        @media (max-width: 768px) {

            .hero-slide {
                height: 330px;
            }

            .hero-overlay {
                padding: 50px 25px 25px;
            }

            .hero-title {
                font-size: 27px;
            }

            .candidate-carousel {
                padding-left: 55px;
                padding-right: 55px;
            }

            #candidateCarousel .carousel-control-prev {
                left: 8px;
            }

            #candidateCarousel .carousel-control-next {
                right: 8px;
            }

            .welcome-section h1 {
                font-size: 28px;
            }
        }

        @media (max-width: 480px) {

            .hero-slide {
                height: 245px;
            }

            .candidate-carousel {
                padding-left: 45px;
                padding-right: 45px;
            }

            .candidate-card {
                padding: 25px 20px;
            }

            .candidate-image-wrapper {
                width: 105px;
                height: 105px;
            }

            .candidate-name {
                font-size: 20px;
            }

            #candidateCarousel .carousel-control-prev,
            #candidateCarousel .carousel-control-next {
                width: 40px;
                height: 40px;
                margin-top: -20px;
            }
        }

    </style>


    <div class="home-page">


        <!-- =================================================
             BANNER CAROUSEL
        ================================================== -->

        <section class="hero-section">

            <asp:Panel
                ID="pnlCarousel"
                runat="server"
                CssClass="hero-carousel carousel slide"
                ClientIDMode="Static"
                data-bs-ride="carousel"
                data-bs-interval="5000">

                <asp:Literal
                    ID="litIndicators"
                    runat="server" />

                <div class="carousel-inner">

                    <asp:Literal
                        ID="litSlides"
                        runat="server" />

                </div>

                <button
                    class="carousel-control-prev"
                    type="button"
                    data-bs-target="#pnlCarousel"
                    data-bs-slide="prev">

                    <span class="carousel-control-prev-icon"></span>

                    <span class="visually-hidden">
                        Previous
                    </span>

                </button>

                <button
                    class="carousel-control-next"
                    type="button"
                    data-bs-target="#pnlCarousel"
                    data-bs-slide="next">

                    <span class="carousel-control-next-icon"></span>

                    <span class="visually-hidden">
                        Next
                    </span>

                </button>

            </asp:Panel>


            <asp:Panel
                ID="pnlNoBanner"
                runat="server"
                CssClass="no-banner"
                Visible="false">

                <div class="no-banner-content">

                    <i class="bi bi-images"></i>

                    <h2>
                        Welcome to Student Registration System
                    </h2>

                    <p>
                        No active banners are currently available.
                    </p>

                </div>

            </asp:Panel>

        </section>


        <!-- =================================================
             WELCOME
        ================================================== -->

        <section class="welcome-section">

            <div class="welcome-badge">

                <i class="bi bi-mortarboard-fill"></i>

                Student Management Portal

            </div>

            <h1>
                Welcome to Student Registration System
            </h1>

            <div class="section-divider"></div>

            <p>
                A modern and convenient platform for student
                registration, information management and
                accessing essential student services through
                a single centralized system.
            </p>

        </section>


        <!-- =================================================
             ACTIVE CANDIDATES
        ================================================== -->

        <section class="candidate-section">

            <div class="candidate-heading">

                <div class="candidate-badge">

                    <i class="bi bi-person-check-fill"></i>

                    Registered Candidates

                </div>

                <h2>
                    Our Active Students
                </h2>

                <p>
                    Meet the registered and approved students
                    currently active in the system.
                </p>

            </div>


            <!-- =================================================
                 CANDIDATE CAROUSEL
            ================================================== -->

            <asp:Panel
                ID="pnlCandidateCarousel"
                runat="server"
                ClientIDMode="Static"
                CssClass="candidate-carousel carousel slide"
                data-bs-ride="carousel"
                data-bs-interval="4500">

                <asp:Literal
                    ID="litCandidateIndicators"
                    runat="server" />

                <div class="carousel-inner">

                    <asp:Literal
                        ID="litCandidateSlides"
                        runat="server" />

                </div>


                <!-- PREVIOUS -->

                <button
                    type="button"
                    class="carousel-control-prev"
                    data-bs-target="#pnlCandidateCarousel"
                    data-bs-slide="prev">

                    <span class="carousel-control-prev-icon"></span>

                    <span class="visually-hidden">
                        Previous
                    </span>

                </button>


                <!-- NEXT -->

                <button
                    type="button"
                    class="carousel-control-next"
                    data-bs-target="#pnlCandidateCarousel"
                    data-bs-slide="next">

                    <span class="carousel-control-next-icon"></span>

                    <span class="visually-hidden">
                        Next
                    </span>

                </button>

            </asp:Panel>


            <!-- =================================================
                 NO CANDIDATES
            ================================================== -->

            <asp:Panel
                ID="pnlNoCandidates"
                runat="server"
                CssClass="no-candidates"
                Visible="false">

                <div class="no-candidates-content">

                    <i class="bi bi-people"></i>

                    <h3>
                        No Active Candidates
                    </h3>

                    <p>
                        There are currently no registered and
                        approved active candidates to display.
                    </p>

                </div>

            </asp:Panel>

        </section>


        <!-- =================================================
             FEATURE CARDS
        ================================================== -->

        <section class="feature-section">

            <div class="row g-4">


                <div class="col-xl-3 col-lg-6 col-md-6">

                    <div class="feature-card">

                        <div class="feature-icon">
                            <i class="bi bi-person-plus-fill"></i>
                        </div>

                        <h3>
                            Student Registration
                        </h3>

                        <p>
                            Register as a student and securely
                            submit your required information.
                        </p>

                        <a
                            href="Registration.aspx"
                            class="btn btn-primary feature-btn">

                            <i class="bi bi-arrow-right"></i>

                            Register Now

                        </a>

                    </div>

                </div>


                <div class="col-xl-3 col-lg-6 col-md-6">

                    <div class="feature-card">

                        <div class="feature-icon">
                            <i class="bi bi-people-fill"></i>
                        </div>

                        <h3>
                            View Students
                        </h3>

                        <p>
                            Browse registered student information
                            available through the system.
                        </p>

                        <a
                            href="Students.aspx"
                            class="btn btn-success feature-btn">

                            <i class="bi bi-arrow-right"></i>

                            View Students

                        </a>

                    </div>

                </div>


                <div class="col-xl-3 col-lg-6 col-md-6">

                    <div class="feature-card">

                        <div class="feature-icon">
                            <i class="bi bi-person-lock"></i>
                        </div>

                        <h3>
                            Student Login
                        </h3>

                        <p>
                            Access your personal student dashboard
                            and account information.
                        </p>

                        <a
                            href="Login.aspx"
                            class="btn btn-info feature-btn">

                            <i class="bi bi-box-arrow-in-right"></i>

                            Student Login

                        </a>

                    </div>

                </div>


                <div class="col-xl-3 col-lg-6 col-md-6">

                    <div class="feature-card">

                        <div class="feature-icon">
                            <i class="bi bi-shield-lock-fill"></i>
                        </div>

                        <h3>
                            Admin Login
                        </h3>

                        <p>
                            Access the administration panel to
                            manage the student management system.
                        </p>

                        <a
                            href="AdminLogin.aspx"
                            class="btn btn-dark feature-btn">

                            <i class="bi bi-shield-check"></i>

                            Admin Login

                        </a>

                    </div>

                </div>

            </div>

        </section>

    </div>

</asp:Content>