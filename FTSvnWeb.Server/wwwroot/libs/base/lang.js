class classSetting {
    #isSetting;
    constructor() {
        /*delete this.#isSetting;*/
        this.#isSetting = false;
    }
    IsGrante() {
        return new Promise((resolve, reject) => {
            $.get("/Build/IsGante")
                .done((rs) => {
                    this.#isSetting = (rs.toLowerCase() == "true") ? true : false;
                resolve(this.#isSetting); 
            }).fail((ex) => {
                this.#isSetting = false
                console.log(ex);
                resolve(this.#isSetting);
            });
        });
    };
    InitSetting() {
        //$(document).on("click", ".btnExcuteUI", function (e) {
        //    const event = $(this).data("event");
        //    const fn = $(this).data("fn");
        //    const args = $(this).data("args") || e;
        //    let scope = window;
        //    if (event) {
        //        const keys = event.split(".");
        //        keys.forEach(x => scope = scope[x]);
        //    }
        //    Execute(scope, fn, args);
        //});
        //$('*').keydown(async (e) => {
        //    if (e.keyCode === 120) {
        //        if (("," + sessionStorage.USER_GROUP_ID + ",").indexOf(",ADMIN,") != -1) {
        //            this.Dialog("open");
        //        }
        //        else {
        //            const isPer = await kendoPerSetting();
        //            if (isPer) {
        //                this.Dialog("open");
        //            }
        //        }
        //    }
        //});
    };
    async Dialog(action) {
        if ((sessionStorage.USER_GROUP_ID !== "ADMIN" && (!sessionStorage.LIST_USER_GROUP || sessionStorage.LIST_USER_GROUP.indexOf(":ADMIN:") === -1))) {
            const isgante = await this.IsGrante();
            if (!isgante) {
                return alert("Need Administrators!");
            }
        }
        //if (!this.#isSetting)
        //    return alert("Need Administrators!");

        if (!window.ui)
            window.ui = {};
        if (!window.ui.dl_dialogF9) {
            if ($("#dl_dialogF9").length === 0) {
                $("body").append(`<div id='dl_dialogF9'><div id="pageSetting"></div></div>`);
            }
            window.ui.dl_dialogF9 = $("#dl_dialogF9").kendoWindow({
                visible: false,
                width: 450,
                title: "",
                resizable: false,
                modal: true,
                actions: ["Close"],
            }).data("kendoWindow");

        }
        if (action === "open") {
            let ArrayBase = [];
            for (let name in window) {
                if (window[name] && window[name].classname == "Base") {
                    ArrayBase.push(name);
                }
            }
            $("#pageSetting").html('');
            $("#pageSetting").append(`
                <h5 style="margin-bottom:5px;">Default Values:</h5>
                <div class='row'>
                    <div class='col-md-4 col-12 col-xs-12'><button class="btnExcuteUI" data-event="" data-fn="InitDefaultValue" data-args=true style="width:100%;">Default Values</button></div>
                </div><br/>
            `);
            for (let x in ArrayBase) {
                let key = ArrayBase[x];
                let name = (window[key] && window[key].titlename) ? window[key].titlename : window[key].TableName;
                $("#pageSetting").append(`
                    <h5 style="margin-bottom:5px;">${name}</h5>
                    <div class='row'>
                        <div class='col-md-3 col-12 col-xs-12'><button class="btnExcuteUI" data-event="${key}.SyncUI" data-fn="SyncToolbarTaskboard" style="width:100%;">Board</button></div>
                        <div class='col-md-3 col-12 col-xs-12'><button class="btnExcuteUI" data-event="${key}.Config" data-fn="Open" style="width:100%;">Grid</button></div>
                        <div class='col-md-3 col-12 col-xs-12'><button class="btnExcuteUI" data-event="${key}.SyncUI" data-fn="SyncToolbar" style="width:100%;">Toolbar</button></div>
                        <div class='col-md-3 col-12 col-xs-12'><button class="btnExcuteUI" data-event="${key}.SyncUI" data-fn="SyncToolbarEdit" style="width:100%;">ToolbarPoup</button></div>
                    </div><br/>
                `);
            }
            if (window.ui.dl_dialogF9) {
                window.ui.dl_dialogF9.open().center();
            }
        }
        else if (action === "close") {
            if (window.ui.dl_dialogF9) {
                window.ui.dl_dialogF9.open().center();
            }
        }
    }
}
var langlist = {};
var lang = "";
var langCode = "";
var langs = ['vi', 'en'];
var langJS = null;
var hash = "";
window.TextKey = function (key) {
    let value = TextJob(key);
    if (value && value.trim() != "") {
        return value;
    }
    window.langPage = lang[langCode];
    window.keylang = sessionStorage.MENU_ID;
    if (window.keylang) {
        const page = window.keylang;
        if (langPage && langPage[page] && langPage[page][key]) {
            return langPage[page][key]
        }
        else {
            let elements = document.querySelectorAll(`[tkey="${key}"]`);
            if (elements.length > 0) {
                return elements[0].innerText;
            }
        }
    }
    return "";
}
window.TextJob = function (key) {
    window.langPage = lang[langCode];
    const page = "Job";
    if (langPage && langPage[page] && langPage[page][key]) {
        return langPage[page][key]
    }
    else {
        let elements = document.querySelectorAll(`[tkey="${key}"]`);
        if (elements.length > 0) {
            return elements[0].innerText;
        }
    }
    return "";
}
var langobject = {
    is: false,
    contextmenu: "",
    idcontext: "contextmenu_lang",
    idinput: "input_translate",
    idbtnsave: "btn_savelang",
    idbtnOpeConfigLang: "btnOpeConfigLang",
    idbtnRightClickLang: "btnRightClickLang",
    init: function () {
        window.langCode = sessionStorage.LANGUAGE;
        if (!langobject.is) {
            langobject.is = true;
            const text = (window.langCode == "VN" || window.langCode == "vi") ? "Dịch ra tiếng việt (VN)" : `Translate to ${window.langCode}`;
            if ($("#" + langobject.idcontext).length == 0) {
                $("#body").append(`
                <ul id="${langobject.idcontext}" style="border-radius:6px;">
                    <li>${text}</li>
                    <li><input id="${langobject.idinput}" class="btn-light k-rounded-md" style="border-radius: 4px;height:26px;border: 0;" value = "" />
                        <button id="${langobject.idbtnsave}" class="k-badge k-badge-solid k-badge-solid-primary k-badge-md k-rounded-md"><i class="k-icon k-i-save"></i></button>
                    </li>
                </ul>
            `);
            }
            let $idcontext = $("#" + langobject.idcontext);
            let $idinput = $("#" + langobject.idinput);
            let $idbtnsave = $("#" + langobject.idbtnsave);
            let $idbtnOpeConfigLang = $("#" + langobject.idbtnOpeConfigLang);
            if (!langobject.contextmenu) {
                langobject.contextmenu = $idcontext.kendoContextMenu({
                    target: "#body",
                    filter: "[tkey]",
                    closeOnClick: false,
                    openOnClick: false,
                    animation: {
                        open: { effects: "fadeIn" },
                        duration: 200
                    },
                    open: function (e) {
                        let $idbtnRightClickLang = $("#" + langobject.idbtnRightClickLang);
                        if (!$idbtnRightClickLang.is(':checked')) {
                            return e.preventDefault();
                        }
                        const tkey = $(e.target).attr('tkey');
                        if (tkey) {
                            $idinput.data("key", tkey);
                            let isMenu = $(e.target).is("[tkey^='mnu_']");
                            if (isMenu) {
                                $idinput.data("node", "Menu");
                            }
                            else {
                                let isJob = $(e.target).is(".cls-job[tkey]");
                                if (isJob) {
                                    $idinput.data("node", "Job");
                                }
                                else {
                                    $idinput.data("node", window.keylang);
                                }
                            }
                            $idinput.val(TextKey(tkey));
                        }

                    },
                }).data("kendoContextMenu");
            }
            if ($idbtnsave.length > 0) {
                $idbtnsave.bind("click", function (e) {

                    let $idbtnRightClickLang = $("#" + langobject.idbtnRightClickLang);
                    if (!$idbtnRightClickLang.is(':checked')) {
                        return;
                    }

                    const node = $idinput.data("node");
                    const key = $idinput.data("key");
                    const value = $idinput.val();
                    if (window.lang[node] === undefined)
                        window.lang[node] = {};

                    window.lang[node][key] = value;
                    langobject.translate(key, value);

                    DotNet.invokeMethodAsync('FTSvnWeb.Server', 'SetLanguageValue', langCode, node, key, value)
                        .then(res => {
                            if (langobject.contextmenu) {
                                langobject.contextmenu.close();
                            }
                        })
                        .catch(err => {
                            console.error("SetLanguageValue:" + ex);
                        });
                });
            }
            if ($idbtnOpeConfigLang.length > 0) {
                $idbtnOpeConfigLang.bind("click", function (e) {
                    Translate();
                    // ẩn thanh cấu hình phải màn hình
                    $('.app-content').click();
                });
            }
        }

        DotNet.invokeMethodAsync('FTSvnWeb.Server', 'GetLanguage')
            .then(rs => {
                try {
                    window.lang = JSON.parse(rs);
                    langJS = window.lang[langCode];
                    /// Lưu ngôn ngữ vào file json
                    $(document).on("click", "#btnSavelanguage", function () {
                        let node = $("#cbo_pageMenu").val();
                        if (langJS[node] == undefined) {
                            langJS[node] = {};
                        }
                        $("#langConfig input[type=text]").each(function (index) {
                            let key = $(this).attr('name');
                            langJS[node][key] = $("#langConfig input[name='" + key + "']").val();
                        });
                        DotNet.invokeMethodAsync('FTSvnWeb.Server', 'SetLanguage', window.langCode, node, JSON.stringify(langJS[node]))
                            .then(res => { })
                            .catch(err => {
                                console.error("SetLanguage:" + ex);
                            });
                    });
                    /// Hiển thị danh sách các node theo MENU_ID
                    $(document).on("change", "#cbo_pageMenu", function () {
                        let isShowNone = $("#chk_languageHidden").is(":checked");
                        let node = $(this).val();
                        if (node == "Menu") {
                            if (isShowNone) {
                                let elements = $("[tkey^='mnu_']");
                                let $element = elements.filter(function (index, element) {
                                    return (element.style.display == "none" || element.classList.contains("d-none"));
                                });
                                InitLangInput($element, node, window.langResource);
                            }
                            else {
                                InitLangInput("[tkey^='mnu_']", node, window.langResource);
                            }
                        }
                        else if (node == "Job") {
                            if (isShowNone) {
                                let elements = $(".cls-job[tkey]");
                                let $element = elements.filter(function (index, element) {
                                    return (element.style.display == "none" || element.classList.contains("d-none"));
                                });
                                InitLangInput($element, node, window.langResource);
                            }
                            else {
                                InitLangInput(".cls-job[tkey]", node, window.langResource);
                            }
                        }
                        else {
                            if (isShowNone) {
                                let elements = $("[tkey]").not("[tkey^='mnu_']").not(".cls-job[tkey]");
                                let $element = elements.filter(function (index, element) {
                                    return (element.style.display == "none" || element.classList.contains("d-none"));
                                });
                                InitLangInput($element, node, window.langResource);
                            }
                            else
                                InitLangInput($("[tkey]").not("[tkey^='mnu_']").not(".cls-job[tkey]"), node, window.langResource);
                        }
                    });
                    $(document).on("change", "#chk_languageHidden", function () {
                        $("#cbo_pageMenu").trigger("change");
                    });
                } catch (ex) {
                    console.error("error in GetLanguage:" + ex);
                }
            })
            .catch(er => console.error("GetLanguage:" + er));
    },
    translate: function (key, value) {
        $(`[tkey='${key}']`).each(function (index) {
            if (value) {
                if ($(this).contents().last()[0] !== undefined) {
                    let content = $(this).contents().last()[0];
                    if ($(content).hasClass("k-cell-inner")) {
                        let $title = $(content).find(".k-column-title");
                        if ($title.length > 0) {
                            $title.contents().last()[0].textContent = value;
                        }
                        else {
                            $(this).contents().last()[0].textContent = value;
                        }
                    }
                    else {
                        $(this).contents().last()[0].textContent = value;
                    }
                }
                else {
                    if ($(this).length === 1 && $(this).contents().length === 0) {
                        $(this)[0].textContent = value;
                    }
                }
            }
        });
    },
};

//function InitHash() {
//    if (sessionStorage.DEFAULT && sessionStorage.DEFAULT === "PORTAL" && location.pathname === "/Portal/Login")
//        return "Portal.Login";
//    if (sessionStorage.DEFAULT && sessionStorage.DEFAULT === "PORTAL") {
//        if (window.MenuId) {
//            return window.MenuId;
//        }
//        return sessionStorage.MENU_ID;
//    }
//    if (location.hash === "" && location.pathname === "/Home/Index") {
//        return "Hrm_Manage.Dashboard";
//    }
//    else if (location.hash === "" && location.pathname !== "/Home/Index" && location.pathname !== "") {
//        if (window.MenuId && window.MenuId == "Recruitment.HoSoNew") {
//            return window.MenuId;
//        }
//        else
//        {
//            return (location.pathname).replace("/", "").replace("/", ".");
//        }
//    }
//    else {
//        return (location.hash).replace("#!/", "").replace("/", ".");
//    }
//}
function getLang() {
    const lang = localStorage.getItem("lang");
    const langlist = localStorage.getItem("langlist").split(",");
    window.langCode = lang; hash = InitHash();
    return new Promise(function (resolve, reject) {
        if (langlist.indexOf(lang) != -1) {
                $.getJSON('/JsonFile/getJson',
                    { langUrl: '../Widget/lang/' + window.langCode + '.json', hash: hash },
                    function (jsdata) {
                        InitTranslate($("[tkey]").not("[tkey^='mnu_']"), jsdata, hash);
                        resolve(jsdata);
                    },
                    function (xhr) {
                        reject(xhr);
                    });
        }
        else {
            reject(lang);
        }
    });
}
function InitLang() {
    window.langCode = navigator.language.substr(0, 2);
    let l = localStorage.getItem("lang");
    window.langCode = (l && l !== null && l !== "") ? l : window.langCode;
    SystemVar.LangID = window.langCode;
    //hash = InitHash();
    if (window.langCode.indexOf(langs)) {
        InitTranslate($("[tkey]").not("[tkey^='mnu_']").not(".cls-job[tkey]"), window.langResource, InitHash());
    }
    else {
        return;
    }
}
function lang_SignIn() {
    window.langCode = navigator.language.substr(0, 2);
    let l = localStorage.getItem("lang");
    window.langCode = (l && l != null && l != "") ? l : window.langCode;
    $.getJSON('/JsonFile/getJson',
        {
            hash: "System.Login",
            langUrl: '../Widget/lang/' + window.langCode + '.json'
        },
        function (jsdata) {
            langJS = jsdata;
            InitTranslate("[tkey]", jsdata, "System.Login");
            if (jsdata && jsdata["System.Login"]) {
                $("#txtuserid").attr("placeholder", jsdata["System.Login"].USER_ID);
                $("#txtpassword").attr("placeholder", jsdata["System.Login"].PASSWORD);
            }
        }
    );
}
//function InitLangConfig() {
//    var clickAlt = false;
//    $('*').keydown(function (e) {
//        if (e.keyCode === 18) {
//            clickAlt = true;
//        }
//    }).keyup(function (ev) {
//        if (ev.keyCode === 18) {
//            clickAlt = false;
//        }
//    }).keydown(function (event) {
//        if (clickAlt) {
//            if (event.keyCode === 18) {
//                return clickAlt = true;
//            }
//            else if (event.keyCode === 76) {
//                if (!window.dl_langPer) {
//                    if ($("#dl_langPer").length === 0) {
//                        $("body").append(`<div id='dl_langPer'></div>`);
//                    }
//                    window.dl_langPer =
//                        $(`#dl_langPer`).kendoDialog({
//                            //width: this.isNote ? 400 : 300,
//                            title: "Permission confirmation?",
//                            modal: true,
//                            content: `<input type="password" id="PerPass" class="k-textbox" />`,
//                            actions: [
//                                {
//                                    text: 'OK',
//                                    primary: true,
//                                    action: function () {
//                                        $.post("/Build/CheckPersmisson", { pass: $("#PerPass").val() })
//                                            .done(function (rs) {
//                                                if (rs === "True") {
//                                                    hash = InitHash();
//                                                    if ($("#langConfig").is(":visible")) { return; }
//                                                    $("#langConfig").remove();
//                                                    Translate();
//                                                }
//                                            });
//                                    }
//                                },
//                                {
//                                    text: 'CANCEL'
//                                }
//                            ]
//                        }).data("kendoDialog");
//                    $("#PerPass").val("");
//                }
//                else {
//                    $("#PerPass").val("");
//                    window.dl_langPer.open();
//                }
//            }
//            clickAlt = false;
//        }
//    });
//    $(document).on("click", "#btnSavelanguage", function () {
//        let hash = $("#cbo_pageMenu").val();
//        if (langJS[hash] == undefined) {
//            langJS[hash] = {};
//        }
//        $("#langConfig input[type=text]").each(function (index) {
//            let key = $(this).attr('name');
//            langJS[hash][key] = $("#langConfig input[name='" + key + "']").val();
//        });
//        $.post('/JsonFile/UpdateJson', { langUrl: '../Widget/lang/' + window.langCode + '.json', hash: hash, langJS: JSON.stringify(langJS) })
//            .then(function (response, status, xhr) {
//                alert(response);
//            }, function (xhr) {
//                alert(xhr.responseText);
//            });
//    });
//    $(document).on("change", "#cbo_pageMenu", function () {
//        let isShowNone = $("#chk_languageHidden").is(":checked");
//        let node = $(this).val();
//        if (node == "Menu") {
//            if (isShowNone) {
//                let elements = $("[tkey^='mnu_']");
//                let $element = elements.filter(function (index, element) {
//                    return (element.style.display == "none" || element.classList.contains("d-none"));
//                });
//                InitLangInput($element, node, window.langResource);
//            }
//            else {
//                InitLangInput("[tkey^='mnu_']", node, window.langResource);
//            }
//        }
//        else if (node == "Job") {
//            if (isShowNone) {
//                let elements = $(".cls-job[tkey]");
//                let $element = elements.filter(function (index, element) {
//                    return (element.style.display == "none" || element.classList.contains("d-none"));
//                });
//                InitLangInput($element, node, window.langResource);
//            }
//            else {
//                InitLangInput(".cls-job[tkey]", node, window.langResource);
//            }
//        }
//        else {
//            if (isShowNone) {
//                let elements = $("[tkey]").not("[tkey^='mnu_']").not(".cls-job[tkey]");
//                let $element = elements.filter(function (index, element) {
//                    return (element.style.display == "none" || element.classList.contains("d-none"));
//                });
//                InitLangInput($element, node, window.langResource);
//            }
//            else
//                InitLangInput($("[tkey]").not("[tkey^='mnu_']").not(".cls-job[tkey]"), node, window.langResource);
//        }
//    });
//    $(document).on("change", "#chk_languageHidden", function () {
//        $("#cbo_pageMenu").trigger("change");
//    });
//}
function InitTranslate(selector, Jsdata, Hash) {
    langJS = (Jsdata !== null && Jsdata !== undefined && Jsdata !== "") ? Jsdata: langJS;
	$(selector).each (function (index)
	{
        if(Jsdata && Jsdata[Hash])
        {
            let strTr = Jsdata[Hash][$(this).attr('tkey')];
            if (strTr !== "" && strTr !== null && strTr !== undefined) {
                if ($(this).contents().last()[0] !== undefined) {
                    let content = $(this).contents().last()[0];
                    if ($(content).hasClass("k-cell-inner")) {
                        let $title = $(content).find(".k-column-title");
                        if ($title.length > 0)
                        {
                            $title.contents().last()[0].textContent = strTr;
                        }
                        else
                        {
                            $(this).contents().last()[0].textContent = strTr;
                        }
                    }
                    else
                    {
                        $(this).contents().last()[0].textContent = strTr;
                    }
                }
                else {
                    if ($(this).length === 1 && $(this).contents().length === 0) {
                        $(this)[0].textContent = strTr;
                    }
                }
            }
        }
	});
}
function InitLangInput(selector, Hash, LangJS){
    var obj = {};
    $("#langConfig > fieldset").empty().append("<legend>"+ Hash +"</legend>");
    $(selector).each(function (index)
	{
        let key = $(this).attr('tkey');
        if (!obj[key]) {
            let txt = $(this).text();
            let value = (LangJS && LangJS[Hash] && LangJS[Hash][key]) ? LangJS[Hash][key] : txt;
            let str = `<div class="single">
                            <div class="d-table">
                            <div class="label d-table-cell">
                                <label>${key}</label>
                            </div>
                            <div class="input d-table-cell">
                                <input type="text" class="k-textbox" name="${key}" value="${value}" />
                            </div>
                            </div>
                        </div>`;
            $("#langConfig > fieldset").append(str);
            obj[key] = true;
        }
	});
};
function InitMenuPersonal(selector1, selector2) {
    InitTranslate($("#header").find("[tkey^='mnu_']"), window.langResource, "Menu");
    InitTranslate($(selector1).find("[tkey]"), window.langResource, "Menu");
    InitTranslate($(selector2).find("[tkey]"), window.langResource, "Menu");
    $("#sidebar-nav-1").append($(selector1));
    $("#sidebar-nav-2").append($(selector2));
    $("a[href$='" + window.location.pathname + "']").parents('.list-group-item').addClass("active");
    $("a[href$='" + window.location.pathname + "']").parents('.sub.collapse').addClass("in");
}
function InitDefaultValue(admin = false) {
    async function Init_dialog(admin) {
        if (admin) {
            if (sessionStorage.USER_GROUP_ID.indexOf("ADMIN") == -1) {
                if (window.ftsvnSetting) {
                    const isgante = await ftsvnSetting.IsGrante();
                    if (!isgante) {
                        alert("Need Administrators!");
                    }
                }
                else {
                    alert("Need Administrators!");
                    return;
                }
            }
        }
        hash = sessionStorage.MENU_ID;
        /*hash = InitHash();*/
        const win = $("#dl_default").kendoWindow({
            visible: false,
            title: "Cấu hình",
            width: "auto",
            modal: true,
            resizable: true,
            actions: ["close"],
        }).data("kendoWindow");
        if (win) {
            win.open().center();
        }
    }
    if (admin) {
        Init_dialog(admin);
        return;
    }
    var Alt = false;
    $('*').keydown(function (e) {
        if (e.keyCode === 18) {
            Alt = true;
        }
    }).keyup(function (ev) {
        if (ev.keyCode === 18) {
            Alt = false;
        }
    }).keydown(function (event) {
        if (Alt) {
            if (event.keyCode === 18) {
                return Alt = true;
            }
            else if (event.keyCode === 79) {
                if (!window.dl_defaultPer) {
                    if ($("#dl_defaultPer").length === 0) {
                        $("body").append(`<div id='dl_defaultPer'></div>`);
                    }
                    window.dl_defaultPer =
                        $(`#dl_defaultPer`).kendoDialog({
                            //width: this.isNote ? 400 : 300,
                            title: "Permission Default value?",
                            modal: true,
                            content: `<input type="password" id="defaultPass" class="k-textbox" />`,
                            actions: [
                                {
                                    text: 'OK',
                                    primary: true,
                                    action: function () {
                                        $.post("/Build/CheckPersmisson", { pass: $("#defaultPass").val() })
                                            .done(function (rs) {
                                                if (rs === "True") {
                                                    Init_dialog(false);
                                                    if ($("#dl_default").data("kendoWindow")) {
                                                        $("#dl_default").data("kendoWindow").open().center();
                                                    }
                                                }
                                            });
                                    }
                                },
                                {
                                    text: 'CANCEL'
                                }
                            ]
                        }).data("kendoDialog");
                    $("#defaultPass").val("");
                }
                else {
                    $("#defaultPass").val("");
                    window.dl_defaultPer.open();
                }
            }
            Alt = false;
        }
    });

    
};
//function LoadDefaultValue() {
//    let d = $.Deferred();
//    hash = InitHash();
//    $.getJSON("/Widget/default/default.json",
//        {
//            t: new Date().getTime()
//        }
//    ).done(function (jsdata, textStatus) {
//        d.resolve(jsdata[hash]);
//    })
//    .fail(function (x, textStatus) {
//        d.reject(x);
//    });
//    return d.promise();
//};
function SyncDefaultvalue(value = {}) {
    /* Truyền dữ liệu dạng object json */
    let json = {};
    const hash = InitHash();
    json[hash] = value;
    $.post('/JsonFile/UpdateJson', { langUrl: '../Widget/default/' + 'default.json', hash: hash, langJS: JSON.stringify(json) })
        .then(function (response, status, xhr) {
            alert(response);
        }, function (xhr) {
            alert(xhr.responseText);
        });
    $("#dl_default").data("kendoWindow").close();
};
function Permission(callbackOK) {
    if (!window.dl_permission) {
        if ($("#dl_permission").length === 0) {
            $("body").append(`<div id='dl_permission'></div>`);
        }
        window.dl_permission =
            $(`#dl_permission`).kendoDialog({
                //width: this.isNote ? 400 : 300,
                title: "Permission?",
                modal: true,
                content: `<input type="password" id="txt_pass" class="k-textbox" style="width:100%;" />`,
                actions: [
                    {
                        text: 'OK',
                        primary: true,
                        action: function () {
                            $.post("/Build/CheckPersmisson", { pass: $("#txt_pass").val() })
                                .done(function (rs) {
                                    callbackOK(rs);
                                });
                        }
                    },
                    {
                        text: 'CANCEL',
                    }
                ]
            }).data("kendoDialog");
        $("#txt_pass").val("");
    }
    else {
        $("#txt_pass").val("");
        window.dl_permission.open();
    }
};
async function Translate()
{
    if ((sessionStorage.USER_GROUP_ID !== "ADMIN" && (!sessionStorage.LIST_USER_GROUP || sessionStorage.LIST_USER_GROUP.indexOf(":ADMIN:") === -1))) {
        const isgante = await ftsvnSetting.IsGrante();
        if (!isgante) {
            return alert("Need Administrators!");
        }
    }
    //hash = InitHash();
    hash = sessionStorage.MENU_ID;
    if ($("#langConfig").is(":visible")) { return; }
    $("#langConfig").remove();
    if ($("#langConfig").length === 0) {
        $("body").append(
            `<div id="langConfig">
                <div style="height:auto; width:100%; display: inline-block;">
                    <a class="k-button btn-none pull-right" id="btnSavelanguage" style="margin: 0 0 0 10px;"><span class="save"></span>&nbsp;CẬP NHẬT</a>
                    <select id="cbo_pageMenu" class="pull-right" style="height:26px;margin: 0 0 0 10px;">
                        <option value="${hash}">${hash}</option>
                        <option value="Job">Job</option>
                        <option value="Menu">Menu</option>
                    </select>
                    <span class="pull-right">
                        <input id="chk_languageHidden" type="checkbox" style="vertical-align: bottom;width:16px;height:16px;" />
                        <label for="chk_languageHidden" style="vertical-align: sub;margin: 0;">Lọc riêng các ngôn ngữ ẩn (không thể chuột phải)</label>
                    </span>
                </div>
                <fieldset><legend>${hash}</legend>
            </div>`);
        if (!$("#langConfig").data("kendoWindow")) {
            $("#langConfig").kendoWindow({ width: "1000px", title: "text", resizable: false, modal: true, actions: ["Close"] });
        }
    }
    InitLangInput($("[tkey]").not("[tkey^='mnu_']").not(".cls-job[tkey]"), hash, window.langResource);
    $("#langConfig").data("kendoWindow").open().maximize().center();
};
function ReadLang() {
    return new Promise(function (resolve, reject) {
        const key3 = InitHash();
        $.getJSON('/JsonFile/ReadLang',
            { path: '../Widget/lang/' + localStorage.lang + '.json', keys: JSON.stringify(["Job", "Menu", key3]) },
            function (rs) {
                window.langResource = rs;
                resolve(rs);
            },
            function (xhr) {
                reject(xhr);
            });
    });
}

/*InitLangConfig();*/

var ftsvnSetting = new classSetting();
Delay("isReady", (func) => {
    langobject.init();
    ftsvnSetting.InitSetting();
});
//$(document).ready(function () {
    
   
//});




