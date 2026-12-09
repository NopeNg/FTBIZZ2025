var timeLeft = 0;
var elem = $("#Timer");
var timerId = null;
var SignInMsgId = "";
const isgoogle2FA = window.isgoogle2FA;
window.isRedirect = undefined;
//window.ftsvn = $.connection.FtsvnHub;
//import db_indexed from "../JsBase/db_indexed.js";

//var SignIn = {
//    Init: async function () {
//        $("#chkremember").change(function () {
//            localStorage.setItem("rememberme", this.checked ? 1 : 0);
//        });
//        if (localStorage.rememberme == 1) {
//            $("#chkremember").attr("checked", true);
//        }
//        else {
//            $("#chkremember").attr("checked", false);
//        }
//        if (window.is_remember && localStorage.rememberme == 1) {
//            let dbo = new db_indexed("dbo_remember");
//            dbo.open().then(async function (e) {
//                try {
//                    const ussasad = await dbo.get("ussasad");
//                    const us = await dbo.decryptMessage(ussasad.key, ussasad.iv, ussasad.ciphertext);
//                    if (us) $("#txtuserid").val(us);
//                } catch (ex) { };
//                try {
//                    const kskkamak = await dbo.get("kskkamak");
//                    const pa = await dbo.decryptMessage(kskkamak.key, kskkamak.iv, kskkamak.ciphertext);
//                    if (pa) $("#txtpassword").val(pa);
//                } catch (ex) { };

//            }, function (ex) { });
//        }
//    },
//    sendMailAdmin: function () {
//        return new Promise((resolve, reject) => {
//            let TypeDevice = Initpc();
//            //let Browser = InitBrowsers();
//            if (kendo.support.mobileOS) {
//                TypeDevice = InitMobile();
//            }
//            $.ajax({
//                url: "/Login/SendMailAdmin/",
//                data: {
//                    __RequestVerificationToken: $("[name='__RequestVerificationToken']").val(),
//                    UserId: $("#txt_SendUserID").val(),
//                    TypeDevice: TypeDevice,
//                    Language: localStorage.lang
//                },
//                cache: false,
//                type: "POST",
//                dataType: "json",
//                success: function (rs) {
//                    if (rs.ID !== 0) {
//                        let content = rs.MSG;
//                        try {
//                            if ($("#" + content).length === 1) {
//                                content = $("#" + content).text();
//                                if (rs.DATA)
//                                    content = content + ": " + rs.DATA;
//                            }
//                        }
//                        catch (ex) { }
//                        $("#lblMessageAdmin").text(content);
//                        reject(content);
//                    }
//                    else {
//                        resolve(rs)
//                    }
//                },
//                error: function (xhr, ajax, err) {
//                    $("#lblMessageAdmin").text(xhr.responseText);
//                    reject(xhr.responseText);
//                }
//            });
//        });
//    },
//    sendotp: function (value) {
//        let boolen = false;
//        SignInMsgId = (value && value.TemplateId) ? value.TemplateId : "";
//        $.ajax({
//            url: "/Login/SendOTP/",
//            data: {
//                __RequestVerificationToken: $("[name='__RequestVerificationToken']").val(),
//                UserId: $("#txtuserid").val(),
//                Language: localStorage.lang,
//                TemplateId: SignInMsgId
//            },
//            cache: false,
//            type: "POST",
//            async: false,
//            success: function (data) {
//                boolen = true;
//            },
//            error: function (reponse) {
//                boolen = false;
//            }
//        });
//        return boolen;
//    },
//    countdown: function () {
//        if (timeLeft == -1) {
//            clearTimeout(timerId);
//            $("#lblMessageStt").text("Request Time Out !");
//            if (SignInMsgId === "EMAIL_SEND_OTP_SIGN_IN") {
//                window.isRedirect = 0;
//            }
//        } else {
//            elem.text(timeLeft.toString() + ' s');
//            timeLeft--;
//        }
//    },
//    placeholder: function (ds) {
//        if (ds && ds["Portal.Login"]) {
//            const rs = ds["Portal.Login"];
//            if (rs.pla_user) {
//                $("#txtuserid").attr("placeholder", rs.pla_user);
//                $("#txt_SendUserID").attr("placeholder", rs.pla_user);
//            }
//            if (rs.pla_password)
//                $("#txtpassword").attr("placeholder", rs.pla_password);
//        }
//    },
//    redirect: function (data) {
//        let router = "../Portal/Index";
//        if (sessionStorage.DEFAULT_GUI && sessionStorage.DEFAULT_GUI === "0")
//            router = "/" + localStorage.HOME_PAGE;
//        if ($.fn.isRouter(sessionStorage.RawUrl) && sessionStorage.RawUrl != "")
//            router = sessionStorage.RawUrl;
//        window.location.href = $.fn.Decode(router);
//    },
//    SetSessionCaptcha: function (data) {
//        return new Promise(async (resolve, reject) => {
//            $.ajax({
//                //async: false,
//                method: "POST",
//                url: "/System/SetSessionCapCha"
//            })
//            .done((rs) => {
//                resolve(true);
//            })
//            .fail((xhr) => {
//                reject(false)
//            });
//        });
//    },
//    SetSessionDevice: function (data) {
//        return new Promise(async (resolve, reject) => {
//            $.ajax({
//                //async: false,
//                method: "POST",
//                url: "/System/SetSessionKeyDevice"
//            })
//            .done((rs) => {
//                resolve(true);
//            })
//            .fail((ex) => {
//                reject(false);
//            });
//        });
//    },
//    slidercaptcha: function () {
//        /* kiểm tra mã captcha */
//        let d = $.Deferred();
//        var is_false = 0;
//        $("#frmcapcha").css("display", "block");
//        $("#formLogin").css("display", "none");
//        $("#lblMessageCapcha").text($("#msg_MessageCapcha").text() + sessionStorage.NUM_FALSE_CAPCHA);
//        var captcha = sliderCaptcha({
//            id: "captcha",
//            repeatIcon: 'fa fa-repeat',
//            width: 300,
//            height: 220,
//            onSuccess: function () {
//                d.resolve(true);
//            },
//            onFail: function () {
//                is_false++;
//                let intOutCapcha = parseInt(sessionStorage.NUM_FALSE_CAPCHA);
//                $("#lblMessageCapcha").text($("#msg_MessageCapcha").text() + (intOutCapcha - is_false));
//                if (is_false >= intOutCapcha) {
//                    let msg = $("#err_Captcha").text() + intOutCapcha;
//                    kendo.confirm(msg).then(function () {
//                        SignIn.resetUser(false);
//                    }, function () {
//                        SignIn.resetUser(false);
//                    });
//                    d.reject(false);
//                }
//            }
//        });
//        return d.promise();
//    },
//    checkDevice: function (data) {
//        return new Promise(async (resolve, reject) => {
//            /* Kiểm tra thiết bị */
//            let Browser = InitBrowsers();
//            let TypeDevice = Initpc();
//            let DeviceId = localStorage.getItem('keyDevice');
//            if (kendo.support.mobileOS) {
//                TypeDevice = InitMobile();
//            }
//            if (localStorage.deviceId && localStorage.typeDevice && localStorage.nameDevice) {
//                DeviceId = localStorage.deviceId;
//                TypeDevice = localStorage.typeDevice;
//                Browser = localStorage.nameDevice;
//            }
//            if (DeviceId === undefined || DeviceId === null || DeviceId === "") {
//                DeviceId = GenerateRandomChar(20);
//                localStorage.setItem("keyDevice", DeviceId);
//            }
//            $("#frmcapcha").css("display", "none");

