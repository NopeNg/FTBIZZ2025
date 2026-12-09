/**
 * Main scripts file
 */
(function ($) {
    'use strict';
    /* Define some variables */
    window.isReady = undefined;
    window.job = null;
    window.job_tran = [];
    window.JobTransaction = undefined;
    window.jobTask = null;
    //var SI = null;
    window.portalMenu = null;
    /*window.ftsvn = new signalR.HubConnectionBuilder().withUrl("/ftsvnhub").build();*/
    window.DropdownTask = document.querySelector('#DropdownTask');
    var messaging = null;
    var SideBarHash = "DayoneSideBar";
    var btnUpID = $("#btn_uploadIdentity");
    const bgtheme = ["light-mode", "dark-mode"];
    const bgstylemenu = ["light-menu", "color-menu", "dark-menu", "gradient-menu"];
    const bgstyleheader = ["light-header", "color-header", "dark-header", "gradient-header"];
    const smlayout = ["default-sidemenu", "closed", "hover-submenu", "hover-submenu1", "icon-overlay", "icon-text"];
    window.eventUI = {};
    window.dotNetBridge = {};
    window.setDotNetBridge = (helper) => {
        if (helper) {
            if (helper.jsBridge) {
                window.dotNetBridge["JsBridge"] = helper.jsBridge;
                window.AppUI.registerDefault(helper.jsBridge);
            }
            if (helper.jsMain)
            {
                window.dotNetBridge["JsMain"] = helper.jsMain;
                window.AppUI.registerF9(helper.jsMain);
            }
        }
    };
    window.AppStorage = {
        setSession: function (data) {
            let keys = Object.keys(data);
            for (let k of keys) {
                sessionStorage.setItem(k, data[k]);
            }
        },
        setLocal: function (data) {
            let keys = Object.keys(data);
            for (let k of keys) {
                localStorage.setItem(k, data[k]);
            }
        },
        getSession: function (data) {
            let keys = Object.keys(data);
            for (let k of keys) {
                data[k] = sessionStorage.getItem(k);
            }
            return data;
        },
        getLocal: function (data) {
            let keys = Object.keys(data);
            for (let k of keys) {
                data[k] = localStorage.getItem(k);
            }
            return data;
        },
        removeSession: function (data) {
            let keys = Object.keys(data);
            for (let k of keys) {
                sessionStorage.removeItem(k);
            }
        },
        removeLocal: function (data) {
            let keys = Object.keys(data);
            for (let k of keys) {
                localStorage.removeItem(k);
            }
        },
        setDefineGlobal: function (data) {
            if (!window.global) {
                // Định nghĩa global là một đối tượng rỗng, không thể gán lại (writable: false)
                Object.defineProperty(window, 'global', {
                    value: {}, // Gán một đối tượng rỗng
                    writable: false,
                    configurable: false,
                    enumerable: true
                });
            }
            if (!window.global[sessionStorage.MENU_ID]) {
                // Định nghĩa global là một đối tượng rỗng, không thể gán lại (writable: false)
                Object.defineProperty(window.global, sessionStorage.MENU_ID, {
                    value: {}, // Gán một đối tượng rỗng
                    writable: false,
                    configurable: false,
                    enumerable: true
                });
            }
            let keys = Object.keys(data);
            for (let k of keys) {
                if (k === "gridInfo" || k === "sys") {
                    let rs = [];
                    try {
                        rs = JSON.parse(data[k]);
                    } catch (e) { }
                    Object.defineProperty(window.global[sessionStorage.MENU_ID], k, {
                        value: rs, 
                        writable: true,
                        configurable: true,
                        enumerable: true
                    });
                    continue;
                }
                else if (k === "componentName") {
                    let name = data?.[k] ?? null;
                    Object.defineProperty(window.global[sessionStorage.MENU_ID], k, {
                        value: name,
                        writable: true,
                        configurable: true,
                        enumerable: true
                    });
                    continue;
                }
                else {
                    if (!window.global[sessionStorage.MENU_ID][k]) {
                        Object.freeze(data[k]);
                        Object.defineProperty(window.global[sessionStorage.MENU_ID], k, {
                            value: data[k],
                            writable: false,
                            configurable: false,
                            enumerable: true
                        });
                    }
                }
                
            }
        },
        getDeviceInfo: function () {
            return GetBrowserDevice();
        }
    };
    window.AppUI = {
        getAxGridMeta: () => {

            const result = [];

            const grids = window.axUI?.grids || {};

            for (let key in grids) {

                const g = grids[key];

                result.push({
                    id: g.id,
                    key: key,
                    gridName: g.config?.gridName || "",
                    idField: g.config?.idField || "",
                    fullNameTItem: g.config?.fullNameTItem || "",
                });
            }

            return result;
        },
        setClass: function (element, classname) {
            $(element).addClass(classname);
        },
        setPerfectScrollbar: function (element) {
            if ($(element).length > 0) {
                const ps = new PerfectScrollbar(element, {
                    useBothWheelAxes: true,
                    suppressScrollX: true,
                });
            }
        },
        registerF9: (JsMain) => {
            document.addEventListener("keydown", function (e) {
                if (e.key === "F9") {
                    e.preventDefault();
                    JsMain.invokeMethodAsync("OnF9Pressed");
                }
            });
        },
        registerGridFix: async (el) => {
            try {
                const JsMain = window.dotNetBridge.JsMain;
                if (JsMain)
                {
                    await JsMain.invokeMethodAsync("OnGridFix",
                        {
                            dotNet: el.dataset.dotnet,
                            menuId: sessionStorage.MENU_ID,
                            fn: el.dataset.fn,
                            gridName: el.dataset.gridname,
                            idField: el.dataset.idfield,
                            fullNameTItem: el.dataset.fntitem
                        }
                    );          
                }
            }
            catch (err) {
                console.error(err);
            }
        },
        registerDefault: (JsBridge) => {
            if (window.eventUI._btnExcuteUIDefault)
                return;
            window.eventUI._btnExcuteUIDefault = true;

            const btnExcuteUIDefault = document.getElementById("btnExcuteUIDefault");
            if (!btnExcuteUIDefault) return;

            btnExcuteUIDefault.addEventListener("click", async () => {
                const componentName = window.global[sessionStorage.MENU_ID].componentName;
                try {
                    const res = await JsBridge.invokeMethodAsync("DispatchAction", componentName, "ExcuteUIDefault", null);
                    if (res.ID !== 0) {
                        console.error(res.MSG);
                    }

                } catch (err) {
                    console.error("Dispatch error:", err);
                }
            });
        },
    };
    window.JobStatusDefault = ["DRAFT", "CHECK", "WITHDRAW", "CHECKED", "REJECT", "ACCEPT", "APPROVED", "CANCEL"];
    //window.blazorScrollHelper = {
    //    // Dictionary để theo dõi thời điểm gọi cuối cùng cho mỗi Grid
    //    lastCalls: {},

    //    throttleScroll: function (componentName, delay, gridId) {
    //        const now = Date.now();
    //        const lastCall = this.lastCalls[gridId] || 0;

    //        // Nếu đã đủ thời gian delay kể từ lần gọi cuối cùng
    //        if (now - lastCall > delay) {
    //            // Cập nhật thời điểm gọi cuối cùng
    //            this.lastCalls[gridId] = now;
    //            const dotNetHelper = window.dotNetBridge.JsBridge;
    //            if (dotNetHelper) {
    //                dotNetHelper.invokeMethodAsync('DispatchAction', componentName, "123");
    //            }
    //        }
    //    }
    //};
    function initNotify() {
        if ($("#page").length > 0) {
            if ($("#popupNotification").length === 0) {
                $("#page").append(`<div id='popupNotification'></div>`);
            }
            if (!window.Notify) {
                window.Notify = $("#popupNotification").kendoNotification({
                    autoHideAfter: 5000,
                    position: {
                        top: 10,
                        right: 30
                    },
                    width: 300,
                    height: "auto",
                    stacking: "down",
                    show: function (e) {
                        $(e.element).parents(".k-animation-container").css({ zIndex: 9999999 });
                    },
                    templates: [
                        {
                            type: "img",
                            template: `<div><img style="width:300px; height:auto;" src="#= URL #" /><br><span>#= FILE_NAME #</span></div>`
                        },
                        {
                            type: "warning",
                            template: function (n) {
                                try {
                                    let $content = $("#" + n.content);
                                    if ($content.length === 1) {
                                        return `<div style="padding:8px;white-space: normal;word-break: break-word;">${$("#" + n.content).text()}</div>`;
                                    }
                                    return `<div style="padding:8px;white-space: normal;word-break: break-word;">${n.content}</div>`;
                                }
                                catch (ex) {
                                    return `<div style="padding:8px;white-space: normal;word-break: break-word;">${n.content}</div>`;
                                }

                            }
                        },
                        {
                            type: "error",
                            template: function (n) {
                                try {
                                    let $content = $("#" + n.content);
                                    if ($content.length === 1) {
                                        return `<div style="padding:8px;white-space: normal;word-break: break-word;">${$("#" + n.content).text()}</div>`;
                                    }
                                    return `<div style="padding:8px;white-space: normal;word-break: break-word;">${n.content}</div>`;
                                }
                                catch (ex) {
                                    return `<div style="padding:8px;white-space: normal;word-break: break-word;">${n.content}</div>`;
                                }
                            }
                        },
                        {
                            type: "success",
                            template: function (n) {
                                try {
                                    let $content = $("#" + n.content);
                                    if ($content.length === 1) {
                                        return `<div style="padding:8px;white-space: normal;word-break: break-word;">${$("#" + n.content).text()}</div>`;
                                    }
                                    return `<div style="padding:8px;white-space: normal;word-break: break-word;">${n.content}</div>`;
                                }
                                catch (ex) {
                                    return `<div style="padding:8px;white-space: normal;word-break: break-word;">${n.content}</div>`;
                                }
                            }
                        },
                        {
                            type: "info",
                            template: function (n) {
                                try {
                                    let $content = $("#" + n.content);
                                    if ($content.length === 1) {
                                        return `<div style="padding:8px;white-space: normal;word-break: break-word;">${$("#" + n.content).text()}</div>`;
                                    }
                                    return `<div style="padding:8px;white-space: normal;word-break: break-word;">${n.content}</div>`;
                                }
                                catch (ex) {
                                    return `<div style="padding:8px;white-space: normal;word-break: break-word;">${n.content}</div>`;
                                }
                            }
                        },
                        {
                            type: "show",
                            template: function (n) {
                                try {
                                    let $content = $("#" + n.content);
                                    if ($content.length === 1) {
                                        return `<div style="padding:8px;white-space: normal;word-break: break-word;">${$("#" + n.content).text()}</div>`;
                                    }
                                    return `<div style="padding:8px;white-space: normal;word-break: break-word;">${n.content}</div>`;
                                }
                                catch (ex) {
                                    return `<div style="padding:8px;white-space: normal;word-break: break-word;">${n.content}</div>`;
                                }
                            }
                        },
                    ]
                }).data("kendoNotification");
            }
        }
    }
    function initService() {
        if ('serviceWorker' in navigator) {
            navigator.serviceWorker.register('/service-worker.js')
                .then(function (registration) {
                    console.log('Registration successful, scope is:', registration.scope);
                }).catch(function (err) {
                    console.error('Service worker registration failed, error:', err);
                });
        }
    }
    //function initFireBase() {
    //    Delay("isReady", function (func) {
    //        DotNet.invokeMethodAsync('FTSvnWeb.Server', 'GetFirebaseClientSDK')
    //            .then(rs => {
    //                console.log('Giá trị Firebase Client SDK từ C#:', rs);
    //                let { fcmApiBlock, ...conf } = rs;
    //                if (!fcmApiBlock) {
    //                    usingFirebase(conf);
    //                }
    //            })
    //            .catch(error => {
    //                console.error('Lỗi khi gọi phương thức C#:', error);
    //            });
    //    });
    //    //$.post("/Fcm_User_Device/getConfig")
    //    //    .done(function (rs) {
    //    //        rs = JSON.parse(rs);
    //    //        let { fcmApiBlock, ...conf } = rs;
    //    //        if (!fcmApiBlock) {
    //    //            usingFirebase(conf);
    //    //        }
    //    //    })
    //    //    .fail(function (ex) { console.log(ex.status) });
    //}
    //function usingFirebase(config) {
    //    const app = initializeApp(config);
    //    const messaging = getMessaging(app);
    //    try {
    //        // Yêu cầu quyền và lấy token thiết bị.
    //        const token = await getToken(messaging, { vapidKey: config.vapidKey });
    //        if (token) {
    //            // Send the token to your server and update the UI if necessary
    //            savesToken(token);
    //        }
    //    } catch (err) {
    //        console.error('Không thể lấy token hoặc yêu cầu quyền.', err);
    //    }

    //    // Xử lý tin nhắn khi ứng dụng đang chạy ở foreground.
    //    onMessage(messaging, (payload) => {
    //        console.log('Tin nhắn foreground nhận được:', payload);
    //        // Bạn có thể hiển thị thông báo hoặc cập nhật giao diện người dùng tại đây.
    //        const title = payload.notification.title;
    //        const options = {
    //            body: payload.notification.body,
    //        };
    //        new Notification(title, options);
    //        //if (Notification.permission == 'granted') {
    //        //    navigator.serviceWorker.getRegistration().then(function (reg) {
    //        //        reg.showNotification(title, options);
    //        //    });
    //        //}
    //    });

    //    //firebase.initializeApp(config);
    //    //messaging = firebase.messaging();
    //    //navigator.serviceWorker.register('/firebase-messaging-sw.js').then(function (registration) {
    //    //    console.log('Registration Firebase Service successful');
    //    //    messaging.useServiceWorker(registration);
    //    //}).catch(function (err) {
    //    //    console.error('Firebase Service worker registration failed, error:', err);
    //    //});

    //    //messaging.usePublicVapidKey(config.vapidKey);
    //    //messaging.requestPermission().then(() => {
    //    //    messaging.getToken({ vapidKey: config.vapidKey }).then((token) => {
    //    //        if (token) {
    //    //            // Send the token to your server and update the UI if necessary
    //    //            savesToken(token);
    //    //        } else {
    //    //            console.log('No registration token available. Request permission to generate one.');
    //    //        }
    //    //    }).catch((err) => {
    //    //        console.log('An error occurred while retrieving token. ', err);
    //    //    });
    //    //});
    //    //messaging.onMessage(function (payload) {
    //    //    console.log('Message received. ', payload);
    //    //    const title = payload.notification.title;
    //    //    const options = {
    //    //        body: payload.notification.body,
    //    //    };
    //    //    if (Notification.permission == 'granted') {
    //    //        navigator.serviceWorker.getRegistration().then(function (reg) {
    //    //            reg.showNotification(title, options);
    //    //        });
    //    //    }
    //    //});
    //    //messaging.onTokenRefresh(function () {
    //    //    messaging
    //    //        .getToken()
    //    //        .then(function (refreshedToken) {
    //    //            savesToken(refreshedToken);
    //    //        })
    //    //        .catch(function (err) {
    //    //            console.log('Unable to retrieve refreshed token ', err);
    //    //        });
    //    //});
    //}
    //function savesToken(token) {
    //    $.post("/Fcm_User_Device/savesToken",
    //        {
    //            fcmId: token,
    //            employeeId: sessionStorage.EMPLOYEE_ID
    //        })
    //        .done(function (ex) {
    //            if (ex.EXCEPTION_ID !== 0 && ex.EXCEPTION_ID != undefined)
    //                console.log(ex.EXCEPTION_MESSAGE);
    //        })
    //        .fail(function (ex) {
    //            console.log(ex.status);
    //        });
    //}
    //function cleanToken(token) {
    //    $.post("/Fcm_User_Device/cleanToken",
    //        {
    //            fcmId: token,
    //            employeeId: sessionStorage.EMPLOYEE_ID
    //        })
    //        .done(function (ex) {
    //            if (ex.EXCEPTION_ID !== 0 && ex.EXCEPTION_ID != undefined)
    //                console.error(ex.EXCEPTION_MESSAGE);
    //        })
    //        .fail(function (ex) {
    //            console.error(ex.status);
    //        });
    //}

    /* Tạo database offline */
    function initIndexedDB() {
        ///* kiểm tra tiền tố (prefixes) */
        //window.indexedDB = window.indexedDB
        //    || window.mozIndexedDB
        //    || window.webkitIndexedDB
        //    || window.msIndexedDB;
        /* kiểm tra window.IDB objects, giao diện tĩnh IDBTransaction, bất đồng bộ */
        //window.IDBTransaction = window.IDBTransaction
        //    || window.webkitIDBTransaction
        //    || window.msIDBTransaction;
        //window.IDBKeyRange = window.IDBKeyRange
        //    || window.webkitIDBKeyRange
        //    || window.msIDBKeyRange;
        if (!window.indexedDB || !window.IDBTransaction || !window.IDBKeyRange) {
            window.alert("Your browser doesn't support a stable version of IndexedDB.");
        }
    };

    //Tạo tab thông báo nghiệp vụ Job-tran bên phải màn hình
    function AsyncBell() {
        let d = $.Deferred();
        const $bageTask = $("#bageTask");
        const $itemsTask = $("#itemsTask");
        const $appheader = $(".app-header.header");
        if ($bageTask.length > 0) {
            $.when(LoadTran(), $.getJSON('/Job_Transaction/LoadJob'))
                .then(function (dt, ds) {
                    const tranid = dt;
                    const history = ds[0];
                    window.JobTransaction = ds[0].JOB_TRANSACTION;
                    if (history.IS_LOGIN === false)
                        return window.location.href = window.location.origin + "/Portal/Login";

                    let fil = history.JOB_TRANSACTION.filter(x => x.ID === 1);
                    $bageTask.text(fil.length);
                    if (fil.length == 0) {
                        $bageTask.removeClass("bg-dot").addClass("bg-dot-pale");
                    }
                    else {
                        $bageTask.removeClass("bg-dot-pale").addClass("bg-dot");
                    }
                    const groupObject = [...new Map(dt.map(item => [item.GROUP_ID, { GROUP_ID: item.GROUP_ID, GROUP_NAME: item.GROUP_NAME }])).values()];
                    if (groupObject.length > 0) {
                        let items = "";
                        groupObject.map(function (u, v) {
                            let tran_ids = dt.filter(x => x.GROUP_ID === u.GROUP_ID);
                            if (tran_ids.length > 0) {
                                let rows = [];
                                for (let i = 0; i < tran_ids.length; i++) {
                                    const row = history.JOB_TRANSACTION.filter(x => x.JOB_TRAN_ID === tran_ids[i].JOB_TRAN_ID && x.ID === 1);
                                    rows.push(...row);
                                }
                                let groupName = TextKey(u.GROUP_ID) || u.GROUP_NAME;
                                const dotcolor = (rows.length == 0) ? "bg-dot-pale" : "bg-dot";
                                items += `<a id="jb_${u.GROUP_ID}" class='dropdown-item d-flex' data-bs-toggle="offcanvas" data-bs-target="#jobTask" aria-controls="jobTask" data-key='${u.GROUP_ID}'>
                                        <span id="dot_${u.GROUP_ID}" class='notification ${dotcolor}' style="font-size: 9px; top:unset; right:unset; width:20px; height:20px;line-height: 20px;text-align: center;color: white;margin: 3px 4px 0 0; position: relative;">${rows.length}</span>
                                        <span class='cls-job' tkey='num_${u.GROUP_ID}' title='num_${u.GROUP_ID}' style="white-space: nowrap;overflow: hidden;text-overflow: ellipsis;">${groupName}</span>
                                      </a>`;

                            }
                        });
                        $itemsTask.html("<div id ='overflowTask'>" + items + "</div>");
                        if (!kendo.support.mobileOS) {
                            const $overflowTask = $("#overflowTask");
                            let height = $appheader.outerHeight() + 30;
                            $overflowTask.height($(window).height() - height);
                            $overflowTask.css({ 'overflow': 'auto', "height": "calc(100vh - 90px)", "max-width": "360px" });
                        }
                    }
                    AsyncColorBell(window.JobTransaction);

                    let jobTask = document.getElementById('jobTask');
                    jobTask.addEventListener('shown.bs.offcanvas', function (e) {
                        if (window.job == null)
                            window.job = {};
                        window.job.id = $(e.relatedTarget).data("key");
                        $("#jobTaskHeader").html($(e.relatedTarget).html());
                        LoadbyJobTranId(window.job.id, $("#jobTaskContent"));
                    });
                    d.resolve(history);
                })
                .fail(function (er) {
                    d.reject(er);
                });
        }
        return d.promise();
    };
    async function AsyncColorBell(dt) {
        if (dt === undefined || dt === null || dt === "") {
            dt = window.JobTransaction;
        }
        let total = 0;
        let DM_JOB_TRAN = JSON.parse(sessionStorage.DM_JOB_TRAN);
        const groupIds = [...new Set(DM_JOB_TRAN.map(item => item.GROUP_ID))];
        if (groupIds.length > 0) {
            if (dt.length > 0) {
                for (let i = 0; i < groupIds.length; i++) {
                    let dem = 0;
                    let tran_id = DM_JOB_TRAN.filter(x => x.GROUP_ID === groupIds[i]).map(x => x.JOB_TRAN_ID).join(",");
                    let listMsg = window.JobTransaction.filter(x => (',' + tran_id + ',').indexOf(',' + x.JOB_TRAN_ID + ',') !== -1);
                    let list1 = listMsg.filter(x => x.ID === 1).sort(function (a, b) { return (new Date(b.JOB_TRAN_DATE).getTime() - new Date(a.JOB_TRAN_DATE).getTime()); });
                    list1.map(function (a, b, c) {
                        let findrow = listMsg.filter(x => x.JOB_TRAN_ID === a.JOB_TRAN_ID &&
                            x.FR_KEY_REFERENCE.toUpperCase() === a.FR_KEY_REFERENCE.toUpperCase() &&
                            x.JOB_TRAN_STATUS_ID != "MSG" && x.JOB_TRAN_STATUS_ID != "VIEW");
                        let maxrow = $.fn.maxArray(findrow, "ID");
                        if (maxrow.length > 0) {
                            maxrow = maxrow[0];
                            let status = maxrow.JOB_TRAN_STATUS_ID;
                            if (maxrow && maxrow.EMPLOYEE_ID_ASSIGN == sessionStorage.EMPLOYEE_ID) {
                                dem++;
                            }
                        }
                    });
                    if (dem == 0) {
                        $("#dot_" + groupIds[i]).removeClass("bg-dot").addClass("bg-dot-pale");
                    }
                    else {
                        $("#dot_" + groupIds[i]).removeClass("bg-dot-pale").addClass("bg-dot");
                    }
                    total = total + dem;
                }
                if (total == 0) {
                    $("#bageTask").removeClass("bg-dot").addClass("bg-dot-pale");
                }
                else {
                    $("#bageTask").removeClass("bg-dot-pale").addClass("bg-dot");
                }
            }
        }
    }
    function RenderTabTask(element, current, idButtonMore, source, listMsg, JobTranId, pageSize) {
        let htm = "";
        for (let z = 0; z < source.length; z++) {
            let a = source[z];
            if (z + 1 > pageSize) {
                break;
            }

            let idlist = `list_${JobTranId}${a.FR_KEY_REFERENCE}`;
            if ($("#" + idlist).length == 0) {
                let str = "";
                let button = GetTaskButton(a, listMsg);
                let list2 = listMsg.filter(x => x.JOB_TRAN_ID === JobTranId && x.FR_KEY_REFERENCE.toUpperCase() === a.FR_KEY_REFERENCE.toUpperCase() && x.ID > 1)
                    .sort(function (a, b) { return (a.ID - b.ID); });
                list2.map(function (a, i, d) {
                    str += `<div class="k-message-group k-alt k-no-avatar">
                        <div class="k-message k-only">
                            <time class="k-message-time" style="opacity:1;left:auto;">${kendo.toString(new Date(a.JOB_TRAN_DATE), "dd'-'MM HH:mm", "u")}</time>
                            <div class="k-bubble" style="padding:4px 8px;">
                                <b style="font-size:10px;font-weight: 500;">${a.EMPLOYEE_ID_TRANSF_NAME} | ${a.JOB_TRAN_STATUS_NAME}</b><br>
                                <span class='fs-12'>${a.JOB_COMMENT}</span>
                            </div>
                        </div>
                    </div>`;
                });
                let JobTranName = TextKey("num_" + a.JOB_TRAN_ID) || a.JOB_TRAN_NAME;
                htm = `<div id="${idlist}" class="k-message-list k-avatars fs-11" style="margin-top:5px;">
                    <div class="k-message-group w-100 p-0" style="max-width:100%">
                        <div class="k-bubble w-100">
                            <div clas="col-md-12" style="width:100%;overflow:auto;">
                                <b class="btn-job" data-key="${a.FR_KEY_REFERENCE}" data-num="0" style="line-height:20px;cursor: pointer; font-size:11px;font-weight: 500;">
                                    <b class="exicon" style="vertical-align: middle;"><i class="fa fa-plus-square-o fs-12"></i></b>&nbsp;
                                    <span tkey="num_${a.JOB_TRAN_ID}">${JobTranName}</span></br>
                                    ${a.EMPLOYEE_NAME} | ${kendo.toString(new Date(a.JOB_TRAN_DATE), "dd'-'MM HH:mm", "u")}
                                </b>
                                <div style="float:right;">${button}</div><br>
                                <span class='fs-12' style='background-color: #b9cace;padding: 2px 5px;border-radius: 6px;'>${a.JOB_TRAN_STATUS_NAME}</span><br>
                                <span class='fs-13'>${a.JOB_COMMENT}</span>
                            </div>
                            <div id="${a.FR_KEY_REFERENCE}" clas="col-md-12" style="width:100%; padding:5px 10px; overflow:auto; display:none;">
                                ${str}
                            </div>
                        </div>
                            
                    </div>
                </div>`;

                element.append(htm);
            }
        }
        $("#" + idButtonMore).remove();
        if ($("#" + idButtonMore).length == 0 && source.length > pageSize) {
            let btn_more = `<div>&nbsp;<a href='javascript:void(${pageSize})' onclick="LoadbyJobTranId('${JobTranId}',window.JobTranContentElement, 100, '${current}');return false;" class="cls-job" tkey='lbl_JobMore' style='color: #526fc8;font-weight: bolder;text-decoration: underline;'>${TextKey('lbl_JobMore')}</a></div>`;
            if ($("#" + idButtonMore).length == 0) {
                btn_more = `<div id="${idButtonMore}">` + btn_more + `</div>`;
                element.append(btn_more);
            }
            else {
                $("#" + idButtonMore).html(btn_more);
            }
        }
    }
    window.LoadbyJobTranId = function (JobTranId, element, pagesize = 0, current = "ALL") {
        let htm = "";
        window.JobTranContentElement = element;
        let DM_JOB_TRAN = JSON.parse(sessionStorage.DM_JOB_TRAN);
        let tran_id = DM_JOB_TRAN.filter(x => x.GROUP_ID === JobTranId).map(x => x.JOB_TRAN_ID).join(",");
        let listMsg = window.JobTransaction.filter(x => (',' + tran_id + ',').indexOf(',' + x.JOB_TRAN_ID + ',') !== -1);
        if (!window.JobTranId || window.JobTranId != JobTranId) {
            element.html("");
            window.JobTranId = JobTranId;
            if (current == "ALL" || current == "NOW") {
                if (window.JobTranPageSizeNow && window.JobTranPageSizeNow[JobTranId]) {
                    window.JobTranPageSizeNow[JobTranId] = 0;
                }
            }
            if (current == "ALL" || current == "ALT") {
                if (window.JobTranPageSizeAlt && window.JobTranPageSizeAlt[JobTranId]) {
                    window.JobTranPageSizeAlt[JobTranId] = 0;
                }
            }
        }
        if (!window.JobTranPageSizeNow) {
            window.JobTranPageSizeNow = [];
        }
        if (!window.JobTranPageSizeAlt) {
            window.JobTranPageSizeAlt = [];
        }
        if (pagesize > 0) {
            if (current == "ALL" || current == "NOW") {
                window.JobTranPageSizeNow[JobTranId] = window.JobTranPageSizeNow[JobTranId] + pagesize;
            }
            if (current == "ALL" || current == "ALT") {
                window.JobTranPageSizeAlt[JobTranId] = window.JobTranPageSizeAlt[JobTranId] + pagesize;
            }
        }
        else {
            if (current == "ALL" || current == "NOW") {
                if (!window.JobTranPageSizeNow[JobTranId] || window.JobTranPageSizeNow[JobTranId] == 0)
                    window.JobTranPageSizeNow[JobTranId] = 10;
            }
            if (current == "ALL" || current == "ALT") {
                if (!window.JobTranPageSizeAlt[JobTranId] || window.JobTranPageSizeAlt[JobTranId] == 0)
                    window.JobTranPageSizeAlt[JobTranId] = 10;
            }
        }
        let list1 = listMsg.filter(x => x.ID === 1)
            .sort(function (a, b) { return (new Date(b.JOB_TRAN_DATE).getTime() - new Date(a.JOB_TRAN_DATE).getTime()); });

        if ($(`#cls-linkApproval-${JobTranId}`).length == 0) {
            let btn_all = `<div id="cls-linkApproval-${JobTranId}" style="padding:5px;">` + GetLinkApproveAll(JobTranId, list1) + `</div>`;
            element.append(btn_all);
        }
        else {
            let btn_all = GetLinkApproveAll(JobTranId, list1);
            $(`#cls-linkApproval-${JobTranId}`).html(btn_all);
        }
        let ArrNow = []; /* Đơn cần duyệt hiện tại */
        let ArrAlt = [] /* Đơn còn lại chưa hoàn hành */
        list1.map(function (a, b, c) {
            let findrow = listMsg.filter(x => x.JOB_TRAN_ID === a.JOB_TRAN_ID &&
                x.FR_KEY_REFERENCE.toUpperCase() === a.FR_KEY_REFERENCE.toUpperCase() &&
                x.JOB_TRAN_STATUS_ID != "MSG" && x.JOB_TRAN_STATUS_ID != "VIEW");
            let maxrow = $.fn.maxArray(findrow, "ID");
            if (maxrow.length > 0) {
                maxrow = maxrow[0];
                if (maxrow && maxrow.EMPLOYEE_ID_ASSIGN == sessionStorage.EMPLOYEE_ID) {
                    ArrNow.push(a);
                }
                else {
                    ArrAlt.push(a);
                }
            }
        });
       
        if ($(`#cls-tab-TaskContent`).length == 0) {
            let clstab = `
            <div id="cls-tab-TaskContent">
                <ul>
                    <li class="k-active">
                        <span id="tab-stepNow" tkey="lbl_cont_stepNow" style="font-size: 12px;font-weight: bold;">${TextKey("lbl_cont_stepNow")}</span>
                    </li>
                    <li>
                        <span id="tab-stepAlt" tkey="lbl_cont_stepAlt" style="font-size: 12px;font-weight: bold;">${TextKey("lbl_cont_stepAlt")}</span>
                    </li>
                </ul>
                <div id="cont-stepNow"></div>
                <div id="cont-stepAlt"></div>
            </div>`;
            element.append(clstab);
            $(`#cls-tab-TaskContent`).kendoTabStrip({
                animation: {
                    open: {
                        effects: "fadeIn"
                    }
                }
            });
        }
        if ($("#tab-stepNow").length > 0) {
            $("#tab-stepNow").text(TextKey("lbl_cont_stepNow") + ` (${ArrNow.length})`);
        }
        if ($("#tab-stepAlt").length > 0) {
            $("#tab-stepAlt").text(TextKey("lbl_cont_stepAlt") + ` (${ArrAlt.length})`);
        }

        if (current == "ALL" || current == "NOW") {
            RenderTabTask($("#cont-stepNow"), "NOW", `btnMoreNow${JobTranId}`, ArrNow, listMsg, JobTranId, window.JobTranPageSizeNow[JobTranId]);
        }
        if (current == "ALL" || current == "ALT") {
            RenderTabTask($("#cont-stepAlt"), "ALT", `btnMoreAlt${JobTranId}`, ArrAlt, listMsg, JobTranId, window.JobTranPageSizeAlt[JobTranId])
        }

        InitTranslate($(".cls-job[tkey]"), window.langResource, "Job");
        $(".btn-job").unbind()
            .on("click", function () {
                let id = $(this).data("key");
                let num = $(this).data("num");
                if (num == 0) {
                    $(this).data("num", 1);
                    $($(this).find(".exicon")).html('<i class="fa fa-minus-square-o fs-12"></i>');
                }
                else {
                    $(this).data("num", 0);
                    $($(this).find(".exicon")).html('<i class="fa fa-plus-square-o fs-12"></i>');
                }
                $("#" + id).toggle();
            });
        $(".btn-vehile-confirm").unbind()
            .on("click", function () {
                let id = $(this).data("key");
                $.post("/Hr_Vehicle/Finish", { id: id }, function (data) {
                    if (data.Errors) {
                        let n = $("#popupNotification")
                            .kendoNotification({
                                position: { bottom: 80 },
                                show: function onShow(e) {
                                    e.element.parent().css({ zIndex: 9999997 });
                                }
                            }).data("kendoNotification");
                        n.show(data.Errors.SERVER.errors[0]);
                        return;
                    }
                    LoadbyJobTranId(window.job.id, $("#jobTaskContent"));
                    ftsvn.server.sendJob(window.job.id, sessionStorage.EMPLOYEE_ID);
                }, "json");
            });
    };
    
    function AsyncBellv1() {
        let d = $.Deferred();
        const $bageTask = $("#bageTask");
        const $itemsTask = $("#itemsTask");
        const $appheader = $(".app-header.header");
        if ($bageTask.length > 0) {
            $.when(LoadTran(), $.getJSON('/Job_Transaction/TotalBell'))
                .then(function (dt, ds) {
                    const tranid = dt; window.BELL = {}; window.BELL_GROUP = [];
                    if (ds[0] && ds[0].BELL && ds[0].BELL[0]) {
                        $bageTask.text(ds[0].BELL[0].Total);
                        window.BELL = ds[0].BELL[0];
                    }
                    if (ds[0] && ds[0].BELL && ds[0].BELL[0] && ds[0].BELL[0].Blur == 1) {
                        $bageTask.removeClass("bg-dot").addClass("bg-dot-pale");
                    }
                    else {
                        $bageTask.removeClass("bg-dot-pale").addClass("bg-dot");
                    }
                    if (ds[0] && ds[0].GROUP && ds[0].GROUP) {
                        window.BELL_GROUP = ds[0].GROUP;
                    }
                    const groupObject = [...new Map(dt.map(item => [item.GROUP_ID, { GROUP_ID: item.GROUP_ID, GROUP_NAME: item.GROUP_NAME }])).values()];
                    if (groupObject.length > 0) {
                        let items = "";
                        groupObject.map(function (u, v) {
                            let totalGroup = 0;
                            let totalCheck = 0;
                            if (ds[0] && ds[0].GROUP && ds[0].GROUP) {
                                let Group = ds[0].GROUP.find(x => x.GROUP_ID === u.GROUP_ID);
                                if (Group && Group.TOTAL && Group.TOTAL > 0) {
                                    totalGroup = Group.TOTAL;
                                }
                                if (Group && Group.NUM_CHECK && Group.NUM_CHECK > 0) {
                                    totalCheck = Group.NUM_CHECK;
                                }
                            }
                            let groupName = TextKey(u.GROUP_ID) || u.GROUP_NAME;
                            const dotcolor = (totalCheck == 0) ? "bg-dot-pale" : "bg-dot";
                            items += `<a id="jb_${u.GROUP_ID}" class='dropdown-item d-flex' data-bs-toggle="offcanvas" data-bs-target="#jobTask" aria-controls="jobTask" data-key='${u.GROUP_ID}'>
                                    <span id="dot_${u.GROUP_ID}" class='notification ${dotcolor}' style="font-size: 9px; top:unset; right:unset; width:20px; height:20px;line-height: 20px;text-align: center;color: white;margin: 3px 4px 0 0; position: relative;">${totalGroup}</span>
                                    <span class='cls-job' tkey='num_${u.GROUP_ID}' title='num_${u.GROUP_ID}' style="white-space: nowrap;overflow: hidden;text-overflow: ellipsis;">${groupName}</span>
                                    </a>`;
                        });
                        $itemsTask.html("<div id ='overflowTask'>" + items + "</div>");
                        if (!kendo.support.mobileOS) {
                            const $overflowTask = $("#overflowTask");
                            let height = $appheader.outerHeight() + 30;
                            $overflowTask.height($(window).height() - height);
                            $overflowTask.css({ 'overflow': 'auto', "height": "calc(100vh - 90px)", "max-width": "360px" });
                        }
                    }
                    let jobTask = document.getElementById('jobTask');
                    jobTask.addEventListener('shown.bs.offcanvas', function (e) {
                        if (window.job == null) {
                            window.job = {};
                        }
                        let group_id = $(e.relatedTarget).data("key");
                        if (!window.job.id || window.job.id != group_id) {
                            window.job.id = group_id;
                            if ($("#cls-linkApproval").length > 0) {
                                $("#cls-linkApproval").html('');
                            }
                            if ($("#cont-stepNow").length > 0) {
                                $("#cont-stepNow").html('');
                            }
                            if ($("#cont-stepAlt").length > 0) {
                                $("#cont-stepAlt").html('');
                            }
                        }

                        if ($("#jobTaskHeader").length > 0) {
                            $("#jobTaskHeader").html($(e.relatedTarget).html());
                        }
                        if ($("#jobTaskContent").length > 0) {
                            if ($(`#cls-linkApproval`).length == 0) {
                                $("#jobTaskContent").append(`<div id="cls-linkApproval"></div>`);
                            }
                            if ($(`#cls-linkApproval-${group_id}`).length == 0) {
                                $("#cls-linkApproval").append(`<div id="cls-linkApproval-${group_id}" style="padding:5px;"></div>`);
                            }
                            let grouptran = window.BELL_GROUP.find(x => x.GROUP_ID == group_id);
                            let numNow = (grouptran && grouptran.NUM_CHECK) ? grouptran.NUM_CHECK : 0;
                            let numAlt = (grouptran && grouptran.TOTAL) ? (grouptran.TOTAL - numNow) : 0;
                            /* Vẽ tab */
                            if ($(`#cls-tab-TaskContent`).length == 0) {
                                let clstab = `
                                <div id="cls-tab-TaskContent">
                                    <ul>
                                        <li class="k-active">
                                            <span id="tab-stepNow" tkey="lbl_cont_stepNow" style="font-size: 11px;font-weight: bold;">${TextKey("lbl_cont_stepNow")} (${numNow})</span>
                                        </li>
                                        <li>
                                            <span id="tab-stepAlt" tkey="lbl_cont_stepAlt" style="font-size: 11px;font-weight: bold;">${TextKey("lbl_cont_stepAlt")} (${numAlt})</span>
                                        </li>
                                    </ul>
                                    <div id="cont-stepNow"></div>
                                    <div id="cont-stepAlt"></div>
                                </div>`;
                                $("#jobTaskContent").append(clstab);
                                $(`#cls-tab-TaskContent`).kendoTabStrip({
                                    animation: {
                                        open: {
                                            effects: "fadeIn"
                                        }
                                    }
                                });
                            }
                            if ($("#tab-stepNow").length > 0) {
                                $("#tab-stepNow").text(`${TextKey("lbl_cont_stepNow")} (${numNow})`);
                            }
                            if ($("#tab-stepAlt").length > 0) {
                                $("#tab-stepAlt").text(`${TextKey("lbl_cont_stepAlt")} (${numAlt})`);
                            }
                            
                        }
                        LoadbyJobTranIdv1(window.job.id, $("#jobTaskContent"));
                    });
                    d.resolve(history);
                })
                .fail(function (er) {
                    d.reject(er);
                });
        }
        return d.promise();
    };
    function RenderTabTaskv1(element, current, idButtonMore, source, listMsg, JobTranId, Fetch) {
        let htm = "";
        let grouptran = window.BELL_GROUP.find(x => x.GROUP_ID == JobTranId);
        let numNow = (grouptran && grouptran.NUM_CHECK) ? grouptran.NUM_CHECK : 0;
        let numAlt = (grouptran && grouptran.TOTAL) ? (grouptran.TOTAL - numNow) : 0;
        let RowsSize = source.length;
        if (current == "NOW") {
            RowsSize = numNow;
        }
        else if (current == "ALT") {
            RowsSize = numAlt;
        }
        for (let z = 0; z < source.length; z++) {
            let a = source[z];
            //if (z + 1 > Fetch) {
            //    break;
            //}

            let idlist = `list_${JobTranId}${a.FR_KEY_REFERENCE}`;
            if ($("#" + idlist).length == 0) {
                let str = "";
                let button = GetTaskButton(a, listMsg);
                let list2 = listMsg.filter(x => x.JOB_TRAN_ID === JobTranId && x.FR_KEY_REFERENCE.toUpperCase() === a.FR_KEY_REFERENCE.toUpperCase() && x.ID > 1)
                    .sort(function (a, b) { return (a.ID - b.ID); });
                list2.map(function (a, i, d) {
                    str += `<div class="k-message-group k-alt k-no-avatar">
                        <div class="k-message k-only">
                            <time class="k-message-time" style="opacity:1;left:auto;">${kendo.toString(new Date(a.JOB_TRAN_DATE), "dd'-'MM HH:mm", "u")}</time>
                            <div class="k-bubble" style="padding:4px 8px;">
                                <b style="font-size:10px;font-weight: 500;">${a.EMPLOYEE_ID_TRANSF_NAME} | ${a.JOB_TRAN_STATUS_NAME}</b><br>
                                <span class='fs-12'>${a.JOB_COMMENT}</span>
                            </div>
                        </div>
                    </div>`;
                });
                let JobTranName = TextKey("num_" + a.JOB_TRAN_ID) || a.JOB_TRAN_NAME;
                htm = `<div id="${idlist}" class="k-message-list k-avatars fs-11" style="margin-top:5px;">
                    <div class="k-message-group w-100 p-0" style="max-width:100%">
                        <div class="k-bubble w-100">
                            <div clas="col-md-12" style="width:100%;overflow:auto;">
                                <b class="btn-job" data-key="${a.FR_KEY_REFERENCE}" data-num="0" style="line-height:20px;cursor: pointer; font-size:11px;font-weight: 500;">
                                    <b class="exicon" style="vertical-align: middle;"><i class="fa fa-plus-square-o fs-12"></i></b>&nbsp;
                                    <span tkey="num_${a.JOB_TRAN_ID}">${JobTranName}</span></br>
                                    ${a.EMPLOYEE_NAME} | ${kendo.toString(new Date(a.JOB_TRAN_DATE), "dd'-'MM HH:mm", "u")}
                                </b>
                                <div style="float:right;">${button}</div><br>
                                <span class='fs-12' style='background-color: #b9cace;padding: 2px 5px;border-radius: 6px;'>${a.JOB_TRAN_STATUS_NAME}</span><br>
                                <span class='fs-13'>${a.JOB_COMMENT}</span>
                            </div>
                            <div id="${a.FR_KEY_REFERENCE}" clas="col-md-12" style="width:100%; padding:5px 10px; overflow:auto; display:none;">
                                ${str}
                            </div>
                        </div>
                            
                    </div>
                </div>`;

                element.append(htm);
            }
        }
        $("#" + idButtonMore).remove();
        if ($("#" + idButtonMore).length == 0 && RowsSize > Fetch) {
            let btn_more = `<div>&nbsp;<a href='javascript:void(${Fetch})' onclick="LoadbyJobTranIdv1('${JobTranId}',window.JobTranContentElement, 100, '${current}');return false;" class="cls-job" tkey='lbl_JobMore' style='color: #526fc8;font-weight: bolder;text-decoration: underline;'>${TextKey('lbl_JobMore')}</a></div>`;
            if ($("#" + idButtonMore).length == 0) {
                btn_more = `<div id="${idButtonMore}">` + btn_more + `</div>`;
                element.append(btn_more);
            }
            else {
                $("#" + idButtonMore).html(btn_more);
            }
        }
    }
    window.LoadbyJobTranIdv1 = function (JobTranId, element, pagesize = 0, current = "ALL") {
        let htm = "";
        window.LoadBellNowReady = false;
        window.LoadBellAltReady = false;
        window.JobTranContentElement = element;
        let DM_JOB_TRAN = JSON.parse(sessionStorage.DM_JOB_TRAN);
        let tran_id = DM_JOB_TRAN.filter(x => x.GROUP_ID === JobTranId).map(x => x.JOB_TRAN_ID).join(",");
        if (!window.JobTranId || window.JobTranId != JobTranId) {
            window.JobTranId = JobTranId;
        }
        /* Load dữ liệu now */
        if (current == "ALL" || current == "NOW") {
            if (current == "NOW") {
                window.LoadBellAltReady = true;
            }
            window.JobTransactionNow = [];
            if (!window.JobTranOffsetNow) {
                window.JobTranOffsetNow = [];
            }
            if (window.JobTranOffsetNow && !window.JobTranOffsetNow[JobTranId]) {
                window.JobTranOffsetNow[JobTranId] = 0;
            }
            if (!window.JobTranFetchNow) {
                window.JobTranFetchNow = [];
            }
            if (window.JobTranFetchNow && !window.JobTranFetchNow[JobTranId]) {
                window.JobTranFetchNow[JobTranId] = 0;
            }
            window.JobTranOffsetNow[JobTranId] = window.JobTranFetchNow[JobTranId];
            pagesize = (pagesize > 0) ? pagesize : 10;
            window.JobTranFetchNow[JobTranId] = window.JobTranOffsetNow[JobTranId] + (pagesize > 0 ? pagesize : 10);
            
            $.getJSON('/Job_Transaction/LoadBellNow', { job_tran_id: JobTranId, offset: window.JobTranOffsetNow[JobTranId], fetch: window.JobTranFetchNow[JobTranId] }).then((rs) => {;
                window.JobTransactionNow = rs.JOB_TRANSACTION || [];
            }).fail(er => { }).always(function (rs) {
                
                window.LoadBellNowReady = true;
            });
        }
        if (current == "ALL" || current == "ALT") {
            if (current == "ALT") {
                window.LoadBellNowReady = true;
            }
            window.JobTransactionAlt = [];
            if (!window.JobTranOffsetAlt) {
                window.JobTranOffsetAlt = [];
            }
            if (window.JobTranOffsetAlt && !window.JobTranOffsetAlt[JobTranId]) {
                window.JobTranOffsetAlt[JobTranId] = 0;
            }
            if (!window.JobTranFetchAlt) {
                window.JobTranFetchAlt = [];
            }
            if (window.JobTranFetchAlt && !window.JobTranFetchAlt[JobTranId]) {
                window.JobTranFetchAlt[JobTranId] = 0;
            }
            window.JobTranOffsetAlt[JobTranId] = window.JobTranFetchAlt[JobTranId];
            pagesize = (pagesize > 0) ? pagesize : 10;
            window.JobTranFetchAlt[JobTranId] = window.JobTranOffsetAlt[JobTranId] + (pagesize > 0 ? pagesize : 10);

            $.getJSON('/Job_Transaction/LoadBellAlt', { job_tran_id: JobTranId, offset: window.JobTranOffsetAlt[JobTranId], fetch: window.JobTranFetchAlt[JobTranId] }).then((rs) => {
                window.JobTransactionAlt = rs.JOB_TRANSACTION || [];
            }).fail(er => { }).always(function (rs) {
                window.LoadBellAltReady = true;
            });

        }
        DelayValue("LoadBellNowReady", (func) => {
            DelayValue("LoadBellAltReady", (func) => {
                /* Đơn cần duyệt hiện tại */
                let ArrNow = window.JobTransactionNow.filter(x => x.ID === 1).sort(function (a, b) { return (new Date(b.JOB_TRAN_DATE).getTime() - new Date(a.JOB_TRAN_DATE).getTime()); }); 
                /* Đơn còn lại chưa hoàn hành */
                let ArrAlt = window.JobTransactionAlt.filter(x => x.ID === 1).sort(function (a, b) { return (new Date(b.JOB_TRAN_DATE).getTime() - new Date(a.JOB_TRAN_DATE).getTime()); });  
                /* Tìm link màn hình duyệt */
                const mergedArray = [...ArrNow, ...ArrAlt];
                let list1 = mergedArray.filter(x => x.ID === 1).sort(function (a, b) { return (new Date(b.JOB_TRAN_DATE).getTime() - new Date(a.JOB_TRAN_DATE).getTime()); });
                if ($(`#cls-linkApproval-${JobTranId}`).length > 0) {
                    $(`#cls-linkApproval-${JobTranId}`).html(GetLinkApproveAll(JobTranId, list1));
                }
                
                if (current == "ALL" || current == "NOW") {
                    RenderTabTaskv1($("#cont-stepNow"), "NOW", `btnMoreNow${JobTranId}`, ArrNow, window.JobTransactionNow, JobTranId, window.JobTranFetchNow[JobTranId]);
                }
                if (current == "ALL" || current == "ALT") {
                    RenderTabTaskv1($("#cont-stepAlt"), "ALT", `btnMoreAlt${JobTranId}`, ArrAlt, window.JobTransactionAlt, JobTranId, window.JobTranFetchAlt[JobTranId])
                }

                //InitTranslate($(".cls-job[tkey]"), window.langResource, "Job");

                $(".btn-job").unbind()
                    .on("click", function () {
                        let id = $(this).data("key");
                        let num = $(this).data("num");
                        if (num == 0) {
                            $(this).data("num", 1);
                            $($(this).find(".exicon")).html('<i class="fa fa-minus-square-o fs-12"></i>');
                        }
                        else {
                            $(this).data("num", 0);
                            $($(this).find(".exicon")).html('<i class="fa fa-plus-square-o fs-12"></i>');
                        }
                        $("#" + id).toggle();
                    });
                $(".btn-vehile-confirm").unbind()
                    .on("click", function () {
                        let id = $(this).data("key");
                        $.post("/Hr_Vehicle/Finish", { id: id }, function (data) {
                            if (data.Errors) {
                                let n = $("#popupNotification")
                                    .kendoNotification({
                                        position: { bottom: 80 },
                                        show: function onShow(e) {
                                            e.element.parent().css({ zIndex: 9999997 });
                                        }
                                    }).data("kendoNotification");
                                n.show(data.Errors.SERVER.errors[0]);
                                return;
                            }
                            LoadbyJobTranId(window.job.id, $("#jobTaskContent"));
                            ftsvn.server.sendJob(window.job.id, sessionStorage.EMPLOYEE_ID);
                        }, "json");
                    });

            }, 100, false);
        }, 100, false);
    };

    function AsyncBellv2() {
        let d = $.Deferred();
        const $bageTask = $("#bageTask");
        const $itemsTask = $("#itemsTask");
        const $appheader = $(".app-header.header");
        if ($bageTask.length > 0) {
            $.when(LoadTran(), $.getJSON('/Job_Transaction/TotalBellv2'))
                .then(function (dt, ds) {
                    const tranid = dt; window.BELL = {}; window.BELL_GROUP = [];
                    if (ds[0] && ds[0].BELL && ds[0].BELL[0]) {
                        $bageTask.text(ds[0].BELL[0].Total);
                        window.BELL = ds[0].BELL[0];
                    }
                    if (ds[0] && ds[0].BELL && ds[0].BELL[0] && ds[0].BELL[0].Blur == 1) {
                        $bageTask.removeClass("bg-dot").addClass("bg-dot-pale");
                    }
                    else {
                        $bageTask.removeClass("bg-dot-pale").addClass("bg-dot");
                    }
                    if (ds[0] && ds[0].GROUP && ds[0].GROUP) {
                        window.BELL_GROUP = ds[0].GROUP;
                    }
                    const groupObject = [...new Map(dt.map(item => [item.GROUP_ID, { GROUP_ID: item.GROUP_ID, GROUP_NAME: item.GROUP_NAME }])).values()];
                    if (groupObject.length > 0) {
                        let items = "";
                        groupObject.map(function (u, v) {
                            let totalGroup = 0;
                            let totalCheck = 0;
                            if (ds[0] && ds[0].GROUP && ds[0].GROUP) {
                                let Group = ds[0].GROUP.find(x => x.GROUP_ID === u.GROUP_ID);
                                if (Group && Group.TOTAL && Group.TOTAL > 0) {
                                    totalGroup = Group.TOTAL;
                                }
                                if (Group && Group.NUM_CHECK && Group.NUM_CHECK > 0) {
                                    totalCheck = Group.NUM_CHECK;
                                }
                            }
                            let groupName = TextKey(u.GROUP_ID) || u.GROUP_NAME;
                            const dotcolor = (totalCheck == 0) ? "bg-dot-pale" : "bg-dot";
                            items += `<a id="jb_${u.GROUP_ID}" class='dropdown-item d-flex' data-bs-toggle="offcanvas" data-bs-target="#jobTask" aria-controls="jobTask" data-key='${u.GROUP_ID}'>
                                    <span id="dot_${u.GROUP_ID}" class='notification ${dotcolor}' style="font-size: 9px; top:unset; right:unset; width:20px; height:20px;line-height: 20px;text-align: center;color: white;margin: 3px 4px 0 0; position: relative;">${totalGroup}</span>
                                    <span class='cls-job' tkey='num_${u.GROUP_ID}' title='num_${u.GROUP_ID}' style="white-space: nowrap;overflow: hidden;text-overflow: ellipsis;">${groupName}</span>
                                    </a>`;
                        });
                        $itemsTask.html("<div id ='overflowTask'>" + items + "</div>");
                        if (!kendo.support.mobileOS) {
                            const $overflowTask = $("#overflowTask");
                            let height = $appheader.outerHeight() + 30;
                            $overflowTask.height($(window).height() - height);
                            $overflowTask.css({ 'overflow': 'auto', "height": "calc(100vh - 90px)", "max-width": "360px" });
                        }
                    }
                    if (!window.jobTask) {
                        window.jobTask = document.getElementById('jobTask');
                        window.jobTask.addEventListener('shown.bs.offcanvas', function (e) {
                            if (window.job == null) {
                                window.job = {};
                            }
                            let group_id = $(e.relatedTarget).data("key");
                            if (!window.job.id || window.job.id != group_id) {
                                window.job.id = group_id;
                                if ($("#cls-linkApproval").length > 0) {
                                    $("#cls-linkApproval").html('');
                                }
                                if ($("#cont-stepNow").length > 0) {
                                    $("#cont-stepNow").html('');
                                }
                                if ($("#cont-stepAlt").length > 0) {
                                    $("#cont-stepAlt").html('');
                                }
                            }

                            if ($("#jobTaskHeader").length > 0) {
                                $("#jobTaskHeader").html($(e.relatedTarget).html());
                            }
                            if ($("#jobTaskContent").length > 0) {
                                if ($(`#cls-linkApproval`).length == 0) {
                                    $("#jobTaskContent").append(`<div id="cls-linkApproval"></div>`);
                                }
                                if ($(`#cls-linkApproval-${group_id}`).length == 0) {
                                    $("#cls-linkApproval").append(`<div id="cls-linkApproval-${group_id}" style="padding:5px;"></div>`);
                                }
                                let grouptran = window.BELL_GROUP.find(x => x.GROUP_ID == group_id);
                                let numNow = (grouptran && grouptran.NUM_CHECK) ? grouptran.NUM_CHECK : 0;
                                let numAlt = (grouptran && grouptran.TOTAL) ? (grouptran.TOTAL - numNow) : 0;
                                /* Vẽ tab */
                                if ($(`#cls-tab-TaskContent`).length == 0) {
                                    let clstab = `
                                <div id="cls-tab-TaskContent">
                                    <ul>
                                        <li class="k-active">
                                            <span id="tab-stepNow" tkey="lbl_cont_stepNow" style="font-size: 11px;font-weight: bold;">${TextKey("lbl_cont_stepNow")} (${numNow})</span>
                                        </li>
                                        <li>
                                            <span id="tab-stepAlt" tkey="lbl_cont_stepAlt" style="font-size: 11px;font-weight: bold;">${TextKey("lbl_cont_stepAlt")} (${numAlt})</span>
                                        </li>
                                    </ul>
                                    <div id="cont-stepNow"></div>
                                    <div id="cont-stepAlt"></div>
                                </div>`;
                                    $("#jobTaskContent").append(clstab);
                                    $(`#cls-tab-TaskContent`).kendoTabStrip({
                                        animation: {
                                            open: {
                                                effects: "fadeIn"
                                            }
                                        }
                                    });
                                }
                                if ($("#tab-stepNow").length > 0) {
                                    $("#tab-stepNow").text(`${TextKey("lbl_cont_stepNow")} (${numNow})`);
                                }
                                if ($("#tab-stepAlt").length > 0) {
                                    $("#tab-stepAlt").text(`${TextKey("lbl_cont_stepAlt")} (${numAlt})`);
                                }

                            }
                            if (window.JobTranOffsetNow && window.JobTranOffsetNow[window.job.id] != undefined && window.JobTranOffsetNow[window.job.id] != null && window.JobTranOffsetNow[window.job.id] >= 0 && window.JobTranId == window.job.id) {
                                window.JobTranOffsetNow[window.job.id] = 0;
                                if (window.JobTranFetchNow[JobTranId] && window.JobTranFetchNow[JobTranId] > 0) {
                                    window.JobTranFetchNow[JobTranId] = 0;
                                }
                            }
                            if (window.JobTranOffsetAlt && window.JobTranOffsetAlt[window.job.id] != undefined && window.JobTranOffsetAlt[window.job.id] != null && window.JobTranOffsetAlt[window.job.id] >= 0 && window.JobTranId == window.job.id) {
                                window.JobTranOffsetAlt[window.job.id] = 0;
                                if (window.JobTranFetchAlt[JobTranId] && window.JobTranFetchAlt[JobTranId] > 0) {
                                    window.JobTranFetchAlt[JobTranId] = 0;
                                }
                            }
                            LoadbyJobTranIdv2(window.job.id, $("#jobTaskContent"));
                        });
                    }
                    d.resolve(history);
                })
                .fail(function (er) {
                    d.reject(er);
                });
        }
        return d.promise();
    };
    function RenderTabTaskv2(element, current, idButtonMore, source, listMsg, JobTranId, Fetch) {
        let htm = "";
        let grouptran = window.BELL_GROUP.find(x => x.GROUP_ID == JobTranId);
        let numNow = (grouptran && grouptran.NUM_CHECK) ? grouptran.NUM_CHECK : 0;
        let numAlt = (grouptran && grouptran.TOTAL) ? (grouptran.TOTAL - numNow) : 0;
        let RowsSize = source.length;
        if (current == "NOW") {
            RowsSize = numNow;
        }
        else if (current == "ALT") {
            RowsSize = numAlt;
        }
        for (let z = 0; z < source.length; z++) {
            let a = source[z];
            //if (z + 1 > Fetch) {
            //    break;
            //}

            let idlist = `list_${JobTranId}${a.FR_KEY_REFERENCE}`;
            if ($("#" + idlist).length == 0) {
                let str = "";
                let button = GetTaskButton(a, listMsg);
                let list2 = listMsg.filter(x => x.JOB_TRAN_ID === JobTranId && x.FR_KEY_REFERENCE.toUpperCase() === a.FR_KEY_REFERENCE.toUpperCase() && x.ID > 1)
                    .sort(function (a, b) { return (a.ID - b.ID); });
                list2.map(function (a, i, d) {
                    str += `<div class="k-message-group k-alt k-no-avatar">
                        <div class="k-message k-only">
                            <time class="k-message-time" style="opacity:1;left:auto;">${kendo.toString(new Date(a.JOB_TRAN_DATE), "dd'-'MM HH:mm", "u")}</time>
                            <div class="k-bubble" style="padding:4px 8px;">
                                <b style="font-size:10px;font-weight: 500;">${a.EMPLOYEE_ID_TRANSF_NAME} | ${a.JOB_TRAN_STATUS_NAME}</b><br>
                                <span class='fs-12'>${a.JOB_COMMENT}</span>
                            </div>
                        </div>
                    </div>`;
                });
                let JobTranName = TextKey("num_" + a.JOB_TRAN_ID) || a.JOB_TRAN_NAME;
                htm = `<div id="${idlist}" class="k-message-list k-avatars fs-11" style="margin-top:5px;">
                    <div class="k-message-group w-100 p-0" style="max-width:100%">
                        <div class="k-bubble w-100">
                            <div clas="col-md-12" style="width:100%;overflow:auto;">
                                <b class="btn-job" data-key="${a.FR_KEY_REFERENCE}" data-num="0" style="line-height:20px;cursor: pointer; font-size:11px;font-weight: 500;">
                                    <b class="exicon" style="vertical-align: middle;"><i class="fa fa-plus-square-o fs-12"></i></b>&nbsp;
                                    <span tkey="num_${a.JOB_TRAN_ID}">${JobTranName}</span></br>
                                    ${a.EMPLOYEE_NAME} | ${kendo.toString(new Date(a.JOB_TRAN_DATE), "dd'-'MM HH:mm", "u")}
                                </b>
                                <div style="float:right;">${button}</div><br>
                                <span class='fs-12' style='background-color: #b9cace;padding: 2px 5px;border-radius: 6px;'>${a.JOB_TRAN_STATUS_NAME}</span><br>
                                <span class='fs-13'>${a.JOB_COMMENT}</span>
                            </div>
                            <div id="${a.FR_KEY_REFERENCE}" clas="col-md-12" style="width:100%; padding:5px 10px; overflow:auto; display:none;">
                                ${str}
                            </div>
                        </div>
                            
                    </div>
                </div>`;

                element.append(htm);
            }
        }
        $("#" + idButtonMore).remove();
        if ($("#" + idButtonMore).length == 0 && RowsSize > Fetch) {
            let btn_more = `<div>&nbsp;<a href='javascript:void(${Fetch})' onclick="LoadbyJobTranIdv1('${JobTranId}',window.JobTranContentElement, 100, '${current}');return false;" class="cls-job" tkey='lbl_JobMore' style='color: #526fc8;font-weight: bolder;text-decoration: underline;'>${TextKey('lbl_JobMore')}</a></div>`;
            if ($("#" + idButtonMore).length == 0) {
                btn_more = `<div id="${idButtonMore}">` + btn_more + `</div>`;
                element.append(btn_more);
            }
            else {
                $("#" + idButtonMore).html(btn_more);
            }
        }
    }
    window.LoadbyJobTranIdv2 = function (JobTranId, element, pagesize = 0, current = "ALL") {
        let htm = "";
        window.LoadBellNowReady = false;
        window.LoadBellAltReady = false;
        window.JobTranContentElement = element;
        let DM_JOB_TRAN = JSON.parse(sessionStorage.DM_JOB_TRAN);
        let tran_id = DM_JOB_TRAN.filter(x => x.GROUP_ID === JobTranId).map(x => x.JOB_TRAN_ID).join(",");
        if (!window.JobTranId || window.JobTranId != JobTranId) {
            window.JobTranId = JobTranId;
        }
        /* Load dữ liệu now */
        if (current == "ALL" || current == "NOW") {
            if (current == "NOW") {
                window.LoadBellAltReady = true;
            }
            window.JobTransactionNow = [];
            if (!window.JobTranOffsetNow) {
                window.JobTranOffsetNow = [];
            }
            if (window.JobTranOffsetNow && !window.JobTranOffsetNow[JobTranId]) {
                window.JobTranOffsetNow[JobTranId] = 0;
            }
            if (!window.JobTranFetchNow) {
                window.JobTranFetchNow = [];
            }
            if (window.JobTranFetchNow && !window.JobTranFetchNow[JobTranId]) {
                window.JobTranFetchNow[JobTranId] = 0;
            }
            window.JobTranOffsetNow[JobTranId] = window.JobTranFetchNow[JobTranId];
            pagesize = (pagesize > 0) ? pagesize : 10;
            window.JobTranFetchNow[JobTranId] = window.JobTranOffsetNow[JobTranId] + (pagesize > 0 ? pagesize : 10);

            $.getJSON('/Job_Transaction/LoadBellNowv2', { job_tran_id: JobTranId, offset: window.JobTranOffsetNow[JobTranId], fetch: window.JobTranFetchNow[JobTranId] }).then((rs) => {
                ;
                window.JobTransactionNow = rs.JOB_TRANSACTION || [];
            }).fail(er => { }).always(function (rs) {

                window.LoadBellNowReady = true;
            });
        }
        if (current == "ALL" || current == "ALT") {
            if (current == "ALT") {
                window.LoadBellNowReady = true;
            }
            window.JobTransactionAlt = [];
            if (!window.JobTranOffsetAlt) {
                window.JobTranOffsetAlt = [];
            }
            if (window.JobTranOffsetAlt && !window.JobTranOffsetAlt[JobTranId]) {
                window.JobTranOffsetAlt[JobTranId] = 0;
            }
            if (!window.JobTranFetchAlt) {
                window.JobTranFetchAlt = [];
            }
            if (window.JobTranFetchAlt && !window.JobTranFetchAlt[JobTranId]) {
                window.JobTranFetchAlt[JobTranId] = 0;
            }
            window.JobTranOffsetAlt[JobTranId] = window.JobTranFetchAlt[JobTranId];
            pagesize = (pagesize > 0) ? pagesize : 10;
            window.JobTranFetchAlt[JobTranId] = window.JobTranOffsetAlt[JobTranId] + (pagesize > 0 ? pagesize : 10);

            $.getJSON('/Job_Transaction/LoadBellAltv2', { job_tran_id: JobTranId, offset: window.JobTranOffsetAlt[JobTranId], fetch: window.JobTranFetchAlt[JobTranId] }).then((rs) => {
                window.JobTransactionAlt = rs.JOB_TRANSACTION || [];
            }).fail(er => { }).always(function (rs) {
                window.LoadBellAltReady = true;
            });

        }
        DelayValue("LoadBellNowReady", (func) => {
            DelayValue("LoadBellAltReady", (func) => {
                /* Đơn cần duyệt hiện tại */
                let ArrNow = window.JobTransactionNow.filter(x => x.ID === 1).sort(function (a, b) { return (new Date(b.JOB_TRAN_DATE).getTime() - new Date(a.JOB_TRAN_DATE).getTime()); });
                /* Đơn còn lại chưa hoàn hành */
                let ArrAlt = window.JobTransactionAlt.filter(x => x.ID === 1).sort(function (a, b) { return (new Date(b.JOB_TRAN_DATE).getTime() - new Date(a.JOB_TRAN_DATE).getTime()); });
                /* Tìm link màn hình duyệt */
                const mergedArray = [...ArrNow, ...ArrAlt];
                let list1 = mergedArray.filter(x => x.ID === 1).sort(function (a, b) { return (new Date(b.JOB_TRAN_DATE).getTime() - new Date(a.JOB_TRAN_DATE).getTime()); });
                if ($(`#cls-linkApproval-${JobTranId}`).length > 0) {
                    $(`#cls-linkApproval-${JobTranId}`).html(GetLinkApproveAll(JobTranId, list1));
                }

                if (current == "ALL" || current == "NOW") {
                    RenderTabTaskv2($("#cont-stepNow"), "NOW", `btnMoreNow${JobTranId}`, ArrNow, window.JobTransactionNow, JobTranId, window.JobTranFetchNow[JobTranId]);
                }
                if (current == "ALL" || current == "ALT") {
                    RenderTabTaskv2($("#cont-stepAlt"), "ALT", `btnMoreAlt${JobTranId}`, ArrAlt, window.JobTransactionAlt, JobTranId, window.JobTranFetchAlt[JobTranId])
                }

                //InitTranslate($(".cls-job[tkey]"), window.langResource, "Job");

                $(".btn-job").unbind()
                    .on("click", function () {
                        let id = $(this).data("key");
                        let num = $(this).data("num");
                        if (num == 0) {
                            $(this).data("num", 1);
                            $($(this).find(".exicon")).html('<i class="fa fa-minus-square-o fs-12"></i>');
                        }
                        else {
                            $(this).data("num", 0);
                            $($(this).find(".exicon")).html('<i class="fa fa-plus-square-o fs-12"></i>');
                        }
                        $("#" + id).toggle();
                    });
                $(".btn-vehile-confirm").unbind()
                    .on("click", function () {
                        let id = $(this).data("key");
                        $.post("/Hr_Vehicle/Finish", { id: id }, function (data) {
                            if (data.Errors) {
                                let n = $("#popupNotification")
                                    .kendoNotification({
                                        position: { bottom: 80 },
                                        show: function onShow(e) {
                                            e.element.parent().css({ zIndex: 9999997 });
                                        }
                                    }).data("kendoNotification");
                                n.show(data.Errors.SERVER.errors[0]);
                                return;
                            }
                            LoadbyJobTranId(window.job.id, $("#jobTaskContent"));
                            ftsvn.server.sendJob(window.job.id, sessionStorage.EMPLOYEE_ID);
                        }, "json");
                    });

            }, 100, false);
        }, 100, false);
    };

    function GetLinkApproveAll(job_tran_id, listMsg) {
        let btn_all = "";
        switch (job_tran_id) {
            case "TASK_ASSIGN":
                {
                    let foundv = listMsg.find(x => x.TYPE_PLAN == "");
                    if (foundv) {
                        let links = GetUrlSelf(job_tran_id);
                        btn_all += `<div>&nbsp;<a href='${links.linkApproval}' class="cls-job" tkey='lbl_LinkToApproval_TASK_ASSIGN' style='color: #526fc8;font-weight: bolder;text-decoration: underline;'>Mở màn hình giao việc dự án</a></div>`;
                    }
                    let foundv1 = listMsg.find(x => x.TYPE_PLAN == "v1");
                    if (foundv1) {
                        let links = GetUrlSelf(job_tran_id, { TYPE_PLAN: "v1"});
                        btn_all += `<div>&nbsp;<a href='${links.linkApproval}' class="cls-job" tkey='lbl_LinkToApproval_TASK_ASSIGN_V1' style='color: #526fc8;font-weight: bolder;text-decoration: underline;'>Mở màn hình giao việc trực tiếp</a></div>`;
                    }
                    break;
                }
            case "MEETING_ROOM":
                {
                    let foundv = listMsg.find(x => x.TYPE_PLAN == "");
                    if (foundv) {
                        let links = GetUrlSelf(job_tran_id);
                        btn_all += `<div>&nbsp;<a href='${links.linkApproval}' class="cls-job" tkey='lbl_LinkToApproval_MEETING_ROOM' style='color: #526fc8;font-weight: bolder;text-decoration: underline;'>Mở màn hình lịch họp cá nhân</a></div>`;
                    }
                    let foundv1 = listMsg.find(x => x.TYPE_PLAN == "Service");
                    if (foundv1) {
                        let links = GetUrlSelf(job_tran_id, { TYPE_PLAN: "Service" });
                        btn_all += `<div>&nbsp;<a href='${links.linkApproval}' class="cls-job" tkey='lbl_LinkToApproval_MEETING_ROOM_SERVICE' style='color: #526fc8;font-weight: bolder;text-decoration: underline;'>Mở màn hình duyệt phòng họp</a></div>`;
                    }
                    break;
                }
            default:
                {
                    let workflow = listMsg.find(x => x.JOB_TRAN_GROUP_ID != undefined && x.JOB_TRAN_GROUP_ID != null && x.JOB_TRAN_GROUP_ID.trim() != "");
                    let maxrow = workflow ? { JOB_TRAN_GROUP_ID: workflow.JOB_TRAN_GROUP_ID } : undefined;
                    let links = GetUrlSelf(job_tran_id, maxrow);
                    btn_all = `<div>&nbsp;<a href='${links.linkApproval}' class="cls-job" tkey='lbl_LinkToApproval' style='color: #526fc8;font-weight: bolder;text-decoration: underline;'>Mở màn hình duyệt</a></div>`;
                    break;
                }
        }
        return btn_all;
    }

    //Tính số nhân viên online
    function InitFtsvn() {
        Delay("isReady", function (func) {
            const code = encodeURIComponent(localStorage.getItem('id') || "");
            const user = encodeURIComponent(sessionStorage.USER_ID || "");
            const employee = encodeURIComponent(sessionStorage.EMPLOYEE_ID || "");
            const platform = encodeURIComponent(window.navigator.platform || "");

            window.ftsvn = new signalR.HubConnectionBuilder().withUrl(`/ftsvnhub?code=${code}&user=${user}&employee=${employee}&platform=${platform}`).withAutomaticReconnect().build();
            //Hàm cập nhật lại online users.
            window.ftsvn.on("recalculateOnlineUsers", function (rs) {
                $('#useronline').text(rs.num);
                if ($('#item_UserOline').length > 0) {
                    rs.DM_USER_ONLINE.map(x => {
                        $('#item_UserOline').append(`<div class="p-3 border-bottom"><i class="fe fe-user"></i><span class='ps-2' style="float: right;">${x}</span></div>`)
                    })
                }
                if (window.User_Online !== null &&
                    window.User_Online !== undefined) {
                    User_Online.SetDataSource(User_Online, rs);
                }
            });

            // Bắt đầu kết nối
            window.ftsvn.start()
                .then(() => {
                    //Delay("isReady", function (func) {
                    //    if (user) {
                    //        window.ftsvn.invoke("SendOnlineUsers");
                    //    }
                    //})
                    /* Đăng xuất trên thiết bị khác, cùng tài khoản */
                    //if (sessionStorage.getItem('ClearDevice')) {
                    //    ftsvn.server.logoutDevice(sessionStorage.USER_ID, localStorage.getItem('id'));
                    //    sessionStorage.setItem('ClearDevice', false);
                    //}
                })
                .catch(err => console.error("Lỗi khi kết nối SignalR:", err.toString()));

        });
        

        // Xử lý sự kiện nhận tin nhắn từ server
        //window.ftsvn.on("ReceiveMessage", function (message) {
        //    console.log("Tin nhắn từ server:", message);
        //    // Gọi hàm Blazor để hiển thị tin nhắn
        //    window.Blazor.invokeMethodAsync('YourBlazorApp', 'HandleMessage', message)
        //        .catch(err => console.error("Lỗi khi gọi Blazor:", err));
        //});

       

        //window.ftsvn.disconnected(function () {
        //    setTimeout(function () {
        //         window.ftsvn.start({ pingInterval: null });
        //    }, 1000);
        //});
               

        //ftsvn.connection.qs = { 'id': localStorage.getItem('id'), 'user': sessionStorage.USER_ID, 'employee': sessionStorage.EMPLOYEE_ID, 'platform': window.navigator.platform };
        //// register online user at the very begining of the page
        //// Start the connection.

        //$.connection.hub.logging = true;
        //$.connection.hub.start({ pingInterval: null })
        //    .done(function () {
        //        // Call the Send method on the hub. 
        //        const connectionId = $.connection.hub.id;
        //        ftsvn.server.send();
        //        //ftsvn.server.sendJob(null, sessionStorage.EMPLOYEE_ID);
        //        /* Đăng xuất trên thiết bị khác, cùng tài khoản */
        //        if (sessionStorage.getItem('ClearDevice')) {
        //            ftsvn.server.logoutDevice(sessionStorage.USER_ID, localStorage.getItem('id'));
        //            sessionStorage.setItem('ClearDevice', false);
        //        }
        //    })
        //    .fail(function () { });

        //$.connection.hub.disconnected(function () {
        //    setTimeout(function () {
        //        $.connection.hub.start({ pingInterval: null });
        //    }, 1000);
        //});

        //// Create a function that the hub can call to recalculate online users.
        //ftsvn.client.recalculateOnlineUsers = function (rs) {
        //    // Add the message to the page. 
        //    $('#useronline').text(rs.num);
        //    if ($('#item_UserOline').length > 0) {
        //        rs.DM_USER_ONLINE.map(x => {
        //            $('#item_UserOline').append(`
        //             <div class="p-3 border-bottom">
        //                <i class="fe fe-user"></i><span class='ps-2' style="float: right;">${x.user}</span>
        //              </div>
        //            `)
        //        })
        //    }
        //    if (window.User_Online !== null &&
        //        window.User_Online !== undefined) {
        //        User_Online.SetDataSource(User_Online, rs);
        //    }
        //};
        //ftsvn.client.logout = function (rs) {
        //    if (sessionStorage.LOGIN_TYPE === "YOHO_MAIL") {
        //        window.location.href = "/Login/logoutYohoMail?Email=" + sessionStorage.LOGIN_MAIL;
        //    }
        //    else if (sessionStorage.LOGIN_TYPE === "MS_MAIL") {
        //        window.location.href = "/Login/LogoutMS";
        //    }
        //    else {
        //        // Add the message to the page. 
        //        sessionStorage.clear();
        //        window.location.href = "/Portal/Login";
        //    }
        //};
        //ftsvn.client.logoutOtherDevice = function (rs) {
        //    // Add the message to the page. 
        //    let msg0 = "";
        //    if (localStorage.lang != "en") {
        //        msg0 = "Tài khoản của bạn đã được đăng nhập ở 1 thiết bị khác";
        //    }
        //    else {
        //        msg0 = "Your account is already logged in on another device";
        //    }
        //    if (window.Notify) {
        //        window.Notify.warning(msg0);
        //    }
        //    setTimeout(function () {
        //        $.post("/Login/Logout", function (data) {
        //            if (data == "True") {
        //                ftsvn.server.logout(sessionStorage.USER_ID, localStorage.getItem('id'));
        //            }
        //        });
        //    }, 5000);
        //};
        //ftsvn.client.Job = function (id) {
        //    if (sessionStorage.BellVersion == "v1") {
        //        AsyncBellv1().done(function (dt) {
        //            InitTranslate($("[tkey]").not("[tkey^='mnu_']").not(".cls-job[tkey]"), window.langResource, InitHash());
        //            InitTranslate($(".cls-job[tkey]"), window.langResource, "Job");
        //        });
        //    }
        //    else if (sessionStorage.BellVersion == "v2") {
        //        AsyncBellv2().done(function (dt) {
        //            InitTranslate($("[tkey]").not("[tkey^='mnu_']").not(".cls-job[tkey]"), window.langResource, InitHash());
        //            InitTranslate($(".cls-job[tkey]"), window.langResource, "Job");
        //        });
        //    }
        //    else {
        //        AsyncBell().done(function (dt) {
        //            InitTranslate($("[tkey]").not("[tkey^='mnu_']").not(".cls-job[tkey]"), window.langResource, InitHash());
        //            InitTranslate($(".cls-job[tkey]"), window.langResource, "Job");
        //        });
        //    }
        //};
        //ftsvn.client.resetUser = function () {
        //    /* 2 user trùng trình duyệt trên thiết bị thì cảnh báo, đăng xuất */
        //    $.post("/Login/Logout", function (data) {
        //        if (data == "True") {
        //            sessionStorage.clear();
        //            window.location.href = "/Portal/Login";
        //        }
        //    });
        //};
        //ftsvn.client.getMessagesChat = function (message_ids, prkey_jobtran, basename) {
        //    let jsbase = window[basename];
        //    if (jsbase != undefined && jsbase.ChatBox != undefined) {
        //        jsbase.ChatBox.Message.Get(message_ids, jsbase);
        //    }
        //    pushChatMessage(message_ids, prkey_jobtran);
        //};
        //ftsvn.client.renderTyping = function (employee_id, basename) {
        //    let jsbase = window[basename];
        //    if (jsbase != undefined && jsbase.ChatBox != undefined) {
        //        jsbase.ChatBox.Message.ShowTyping(employee_id, jsbase);
        //    }
        //};
        //ftsvn.client.clearTyping = function (employee_id, basename) {
        //    let jsbase = window[basename];
        //    if (jsbase != undefined && jsbase.ChatBox != undefined) {
        //        jsbase.ChatBox.Message.HideTyping(employee_id, jsbase);
        //    }
        //};
        //ftsvn.client.SyncMailProgress = function (id, text, isfinish) {
        //    if (isfinish) {
        //        if ($(`#MailProgress #${id}`).length > 0) {
        //            $(`#MailProgress #${id}`).remove();
        //        }
        //        if ($(".cls-MailProgress").length < 1) {
        //            $("#DropdownMailProgress").removeClass("flicker-on");
        //        }
        //    }
        //    else {
        //        $("#DropdownMailProgress").addClass("flicker-on");
        //        if ($(`#MailProgress #${id}`).length === 0) {
        //            $(`#MailProgress`).append(`
        //                <a id="${id}" class="dropdown-item cls-MailProgress" href="#" style="padding:8px 16px;">
        //                    <div style="font-size:10px;"><i class="fe fe-mail"></i>&nbsp;<span id="txt${id}">${text}</span></div>
        //                    <div class="progress progress-md" style="width: 100%; height: 2px;">
        //                        <div class="progress-bar progress-bar-indeterminate bg-info"></div>
        //                    </div>
        //                </a>
        //            `);
        //        }
        //        else {
        //            $("#txt" + id).text(text);
        //        }
        //    }
        //};
        //ftsvn.client.SyncDivProgress = function (id, text, isfinish, data) {
        //    if (isfinish) {
        //        if ($(`#divProgress #${id}`).length > 0) {
        //            $(`#divProgress #${id}`).remove();
        //        }
        //        $("#divProgress").css("display", "none");
        //    }
        //    else {
        //        $("#divProgress").css("display","flex");
        //        if ($(`#divProgress #${id}`).length === 0) {
        //            $(`#divProgress`).append(`
        //                <div id="${id}" class="dropdown-item cls-MailProgress" href="#" style="padding:8px 16px;color: #333;width: 300px;">
        //                    <div style="font-size:10px;"><span id="txt${id}">${text}</span></div>
        //                    <div class="progress progress-md" style="width: 100%; height: 2px;">
        //                        <div class="progress-bar progress-bar-indeterminate bg-info"></div>
        //                    </div>
        //                </div>
        //            `);
        //        }
        //        else {
        //            $("#txt" + id).text(text);
        //        }
        //    }
        //    $('#divProgress').trigger("SyncDivProgress", {
        //        isfinish: isfinish,
        //        data: data,
        //    });
        //};
        //ftsvn.client.SyncDataPlatform = function (id, link, data) {
        //    $('#divDataPlatform').trigger("SyncDataPlatform", {
        //        data: data,
        //    });
        //};
    };
    //Sự kiện đăng xuất
    //function initLogout() {
    //    $(document)
    //        .off("click", "#logout")
    //        .on("click", "#logout", function () {
    //            $.post("/Login/Logout", function (data) {
    //                if (data == "True") {
    //                    ftsvn.server.logout(sessionStorage.USER_ID, localStorage.getItem('id'));
    //                }
    //            });
    //        });
    //}
    function SessionEnd() {
        return new Promise(async (resolve, reject) => {
            try {
                let response = await fetch('/Base/IsSessionEnd');
                if (response.status === 200) {
                    let rs = await response.text();
                    if (rs == "1")
                        resolve(true);
                    else
                        resolve(false);
                }
            } catch (error) {
                resolve(false);
            }
        });
    }
    /* Preloader */
    function preloader() {
        if ($('body > .pageload').length) {
            if ($('body').hasClass('page-loaded')) {
                return;
            }
            $('body').addClass('page-loaded').removeClass('page-loading');
            $('body > .pageload').fadeOut();
        }
    }
    function initSwitch() {
        $('.demo-icon').click(function () {
            if ($('.demo_changer').hasClass("active")) {
                $('.demo_changer').animate({ "right": "-270px" }, function () {
                    $('.demo_changer').removeClass("active");
                });
            } else {
                $('.demo_changer').animate({ "right": "0px" }, function () {
                    $('.demo_changer').addClass("active");
                });
            }
        });
        //p-scroll bar
        const ps5 = new PerfectScrollbar('.sidebar-right1', {
            useBothWheelAxes: true,
            suppressScrollX: true,
        });
        $('.app-content').click(function () {
            if ($('.demo_changer').hasClass("active")) {
                $('.demo_changer').animate({ "right": "-270px" }, function () {
                    $('.demo_changer').removeClass("active");
                });
            }
        });
        if (sessionStorage.USER_GROUP_ID.indexOf("ADMIN") == -1) {
            $('.fixed-plugin').hide();
            return;
        }

        /* màu nền trang web */
        $('[name=bg-theme]').change(function () {
            let value = $(this).filter(':checked').val();
            if (value == "dark-mode") {
                bgstylemenu.forEach((element) => { document.body.classList.remove(element); });
                bgstyleheader.forEach((element) => { document.body.classList.remove(element); });
            }
            bgtheme.forEach((element) => { document.body.classList.remove(element); });
            document.body.classList.add(value);
            SideBar.Set();
        });
        /* màu nền menu-left */
        $('[name=bg-style-menu]').change(function () {
            let value = $(this).filter(':checked').val();
            bgstylemenu.forEach((element) => { document.body.classList.remove(element); });
            document.body.classList.add(value);
            SideBar.Set();
        });
        /* màu nền header */
        $('[name=bg-style-header]').change(function () {
            let value = $(this).filter(':checked').val();
            bgstyleheader.forEach((element) => { document.body.classList.remove(element); });
            document.body.classList.add(value);
            SideBar.Set();
        });
        /* nền */
        $('[name=sm-layout]').change(function () {
            let value = $(this).filter(':checked').val();
            smlayout.forEach((element) => {
                document.body.classList.remove("sidenav-toggled");
                document.body.classList.remove(element);
            });
            if (value !== 'default-sidemenu') {
                document.body.classList.add("sidenav-toggled")
            }
            document.body.classList.add(value);
            SideBar.Set();
        });

        /* logo mini */
        $("#sidebar-logo-mini").change(function () {
            SideBar.SyncLogo("#sidebar-logo-mini", "#preview-logo-mini", ".logo-mini");
        });
        $("#preview-logo-mini")
            .resizable({
                resize: function (e, ui) {
                    const el = $(ui.originalElement).clone();
                    el.removeClass();
                    el.removeAttr("id");
                    $(".logo-mini").each(function () {
                        $(this).css("width", el.width());
                        $(this).css("height", el.height());
                    });
                },
                stop: function (e, ui) {
                    SideBar.Set();
                }
            })
            .draggable({
                drag: function (e) {
                    const el = $(this).clone();
                    el.removeClass();
                    el.removeAttr("id");
                    $(".logo-mini").each(function () {
                        $(this).css("top", el.css("top"));
                        $(this).css("left", el.css("left"));
                    });
                },
                stop: function (e, ui) {
                    SideBar.Set();
                }
            });

        /* logo normal */
        $("#sidebar-logo-normal").change(function () {
            SideBar.SyncLogo("#sidebar-logo-normal", "#preview-logo-normal", ".logo-normal");
        });
        $("#preview-logo-normal")
            .resizable({
                resize: function (e, ui) {
                    const el = $(ui.originalElement).clone();
                    el.removeClass();
                    el.removeAttr("id");
                    $(".logo-normal").each(function () {
                        $(this).css("width", el.width());
                        $(this).css("height", el.height());
                    });
                },
                stop: function (e, ui) {
                    SideBar.Set();
                }
            })
            .draggable({
                drag: function (e) {
                    const el = $(this).clone();
                    el.removeClass();
                    el.removeAttr("id");
                    $(".logo-normal").each(function () {
                        $(this).css("top", el.css("top"));
                        $(this).css("left", el.css("left"));
                    });
                },
                stop: function (e, ui) {
                    SideBar.Set();
                }
            });
    };
    function initMenu() {
        //if ($("#mnl").length === 0) {
        //    preloader();
        //    return;
        //}
        //if (!sessionStorage.getItem("MENU")) {
        //    $.post("../Menu/InitMenuSession", { Module: window.Module }, function (data) {
        //        if (typeof (Storage) === "undefined") {
        //            alert("Rất tiếc, trình duyệt của bạn không hỗ trợ Local Storage...");
        //            preloader();
        //            return;
        //        }

        //        sessionStorage.setItem("MENU", data);
        //        TranslateMenu($.parseHTML(sessionStorage.getItem("MENU")), "@UserName", "@OrganizationName");
        //    }, "json");
        //}
        //else {
        //    TranslateMenu($.parseHTML(sessionStorage.getItem("MENU")), "@UserName", "@OrganizationName");
        //}

        //clear filter url location history
        $(document).on('click', '.cls-history-clear', function (event) {
            event.preventDefault();
            window.history.replaceState({}, document.title, window.location.pathname);
            window.location.reload();
        });

        
        // Activate sidebar slide toggle
        $(document).on("click", "[data-bs-toggle='slide']", function (e) {
            let $this = $(this);
            let checkElement = $this.next();
            let animationSpeed = 300,
                slideMenuSelector = '.slide-menu';
            if (checkElement.is(slideMenuSelector) && checkElement.is(':visible')) {
                checkElement.slideUp(animationSpeed, function () {
                    checkElement.removeClass('open');
                });
                checkElement.parent("li").removeClass("is-expanded");
            }
            else if ((checkElement.is(slideMenuSelector)) && (!checkElement.is(':visible'))) {
                var parent = $this.parents('ul').first();
                var ul = parent.find('ul:visible').slideUp(animationSpeed);
                ul.removeClass('open');
                var parent_li = $this.parent("li");
                checkElement.slideDown(animationSpeed, function () {
                    checkElement.addClass('open');
                    parent.find('li.is-expanded').removeClass('is-expanded');
                    parent_li.addClass('is-expanded');
                });
            }
            if (checkElement.is(slideMenuSelector)) {
                e.preventDefault();
            }
        });

        // Activate sidebar slide toggle
        $(document).on("click", "[data-bs-toggle='sub-slide']", function (e) {
            var $this = $(this);
            var checkElement = $this.next();
            var animationSpeed = 300,
                slideMenuSelector = '.sub-slide-menu';
            if (checkElement.is(slideMenuSelector) && checkElement.is(':visible')) {
                checkElement.slideUp(animationSpeed, function () {
                    checkElement.removeClass('open');
                });
                checkElement.parent("li").removeClass("is-expanded");
            }
            else if ((checkElement.is(slideMenuSelector)) && (!checkElement.is(':visible'))) {
                var parent = $this.parents('ul').first();
                var ul = parent.find('ul:visible').slideUp(animationSpeed);
                ul.removeClass('open');
                var parent_li = $this.parent("li");
                checkElement.slideDown(animationSpeed, function () {
                    checkElement.addClass('open');
                    parent.find('li.is-expanded').removeClass('is-expanded');
                    parent_li.addClass('is-expanded');
                });
            }
            if (checkElement.is(slideMenuSelector)) {
                e.preventDefault();
            }
        });

        // Activate sidebar slide toggle
        $(document).on("click", "[data-bs-toggle='sub-slide2']", function (e) {
            var $this = $(this);
            var checkElement = $this.next();
            var animationSpeed = 300,
                slideMenuSelector = '.sub-slide-menu2';
            if (checkElement.is(slideMenuSelector) && checkElement.is(':visible')) {
                checkElement.slideUp(animationSpeed, function () {
                    checkElement.removeClass('open');
                });
                checkElement.parent("li").removeClass("is-expanded");
            }
            else if ((checkElement.is(slideMenuSelector)) && (!checkElement.is(':visible'))) {
                var parent = $this.parents('ul').first();
                var ul = parent.find('ul:visible').slideUp(animationSpeed);
                ul.removeClass('open');
                var parent_li = $this.parent("li");
                checkElement.slideDown(animationSpeed, function () {
                    checkElement.addClass('open');
                    parent.find('li.is-expanded').removeClass('is-expanded');
                    parent_li.addClass('is-expanded');
                });
            }
            if (checkElement.is(slideMenuSelector)) {
                e.preventDefault();
            }
        });

        // Show imput Search in mobile
        $(document).on("click", "[data-bs-toggle='search']", function (e) {
            var body = $("body");
            if (body.hasClass('search-gone')) {
                body.addClass('search-gone');
                body.removeClass('search-show');
            } else {
                body.removeClass('search-gone');
                body.addClass('search-show');
            }
        });
        /* sự kiện hover chuột vào .app-sidebar */
        $(document).on({
            mouseenter: function () {
                if ($('.app').hasClass('sidenav-toggled')) {
                    $('.app').addClass('sidenav-toggled1');
                }
            },
            mouseleave: function () {
                if ($('.app').hasClass('sidenav-toggled')) {
                    $('.app').removeClass('sidenav-toggled1');
                }
            }
        }, ".app-sidebar");
        /* sự kiện hover chuột vào menu */
        //$(".app-sidebar").hover(function () {
        //    if ($('.app').hasClass('sidenav-toggled')) {
        //        $('.app').addClass('sidenav-toggled1');
        //    }
        //}, function () {
        //    if ($('.app').hasClass('sidenav-toggled')) {
        //        $('.app').removeClass('sidenav-toggled1');
        //    }
        //});
        /* sự kiện auto complete search màn hình phân quyền */
        if ($("#search_menu").length > 0) {
            $("#search_menu").autocomplete({
                source: "../Menu/InitSearchMenu",
                forcus: function (envent, ui) {
                    $("#search_menu").val(ui.item.label);
                    return false;
                },
                select: function (event, ui) {
                    window.location.href = window.location.origin + ui.item.href;
                    return false;
                }
            }).autocomplete("instance")._renderItem = function (ul, item) {
                return $("<li>")
                    .append(`<a href ='${item.href}'>${item.label}</a>`)
                    .appendTo(ul);
            };
        }
       
        
    };
    function toggleSidebar() {
        // Toggle Sidebar
        $(document).on('click', '[data-bs-toggle="sidebar"]', function (event) {
            event.preventDefault();
            $('.app').toggleClass('sidenav-toggled');
            setTimeout(() => {
                $('.app').trigger("resizecard");
            }, 500);

        });

        var w = $(window);
        if (w.outerWidth() <= 1024) {
            $("body").addClass("sidebar-gone");
            $(document).off("click", "body").on("click", "body", function (e) {
                if ($(e.target).hasClass('sidebar-show') || $(e.target).hasClass('search-show')) {
                    $("body").removeClass("sidebar-show");
                    $("body").addClass("sidebar-gone");
                    $("body").removeClass("search-show");
                }
            });
        } else {
            $("body").removeClass("sidebar-gone");
        }
    };
    function TranslateMenu(selector, UserName, OrganizationName) {
        InitTranslate($(selector).find("[tkey]"), window.langResource, "Menu");
        $("#mnl").append(selector);
        document.title = $("#" + sessionStorage.MENU_ID).text();
        /* Mở rộng menu */
        $(".app-sidebar li a").each(function () {
            var pageUrl = window.location.href.split(/[?#]/)[0];
            if (this.href == pageUrl) {
                $(this).addClass("active");
                $(this).parent().addClass("is-expanded");
                $(this).parent().parent().prev().addClass("active");
                $(this).parent().parent().addClass("open");
                $(this).parent().parent().prev().addClass("is-expanded");
                $(this).parent().parent().parent().addClass("is-expanded");
                $(this).parent().parent().parent().parent().addClass("open");
                $(this).parent().parent().parent().parent().prev().addClass("active");
                $(this).parent().parent().parent().parent().parent().addClass("is-expanded");
                $(this).parent().parent().parent().parent().parent().parent().prev().addClass("active");
                $(this).parent().parent().parent().parent().parent().parent().parent().addClass("is-expanded");
            }
        });
        //preloader();
    };
    //var uiKeyCode = {
    //    Init: function () {
            
    //        $(document).on("click", ".btnExcuteUI", function (e) {
    //            const event = $(this).data("event");
    //            const fn = $(this).data("fn");
    //            if (event) {
    //                let scope = window;
    //                const keys = event.split(".");
    //                keys.forEach(x => scope = scope[x]);
    //                Execute(scope, fn, e);
    //            }
    //        });
    //        $('*').keydown(async (e) => {
    //            if (e.keyCode === 120) {
    //                if (("," + sessionStorage.USER_GROUP_ID + ",").indexOf(",ADMIN,") != -1) {
    //                    this.Dialog("open");
    //                }
    //                else {
    //                    const isPer = await kendoPerSetting();
    //                    if (isPer) {
    //                        this.Dialog("open");
    //                    }
    //                }
    //            }
    //        });
    //    },
    //    Dialog: function (action) {
    //        if (!window.ui)
    //            window.ui = {};
    //        if (!window.ui.dl_dialogF9) {
    //            if ($("#dl_dialogF9").length === 0) {
    //                $("body").append(`<div id='dl_dialogF9'><div id="pageSetting"></div></div>`);
    //            }
    //            window.ui.dl_dialogF9 = $("#dl_dialogF9").kendoWindow({
    //                visible: false,
    //                width: 450,
    //                title: "",
    //                resizable: false,
    //                modal: true,
    //                actions: ["Close"],
    //            }).data("kendoWindow");

    //        }
    //        if (action === "open") {
    //            let ArrayBase = [];
    //            for (let name in window) {
    //                if (window[name] && window[name].classname == "Base") {
    //                    ArrayBase.push(name);
    //                }
    //            }
    //            $("#pageSetting").html('');
    //            for (let x in ArrayBase) {
    //                let key = ArrayBase[x];
    //                $("#pageSetting").append(`
    //                            <h5>${window[key].TableName}</h5>
    //                            <div class='row'>
    //                                <div class='col-md-4 col-12 col-xs-12'><button class="btnExcuteUI" data-event="${key}.SyncUI" data-fn="SyncToolbarTaskboard" style="width:100%;">Board Toolbar</button></div>
    //                                <div class='col-md-4 col-12 col-xs-12'><button class="btnExcuteUI" data-event="${key}.SyncUI" data-fn="SyncToolbar" style="width:100%;">Grid Toolbar</button></div>
    //                                <div class='col-md-4 col-12 col-xs-12'><button class="btnExcuteUI" data-event="${key}.SyncUI" data-fn="SyncToolbarEdit" style="width:100%;">Popup Toolbar</button></div>
    //                            </div>
    //                        `);
    //            }
    //            if (window.ui.dl_dialogF9) {
    //                window.ui.dl_dialogF9.open().center();
    //            }
    //        }
    //        else if (action === "close") {
    //            if (window.ui.dl_dialogF9) {
    //                window.ui.dl_dialogF9.open().center();
    //            }
    //        }
    //    }
    //}
    var SideBar = {
        Init: function () {
            /* load file json, khởi tạo */
            this.Get().done(function (rs) {
                if (rs && rs[SideBarHash]) {
                    const json = rs[SideBarHash];

                    /* màu nền menu left */
                    let bien1 = "bg-style-menu";
                    if (json[bien1] !== undefined && json[bien1] !== null) {
                        $(`[name=${bien1}][value=${json[bien1]}]`).attr('checked', '');
                        bgstylemenu.forEach((element) => { document.body.classList.remove(element); });
                        document.body.classList.add(json[bien1]);
                    }

                    /* màu nền header */
                    let bien2 = "bg-style-header";
                    if (json[bien2] !== undefined && json[bien2] !== null) {
                        $(`[name=${bien2}][value=${json[bien2]}]`).attr('checked', '');
                        bgstyleheader.forEach((element) => { document.body.classList.remove(element); });
                        document.body.classList.add(json[bien2]);
                    }

                    /* màu nền menu left */
                    let bien0 = "bg-theme";
                    if (json[bien0] !== undefined && json[bien0] !== null) {
                        $(`[name=${bien0}][value=${json[bien0]}]`).attr('checked', '');
                        if (json[bien0] == "dark-mode") {
                            bgstylemenu.forEach((element) => { document.body.classList.remove(element); });
                            bgstyleheader.forEach((element) => { document.body.classList.remove(element); });
                        }
                        bgtheme.forEach((element) => { document.body.classList.remove(element); });
                        document.body.classList.add(json[bien0]);
                    }

                    let bien3 = "sm-layout";
                    if (json[bien3] !== undefined && json[bien3] !== null) {
                        $(`[name=${bien3}][value=${json[bien3]}]`).attr('checked', '');
                        let value = $(`[name=${bien3}][value=${json[bien3]}]`).val();
                        smlayout.forEach((element) => {
                            document.body.classList.remove("sidenav-toggled");
                            document.body.classList.remove(element);
                        });
                        if (value !== 'default-sidemenu') {
                            document.body.classList.add("sidenav-toggled")
                        }
                        document.body.classList.add(json[bien3]);
                    }

                    /* logo mini */
                    let bien4 = "logo-mini";
                    if (json[bien4] !== undefined && json[bien4] !== null) {
                        json[bien4] = JSON.parse(json[bien4]);
                        $(".logo-mini").each(function () {
                            if (json[bien4]["src"]) {
                                $(this).attr("src", json[bien4]["src"]);
                            }
                            if (json[bien4]["width"]) {
                                $(this).css("width", json[bien4]["width"]);
                            }
                            if (json[bien4]["height"]) {
                                $(this).css("height", json[bien4]["height"]);
                            }
                            if (json[bien4]["left"]) {
                                $(this).css("left", json[bien4]["left"]);
                            }
                            if (json[bien4]["top"]) {
                                $(this).css("top", json[bien4]["top"]);
                            }
                        });
                        let $prLogoMini = $("#preview-logo-mini");
                        if (json[bien4]["src"]) {
                            $prLogoMini.attr("src", json[bien4]["src"]);
                        }
                        if (json[bien4]["width"]) {
                            $prLogoMini.css("width", `calc(${json[bien4]["width"]} + 8px)`);
                        }
                        if (json[bien4]["height"]) {
                            $prLogoMini.css("height", `calc(${json[bien4]["height"]} + 8px)`);
                        }
                        if (json[bien4]["left"]) {
                            $prLogoMini.css("left", json[bien4]["left"]);
                        }
                        if (json[bien4]["top"]) {
                            $prLogoMini.css("top", json[bien4]["top"]);
                        }

                    }

                    /* logo normal */
                    let bien5 = "logo-normal";
                    if (json[bien5] !== undefined && json[bien5] !== null) {
                        json[bien5] = JSON.parse(json[bien5]);
                        $(".logo-normal").each(function () {
                            if (json[bien5]["src"]) {
                                $(this).attr("src", json[bien5]["src"]);
                            }
                            if (json[bien5]["width"]) {
                                $(this).css("width", json[bien5]["width"]);
                            }
                            if (json[bien5]["height"]) {
                                $(this).css("height", json[bien5]["height"]);
                            }
                            if (json[bien5]["left"]) {
                                $(this).css("left", json[bien5]["left"]);
                            }
                            if (json[bien5]["top"]) {
                                $(this).css("top", json[bien5]["top"]);
                            }
                        });
                        let $prLogoNormal = $("#preview-logo-normal");
                        if (json[bien5]["src"]) {
                            $prLogoNormal.attr("src", json[bien5]["src"]);
                        }
                        if (json[bien5]["width"]) {
                            $prLogoNormal.css("width", `calc(${json[bien5]["width"]} + 8px)`);
                        }
                        if (json[bien5]["height"]) {
                            $prLogoNormal.css("height", `calc(${json[bien5]["height"]} + 8px)`);
                        }
                        if (json[bien5]["left"]) {
                            $prLogoNormal.css("left", json[bien5]["left"]);
                        }
                        if (json[bien5]["top"]) {
                            $prLogoNormal.css("top", json[bien5]["top"]);
                        }

                    }
                }
                initSwitch();
            })
        },
        Get: function () {
            /* Lấy dữ liệu file json */
            let d = $.Deferred();
            DotNet.invokeMethodAsync('FTSvnWeb.Server', 'GetConfigDefault')
                .then(rs => {
                    try {
                        rs = JSON.parse(rs);
                    } catch { }
                    d.resolve(rs);
                })
                .catch(error => {
                    d.reject(error);
                });
            return d.promise();
        },
        Set: function () {
            /* Lưu dữ liệu file json */
            let json = {};
            json[SideBarHash] = {
                "User_Id": sessionStorage.USER_ID,
                "Date": GetDateTime(new Date()),
                "bg-theme": $('[name=bg-theme]:checked').val(),
                "bg-style-menu": $('[name=bg-style-menu]:checked').val(),
                "bg-style-header": $('[name=bg-style-header]:checked').val(),
                "sm-layout": $('[name=sm-layout]:checked').val(),
                "logo-mini": {
                    "src": $($(".logo-mini")[0]).attr("src"),
                    "width": $($(".logo-mini")[0]).css("width"),
                    "height": $($(".logo-mini")[0]).css("height"),
                    "left": $($(".logo-mini")[0]).css("left"),
                    "top": $($(".logo-mini")[0]).css("top"),
                },
                "logo-normal": {
                    "src": $($(".logo-normal")[0]).attr("src"),
                    "width": $($(".logo-normal")[0]).css("width"),
                    "height": $($(".logo-normal")[0]).css("height"),
                    "left": $($(".logo-normal")[0]).css("left"),
                    "top": $($(".logo-normal")[0]).css("top"),
                }
            };
            $.post('/JsonFile/UpdateJson',
                {
                    hash: SideBarHash,
                    langJS: JSON.stringify(json),
                    langUrl: '../Widget/default/' + 'default.json'
                },
                function (response) {
                    console.log(response);
                });
        },
        SyncLogo: function (input, preview, logo) {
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
                            $(this).attr("src", $(preview).attr("src"));
                            $(this).css("width", $(preview).css("width"));
                            $(this).css("height", $(preview).css("height"));
                            $(this).css("left", $(preview).css("left"));
                            $(this).css("top", $(preview).css("top"));
                        });
                        SideBar.Set();
                    }
                });
            }
        },
    };
    // Upload ảnh CMTND/CCCD
    var IDCard = {
        Init: function () {
            btnUpID
                .off("click")
                .on("click", function () {
                    IDCard.Open();
                });
        },
        Open: function () {
            if ($("#dl_IDCard").length === 0) {
                $(document.body).append(`<div id="dl_IDCard" title="lbl_upload_CCCD" style="display:none; padding: 0 0;">
                    <div class="col-lg-12" style="margin: 15px auto">
                        <div class="row">
                            <div class="col-lg-6 col-xs-12">
                                <img class="img-id_before img-responsive mar-auto" src="../../Images/img2-md.jpg" alt="">
                                <a id="btn_IdUpBefore" tkey="lbl_ID_UPLOAD_BEFORE" title="lbl_ID_UPLOAD_BEFORE" class="btn-image btn-u btn-u-sm" href="javascript:void(0);" style="display: flex ; align-items: center; justify-content: center" onclick="document.getElementById('EmployeeIdentityBefore').click()">Upload Mặt trước</a>
                            </div>
                            <div class="col-lg-6 col-xs-12">
                                <img class="img-id_after img-responsive mar-auto" src="../../Images/img2-md.jpg" alt="">
                                <a id="btn_IdUpAfter" tkey="lbl_ID_UPLOAD_AFTER" title="lbl_ID_UPLOAD_AFTER" class="btn-image btn-u btn-u-sm" href="javascript:void(0); " style="display: flex; align-items: center; justify-content: center" onclick="document.getElementById('EmployeeIdentityAfter').click()">Upload Mặt sau</a>
                            </div>
                        </div>
                    </div>
                    <input type="file" id="EmployeeIdentityBefore" accept="image/*" style="display:none;" />
                    <input type="file" id="EmployeeIdentityAfter" accept="image/*" style="display:none;" />
                </div>`
                );
                $("#btn_IdUpBefore").text($("#lbl_ID_UPLOAD_BEFORE").text());
                $("#btn_IdUpAfter").text($("#lbl_ID_UPLOAD_AFTER").text());
            }
            if (!$("#dl_IDCard").data("kendoWindow")) {
                $("#dl_IDCard").kendoWindow({
                    width: (kendo.support.mobileOS ||
                        $(window).width() < 768) ? ($(window).width() - 21) : 700,
                    height: 420,
                    title: $("#lbl_upload_CCCD").text(),
                    visible: false,
                    modal: true,
                    actions: [
                        "Close"
                    ],
                }).data("kendoWindow");
            }
            $("#EmployeeIdentityBefore")
                .unbind()
                .bind("change", function (event) {
                    IDCard.handleFileIdentity(event, true)
                });
            $("#EmployeeIdentityAfter")
                .unbind()
                .bind("change", function (event) {
                    IDCard.handleFileIdentity(event, false)
                });

            IDCard.Read();
            $("#dl_IDCard").data("kendoWindow").center().open();
        },
        Read: function () {
            $.ajax({
                type: "GET",
                url: "/Hr_Employee_Images/Read",
                contentType: "application/json; charset=utf-8",
                dataType: 'json',
                data: {
                    Condittion: sessionStorage.EMPLOYEE_ID,
                    Employee_Id: sessionStorage.EMPLOYEE_ID,
                    isCreateModel: false,
                    MENU_ID: sessionStorage.MENU_ID
                },
                success: function (result) {
                    if (result != undefined && result.HR_EMPLOYEE_IMAGES.length > 0) {
                        if (result.HR_EMPLOYEE_IMAGES[0]["IDENTITY_BEFORE"] != "AAAAAA==" && result.HR_EMPLOYEE_IMAGES[0]["IDENTITY_BEFORE"] != null) {
                            let ImageUriIDBefore = 'data:image/*;base64,' + result.HR_EMPLOYEE_IMAGES[0]["IDENTITY_BEFORE"];
                            $("img.img-id_before").attr("src", ImageUriIDBefore);
                        }
                        if (result.HR_EMPLOYEE_IMAGES[0]["IDENTITY_AFTER"] != "AAAAAA==" && result.HR_EMPLOYEE_IMAGES[0]["IDENTITY_AFTER"] != null) {
                            let ImageUriIDAfter = 'data:image/*;base64,' + result.HR_EMPLOYEE_IMAGES[0]["IDENTITY_AFTER"];
                            $("img.img-id_after").attr("src", ImageUriIDAfter);
                        }
                    }

                }
            });
        },
        UpdateImageIdentity: function (image, Condittion, isBf) {
            kendo.ui.progress($("#dl_IDCard"), true);
            $.ajax({
                dataType: "json",
                url: "/Hr_Employee_Images/UpdateIdentityAfter",
                type: 'POST',
                data: { imageUri: image, Condittion: Condittion, isIdbf: isBf },
                success: function (data) {
                    kendo.ui.progress($("#dl_IDCard"), false);
                    if (data[0] == "Errors") {
                        alert(data[1]);
                        return;
                    }
                    IDCard.Read();
                },
                error: function (xhr, ajaxOptions, thrownError) {
                    kendo.ui.progress($("#dl_IDCard"), false);
                    alert(xhr.status);
                }
            });
        },
        handleFileIdentity: function (event, isBf) {
            var input = event.target;
            for (var i = 0; i < input.files.length; i++) {
                if (input.files[i].size > 3 * 1024 * 1024) {
                    alert("Max size: 3MB");
                    return;
                }
                var TypeArr = ['image/jpg', 'image/jpeg', 'image/png'];
                if ($.inArray(input.files[i].type, TypeArr) == -1) {
                    alert(input.files[i].name + "| jpg, jpeg, png")
                    return;
                }
            }
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    var dataURL = reader.result;
                    var ImageUri = dataURL.split(",", 2);
                    IDCard.UpdateImageIdentity(ImageUri[1], sessionStorage.EMPLOYEE_ID, isBf);
                };
                reader.readAsDataURL(input.files[0]);
            }
        },
    };
    var userphoto = {
        init: function () {
            $("#refresh-fa-icon").click((e) => {
                $(e.target).addClass("fa-spin");
                this.read().then((rs) => {
                    setTimeout(() => { $(e.target).removeClass("fa-spin");  }, 2000);                   
                }, (err) => { });
            });
        },
        read: function () {
            return new Promise((resolve, reject) => {
                $.post("/Hr_Employee_Images/Read",
                    {
                        Employee_Id: sessionStorage.EMPLOYEE_ID,
                        isCreateModel: false,
                        MENU_ID: sessionStorage.MENU_ID
                    },
                    function (rs) {
                        if (rs.HR_EMPLOYEE_IMAGES.length > 0 && rs.HR_EMPLOYEE_IMAGES[0].EMPLOYEE_PHOTO !== "AAAAAA==" && rs.HR_EMPLOYEE_IMAGES[0].EMPLOYEE_PHOTO !== null) {
                            localStorage.setItem("user_photo", rs.HR_EMPLOYEE_IMAGES[0].EMPLOYEE_ID + ":" + rs.HR_EMPLOYEE_IMAGES[0].EMPLOYEE_PHOTO);
                            $(".user-photo").attr("src", "data:image/*;base64," + rs.HR_EMPLOYEE_IMAGES[0].EMPLOYEE_PHOTO);                            
                        }
                        resolve(true);
                    }, "json")
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        console.error("Lỗi yêu cầu AJAX:", textStatus, errorThrown, jqXHR.status);
                        reject(new Error(`Yêu cầu thất bại: ${textStatus} - ${errorThrown}`));
                    });
            });
        },
        getlocal: function () {
            const regex = new RegExp(`^${sessionStorage.EMPLOYEE_ID}:`);
            let user_photo = localStorage.user_photo.replace(regex, "");
            $(".user-photo").attr("src", "data:image/*;base64," + user_photo);
        },
    }

    function init() {
        /* change favicon */
        if (localStorage["logo-icon"]) {
            $(".logo-icon").attr("href", localStorage["logo-icon"]);
        };
        initNotify();
        /*initService();*/
        /*initFireBase();*/
        InitFtsvn();
        toggleSidebar();
        $(window).resize(toggleSidebar);
        initMenu();
        /*initLogout();*/
        Delay("isReady", (func) => {
            SideBar.Init();
        });
       
        //if (userphoto) {
        //    userphoto.init();
        //    if (localStorage.user_photo !== undefined && localStorage.user_photo !== null && localStorage.user_photo !== "" && localStorage.user_photo.startsWith(sessionStorage.EMPLOYEE_ID + ":")) {
        //        userphoto.getlocal()
        //    }
        //    else {
        //        userphoto.read();
        //    }
        //}
        /*ftsvn.client.Job(null);*/
        //uiKeyCode.Init();
        //setInterval(() => {
        //    SessionEnd().then((rs) => {
        //        if (rs === false) {
        //            alert(TextKey("MSG_SESSION_TIMEOUT"));
        //        }
        //    })
        //}, 300000);
    }
    init();
    //Delay("isReady", function (func) {
        
    //});
})(jQuery);