//            kendo.ui.progress($("#page"), true);
//            $.post("/Sec_User_Device/CheckUserDeivce",
//                {
//                    DeviceId: DeviceId
//                })
//                .done((rs) => {
//                    kendo.ui.progress($("#page"), false);
//                    try {
//                        rs = JSON.parse(rs);
//                        rs.DeviceId = DeviceId;
//                        rs.TypeDevice = TypeDevice;
//                        rs.Browser = Browser;
//                        resolve(rs);
//                    } catch (jex) {
//                        reject(jex);
//                    }
//                })
//                .fail((ex) => {
//                    kendo.ui.progress($("#page"), false);
//                    reject(ex);
//                });
//        });
//    },
//    addDevice: function (DeviceId, TypeDevice, Browser) {
//        kendo.ui.progress($("#page"), true);
//        kendo.confirm($("#msg_ex_2").text()).then(function () {
//            $.post("/Sec_User_Device/AddUserDevice",
//                {
//                    DeviceId: DeviceId,
//                    TypeDevice: TypeDevice,
//                    Browser: Browser
//                },
//                function (rs) {
//                    kendo.ui.progress($("#page"), true);
//                    if (rs.EXCEPTION_ID == 0) {
//                        kendo.alert($("#msg_checkEmail").text());
//                    }
//                    else {
//                        kendo.alert(rs.EXCEPTION_MESSAGE);
//                    }
//                    setTimeout(function () {
//                        SignIn.resetUser(false);
//                    }, 5000);
//                },
//                "json");
//        }, function () {
//            SignIn.resetUser(false)
//        });
//    },
//    checkAccount: async function () {
//        let userid = $("#txtuserid").val();
//        let password = $("#txtpassword").val();
//        let CheckDomain = !!$("#txtCheckLogin").val();
//        //Check empty user & pass
//        if (userid.length == 0 || password.length == 0) {
//            $("#lblMessage").text($("#err_1").text());
//            return;
//        }
//        kendo.ui.progress($("#page"), true);
//        if (window.is_remember && localStorage.rememberme == 1) {
//            let dbo = new db_indexed("dbo_remember");
//            try {
//                let rs = await dbo.open();
//                if (rs) {
//                    let isdel = await dbo.delkeydevice();
//                    if (isdel) {
//                        let isadd = await dbo.addkeydevice(userid, password, localStorage.keyDevice);
//                    }
//                }
//            } catch (ex) {}
//        }
//        else {
//            localStorage.setItem("rememberme", 0);
//        }

//        $.ajax({
//            url: "/Login/Login/",
//            data: { UserId: userid, Password: password, Language: localStorage.lang, CheckDomain: CheckDomain },
//            cache: false,
//            type: "POST",
//            dataType: "json",
//            success: async function (data) {
//                kendo.ui.progress($("#page"), false); //End Progress
//                if (data.EXCEPTION_ID == 0) {
//                    if (sessionStorage.getItem("NAVIGATION") != null && sessionStorage.getItem("NAVIGATION") != "") {
//                        window.location.href = sessionStorage.getItem("NAVIGATION");
//                        sessionStorage.removeItem('NAVIGATION');
//                    }
//                    else {
//                        let page = $.fn.Request("Page");
//                        let prkey = $.fn.Request("Pr_Key");
//                        if (page !== "" && page !== null) {
//                            window.location.href = ".." + page + ((prkey !== "" && prkey != null) ? ("?Pr_key=" + prkey) : "");
//                        }
//                        else {
//                            if (sessionStorage.IS_CHECK_LOGIN_OTP == "1") {
//                                /* Có sử dụng mã OTP */
//                                try {
//                                    window.isRedirect = undefined;
//                                    var sendScc = SignIn.sendotp({ TemplateId: "EMAIL_SEND_OTP_SIGN_IN" });
//                                    if (sendScc === true) {
//                                        $("#formLogin").hide();
//                                        $("#frmOTP").show();
//                                        $("#inputOTP").val("");
//                                        $("#lblMessageStt").text("");
//                                        clearTimeout(timerId);
//                                        timeLeft = Number(sessionStorage.getItem("Timeout"));
//                                        timerId = setInterval(function () { SignIn.countdown(); }, 1000);
//                                        if (localStorage.lang == "VN") {
//                                            $("#lblMessageStt").text("Gửi OTP thành công !");
//                                        }
//                                        else {
//                                            $("#lblMessageStt").text("Send OTP Successful !");
//                                        }
//                                        let rsverify = await new Promise(function (resolve, reject) {
//                                            Delay("isRedirect", function (func) {
//                                                resolve(isRedirect);
//                                            });
//                                        });
//                                        if (rsverify != 1) { return $("#Previous").click(); }
//                                    }
//                                    else { return; }
//                                } catch (otpex) { return; }
//                            }
//                            if (sessionStorage.IS_CHECK_LOGIN_CAPTCHA == "1") {
//                                /* Có sử dụng mã captcha */
//                                try {
//                                    let rs = await SignIn.slidercaptcha();
//                                    if (rs) {
//                                        try {
//                                            let isSetCap = await SignIn.SetSessionCaptcha(data);
//                                            if (isSetCap) {}
//                                        } catch (capex) { return; }
//                                    }
//                                } catch (sliex) { return; }
//                            }
//                            if (sessionStorage.IS_CHECK_LOGIN_KEY_MAC == "1") {
//                                /* Có kiểm tra thiết bị đăng nhập */
//                                sessionStorage.setItem('ClearDevice', true);
//                                try {
//                                    let rs = await SignIn.checkDevice(data);
//                                    if (rs) {
//                                        if (rs.EXCEPTION_ID == 0) {
//                                            try {
//                                                let isSetDevice = await SignIn.SetSessionDevice(data);
//                                                if (isSetDevice) { }

//                                            } catch (sdex) { return; }
//                                        }
//                                        else if (rs.EXCEPTION_ID == 1) {
//                                            /* key chưa kích hoạt */
//                                            alert($("#msg_ex_1").text());
//                                            setTimeout(function () {
//                                                SignIn.resetUser(false);
//                                            }, 1000);
//                                            return;
//                                        }
//                                        else if (rs.EXCEPTION_ID == 2) {
//                                            /* tạo key mới */
//                                            SignIn.addDevice(rs.DeviceId, rs.TypeDevice, rs.Browser);
//                                            return;
//                                        }
//                                        else if (rs.EXCEPTION_ID == 3) {
//                                            /* Số lượng thiết bị vượt quá giới hạn */
//                                            alert($("#msg_ex_3").text());
//                                            SignIn.resetUser(false);
//                                            setTimeout(function () {
//                                                SignIn.resetUser(false);
//                                            }, 1000);
//                                            return;
//                                        }
//                                    }
//                                } catch (dex) {
//                                    return;
//                                }
//                            }
//                            if (isgoogle2FA) {
//                                if (data && data.Auth2FAModel &&
//                                    data.Auth2FAModel.QrCodeSetupImageUrl != undefined &&
//                                    data.Auth2FAModel.QrCodeSetupImageUrl != null &&
//                                    data.Auth2FAModel.QrCodeSetupImageUrl != "") {
//                                    accordionAuth2FA.style.display = "block";
//                                    imgAuth2FA.src = data.Auth2FAModel.QrCodeSetupImageUrl;
//                                    qr_Account.value = data.Auth2FAModel.Account;
//                                    qr_ManualEntryKey.value = data.Auth2FAModel.ManualEntryKey;
//                                }
//                                else {
//                                    accordionAuth2FA.style.display = "none";
//                                }
//                                formLogin.style.display = "none";
//                                frmAuth2FA.style.display = "block";
//                                return;
//                            }
//                            /* Sau khi ktra captcha, device, auth thì chuyển hướng đến trang chủ */
//                            SignIn.redirect(data);
//                        }
//                    }
//                } else {
//                    $("#lblMessage").text($("#" + data.EXCEPTION_MESSAGE).text());
//                }
//            },
//            error: function (reponse) {
//                kendo.ui.progress($("#page"), false); //End Progress
//                alert("error : " + reponse.responseText);
//            }
//        });
//    },
//    resetUser: function (isCheckAccount = true) {
//        /* 2 user trùng trình duyệt trên thiết bị thì đăng xuất tất cả và đăng nhập lại */
//        $.post("/Login/Logout", function (data) {
//            if (data == "True") {
//                $.post('/Share/ChangeLanguage', { lang: localStorage.lang }, (lang) => {
//                    if (isCheckAccount) {
//                        SignIn.checkAccount();
//                    }
//                    else {
//                        window.location.reload();
//                    }
//                }, "text");
//            }
//        });
//    },
//    verifyOTP: function () {
//        return new Promise((resolve, reject) => {
//            if (timeLeft == -1) {
//                clearTimeout(timerId);
//                $("#lblMessageStt").text("Request Time Out !");
//                return reject($("#lblMessageStt").text());
//            }
//            var otp = $("#inputOTP").val();
//            kendo.ui.progress($("#page"), true)
//            $.ajax({
//                url: "/Login/VerifyOTP/",
//                data: {
//                    __RequestVerificationToken: $("[name='__RequestVerificationToken']").val(),
//                    Otp: otp,
//                    UserId: $("#txtuserid").val(),
//                    Language: localStorage.lang
//                },
//                cache: false,
//                type: "POST",
//                dataType: "json",
//                success: function (rs) {
//                    kendo.ui.progress($("#page"), false);
//                    if (rs.ID != 0) {
//                        $("#lblMessageStt").text(rs.MSG);
//                    }
//                    else {
//                        clearTimeout(timerId);
//                        $("#lblMessageStt").text(rs.MSG);
//                    }
//                    resolve(rs);
//                },
//                error: function (reponse) {
//                    kendo.ui.progress($("#page"), false);
//                    $("#lblMessageStt").text(reponse);
//                    reject(reponse);
//                }
//            });
//        });
//    },
//    verifyAuth2FA: function () {
//        return new Promise((resolve, reject) => {
//            lblMessageAuth2FA.innerText = "";
//            $.ajax({
//                url: "/Login/VerifyAuth2FA/",
//                data: {
//                    __RequestVerificationToken: $("[name='__RequestVerificationToken']").val(),
//                    CodeDigit: $("#txtCodeDigit").val(),
//                },
//                cache: false,
//                type: "POST",
//                dataType: 'json',
//                success: function (rs, status, xhr) {
//                    if (rs && rs.ID != 0) {
//                        let content = rs.MSG;
//                        try {
//                            if ($("#" + content).length === 1) {
//                                content = $("#" + content).text();
//                            }
//                        } catch (ex) { }
//                        if (rs.DATA) {
//                            content = content + ": " + rs.DATA;
//                        }
//                        lblMessageAuth2FA.innerText = content
//                        reject(rs);
//                    }
//                    resolve(rs);
//                },
//                error: function (xhr) {
//                    let rs = xhr.responseJSON;
//                    if (rs && rs.ID != 0) {
//                        let content = rs.MSG;
//                        try {
//                            if ($("#" + content).length === 1) {
//                                content = $("#" + content).text();
//                            }
//                        } catch (ex) { }
//                        if (rs.DATA) {
//                            content = content + ": " + rs.DATA;
//                        }
//                        lblMessageAuth2FA.innerText = content;
//                    }
//                    reject(xhr);
//                }
//            });
//        });
//    },
//    signalRFtsvn: function () {
//        let userid = $("#txtuserid").val();
//        ftsvn.connection.qs = { 'id': localStorage.getItem('id'), 'user': userid, 'employee': "", 'platform': window.navigator.platform };
//        // register online user at the very begining of the page
//        // Start the connection.

//        //$.connection.hub.logging = true;
//        $.connection.hub.start({ pingInterval: null })
//            .done(function () {
//                // Call the Send method on the hub. 
//                const connectionId = $.connection.hub.id;
//                ftsvn.server.sycnUsers(userid, localStorage.getItem('id'))
//                    .done(function (flag) {
//                        if (flag == 1) {
//                            setTimeout(function () { SignIn.resetUser(); }, 1000);
//                        }
//                        else {
//                            SignIn.resetUser();
//                        }
                        
//                    });
//            })
//            .fail(function () { });

//        $.connection.hub.disconnected(function () {
//            setTimeout(function () {
//                $.connection.hub.start({ pingInterval: null });
//            }, 1000);
//        });
//    },
//};
var customize = {
    node: "LoginPage",
    Init: function () {
        if (window && window.navigator && window.navigator.userAgent) {
            if (window.navigator.userAgent.toLowerCase().indexOf(" zalo ") != -1 ||
                window.navigator.userAgent.toLowerCase().indexOf(" zalotheme") != -1) {
                alert("The website is not supported on Zalo, please reopen it with Safari or Chrome browser. \n\r Trang web không được hỗ trợ trên zalo, vui lòng mở lại bằng trình duyệt safari hoặc chrome.");
                window.location.href = "about:blank";
            }
        }

        let node = this.node;
        /* load file json, khởi tạo */
        this.getlogo().done(function (rs) {            
            if (rs && rs[node]) {
                const json = rs[node];

                /* logo normal */
                let bien0 = "logo-login";
                if (json[bien0] !== undefined && json[bien0] !== null) {
                    json[bien0] = JSON.parse(json[bien0]);
                    $("." + bien0).each(function () {
                        if (json[bien0]["src"]) {
                            $(this).attr("src", json[bien0]["src"]);
                        }
                        if (json[bien0]["width"]) {
                            $(this).css("width", json[bien0]["width"]);
                        }
                        if (json[bien0]["height"]) {
                            $(this).css("height", json[bien0]["height"]);
                        }
                    });
                    let $prLogoLogin = $("#preview-" + bien0);
                    if (json[bien0]["src"]) {
                        $prLogoLogin.attr("src", json[bien0]["src"]);
                    }
                    if (json[bien0]["width"]) {
                        $prLogoLogin.css("width", `calc(${json[bien0]["width"]} + 8px)`);
                    }
                    if (json[bien0]["height"]) {
                        $prLogoLogin.css("height", `calc(${json[bien0]["height"]} + 8px)`);
                    }
                }

                /* logo icon - favicon */
                let bien1 = "logo-icon";
                if (json[bien1] !== undefined && json[bien1] !== null) {
                    json[bien1] = JSON.parse(json[bien1]);
                    $("." + bien1).each(function () {
                        if (json[bien1]["href"]) {
                            localStorage["logo-icon"] = json[bien1]["href"];
                            $(this).attr("href", json[bien1]["href"]);
                        }
                    });
                    let $prLogoLogin = $("#preview-" + bien1);
                    if (json[bien1]["href"]) {
                        $prLogoLogin.attr("src", json[bien1]["href"]);
                    }
                }

                /* background - logo */
                let bien3 = "login-bg1";
                if (json[bien3] !== undefined && json[bien3] !== null) {
                    json[bien3] = JSON.parse(json[bien3]);
                    if (json[bien3]) {
                        if (json[bien3]["background-image"]) {
                            $("." + bien3).css("background-image", json[bien3]["background-image"]);
                        }
                        if (json[bien3]["--bgcolor"]) {
                            $("." + bien3).css("--bgcolor", json[bien3]["--bgcolor"]);
                            $("#bg-color-login").val(json[bien3]["--bgcolor"]);
                        }
                        if (json[bien3]["--alpha"]) {
                            $("." + bien3).css("--alpha", json[bien3]["--alpha"]);
                            $("#bg-alpha-login").val(json[bien3]["--alpha"]);
                        }
                        if (json[bien3]["--bdfilter"]) {
                            $("." + bien3).css("--bdfilter", json[bien3]["--bdfilter"]);
                            $("#bg-bdfilter-login").val(json[bien3]["--bdfilter"].replace("px",""));
                        }
                    }
                }
            }
            customize.eventlistener();
        })

        document.getElementById("btnLoginCustomize").addEventListener("click", function () { customize.checkpermission(); });
    },
    eventlistener: function () {
        /* logo login */
        $("#logo-login").change(function () {
            customize.synclogo("#logo-login", "#preview-logo-login", ".logo-login");
        });
        $("#preview-logo-login")
            .resizable({
                resize: function (e, ui) {
                    const el = $(ui.originalElement).clone();
                    el.removeClass();
                    el.removeAttr("id");
                    $(".logo-login").each(function () {
                        $(this).css("width", el.width());
                        $(this).css("height", el.height());
                    });
                },
                stop: function (e, ui) {
                    customize.setlogo();
                }
            });
        /* logo icon - favicon */
        $("#logo-icon").change(function () {
            customize.synclogo("#logo-icon", "#preview-logo-icon", ".logo-icon");
        });
        /* ảnh nền login */
        $("#bg-img-login").change(function () {
            customize.synclogo("#bg-img-login", "", ".login-bg1");
        });
        /* màu nền */
        $("#bg-color-login").change(function () {
            let rgba = HexToRGBA($("#bg-color-login").val(), $("#bg-alpha-login").val());
            $(".login-bg1").css("--bgcolor", rgba);
            customize.setlogo();
        });
        /* nền trong suốt */
        $("#bg-alpha-login").change(function () {
            let rgba = HexToRGBA($("#bg-color-login").val(), $("#bg-alpha-login").val());
            $(".login-bg1").css("--alpha", $("#bg-alpha-login").val());
            $(".login-bg1").css("--bgcolor", rgba);
            customize.setlogo();
        });
        /* Lọc, làm nhòe */
        $("#bg-bdfilter-login").change(function () {
            $(".login-bg1").css("--bdfilter", `${$(this).val()}px`);
            customize.setlogo();
        });
    },
    getlogo: function () {
        /* Lấy dữ liệu file json */
        let d = $.Deferred();
        //$.getJSON('/JsonFile/getJson',
        //    {
        //        hash: customize.node,
        //        langUrl: '../Widget/default/' + 'default.json'
        //    },
        //    function (rs) {
        //        d.resolve(rs);
        //    },
        //    function (x) { d.reject(x); }
        //);
        d.resolve(null);
        return d.promise();
    },
    setlogo: function () {
        /* Lưu dữ liệu file json */
        let json = {};
        let $bgimg = $($(".login-bg1")[0]).css("background-image");
        if ($bgimg.indexOf(location.origin) != -1) {
            $bgimg = $bgimg.replace(location.origin, "..");
        }
        json[customize.node] = {
            "logo-login": {
                "src": $($(".logo-login")[0]).attr("src"),
                "width": $($(".logo-login")[0]).css("width"),
                "height": $($(".logo-login")[0]).css("height")
            },
            "logo-icon": {
                "href": $($(".logo-icon")[0]).attr("href")
            },
            "login-bg1": {
                "background-image": $($(".login-bg1")[0]).css("background-image"),
                "--bgcolor": $($(".login-bg1")[0]).css("--bgcolor"),
                "--alpha": $($(".login-bg1")[0]).css("--alpha"),
                "--bdfilter": $($(".login-bg1")[0]).css("--bdfilter"),
            }
        };
        $.post('/JsonFile/UpdateJson',
            {
                hash: customize.node,
                langJS: JSON.stringify(json),
                langUrl: '../Widget/default/' + 'default.json'
            },
            function (response) {
                console.log(response);
            });
    },
    synclogo: function (input, preview, logo) {
        /* Tải lên logo từ máy tính*/
        let _files = document.querySelector(input).files;
        if (_files.length > 0) {
            let file = _files[0]
            if (file.size > 4 * 1024 * 1024) {
                alert("Cỡ ảnh không được quá 4MB!");
                return;
            }
            let formData = new FormData();
            formData.append("FILE", file);
            $.ajax({
                dataType: "json",
                url: "/Menu/UploadLogo",
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                success: function (data) {
                    if (data.EXCEPTION_ID !== 0) {
                        return alert(data.EXCEPTION_MESSAGE);
                    }
                    $(preview).attr("src", data.EXCEPTION_DATA);
                    $(logo).each(function () {
                        if (logo === ".logo-icon") {
                            $(this).attr("href", $(preview).attr("src"));
                        }
                        else if (logo === ".login-bg1"){
                            $(this).css("background-image", `url("${data.EXCEPTION_DATA}")`);
                        }
                        else
                        {
                            $(this).attr("src", $(preview).attr("src"));
                            $(this).css("width", $(preview).css("width"));
                            $(this).css("height", $(preview).css("height"));
                        }
                    });
                    customize.setlogo();
                }
            });
        }
    },
    checkpermission: function () {
        Permission(function (rs) {
            if (rs === "True") {
                let id = document.getElementById("dialog_Customize");
                let dl_customize = new bootstrap.Modal(id, { backdrop: "static" });
                dl_customize.show();
            }
        })
    }
}
customize.Init();
//SignIn.Init();

//$(document).keyup(function (e) {
//    if (e.keyCode == '13') {
//        if ($("#formLogin").css('display') == 'none' || $("#formLogin").css("visibility") == "hidden") {
//            if ($("#frmAuth2FA").css('display') != 'none') {
//                SignIn.verifyAuth2FA().then((rs) => { SignIn.redirect(); }, (ex) => { });
//            }
//            else
//            {

//            }
//        }
//        else
//        {
//            SignIn.signalRFtsvn();
//        }
//    }
//});
//$("#txtCodeDigit").bind("keyup keypress", function (e) {
//    let code = e.keyCode || e.which;
//    if (code == '13') {
//        if ($(this).val() == '') {
//            e.preventDefault();
//            return false;
//        }
//        else {
//            SignIn.verifyAuth2FA().then((rs) => { SignIn.redirect(); }, (ex) => { });
//        }
//    }
//}).on("input", function () {
//    let code = $(this).val();
//    if (code.length === 6 && /^\d+$/.test(code)) {
//        SignIn.verifyAuth2FA().then((rs) => { SignIn.redirect(); }, (ex) => { });
//    }
//});
//$("#txt_SendUserID").bind("keyup keypress", function (e) {
//    let code = e.keyCode || e.which;
//    if (code == '13') {
//        if ($(this).val() == '') {
//            e.preventDefault();
//            return false;
//        }
//        else {
//            SignIn.sendMailAdmin().then(function (rs) { }, function (ex) { });
//        }
//    }
//});
//$(document).ready(function () {
//    $("#btnSignIn").click(function () {
//        SignIn.signalRFtsvn();
//    });
//    $("#inputOTP").kendoMaskedTextBox({
//        mask: "& & & & & &"
//    });
//    $("#refresh").click(function () {
//        $("#inputOTP").val("");
//        $("#lblMessageStt").text("");
//        var userid = $("#txtuserid").val();
//        kendo.ui.progress($("#page"), true);
//        setTimeout(function () {
//            kendo.ui.progress($("#page"), false);
//            var sendScc = SignIn.sendotp({ TemplateId: (SignInMsgId === "EMAIL_SEND_OTP_SIGN_IN") ? "EMAIL_SEND_OTP_SIGN_IN" : "" });
//            if (sendScc === true) {
//                if (localStorage.lang == "VN") {
//                    $("#lblMessageStt").text("Gửi OTP thành công !");
//                }
//                else {
//                    $("#lblMessageStt").text("Send OTP Successful !");
//                }
//                clearTimeout(timerId);
//                timeLeft = Number(sessionStorage.getItem("Timeout"));
//                timerId = setInterval(function () { SignIn.countdown(); }, 1000);
//            }
//            else {
//                if (localStorage.lang == "VN") {
//                    $("#lblMessageStt").text("Gửi OTP thất bại !");
//                }
//                else {
//                    $("#lblMessageStt").text("Send OTP Fail !");
//                }
//                return;
//            }
//        }, 500);
//    })
//    $("#btnVerify").click(async function () {
//        if (timeLeft == -1) {
//            clearTimeout(timerId);
//            $("#lblMessageStt").text("Request Time Out !");
//            return;
//        }
//        var otp = $("#inputOTP").val();
        
//        if (SignInMsgId === "EMAIL_SEND_OTP_SIGN_IN") {
//            try {
//                let rs = await SignIn.verifyOTP();
//                if (rs.ID === 0) {
//                    window.isRedirect = 1;
//                }
//                else {
//                    window.isRedirect = 0;
//                }
//            } catch (ex) { window.isRedirect = 0; return  }
//        }
//        else {
//            kendo.ui.progress($("#page"), true);
//            $.ajax({
//                url: "/Login/CheckOPT/",
//                data: {
//                    __RequestVerificationToken: $("[name='__RequestVerificationToken']").val(),
//                    Otp: otp,
//                    UserId: $("#txtuserid").val(),
//                    Language: localStorage.lang
//                },
//                cache: false,
//                type: "POST",
//                dataType: "json",
//                success: function (data) {
//                    kendo.ui.progress($("#page"), false);
//                    if (data.ID != 0) {
//                        $("#lblMessageStt").text(data.MSG);
//                    }
//                    else {
//                        clearTimeout(timerId);
//                        $("#lblMessageStt").text(data.MSG);
//                    }
//                },
//                error: function (reponse) {
//                    kendo.ui.progress($("#page"), false);
//                    $("#lblMessageStt").text(reponse);
//                }
//            });
//        }
//    })
//    $("#Previous").click(function () {
//        $("#frmOTP").hide();
//        $("#formLogin").show();
//        window.isRedirect = 0;
//    });
//    $("#btnGoBack").click(function () {
//        $("#frmSendAdmin").hide();
//        $("#formLogin").show();
//    });
//    $("#btnForgot").click(function () {
//        if (sessionStorage.isForgotMailToAdmin == 1) {
//            $("#txt_SendUserID").val("");
//            $("#lblMessageAdmin").text("");
//            //Check empty user
//            if ($("#txtuserid").val().length == 0) {
//                $("#lblMessage").text($("#err_3").text());
//                return;
//            }
//            $("#formLogin").hide();
//            $("#frmSendAdmin").show();
//            $("#txt_SendUserID").val($("#txtuserid").val());
//        }
//        else {
//            $("#inputOTP").val("");
//            $("#lblMessageStt").text("");
//            //Check empty user
//            if ($("#txtuserid").val().length == 0) {
//                $("#lblMessage").text($("#err_3").text());
//                return;
//            }
//            kendo.ui.progress($("#page"), true);
//            setTimeout(function () {
//                var sendScc = SignIn.sendotp();
//                kendo.ui.progress($("#page"), false)
//                if (sendScc === true) {
//                    $("#formLogin").hide();
//                    $("#frmOTP").show();
//                    clearTimeout(timerId);
//                    timeLeft = Number(sessionStorage.getItem("Timeout"));
//                    timerId = setInterval(function () { SignIn.countdown(); }, 1000);
//                    if (localStorage.lang == "VN") {
//                        $("#lblMessageStt").text("Gửi OTP thành công !");
//                    }
//                    else {
//                        $("#lblMessageStt").text("Send OTP Successful !");
//                    }
//                }
//                else {
//                    if (localStorage.lang == "VN") {
//                        $("#lblMessage").text("Gửi OTP thất bại !");
//                    }
//                    else {
//                        $("#lblMessage").text("Send OTP Fail !");
//                    }
//                    return;
//                }
//            }, 500)
//        }
//    });
//    $("#btnRequestPass").click(function () {
//        SignIn.sendMailAdmin().then(function (rs) { }, function (ex) { });
//    });
//    $("#btnVerifyAuth2FA").click(function () {
//        SignIn.verifyAuth2FA()
//            .then((rs) => { SignIn.redirect();}, (ex) => { });
//    });
//    $(".btn-copyqr").click(function (e) {
//        let id = this.dataset.copyqr;
//        if (id) {
//            const element = document.getElementById(id);
//            /*Select the text field*/
//            element.select();
//            /*For mobile devices*/
//            element.setSelectionRange(0, 99999); 
//            /*Copy the text inside the text field*/
//            navigator.clipboard.writeText(element.value);
//        }
//    });
//    $('select[name="language"]').on('change', function (e) {
//        const lang = $("option:selected", this).val();
//        localStorage.setItem("lang", lang);
//        $.post('/Share/ChangeLanguage', { lang: localStorage.lang }, (lang) => { }, "text");
//        getLang().then((ds) => SignIn.placeholder(ds));
//    });
//    $('select[name="language"]').val(localStorage.lang).trigger("change");
//    $('#customize-pills-tab [data-bs-toggle="pill"]').on('shown.bs.tab', function (event) {
//        let id = $(event.target).attr("id");
//        if (id != undefined && id != null && id != "") {
//            $("#customize-active").removeAttr('class').addClass("active-" + id);
//        }
//    });
//    $('input[type=radio][name=radioQRAndroidIOS]').change(function () {
//        if (this.value == 'androi') {
//            androi.style.display = "flex";
//            ios.style.display = "none";
//        }
//        else if (this.value == 'ios') {
//            androi.style.display = "none";
//            ios.style.display = "flex";
//        }
//    });

//    var TYPE_LOGIN = null;
//    if (!TYPE_LOGIN) {
//        TYPE_LOGIN = $('#TYPE_LOGIN').kendoRadioGroup({
//            items: [$("#Login_Email").text(), $("#Login_ID").text()],
//            layout: "horizontal",
//            value: $("#Login_Email").text(),
//            change: function (e) {
//                if (e.newValue == $("#Login_ID").text()) {
//                    $("#txtCheckLogin").val(true);
//                } else {
//                    $("#txtCheckLogin").val("");
//                }
//            }
//        }).data("kendoRadioGroup");
//    }
//    $("#btnSignInNoDomain").click(function () {
//        let userid = $("#txtuserid").val();
//        let password = $("#txtpassword").val();
//        //Check empty user & pass
//        if (userid.length == 0 || password.length == 0) {
//            $("#lblMessage").text($("#err_1").text());
//            return;
//        }
//        kendo.ui.progress($("#page"), true);//Start Progress
//        $.ajax({
//            url: "/Login/Login/",
//            data: { UserId: userid, Password: password, Language: localStorage.lang, CheckDomain: '@isCheckDomain' },
//            cache: false,
//            type: "POST",
//            dataType: "json",
//            success: function (data) {
//                kendo.ui.progress($("#page"), false); //End Progress
//                if (data.EXCEPTION_ID == 0) {
//                    if (sessionStorage.getItem("NAVIGATION") != null && sessionStorage.getItem("NAVIGATION") != "") {
//                        window.location.href = sessionStorage.getItem("NAVIGATION");
//                        sessionStorage.removeItem('NAVIGATION');
//                    }
//                    else {
//                        let page = $.fn.Request("Page");
//                        let prkey = $.fn.Request("Pr_Key");
//                        if (page !== "" && page !== null) {
//                            window.location.href = ".." + page + ((prkey !== "" && prkey != null) ? ("?Pr_key=" + prkey) : "");
//                        }
//                        else {
//                            try {
//                                let router = "../";
//                                if (sessionStorage.DEFAULT_GUI && sessionStorage.DEFAULT_GUI === "0") {
//                                    router = "/e-dashboard";
//                                }
//                                window.location.href = $.fn.Decode(("@RawUrl.ToString()" !== "") ? "@RawUrl" : router);
//                            }
//                            catch (ex) { }
//                        }
//                    }
//                } else {
//                    if (data.EXCEPTION_MESSAGE === "MSG_LOGIN_FAILED")
//                        $("#lblMessage").text($("#MSG_LOGIN_FAILED").text());
//                    else
//                        $("#lblMessage").text($("#" + data.EXCEPTION_MESSAGE).text());

//                }
//            },
//            error: function (reponse) {
//                kendo.ui.progress($("#page"), false); //End Progress
//                alert("error : " + reponse);
//            }
//        });
//    });

//});