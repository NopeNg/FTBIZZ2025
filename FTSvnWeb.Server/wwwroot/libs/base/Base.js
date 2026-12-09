/*******************************************************************************************************
*                          
*
*                                          _oo0oo_
*                                         o8888888o
*                                         88" . "88
*                                         (| -_- |)
*                                         0\  =  /0
*                                       ___/`---'\___
*                                     .'|\|       |/|'.
*                                    / \|||\  :  /|||/ \
*                                   / _||||| -:- |||||_ \
*                                  |   |\\\\  -  ////|   |
*                                 |  \_||''\\---//''||_/  |
*                                 \  .-\__ . '-' .___/-.  /
*                                ___'. .'  /--.--\  `. .'___
*                             ."" '<  `.___\_<|>_/___.' >' "".
*                            | | :  `- \`.;`\ _ /`;.`/ - ` : | |
*                            \  \ `_.   \_ __\ /__ _/   .-` /  /
*                        =====`-.____`.___ \_____/___.-`___.-'=====
*                                          `=---='
*
* ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
* Create Date: 4.2.2021
* Firts Trust Solution Viet Nam
* Create by: bao.nguyen                     
***********************************************************************************************************/
class Base {
    constructor(i, menuid) {
        i = (i == 0) ? i : (i || "");
        this.index = i;
        this.langheader = false;
        this._uid = Date.now();
        this.name = "$_" + i;
        this.classname = "Base";
        this.model = "model";
        this.pageid = "page";
        this.bindid = document.body;
        this.datalist = { id: "datalist" + this.index };
        this.ui = {};
        this.sys = {};
        this.type = "grid";
        this.MenuId = menuid || null;
        this.isCopy = false;
        this.FlagNew = false;//Add Or Edit
        this.Job_Tran_Id = "";
        this.Type_Plan = "";
        this.TableName = "";
        this.titlename = "";
        this.DataSet = null;
        this.IdField = "PR_KEY";
        this.row = "row" + i;
        this.rowTransfer = "rowTransfer" + i;
        this.Condittion = "1=1";
        this.DataRead = null;
        this.Controller = "Controller";
        this.ComponentName = "";
        this.Action = { Read: 'Read', Create: 'Add', Update: 'UpdateRows', UpdateOnly: 'Edit', Destroy: 'Delete', AddNewRow: 'AddNewRow', Rules: "Rules" };
        this.Storage_Config = null;
        this.UserInfo = null;
        this.Template = { rowTemplate: undefined, altRowTemplate: undefined };
        this.isRead = true;
        this.isUpdateData = false;
        this.setRow = [];
        this.setAdded = [];
        this.setDeleted = [];
        this.setModified = [];
        this.SaveAndClose = false;
        this.IsOnline = false;
        this.isCreateJson = false;
        this.Period = { toggle: false, Start: 1 };
        this.sysdefault = {
            row: {},
            date: "dd/MM/yyyy",
            time: "HH:mm",
            number: "#,#.######",
            listDate: [
                "HH:mm",
                "HH:mm:ss",
                "dd/MM/yyyy",
                "dd/MM/yyyy HH:mm",
                "dd/MM/yyyy HH:mm:ss",
                "MM/dd/yyyy HH:mm",
                "MM/dd/yyyy HH:mm:ss",
            ],
            gridDate: [
                "{0:HH:mm}",
                "{0:HH:mm:ss}",
                "{0:dd/MM/yyyy}",
                "{0:dd/MM/yyyy HH:mm}",
                "{0:dd/MM/yyyy HH:mm:ss}",
                "{0:MM/dd/yyyy HH:mm}",
                "{0:MM/dd/yyyy HH:mm:ss}",
            ],
            listNumber: ["n", "n0", "n1", "c", "c0", "c1", "p", "p0", "p1", "#,#.######"],
            gridNumber: ["{0:n}", "{0:n0}", "{0:n1}", "{0:c}", "{0:c0}", "{0:c1}", "{0:p}", "{0:p0}", "{0:p1}", "{0:#,#.######}"],
            gridAggregate: ["sum", "max", "min", "count", "average"],
            tools: ["bold", "italic", "underline", "strikethrough", "justifyLeft", "justifyCenter", "justifyRight", "justifyFull", "insertUnorderedList", "insertOrderedList", "insertUpperRomanList", "insertLowerRomanList", "indent", "outdent", "createLink", "unlink", "insertImage", "insertFile", "subscript", "superscript", "tableWizard", "createTable", "addRowAbove", "addRowBelow", "addColumnLeft", "addColumnRight", "deleteRow", "deleteColumn", "mergeCellsHorizontally", "mergeCellsVertically", "splitCellHorizontally", "splitCellVertically", "tableAlignLeft", "tableAlignCenter", "tableAlignRight", "viewHtml", "formatting", "cleanFormatting", "copyFormat", "applyFormat", "fontName", "fontSize", "foreColor", "backColor", "print"]
        };
        this.grid = {
            _: this,
            stt: true,
            id: "grid" + i,
            source: {
                sorts: [], /* sắp sếp dataSource */
                schema: [],
                define: {},
                filter: null,
                pageSize: 100,
                aggregate: [], /* hàm tính cột */
                group: undefined,
            },
            columns: [],
            dataSource: [],
            expression: [],
            exel: {
                fileName: "Export.xlsx"
            },
            sortable: true,
            editable: true,
            checkbox: false,
            groupable: false,
            width: undefined,
            scrollable: true,
            reorderable: (kendo.support.mobileOS || $(window).width() < 768) ? false : true,
            resizable: true,
            persistSelection: false,
            selectable: "multiple, row",
            columnMenu: false,
            contextMenu: false,
            contextCommand: function () {},
            rowTemplate: undefined,
            detailTemplate: undefined,
            detailInit: undefined,
            isReadEnding: undefined,
            pageable: { pageSizes: [100, 200, 500, "all"], buttonCount: 3 },
            page: function (e) {},
            sort: function (e) {
                let that = e.sender.base;
                if (that.SyncUI.PageUI.isCheckboxAllApprove) {
                    let $allcheck = $(`#${that.grid.id} .select-all > input.k-select-checkbox`);
                    let isCheck = $allcheck.is(":checked");
                    if (isCheck) {
                        e.preventDefault();
                    }
                    let $groupcheck = $(`#${that.grid.id} .k-group-checkbox`);
                    if ($groupcheck.length > 0) {
                        let hasGroupChecked = $groupcheck.is(":checked");
                        if (hasGroupChecked) {
                            e.preventDefault();
                        }
                    }
                }
            },
            filterable: { extra: false },
            filter: function (e) {
                //console.log(e);
                //if (e.field == "Category" && e.filter !== null) {
                //    var currentFilter = []
                //    var filtersCount = e.filter.filters[0].length
                //    var value = e.filter.filters[0].value
                //    if (e.sender.dataSource.filter() !== undefined) {
                //        currentFilter = e.sender.dataSource.filter().filters // Retain the other filters
                //    }
                //    currentFilter.push({ field: "Category.CategoryName", operatot: "eq", value: value })
                //    e.preventDefault()
                //    e.sender.dataSource.filter(currentFilter)
                //}
            },
            filterMenuInit: function (e, _this) {
                var DropDown = e.container.find('[data-bind="value: filters[0].operator"]').data('kendoDropDownList');
                if (DropDown) {
                    var col = _this.grid.source.schema[e.field];
                    if (col && col.type == "string") {
                        DropDown.value("contains");
                        DropDown.trigger("change");
                    }
                }
            },
            height: GetHeightBody() - 180,
            change: function (e, _this) {
                let rows = e.sender.select();
                if (!_this.grid.editable || _this.grid.editable === "popup") {
                    let item = e.sender.dataItem(rows);
                    window[_this.model].set(_this.row, item);
                    $("#" + _this.grid.id).data("kendoGrid").expandRow(rows);
                }
                else {
                    let items = new Array();
                    for (let i = 0; i < rows.length; i++) {
                        items[i] = e.sender.dataItem(rows[i]);
                    }
                }
            },
            dataBound: function (e) {
                //if (this.dataSource.sort() && this.dataSource.sort().length > 0) {}
                if (e && e.sender && e.sender.base) {
                    let grid = e.sender;
                    let currentPage = grid.dataSource.page();
                    let pageSize = grid.dataSource.pageSize();

                    if (e.sender.base.grid.previousPage && e.sender.base.grid.previousPageSize) {
                        let isChangeSize = false;
                        // Kiểm tra sự thay đổi trang
                        if (currentPage !== e.sender.base.grid.previousPage) {
                            e.sender.base.grid.previousPage = currentPage;
                            isChangeSize = true;
                        }
                        // Kiểm tra sự thay đổi kích thước trang
                        if (pageSize !== e.sender.base.grid.previousPageSize) {
                            e.sender.base.grid.previousPageSize = pageSize || "All";
                            isChangeSize = true;
                        }
                        if (isChangeSize) {
                            if (e.sender.base.grid.Collapse.isload) {
                                if (e.sender.dataSource.view().length > 0) {
                                    $(`#${e.sender.base.grid.id} .k-grouping-row`).each(function () {
                                        e.sender.collapseGroup($(this));
                                    });
                                }
                            }
                        }
                    }
                    else {
                        e.sender.base.grid.previousPage = currentPage;
                        e.sender.base.grid.previousPageSize = pageSize;
                    }
                }
            },
            ItemSelect: function () {
                let items = [];
                let trs = this._.ui.grid.select()
                for (let i = 0; i < trs.length; i++) {
                    let item = this._.ui.grid.dataItem(trs[i]);
                    let found = items.find(x => x.uid == item.uid);
                    if (found == undefined) {
                        items[i] = item;
                    }
                }
                return items;
            },
            idSelect: function (column) {
                let items = this.ItemSelect();
                if (!column) {
                    column = this._.IdField;
                }
                let ArrayID = items.distinct(column);
                return ArrayID;
            },
            addSelect: function (arr) {
                /* Hàm này không phải evenst của kendo grid */
                let that = this;
                for (let i = 0; i < arr.length; i++) {
                    const uid = arr[i];
                    let $selected = $(`#${this.id} tr[data-uid='${uid}']`);
                    let $onlycheck = $(`#${this.id} tr[data-uid='${uid}'] .select-only > .k-select-checkbox`);
                    $selected.addClass("k-selected");
                    $onlycheck.prop("checked", true);
                }
            },
            clearSelect: function (uids) {
                /* Hàm này không phải evenst của kendo grid */
                let that = this;
                if (uids && uids.length > 0) {
                    for (let id of uids) {
                        let $selected = $(`#${this.id} tr[data-uid="${id}"]`);
                        let $onlycheck = $(`#${this.id} tr[data-uid="${id}"] .select-only > .k-select-checkbox`);
                        $selected.removeClass("k-selected");
                        $onlycheck.prop("checked", false);
                    }
                }
                else
                {
                    let $selected = $(`#${this.id} tr.k-selected`);
                    let $onlycheck = $(`#${this.id} .select-only > .k-select-checkbox`);
                    $selected.removeClass("k-selected");
                    $onlycheck.prop("checked", false);
                }
            },
            classSelect: function (cls) {
                /* Hàm này không phải evenst của kendo grid */
                let that = this;
                let arUids = [];
                let uids = this.idSelect("uid");
                for (let i = 0; i < uids.length; i++) {
                    let $tr = $("tr[data-uid='" + uids[i] + "']");
                    if ($tr.length > 0) {
                        let $found = $tr.find(cls);
                        if ($found.length > 0) {
                            arUids.push(uids[i]);
                        }
                    }
                }
                this.clearSelect();
                this.groupSelected(false);
                this.addSelect(arUids);
                if (arUids.length > 0) 
                {
                    this.groupSelected(true);
                }
                return arUids;
            },
            groupSelect: function (bool, groupValues) {
                if (groupValues && (groupValues instanceof Set || Array.isArray(groupValues)) && (groupValues.length > 0 || groupValues.size > 0))
                {
                    for (let group of groupValues) {
                        /* Tách chuỗi thành mảng các phần tử. Loại bỏ dấu [ và ] */
                        let parts = group.split('][').map(part => part.replace(/^\[|\]$/g, ''));
                        /* Tạo mảng giảm dần */
                        let result = [];
                        for (let i = parts.length; i >= 1; i--) {
                            result.push('[' + parts.slice(0, i).join('][') + ']');
                        }
                        /* Tích và bỏ tích các group */
                        for (let g of result) {
                            let parentGroup = $(`#${this._.grid.id} input.k-group-checkbox[data-group="${g}"]`);
                            if (parentGroup.length > 0) {
                                let allcheck = $(`#${this._.grid.id} td.select-only[data-group^="${g}"] > input.k-select-checkbox`);
                                let hasUnchecked = allcheck.filter(':not(:checked)').first();
                                if (hasUnchecked.length == 0) {
                                    parentGroup.prop("checked", true);
                                }
                                else {
                                    parentGroup.prop("checked", false);
                                }
                            }
                        }
                    }
                }
                else
                {
                    let elementGroup = $(`#${this._.grid.id} .k-group-checkbox`);
                    if (elementGroup.length > 0) {
                        elementGroup.prop("checked", bool);
                    }
                }                
            },
            groupSelected: function (bool) {
                let trs = $(`#${this._.grid.id} tr.k-selected`);
                let groupValues = new Set();
                trs.each(function () {
                    let dataGroup = $(this).find('td.select-only').attr('data-group');
                    if (dataGroup) groupValues.add(dataGroup);
                });
                if (groupValues && groupValues.size > 0) {
                    for (let group of groupValues) {
                        /* Tách chuỗi thành mảng các phần tử. Loại bỏ dấu [ và ] */
                        let parts = group.split('][').map(part => part.replace(/^\[|\]$/g, ''));
                        /* Tạo mảng giảm dần */
                        let result = [];
                        for (let i = parts.length; i >= 1; i--) {
                            result.push('[' + parts.slice(0, i).join('][') + ']');
                        }
                        /* Tích và bỏ tích các group */
                        for (let g of result) {
                            let parentGroup = $(`#${this._.grid.id} input.k-group-checkbox[data-group="${g}"]`);
                            if (parentGroup.length > 0) {
                                let allcheck = $(`#${this._.grid.id} td.select-only[data-group^="${g}"] > input.k-select-checkbox`);
                                let hasUnchecked = allcheck.filter(':not(:checked)').first();
                                if (hasUnchecked.length == 0) {
                                    parentGroup.prop("checked", true);
                                }
                                else {
                                    parentGroup.prop("checked", false);
                                }
                            }
                        }
                    }
                }
                else {
                    let elementGroup = $(`#${this._.grid.id} .k-group-checkbox`);
                    if (elementGroup.length > 0) {
                        elementGroup.prop("checked", bool);
                    }
                }
            },
            fieldRequire: {},
            Collapse: { isload: false },
            previousPage: 0,
            previousPageSize: 0,
        };
        this.frkey = "";
        this.isJson = false;
        this.includeChildren = false,
        this.isReadSchema = false, /* Hoàn thành đọc schema */
        this.TimeStart = new Date();
        this.TimeEnd = new Date();
        this.Lang = { LangCode: "", Hash: "", LangJS: {} };
        this.popup = {
            id: "popup" + this.index,
            visible: false,
            width: 700,
            height: "auto",
            modal: true,
            resizable: false,
            draggable: true,
            title: "",
            actions: ["close"],
            closeLoad: false,
            confirm: false,
            cancelAdd: false,
            position: "center",
            isMaximize: false,
            appendTo: document.body,
            isUsing: false,
        };
        this.Toolbar = {
            _this: this,
            Period: false,
            PrOrg: {
                _: this, id: `btnPrOrg${this.index}`, text: "Cây tổ chức", hidden: true, overflow: "auto", icon: "layout-1-by-4", showText: "overflow",
                click: function (e) {
                    this._.PrOrg.Dialog();
                    if (this._.ui.dl_PrOrg) {
                        /* Nếu cha của datalist có tồn tại class: .card > .card-body thì fix cứng top, left  */
                        let top = "35px";
                        let left = "10px";
                        if ($("#" + this._.datalist.id).closest(".card-body").length == 0) {
                            /* Nếu cha của datalist không tồn tại class: .card > .card-body thì tính top, left  */
                            let rect = $('#' + this.id)[0].getBoundingClientRect();
                            let offset = $('#' + this.id).offset();
                            /* lấy margin-top của app-content để tính top của popup */
                            let padding = parseFloat($('#' + this.id).css('padding-top')) * 2;
                            let margintop_appheader = $(".app-header").outerHeight();
                            margintop_appheader = (margintop_appheader) ? margintop_appheader : 0;
                            let margintop_sideapp = parseFloat($(".side-app").css('padding-top'));
                            margintop_sideapp = (margintop_sideapp) ? margintop_sideapp : 0;
                            top = (rect.top + window.scrollY + rect.height + padding - margintop_appheader - margintop_sideapp).toFixed(2) + "px";
                            /* lấy margin-left của app-content để tính left của popup */
                            let paddingleft = parseFloat($('#' + this.id).css('padding-left'));
                            let marginleft_sideapp = parseFloat($(".side-app").css('padding-left'));
                            marginleft_sideapp = (marginleft_sideapp) ? marginleft_sideapp : 0;
                            let marginleft_appcontent = parseFloat($(".app-content").css('margin-left'));
                            marginleft_appcontent = (marginleft_appcontent) ? marginleft_appcontent : 0;
                            left = (rect.left + window.scrollX + paddingleft - marginleft_sideapp - marginleft_appcontent).toFixed(2) + "px";
                        }

                        let dl_PrOrg = this._.ui.dl_PrOrg;
                        let popup = dl_PrOrg.popup;

                        if (!dl_PrOrg.options.autoBind && !dl_PrOrg.dataSource.data().length) {
                            dl_PrOrg.treeview._progress(true);
                            if (dl_PrOrg._isFilterEnabled()) {
                                dl_PrOrg._search();
                            } else {
                                dl_PrOrg.dataSource.fetch();
                            }
                        }

                        if (popup.visible() || !dl_PrOrg._allowOpening()) {
                            return;
                        }

                        popup.one("activate", dl_PrOrg._focusInputHandler);
                        popup._hovered = true;
                        popup.open(left, top);
                    }
                }
            },
            /*CheckBoxAllApply: { _: this, id: `btnCheckBoxAllApply${this.index}`, template: `<label tkey="lbl_CheckBoxAllApply" for="chk_CheckBoxAllApply${this.index}" style="margin-bottom:0;">Chọn đơn có quyền</label><input id="chk_CheckBoxAllApply${this.index}" type="checkbox" />`, text: "Chọn đơn có quyền", hidden: true, overflow: "auto"},*/
            Add: { _: this, id: `btnAdd${this.index}`, text: "Add", hidden: false, overflow: "auto", icon: "file-add", click: function (e) { this._.Create.Execute(e); } },
            Copy: {
                _: this, id: `btnCopy${this.index}`, text: "Copy", hidden: true, overflow: "auto", icon: "copy",
                click: function () {
                    let _this = this._;
                    var rowSelect = _this.ui.grid.select();
                    if (rowSelect.length == 0 || rowSelect.length > 1) {
                        _this.ui.Notification.warning($("#lbl_only_must_select_1_row").text());
                        return;
                    }
                    this._.rowCopied = _this.ui.grid.dataItem(rowSelect[0]);
                    _this.isCopy = true;
                    _this.Create.Execute();
                }
            },
            Edit: {
                _: this, id: `btnEdit${this.index}`, text: "Edit", hidden: true, overflow: "auto", icon: (kendo.version == "2021.3.914" ? "edit" : "pencil"),
                click: function () {
                    if (this._.SyncUI.PageUI.isCheckboxAllApprove) {
                        let rows = this._.ui.grid.select();
                        if (rows.length > 0) {
                            let item = this._.ui.grid.dataItem(rows[0]);
                            const uid = item.uid;
                            this._.ui.grid.clearSelection();
                            this._.ui.grid.select(`tr[data-uid=${uid}]`);
                            item = this._.ui.grid.dataItem(this._.ui.grid.select());
                            window[this._.model].set(this._.row, item);

                            /* bỏ check header */
                            if (this._.grid.checkbox) {
                                let $allcheck = $(`#${this._.grid.id} .select-all > input.k-select-checkbox`);
                                let isCheck = $allcheck.is(":checked");
                                if (isCheck) {
                                    $allcheck.prop("checked", false);
                                }
                            }
                        }
                    }
                    if (this._.grid.checkbox) {
                        this._.grid.groupSelect(false);
                        this._.grid.groupSelected(true);
                    }
                    this._.Edit.Click();
                }
            },
            Delete: { _: this, id: `btnDelete${this.index}`, text: "Delete", hidden: false, overflow: "auto", icon: (kendo.version == "2021.3.914" ? "delete" : "trash"), click: function (ev) { this._.Destroy.Execute(ev); } },
            Update: { _: this, id: `btnUpdate${this.index}`, text: "Update", hidden: false, overflow: "auto", icon: "save", click: function (e) { this._.Update.Execute(e); } },
            Refresh: { _: this, id: `btnRefresh${this.index}`, text: "Refresh", hidden: false, overflow: "auto", icon: (kendo.version == "2021.3.914" ? "refresh" : "arrow-rotate-cw-small"), click: function () { this._.Read.Execute(); } },
            Submit: {
                _: this, id: `btnSubmit${this.index}`, text: "Submit", hidden: true, overflow: "auto", icon: "track-changes",
                click: function () {
                    this._.Submit.sender.idtarget = this.id;
                    if (this._.Submit.isDialog) {
                        this._.Submit.Dialog();
                        this._.ui.dl_Submit.open().center();
                    }
                    else {
                        this._.Submit.Execute();
                    }
                }
            },
            Withdraw: {
                _: this, id: `btnWithdraw${this.index}`, text: "Withdraw", hidden: true, overflow: "auto", icon: "track-changes-enable",
                click: function () {
                    this._.Withdraw.sender.idtarget = this.id;
                    if (this._.Withdraw.isDialog) {
                        this._.Withdraw.Dialog();
                        this._.ui.dl_Withdraw.open().center();
                    }
                    else {
                        this._.Withdraw.Execute();
                    }
                }
            },
            Check: {
                _: this, id: `btnCheck${this.index}`, text: "Check", hidden: true, overflow: "auto", icon: "check-outline", isclick: false,
                click: function () {
                    this.isclick = true;
                    this._.Check.sender.idtarget = this.id;
                    if (this._.Check.isDialog) {
                        this._.Check.Dialog();
                        this._.ui.dl_Check.open().center();
                    }
                    else {
                        this._.Check.Execute();
                    }
                }
            },
            Accept: {
                _: this, id: `btnAccept${this.index}`, text: "Accept", hidden: true, overflow: "auto", icon: "track-changes-accept",
                click: function () {
                    this._.Accept.sender.idtarget = this.id;
                    if (this._.Accept.isDialog) {
                        this._.Accept.Dialog();
                        this._.ui.dl_Accept.open().center();
                    }
                    else {
                        this._.Accept.Execute();
                    }
                }
            },
            Approval: {
                _: this, id: `btnApproval${this.index}`, text: "Approval", hidden: true, overflow: "auto", icon: "track-changes-accept", isclick: false,
                click: function () {
                    this.isclick = true;
                    this._.Approval.sender.idtarget = this.id;
                    if (this._.Approval.isDialog) {
                        this._.Approval.Dialog();
                        this._.ui.dl_Approval.open().center();
                    }
                    else {
                        this._.Approval.Execute();
                    }
                }
            },
            InProgress: {
                _: this, id: `btnInProgress${this.index}`, text: "InProgress", hidden: true, overflow: "auto", icon: "track-changes-accept", isclick: false,
                click: function () {
                    this.isclick = true;
                    this._.InProgress.sender.idtarget = this.id;
                    if (this._.InProgress.isDialog) {
                        this._.InProgress.Dialog();
                        this._.ui.dl_InProgress.open().center();
                    }
                    else {
                        this._.InProgress.Execute();
                    }
                }
            },
            Finish: {
                _: this, id: `btnFinish${this.index}`, text: "Finish", hidden: true, overflow: "auto", icon: "track-changes-accept", isclick: false,
                click: function () {
                    this.isclick = true;
                    this._.Finish.sender.idtarget = this.id;
                    if (this._.Finish.isDialog) {
                        this._.Finish.Dialog();
                        this._.ui.dl_Finish.open().center();
                    }
                    else {
                        this._.Finish.Execute();
                    }
                }
            },
            Reject: {
                _: this, id: `btnReject${this.index}`, text: "Reject", hidden: true, overflow: "auto", icon: "track-changes-enable", click: function () {
                    this._.Reject.sender.idtarget = this.id;
                    this._.Reject.Execute();
                }
            },
            Retract: { _: this, id: `btnRetract${this.index}`, text: "Retract", hidden: true, overflow: "auto", icon: "track-changes-reject", click: function () { this._.Retract.Execute(); } },
            Cancel: {
                _: this, id: `btnCancel${this.index}`, text: "Cancel", hidden: true, overflow: "auto", icon: "track-changes-reject",
                click: function () {
                    this._.Cancel.sender.idtarget = this.id;
                    if (this._.Cancel.isDialog) {
                        this._.Cancel.Dialog();
                        this._.ui.dl_Cancel.open().center();
                    }
                    else {
                        this._.Cancel.Execute();
                    }
                }
            },
            Forward: {
                _: this, id: `btnForward${this.index}`, text: "Forward", hidden: true, overflow: "auto", icon: "redo", isclick: false,
                click: function () {
                    this.isclick = true;
                    this._.Forward.sender.idtarget = this.id;
                    if (this._.Forward.isDialog) {
                        this._.Forward.Dialog();
                        this._.ui.dl_Forward.open().center();
                    }
                    else {
                        this._.Forward.Execute();
                    }
                }
            },
            Print: {
                _: this, id: `btnPrint${this.index}`, text: "Print", hidden: true, overflow: "auto", icon: "print", isdefault: false, isclick: false,
                click: function () {
                    if (this._.FlagNew) {
                        return this._.ui.Notification.warning("Msg_Unsaved_Not_Print");
                    }
                    this.isclick = true;
                    if (this.isdefault) {
                        this._.Print.Dialog();
                        if (this._.Print.isDialog) {
                            this._.ui.dl_Print.open().center();
                            this._.Print.Execute();
                        }
                        else {
                            this._.Print.Preview();
                        }
                    }
                    else {
                        this._.tbnPrint_click();
                    }
                }
            },
            Email: {
                _: this, id: `btnEmail${this.index}`, text: "Email", hidden: true, overflow: "auto", icon: "envelop",
                click: function () {
                    let _this = this._;
                    if (this._.Email.isDialog) {
                        this._.Email.Dialog();
                        this._.ui.dl_Email.open().center();
                    }
                    else {
                        kendo.confirm($("#msg_Email_question").text())
                            .done(function () {
                                _this.Email.Execute();
                            })
                            .fail(function () {
                                //return false;
                            });

                    }
                }
            },
            Zalo: {
                _: this, id: `btnZalo${this.index}`, text: "Zalo", hidden: true, overflow: "auto", icon: "comment",
                click: function () {
                    let _this = this._;
                    if (this._.Zalo.isDialog) {
                        this._.Zalo.Dialog();
                        this._.ui.dl_Zalo.open().center();
                    }
                    else {
                        kendo.confirm($("#msg_Zalo_question").text())
                            .done(function () {
                                _this.Zalo.Execute();
                            })
                            .fail(function () {
                                //return false;
                            });

                    }
                }
            },
            Search: { _: this, id: `btnSearch${this.index}`, text: "Search", hidden: true, overflow: "auto", icon: "search", click: function () { this._.Search.Open(); } },
            Transfer: {
                _: this, id: `btnTransfer${this.index}`, text: "Transfer", hidden: true, overflow: "auto", icon: "comment",
                click: function () {
                    this._.Transfer.Dialog();
                    this._.Transfer.Add();
                    this._.ui.dl_Transfer.open().center();
                    if (this._.Transfer.isShowMessage) {
                        $(`#JobMessage${this._.index}`).height(this._.Transfer.height - $(`#JobTransfer${this._.index}`).height() - 120);
                    }
                   /* this._.ui.dl_Transfer.css("z-index", 9999993);*/
                }
            },
            Import: { _: this, id: `btnImport${this.index}`, text: "Import", hidden: true, overflow: "auto", icon: "import", click: function () { this._.Import.Excel(); } },
            Export: { _: this, id: `btnExport${this.index}`, text: "Export", hidden: true, overflow: "auto", icon: "export", click: function () { this._.Export.Excel(); } },
            Full: {
                _: this, id: `btnFullGrid${this.index}`, text: "Full", hidden: true, overflow: "auto", icon: "full-screen",
                click: function () {
                    this._.ui.toolbar.hide($('#' + this.id));
                    this._.ui.toolbar.show($('#' + this._.Toolbar.Mini.id));
                    $("#nav-1").hide();
                    $("#main-container").removeClass("container");
                    $("#content").removeClass("col-md-9");
                    $("#header").addClass("dis-none");
                    $("#page").height("auto");
                    $("#page-content").height($("#page").height());
                    $("#main-container").css({ "padding": "0 0 10px 0" });
                    $("#footer").hide();
                    if (this._.type === "scheduler") {
                        this._.ui.scheduler.setOptions({
                            height: ($(window).height() - 120)
                        });
                        this._.ui.scheduler.refresh();
                    }
                    else if (this._.type === "gantt") {
                        this._.ui.gantt.setOptions({
                            height: ($(window).height() - 120)
                        });
                        this._.ui.gantt.refresh();
                    }
                    else if (this._.type === "popup" || this._.type === "inline" || this._.type === "grid" || this._.type === "treelist") {
                        this._.ui.grid.setOptions({
                            height: ($(window).height() - 120)
                        });
                        this._.ui.grid.refresh();
                    }
                }
            },
            Mini: {
                _: this, id: `btnMiniGrid${this.index}`, text: "Mini", hidden: true, overflow: "auto", icon: "full-screen-exit",
                click: function () {
                    this._.ui.toolbar.hide($('#' + this.id));
                    this._.ui.toolbar.show($('#' + this._.Toolbar.Full.id));
                    $("#header").removeClass("dis-none");
                    $("#content").addClass("col-md-9");
                    $("#main-container").addClass("container");
                    $("#nav-1").show();
                    $("#page").height($(window).height() - $("#header").height() - $("#footer").height() - 110);
                    $("#page-content").height($("#page").height() - $("#SeachInvoice").outerHeight() - $("#page-header").outerHeight()).css({ "overflow": "auto" });
                    $("#main-container").css({ "padding": "20px 10px 40px 10px" });
                    $("#footer").show();
                    if (this._.type === "scheduler") {
                        this._.ui.scheduler.setOptions({
                            height: ($(window).height() - 120)
                        });
                        this._.ui.scheduler.refresh();
                    }
                    else if (this._.type === "gantt") {
                        this._.ui.gantt.setOptions({
                            height: ($(window).height() - 120)
                        });
                        this._.ui.gantt.refresh();
                    }
                    else if (this._.type === "popup" || this._.type === "inline" || this._.type === "grid" || this._.type === "treelist") {
                        this._.ui.grid.setOptions({
                            height: ($(window).height() - 120)
                        });
                        this._.ui.grid.refresh();
                    }
                }
            },
            Grid: { _: this, id: `btnGrid${this.index}`, text: "Grid", hidden: false, overflow: "always", icon: "grid", click: function () { this._.Config.Open(); } },
            Form: { _: this, id: `btnForm${this.index}`, text: "Form", hidden: true, overflow: "always", icon: "form-element", click: function () { this._.ConfigForm(); } },
            Lang: { _: this, id: `btnLang${this.index}`, text: "Lang", hidden: false, overflow: "always", icon: "spell-checker", click: function () { Translate(); /* hàm trong file lang.js */ } },
            Error_Log: { _: this, id: `btnError_Log${this.index}`, text: "Error_Log", hidden: true, overflow: "always", icon: "warning", click: function () { this._.InitErrorLog(); } },
            Hide: { _: this, id: `btnHide${this.index}`, text: "Hidden button", hidden: false, overflow: "always", icon: "button", click: function () { this._.SyncUI.SyncToolbar(); } },
            StorageConfig: { _: this, id: `btnStorageConfig${this.index}`, text: "Storage Config", hidden: true, overflow: "always", icon: "config", click: function () { InitDefaultValue(true); } },
            Systemvar: {
                _: this, id: `btnSystemvar${this.index}`, text: "Systemvar", hidden: true, overflow: "always", icon: "parameters",
                click: function () {
                    if (sessionStorage.USER_GROUP_ID.indexOf("ADMIN") == -1) {
                        return alert("Need Administrators!");
                    }
                    window.open('/bien-he-thong');
                }
            },
            CheckboxAllConfig: { _: this, id: `btnCheckboxAllConfig${this.index}`, text: "Cấu hình nút: check all", hidden: true, overflow: "always", icon: "button", click: function () { this._.SyncUI.SyncCheckboxAll(); } },
        };
        this.isSync = true;
        this.isSys = true;
        this.IsRtl = true;
        this.IsPortal = false;
        this.ToolbarEdit = {
            Update: {
                _: this, id: `btnSaveEdit${this.index}`, text: "Save", hidden: false, overflow: "auto", icon: "save",
                click: function (e) {
                    this._.Update.isSaveDraft = false;
                    this._.Update.Execute(e);
                }
            },
            UpdateDraft: {
                _: this, id: `btnSaveDraftEdit${this.index}`, text: "Lưu nháp", hidden: true, overflow: "auto", icon: "save",
                click: function () {
                    this._.Update.isSaveDraft = true;
                    this._.Update.Execute();
                }
            },
            Submit: {
                _: this, id: `btnSubmitEdit${this.index}`, text: "Submit", hidden: true, overflow: "auto", icon: "track-changes",
                click: function (ev) {
                    let _this = this._;
                    this._.Submit.sender.idtarget = this.id;
                    this._.Submit.Dirty()
                        .done(function (dirty) {
                            if (!dirty) {
                                if (_this.Submit.isDialog) {
                                    _this.Submit.Dialog();
                                    _this.ui.dl_Submit.open().center();
                                }
                                else {
                                    _this.Submit.Execute();
                                }
                            }
                            else {
                                _this.Update.Execute(ev).then(function (data) {
                                        if (_this.Submit.isDialog) {
                                            _this.Submit.Dialog();
                                            _this.ui.dl_Submit.open().center();
                                        }
                                        else {
                                            _this.Submit.Execute();
                                        }
                                    }, function (ex) { });
                            }
                        })
                        .fail(function (e) {
                            _this.ui.Notification.error(e);
                        });
                }
            },
            Withdraw: {
                _: this, id: `btnWithdrawEdit${this.index}`, text: "Withdraw", hidden: true, overflow: "auto", icon: "track-changes-enable",
                click: function () {
                    this._.Withdraw.sender.idtarget = this.id;
                    if (this._.Withdraw.isDialog) {
                        this._.Withdraw.Dialog();
                        this._.ui.dl_Withdraw.open().center();
                    }
                    else {
                        this._.Withdraw.Execute();
                    }
                }
            },
            Check: {
                _: this, id: `btnCheckEdit${this.index}`, text: "Check", hidden: true, overflow: "auto", icon: "check-outline", isclick: false,
                click: function (ev) {
                    this.isclick = true;
                    let _this = this._;
                    this._.Check.sender.idtarget = this.id;
                    this._.Check.Dirty()
                        .done(function (dirty) {
                            if (!dirty) {
                                if (_this.Check.isDialog) {
                                    _this.Check.Dialog();
                                    _this.ui.dl_Check.open().center();
                                }
                                else {
                                    _this.Check.Execute(sender);
                                }
                            }
                            else {
                                _this.Update.Execute(ev).then(function (data) {
                                    setTimeout(function () {
                                        _this.ui.Notification.hide();
                                        if (_this.Check.isDialog) {
                                            _this.Check.Dialog();
                                            _this.ui.dl_Check.open().center();
                                            _this.Source.SelectByUid(window[_this.model].get(_this.row));
                                        }
                                        else {
                                            _this.Source.SelectByUid(window[_this.model].get(_this.row));
                                            _this.Check.Execute();
                                        }
                                    }, 500);
                                }, function () { });
                            }
                        })
                        .fail(function (e) {
                            _this.ui.Notification.error(e);
                        });
                }
            },
            Recheck: {
                _: this, id: `btnRecheckEdit${this.index}`, text: "Recheck", hidden: true, overflow: "auto", icon: "check-outline",
                click: function (ev) {
                    let _this = this._;
                    this._.Recheck.sender.idtarget = this.id;
                    this._.Recheck.Dirty()
                        .done(function (dirty) {
                            if (!dirty) {
                                if (_this.Recheck.isDialog) {
                                    _this.Recheck.Dialog();
                                    _this.ui.dl_Recheck.open().center();
                                }
                                else {
                                    _this.Recheck.Execute();
                                }
                            }
                            else {
                                _this.Update.Execute(ev).then(function (data) {
                                    if (_this.Recheck.isDialog) {
                                        _this.Recheck.Dialog();
                                        _this.ui.dl_Recheck.open().center();
                                    }
                                    else {
                                        _this.Recheck.Execute();
                                    }
                                }, function (xhr) { });
                            }
                        })
                        .fail(function (e) {
                            _this.ui.Notification.error(e);
                        });
                }
            },
            Accept: {
                _: this, id: `btnAcceptEdit${this.index}`, text: "Accept", hidden: true, overflow: "auto", icon: "track-changes-accept",
                click: function (ev) {
                    let _this = this._;
                    this._.Accept.sender.idtarget = this.id;
                    _this.Accept.Dirty()
                        .done(function (dirty) {
                            if (!dirty) {
                                if (_this.Accept.isDialog) {
                                    _this.Accept.Dialog();
                                    _this.ui.dl_Accept.open().center();
                                }
                                else {
                                    _this.Accept.Execute();
                                }
                            }
                            else {
                                _this.Update.Execute(ev).then(function (data) {
                                    if (_this.Accept.isDialog) {
                                        _this.Accept.Dialog();
                                        _this.ui.dl_Accept.open().center();
                                    }
                                    else {
                                        _this.Accept.Execute();
                                    }
                                }, function () { });
                            }
                        })
                        .fail(function (e) {
                            _this.ui.Notification.error(e);
                        });
                }
            },
            Approval: {
                _: this, id: `btnApprovalEdit${this.index}`, text: "Approval", hidden: true, overflow: "auto", icon: "track-changes-accept", isclick: false,
                click: function (ev) {
                    this.isclick = true;
                    let _this = this._;
                    this._.Approval.sender.idtarget = this.id;
                    this._.Approval.Dirty()
                        .done(function (dirty) {
                            if (!dirty) {
                                if (_this.Approval.isDialog) {
                                    _this.Approval.Dialog();
                                    _this.ui.dl_Approval.open().center();
                                }
                                else {
                                    _this.Approval.Execute();
                                }
                            }
                            else {
                                _this.Update.Execute(ev).then(function (data) {
                                    setTimeout(function () {
                                        _this.ui.Notification.hide();
                                        if (_this.Approval.isDialog) {
                                            _this.Approval.Dialog();
                                            _this.ui.dl_Approval.open().center();
                                            _this.Source.SelectByUid(window[_this.model].get(_this.row));
                                        }
                                        else {
                                            _this.Source.SelectByUid(window[_this.model].get(_this.row));
                                            _this.Approval.Execute();
                                        }
                                    }, 500);
                                }, function () { });
                            }
                        })
                        .fail(function (e) {
                            _this.ui.Notification.error(e);
                        });
                }
            },
            InProgress: {
                _: this, id: `btnInProgressEdit${this.index}`, text: "InProgress", hidden: true, overflow: "auto", icon: "track-changes-enable", isclick: false,
                click: function (ev) {
                    this.isclick = true;
                    let _this = this._;
                    this._.InProgress.sender.idtarget = this.id;
                    this._.InProgress.Dirty()
                        .done(function (dirty) {
                            if (!dirty) {
                                if (_this.InProgress.isDialog) {
                                    _this.InProgress.Dialog();
                                    _this.ui.dl_InProgress.open().center();
                                }
                                else {
                                    _this.InProgress.Execute();
                                }
                            }
                            else {
                                _this.Update.Execute(ev).then(function (data) {
                                    setTimeout(function () {
                                        _this.ui.Notification.hide();
                                        if (_this.InProgress.isDialog) {
                                            _this.InProgress.Dialog();
                                            _this.ui.dl_InProgress.open().center();
                                            _this.Source.SelectByUid(window[_this.model].get(_this.row));
                                        }
                                        else {
                                            _this.Source.SelectByUid(window[_this.model].get(_this.row));
                                            _this.InProgress.Execute();
                                        }
                                    }, 500);
                                }, function (ex) { });
                            }
                        })
                        .fail(function (e) {
                            _this.ui.Notification.error(e);
                        });
                }
            },
            Finish: {
                _: this, id: `btnFinishEdit${this.index}`, text: "Finish", hidden: true, overflow: "auto", icon: "track-changes-accept",
                click: function (ev) {
                    this.isclick = true;
                    let _this = this._;
                    this._.Finish.sender.idtarget = this.id;
                    this._.Finish.Dirty()
                        .done(function (dirty) {
                            if (!dirty) {
                                if (_this.Finish.isDialog) {
                                    _this.Finish.Dialog();
                                    _this.ui.dl_Finish.open().center();
                                }
                                else {
                                    _this.Finish.Execute();
                                }
                            }
                            else {
                                _this.Update.Execute(ev).then(function (data) {
                                    setTimeout(function () {
                                        _this.ui.Notification.hide();
                                        if (_this.Finish.isDialog) {
                                            _this.Finish.Dialog();
                                            _this.ui.dl_Finish.open().center();
                                            _this.Source.SelectByUid(window[_this.model].get(_this.row));
                                        }
                                        else {
                                            _this.Source.SelectByUid(window[_this.model].get(_this.row));
                                            _this.Finish.Execute();
                                        }
                                    }, 500);
                                }, function () { });
                            }
                        })
                        .fail(function (e) {
                            _this.ui.Notification.error(e);
                        });
                }
            },
            Reject: {
                _: this, id: `btnRejectEdit${this.index}`, text: "Reject", hidden: true, overflow: "auto", icon: "track-changes-enable",
                click: function (ev) {
                    this.isclick = true;
                    let _this = this._;
                    this._.Reject.sender.idtarget = this.id;
                    this._.Reject.Dirty()
                        .done(function (dirty) {
                            if (!dirty) {
                                if (_this.Reject.isDialog) {
                                    _this.Reject.Dialog();
                                    _this.ui.dl_Reject.open().center();
                                }
                                else {
                                    _this.Reject.Execute();
                                }
                            }
                            else {
                                _this.Update.Execute(ev).then(function (data) {
                                    setTimeout(function () {
                                        _this.ui.Notification.hide();
                                        if (_this.Reject.isDialog) {
                                            _this.Reject.Dialog();
                                            _this.ui.dl_Reject.open().center();
                                            _this.Source.SelectByUid(window[_this.model].get(_this.row));
                                        }
                                        else {
                                            _this.Source.SelectByUid(window[_this.model].get(_this.row));
                                            _this.Reject.Execute();
                                        }
                                    }, 500);
                                }, function () { });
                            }
                        })
                        .fail(function (e) {
                            _this.ui.Notification.error(e);
                        });

                }
            },
            Cancel: {
                _: this, id: `btnCancelEdit${this.index}`, text: "Cancel", hidden: true, overflow: "auto", icon: "track-changes-reject",
                click: function () {
                    this._.Cancel.sender.idtarget = this.id;
                    if (this._.Cancel.isDialog) {
                        this._.Cancel.Dialog();
                        this._.ui.dl_Cancel.open().center();
                    }
                    else {
                        this._.Cancel.Execute();
                    }
                }
            },
            Forward: {
                _: this, id: `btnForwardEdit${this.index}`, text: "Forward", hidden: true, overflow: "auto", icon: "redo",
                click: function (ev) {
                    this._.Forward.sender.idtarget = this.id;
                    this._.Forward.Dirty()
                        .done((dirty) => {
                            if (!dirty) {
                                if (this._.Forward.isDialog) {
                                    this._.Forward.Dialog();
                                    this._.ui.dl_Forward.open().center();
                                }
                                else {
                                    this._.Forward.Execute();
                                }
                            }
                            else {
                                this._.Update.Execute(ev).then((data) => {
                                    if (this._.Forward.isDialog) {
                                        this._.Forward.Dialog();
                                        this._.ui.dl_Forward.open().center();
                                    }
                                    else {
                                        this._.Forward.Execute();
                                    }
                                }, (ex) => { });
                            }
                        })
                        .fail((e) => {
                            this._.ui.Notification.error(e);
                        });
                }
            },
            Print: {
                _: this, id: `btnPrintEdit${this.index}`, text: "Print", hidden: true, overflow: "auto", icon: "print", isdefault: false, isclick: false,
                click: function () {
                    if (this._.FlagNew) {
                        return this._.ui.Notification.warning("Msg_Unsaved_Not_Print");
                    }
                    this.isclick = true;
                    if (this.isdefault) {
                        this._.Print.Dialog();
                        if (this._.Print.isDialog) {
                            this._.ui.dl_Print.open().center();
                            this._.Print.Execute();
                        }
                        else {
                            this._.Print.Preview();
                        }
                    }
                    else {
                        this._.tbnPrint_click();
                    }
                }
            },
            Email: {
                _: this, id: `btnEmailEdit${this.index}`, text: "Email", hidden: true, overflow: "auto", icon: "envelop",
                click: function () {
                    if (this._.Email.isDialog) {
                        this._.Email.Dialog();
                        this._.ui.dl_Email.open().center();
                    }
                    else {
                        this._.Email.Execute();
                    }
                }
            },
            Zalo: {
                _: this, id: `btnZaloEdit${this.index}`, text: "Zalo", hidden: true, overflow: "auto", icon: "comment",
                click: function () {
                    if (this._.Zalo.isDialog) {
                        this._.Zalo.Dialog();
                        this._.ui.dl_Zalo.open().center();
                    }
                    else {
                        this._.Zalo.Execute();
                    }
                }
            },
            Attach: {
                _: this, id: `btnAttachEdit${this.index}`, text: "Giấy tờ", hidden: true, overflow: "auto", icon: "folder-more", isclick: false,
                click: function () {
                    let that = this;
                    this.isclick = true;
                    this._.Attach.Dialog();
                    if (this._.Attach.isDialog) {
                        this._.Attach.ListView();
                        this._.Attach.Read.Execute().then(function () {
                            that._.ui.dl_Attach.open().center();
                        }, function () { });
                    }
                    else {
                        this._.Attach.ListView();
                        this._.Attach.Read.Execute();
                    }
                }
            },
            Transfer: {
                _: this, id: `btnTransferEdit${this.index}`, text: "Transfer", hidden: true, overflow: "always", icon: "comment",
                click: function () {
                    if (this._.FlagNew || window[this._.model][this._.row] == null) {
                        return this._.ui.Notification.warning($('#lbl_msg_empty').text());
                    }
                    this._.Transfer.Dialog();
                    this._.Transfer.Add();
                    this._.ui.dl_Transfer.open().center();
                }
            },
            GetHref: {
                _: this, id: `btnGetHrefEdit${this.index}`, text: "Lấy link URL", hidden: true, overflow: "auto", icon: "link",
                click: function () {
                    if (window[this._.model] && window[this._.model][this._.row]) {
                        alert(window.location.href.trimEnd("/") + "?id=" + window[this._.model][this._.row][this._.IdField]);
                    }
                }
            },
            Copy: {
                _: this, id: `btnCopyEdit${this.index}`, text: "Copy", hidden: true, overflow: "auto", icon: "copy",
                click: function () {
                    let _this = this._;
                    _this.Update.Execute().then(function () {
                        _this.ui.popup.close();
                        _this.isCopy = true;
                        _this.Create.Execute();
                    },
                    function () { });
                }
            },
            ChatBox: {
                _: this, id: `btnChatBoxEdit${this.index}`, text: "Chat", hidden: true, overflow: "auto", icon: "inbox",
                click: function () {
                    let that = this._;
                    this._.ChatBox.Execute();
                }
            },
            Close: { _: this, id: `btnCloseEdit${this.index}`, text: "Close", hidden: false, overflow: "auto", icon: "x", click: function () { this._.ui.popup.close() } },
            WorkFlow: {
                _: this, id: `btnWorkFlowEdit${this.index}`, text: "Workflow", hidden: false, overflow: "always", icon: "file-presentation",
                click: async function () {
                    this._.WorkFlow.Dialog();
                    if (this._.ui.dl_WorkFlow) {
                        let fileread = undefined;
                        try {
                            let rs = await this._.WorkFlow.Execute();
                            if (rs.length > 0) {
                                fileread = rs.find(x => $.fn.isfile(x.URL, "png") || $.fn.isfile(x.URL, "jpg") || $.fn.isfile(x.URL, "jpeg") || $.fn.isfile(x.URL, "PNG") || $.fn.isfile(x.URL, "JPG") || $.fn.isfile(x.URL, "JPEG"));
                                
                            }
                            if (fileread !== undefined) {
                                this._.ui.dl_WorkFlow.open().center().maximize();
                                this._.ui.dl_WorkFlow.refresh({
                                    iframe: true,
                                    url: `${fileread.URL}`,
                                });
                            }
                            else {
                                this._.WorkFlow.Render(rs);
                                this._.ui.dl_WorkFlow.open().center().maximize();
                            }  
                        } catch (ex) {}                        
                    }
                }
            },
            SyncUI: { _: this, id: `btnSyncUIEdit${this.index}`, text: "UI", hidden: true, overflow: "always", icon: "html5", click: function () { this._.SyncUI.Init(); } },
            Hide: { _: this, id: `btnHideEdit${this.index}`, text: "Hidden button", hidden: false, overflow: "always", icon: "button", click: function () { this._.SyncUI.SyncToolbarEdit(); } },
        };
        this.SYS_KENDOUI = [
            { ID: "", NAME: "Choose type...", TAG: "" },
            { ID: "password", NAME: "password", TAG: "INPUT" },
            { ID: "kendoTextBox", NAME: "kendoTextBox", TAG: "INPUT" },
            { ID: "kendoMaskedTextBox", NAME: "kendoMaskedTextBox", TAG: "INPUT" },
            { ID: "kendoNumericTextBox", NAME: "kendoNumericTextBox", TAG: "INPUT" },
            { ID: "kendoTextArea", NAME: "TextArea", TAG: "TEXTAREA" },
            { ID: "kendoEditor", NAME: "Editor", TAG: "TEXTAREA" },
            { ID: "kendoDateInput", NAME: "DateInput", TAG: "INPUT" },
            { ID: "kendoDatePicker", NAME: "DatePicker", TAG: "INPUT" },
            { ID: "kendoTimePicker", NAME: "TimePicker", TAG: "INPUT" },
            { ID: "kendoDateTimePicker", NAME: "DateTimePicker", TAG: "INPUT" },
            { ID: "kendoDateRangePicker", NAME: "DateRangePicker (chưa dùng)", TAG: "INPUT" },
            { ID: "kendoSelect", NAME: "kendoSelect", TAG: "INPUT" },
            { ID: "kendoDropDownList", NAME: "DropDownList", TAG: "INPUT" },
            { ID: "kendoComboBox", NAME: "ComboBox", TAG: "INPUT" },
            { ID: "kendoMultiSelect", NAME: "MultiSelect", TAG: "SELECT" },
            { ID: "Image", NAME: "Image", TAG: "IMAGE" },
            { ID: "Upload", NAME: "Upload", TAG: "Upload" },
            { ID: "checkbox", NAME: "checkbox", TAG: "CHECKBOX" },

            //{ ID: "kendoMultiColumnComboBox", NAME: "kendoMultiColumnComboBox" },
            //{ ID: "kendoAutoComplete", NAME: "kendoAutoComplete" },
            //{ ID: "kendoColorPalette", NAME: "kendoColorPalette" },
            //{ ID: "kendoColorPicker", NAME: "kendoColorPicker" },
            //{ ID: "kendoDateInput", NAME: "kendoDateInput" }
        ];
        this.scheduler = {
            _: this,
            id: "grid" + i,
            source: {
                schema: [],
                define: {},
                filter: null,
                pairing: {
                    title: "title",
                    start: "start",
                    end: "end",
                    description: "description"
                },
            },
            dataSource: [],
            editable: false,
            selectable: true,
            date: new Date(),
            startDate: undefined,
            endDate: undefined,
            isReadEnding: undefined,
            startTime: new Date(new Date().getFullYear(), new Date().getMonth(), new Date().getDate(), 0, 0, 0),
            endTime: new Date(new Date().getFullYear(), new Date().getMonth(), new Date().getDate(), 23, 59, 59),
            height: GetHeightBody() - 150,
            majorTimeHeaderTemplate: kendo.template("#=kendo.toString(date, 'HH:mm')#"),
            eventTemplate: undefined,
            views: {
                day: { type: "day", eventTemplate: undefined },
                week: { type: "week", eventTemplate: undefined },
                workWeek: { type: "workWeek", eventTemplate: undefined },
                month: {
                    type: "month",
                    selected: true,
                    eventsPerDay: 4,
                    eventSpacing: 4,
                    adaptiveSlotHeight: true,
                    eventTemplate: undefined,
                    eventHeight: 45,
                },
                agenda: { type: "agenda", eventTemplate: undefined }
            },
            resources: [
                //{
                //    field: "JOB_TRAN_STATUS_ID",
                //    dataSource: [
                //        { value: "Wait", color: "#eaf8ff" },
                //        { value: "", color: "#fdfdf4" }
                //    ]
                //}
            ],
            dataBound: function (e) { },
            navigate: function (e) {
                window.history.replaceState({}, document.title, window.location.pathname);
                let view = e.view;
                let action = e.action;
                let start = null, end = null;
                let date = (action === "changeDate") ? e.sender.calendar._current : e.date;
                let firstDay = kendo.culture().calendar.firstDay; // Ngày bắt đầu tuần theo ngôn ngữ (vn) or (en)

                if (view === "day") {
                    start = new Date(date);
                    end = new Date(date);
                }
                else if (view === "month") {
                    /* set ngày bắt đầu, ngày kết thúc của view */
                    start = date.calendarStart(firstDay);
                    end = date.calendarEnd(firstDay);
                }
                else if (view === "agenda") {
                    /* set ngày bắt đầu, ngày kết thúc của view */
                    start = new Date(date);
                    let datediff = new Date(start);
                    datediff.setDate(datediff.getDate() + 7);
                    end = new Date(datediff);
                }
                else if (view === "week") {
                    /* set ngày bắt đầu, ngày kết thúc của view */
                    if (action === "changeView" || action === "changeDate" || action === "today") {
                        let first = new Date(date);
                        start = first.weekstart(0, firstDay);
                        end = first.weekend(0, firstDay);
                    }
                    else if (action == "next") {
                        start = new Date(date);
                        let datediff = new Date(start);
                        datediff.setDate(datediff.getDate() + 6);
                        end = new Date(datediff);
                    }
                    else if (action == "previous") {
                        end = new Date(date);
                        let datediff = new Date(end);
                        datediff.setDate(datediff.getDate() - 6);
                        start = new Date(datediff);
                    }
                }
                this.startDate = start;
                this.endDate = end;
                this._.ui.fromDate.value(start);
                this._.ui.thruDate.value(end);
                this._.Read.Execute();
                //console.log("start: " + start);
                //console.log("end: " + end);
            },
        };
        this.TableNameRef = "GANTT_DEPENDENCIES";
        this.FrKeyRef = "";
        this.gantt = {
            _: this,
            stt: true,
            id: "grid" + i,
            source: {
                schema: [],
                define: {},
                filter: null,
                pairing: {
                    //id: "id",
                    title: "title",
                    orderId: "orderId",
                    parentId: "parentId",
                    start: "start",
                    end: "end",
                    plannedStart: "plannedStart",
                    plannedEnd: "plannedEnd",
                    percentComplete: "percentComplete",
                    summary: "summary", //boolean
                    expanded: "expanded", //boolean
                },
            },
            columns: [],
            date: new Date(),
            currentTimeMarker: true,
            dataSource: [],
            dependencies: [],
            editable: {
                move: false,
                resize: false,
                create: false,
                destroy: false,
                update: false,
                reorder: false,
            },
            checkbox: false,
            filterable: true,
            reorderable: true,
            navigatable: true,
            selectable: true,
            showPlannedTasks: false,
            height: GetHeightBody() - 150,
            showWorkHours: false,
            showWorkDays: false,
            snap: false,
            resizable: true,
            isReadEnding: undefined,
            taskTemplate: undefined,
            rowHeight: "auto",
            views: {
                day: { type: "day" },
                week: { type: "week", selected: true },
                month: { type: "month" }
            },
            resources: {
                //field: "taskResources",
                //dataSource: [
                //    { id: 0, name: "Resource 1", color: "green", format: "p0" },
                //    { id: 1, name: "Resource 2", color: "#32cd32", format: "p0" }
                //]
            },
            toolbar: [
                //{ name: "append" },
                //{ name: "pdf" }
            ],
            tooltip: {
                visible: false,
                template: "Title: #= task.title #"
            },
            dataBinding: function (e) { },
            navigate: function (e) { },
            listWidth: "70%",
            dataBound: function (e) {
                console.log(e);
            },
            edit: function (e) {
                let that = e.sender.base;
                e.model = e.task;
                if (e.model.isNew() && !e.model.dirty) {
                    e.model.set("STATUS_ROWS", true);
                    that.Source.Default(e);
                }
                $(e.container).addClass("k-edit-cell");
                const aria = e.container.attr("aria-describedby");
                if (aria) {
                    e.field = $("#" + aria).data("field");
                }
                if (!e.model.isNew()) {
                    if (e.field === that.IdField) {
                        $(e.container).removeClass("k-edit-cell");
                        e.preventDefault();
                    }
                }
                let item = that.Source.Data().find(x => x.COLUMN_NAME === e.field && (x.IS_READONLY === 1 || x.IS_READONLY === true));
                if (item !== undefined) {
                    $(e.container).removeClass("k-edit-cell");
                    e.preventDefault();
                }
                e.sender._preventItemChange = true;
                $(e.container).text("");
            },
            save: function (e) {
                let that = e.sender.base;
                e.preventDefault();
                if (e.values) {
                    let key = Object.keys(e.values)[0];
                    e.field = key;
                    if (e.values[key] !== undefined) {
                        if (e.values[key] === null)
                            e.values[key] = "";

                        e.task[key] = e.values[key];
                        that.Source.Calc(e, that)
                            .done((dt) => {
                                if (!e.task.isNew() && that.IsOnline) {
                                    that.Source.SetModel(e, key, that);
                                }
                            })
                            .fail(function (rs) {
                                kendo.alert(xhr);
                            });

                        that.Source.Calculate(e, key);
                    }
                }
            },
            add: async function (e) {
                let that = e.sender.base;
                if (e.task) {
                    let task = e.task;
                    if (e.sender && e.sender.actionAdd == undefined) {
                        e.sender.actionAdd = "add";
                    }
                    if (e.sender && e.sender.actionAdd) {
                        let pairing = that.gantt.source.pairing;
                        let trs = e.sender.select();
                        if (trs.length == 1) {
                            let row = e.sender.dataItem(trs);
                            if (row) {
                                try {
                                    let dt = await that.Create.AddNewRow(e);
                                    if (dt && dt.length > 0) {

                                        let item = dt[0];
                                        //task.id = null;
                                        //task._defaultId = null;
                                        //task.__proto__._defaultId = null;
                                        if (item !== undefined && item !== null) {
                                            item = that.fn.SetFormatItem(item);
                                            $.extend(task, item);
                                            $.extend(task, that.sysdefault.row);
                                        }
                                        task.STATUS_ROWS = true;

                                    }
                                }
                                catch (x) {
                                    console.log(x);
                                }

                                let order = row[pairing.orderId];
                                if (e.sender.actionAdd == "insert-before") {
                                    order = order - 1;
                                }
                                else if (e.sender.actionAdd == "insert-after") {
                                    order = order + 1;
                                }
                                order = (order < 0) ? 0 : order;
                                e.task.set("orderId", order);
                                e.task.set(pairing.orderId, order);
                                e.task.set(pairing.plannedStart, row[pairing.plannedStart]);
                                e.task.set(pairing.plannedEnd, row[pairing.plannedEnd]);
                                e.task.set(pairing.start, row[pairing.start]);
                                e.task.set(pairing.end, row[pairing.end]);

                                task = that.Create.Default(task, row, e.sender.actionAdd);
                                task.set("id", task[that.IdField]);
                                task.id = task[that.IdField];
                                task._defaultId = task[that.IdField];
                                task.__proto__._defaultId = task[that.IdField];
                            }
                            else {
                                try {
                                    let dt = await that.Create.AddNewRow(e);
                                    if (dt && dt.length > 0) {

                                        let item = dt[0];
                                        //task.id = null;
                                        //task._defaultId = null;
                                        //task.__proto__._defaultId = null;
                                        if (item !== undefined && item !== null) {
                                            item = that.fn.SetFormatItem(item);
                                            $.extend(task, item);
                                            $.extend(task, that.sysdefault.row);
                                        }
                                        task.STATUS_ROWS = true;

                                    }
                                }
                                catch (x) {
                                    console.log(x);
                                }
                                task = that.Create.Default(task, null, e.sender.actionAdd);
                                task.set("id", task[that.IdField]);
                                task.id = task[that.IdField];
                                task._defaultId = task[that.IdField];
                                task.__proto__._defaultId = task[that.IdField];
                            }
                        }
                        else {
                            try {
                                let dt = await that.Create.AddNewRow(e);
                                if (dt && dt.length > 0) {

                                    let item = dt[0];
                                    //task.id = null;
                                    //task._defaultId = null;
                                    //task.__proto__._defaultId = null;
                                    if (item !== undefined && item !== null) {
                                        item = that.fn.SetFormatItem(item);
                                        $.extend(task, item);
                                        $.extend(task, that.sysdefault.row);
                                    }
                                    task.STATUS_ROWS = true;

                                }
                            }
                            catch (x) {
                                console.log(x);
                            }
                            task = that.Create.Default(task, null, e.sender.actionAdd);
                            task.set("id", task[that.IdField]);
                            task.id = task[that.IdField];
                            task._defaultId = task[that.IdField];
                            task.__proto__._defaultId = task[that.IdField];
                        }
                    }
                }
            },
        };
        this.treelist = {
            _: this,
            stt: true,
            id: "grid" + i,
            source: {
                parentId: "",
                expanded: true,
                sorts: [], /* sắp sếp dataSource */
                schema: [],
                define: {},
                filter: null,
                pageSize: 100,
                aggregate: [], /* hàm tính cột */
            },
            columns: [],
            dataSource: [],
            expression: [],
            sortable: true,
            editable: false,
            checkbox: false,
            width: undefined,
            isReadEnding: undefined,
            scrollable: true,
            reorderable: (kendo.support.mobileOS || $(window).width() < 768) ? false : true,
            resizable: "auto",
            selectable: "multiple, row",
            rowTemplate: undefined,
            pageable: { alwaysVisible: false, pageSize: 1000, pageSizes: true },
            filterable: { extra: false },
            filterMenuInit: function (e, _this) {
                var DropDown = e.container.find('[data-bind="value: filters[0].operator"]').data('kendoDropDownList');
                if (DropDown) {
                    var col = _this.grid.source.schema[e.field];
                    if (col && col.type == "string") {
                        DropDown.value("contains");
                        DropDown.trigger("change");
                    }
                }
            },
            height: GetHeightBody() - 180,
            change: function (e, _this) {
                let rows = e.sender.select();
                if (!_this.grid.editable || _this.grid.editable === "popup") {
                    let item = e.sender.dataItem(rows);
                    window[_this.model].set(_this.row, item);
                    $("#" + _this.grid.id).data("kendoGrid").expandRow(rows);
                }
                else {
                    let items = new Array();
                    for (let i = 0; i < rows.length; i++) {
                        items[i] = e.sender.dataItem(rows[i]);
                    }
                }
            },
            dataBound: function (e) { },
            ItemSelect: function () {
                let items = [];
                let trs = this._.ui.treelist.select()
                for (let i = 0; i < trs.length; i++) {
                    let item = this._.ui.treelist.dataItem(trs[i]);
                    let found = items.find(x => x.uid == item.uid);
                    if (found == undefined) {
                        items[i] = item;
                    }
                }
                return items;
            },
        };
        this.isready = undefined;
    }

    /*=========== property ==========*/
    Page = {
        _: this,
        Init: function () {
            return new Promise(async (resolve, reject) => {
                if (this._.IdField === "" || this._.IdField === null || this._.IdField == undefined) {
                    //this._.IdField = this._.sys.IdField;
                    console.error("Chưa khai báo IdField: Mã cột khóa chính");
                }
                if (this._.TableName === "" || this._.TableName === null || this._.TableName === undefined) {
                    //this._.TableName = this._.sys.TableName;
                    console.error("Chưa khai báo TableName: Tên bảng dữ liệu");
                }

                this._.label.Create(this._.pageid);
                if (this._.type === "popup") {
                    this._.grid.editable = "popup";
                }
                if (this._.type !== "form") {
                    this.AddPage();
                }
                //this._.Language.Init();
                this._.Source.Init();
                this.Toolbar();
                if (this._.type === "popup" || this._.type === "scheduler" || this._.type === "gantt" || this._.type === "treelist" || this._.popup.isUsing) {
                    this.ToolbarEdit();
                }
                if (this._.TaskBoard && this._.TaskBoard.active) {
                    this.ToolbarTaskboard();
                }
                this.Notification();
                this._.Config.Dialog();
                this._.Search.Dialog();
                if (this._.type === "scheduler") {
                    let rs_set = await this._.Source.SetScheduler([]);
                }
                else if (this._.type === "gantt") {
                    let rs_set = await this._.Source.SetGantt([]);
                }
                else if (this._.type === "treelist") {
                    let rs_set = await this._.Source.SetTreeList([]);
                }
                else {
                    let rs_set = await this._.Source.Set([]);
                }

                if (this._.ui.ToolbarEdit) {
                    /* hiển thị khung chat */
                    let button = this._.ui.ToolbarEdit.options.items.
                        find(x => x.id == this._.ToolbarEdit.ChatBox.id);
                    if (!button.hidden) {
                        this._.ChatBox.Dialog();
                    }
                }

                resolve(true);
            });
        },
        AddPage: function () {
            let _this = this._;
            let that = this;
            if (this._.TaskBoard.active) {
                this._.TaskBoard.init();
            }
            if ($("#" + this._.datalist.id).length === 0) {
                $("#" + this._.pageid).append(
                    `<div id="${this._.datalist.id}">
                        <div id="ToolbarList${this._.index}" class="ToolbarList"></div>
                        <div id="grid${this._.index}" class="bb-0"></div>
                        <div id="${this._.popup.id}" style="display:none; padding:0 15px;">
                            <div id="ToolbarEdit${this._.index}" class="${this._.IsRtl ? 'k-rtl' : ''} row p-5-15"></div>
                            <div id="SyncUI${this._.index}" class="row p-5-15 u-shadow-none" style="display:none;"></div>
                            <div id="ContentUI${this._.index}" class="row p-5-15"></div>
                        </div>
                    </div>`
                );
            }
            else if ($("#" + this._.datalist.id).length === 1) {
                if ($(`#ToolbarList${this._.index}`).length === 0)
                    $("#" + this._.datalist.id).append(`<div id="ToolbarList${this._.index}" class="ToolbarList"></div>`);
                if ($(`#grid${this._.index}`).length === 0)
                    $("#" + this._.datalist.id).append(`<div id="grid${this._.index}" class="bb-0"></div>`);
                if ($("#" + this._.popup.id).length === 0)
                    $("#" + this._.datalist.id).append(`<div id="${this._.popup.id}" style="display:none; padding:0 15px;"></div>`);
                if ($("#ToolbarEdit" + this._.index).length === 0)
                    $("#" + this._.popup.id).append(`<div id="ToolbarEdit${this._.index}" class="${this._.IsRtl ? 'k-rtl' : ''} row p-5-15"></div>`);
                if ($("#SyncUI" + this._.index).length === 0)
                    $("#" + this._.popup.id).append(`<div id="SyncUI${this._.index}" class="row p-5-15 u-shadow-none" style="display:none;"></div>`);
                if ($("#ContentUI" + this._.index).length === 0)
                    $("#" + this._.popup.id).append(`<div id="ContentUI${this._.index}" class="row p-5-15"></div>`);
            }
            this._.popup.width = (kendo.support.mobileOS || $(window).width() < 768) ? ($(window).width() - 21) : this._.popup.width;
            this._.ui.popup =
                $("#" + this._.popup.id).kendoWindow({
                    modal: this._.popup.modal,
                    width: this._.popup.width,
                    height: this._.popup.height,
                    actions: this._.popup.actions,
                    visible: this._.popup.visible,
                    resizable: this._.popup.resizable,
                    draggable: this._.popup.draggable,
                    title: "",
                    position: (this._.popup.position == "center") ? undefined : this._.popup.position,
                    //appendTo: this._.popup.appendTo,
                    open: function (e) {
                        if (_this.popup.position == "center")
                            this.center();
                        if (_this.popup.isMaximize)
                            this.maximize();
                    },
                    close: function (e) {
                        if (_this.FlagNew && _this.popup.confirm && e.userTriggered) {
                            e.preventDefault();
                            kendo.confirm($("#msg_Close_Save").text())
                                .done(function () {
                                    _this.ToolbarEdit.Update.click();
                                    e.sender.close();
                                })
                                .fail(function () {
                                    //_this.ui.grid.cancelChanges();
                                    that.PopupClose(e);
                                });
                        }
                        else {
                            that.PopupClose(e);
                        }
                    }
                }).data("kendoWindow");
        },
        PopupClose: function (e) {
            let that = this._;
            if (that.FlagNew && that.popup.cancelAdd) {
                if (that.type === "scheduler") {
                    that.ui.scheduler.dataSource.cancelChanges()
                }
                else if (that.type === "gantt") {
                    if (that.FlagNew && window[that.model] && window[that.model][that.row] && window[that.model][that.row].isNew()) {
                        if (!that.gantt.editable.update) {
                            that.ui.gantt._removeTask(window[that.model][that.row]);
                        }
                    }
                }
                else if (that.type === "treelist") {
                    that.ui.treelist.dataSource.cancelChanges();
                }
                else {
                    that.ui.grid.cancelChanges();
                }
                //that.type === "scheduler" ? that.ui.scheduler.dataSource.cancelChanges() : that.ui.grid.cancelChanges();
            }
            if (that.popup.closeLoad)
                that.Read.Execute();
            if (that.ui.dl_ChatBox) {
                that.ui.dl_ChatBox.close();
            }
            if (e._defaultPrevented) {
                e.sender.close();
            }
        },
        Toolbar: function () {
            let that = this;
            let Item = [];
            let u = this._.Toolbar;
            for (let x in u) {
                if (x === "lock" || x === "Period" || x === "_this") { continue; }
                if (u[x].template) {
                    Item.push({
                        id: u[x].id,
                        hidden: u[x].hidden,
                        icon: `${u[x].icon}`,
                        overflow: u[x].overflow,
                        text: u[x].text,
                        template: u[x].template,
                        attributes: { "class": "buttonToolbar", "tkey": `${u[x].id}` },
                    });
                }
                else
                {
                    Item.push({
                        id: u[x].id,
                        type: "button",
                        hidden: u[x].hidden,
                        icon: `${u[x].icon}`,
                        overflow: u[x].overflow,
                        text: u[x].text,
                        attributes: { "class": "buttonToolbar", "tkey": `${u[x].id}` },
                        click: function (e) { u[x].click(this); }
                    });
                }
            }

            Item = this.AddToolbar(Item);

            this._.SyncUI.PageUI.Toolbar.map(function (x) {
                let find = Item.find(f => f.id == x.id || f.id + "_overflow" == x.id);
                if (find !== undefined)
                    find.hidden = x.hidden;
            });

            if (!this._.ui.toolbar) {
                this._.ui.toolbar =
                    $(`#ToolbarList${this._.index}`)
                        .kendoToolBar({ items: Item })
                        .data("kendoToolBar");
            }
            //if (!this._.ui.chk_CheckBoxAllApply) {
            //    try {
            //        this._.ui.chk_CheckBoxAllApply = $("#chk_CheckBoxAllApply" + this._.index).kendoCheckBox({
            //            change: function (e) {
            //                if (e.checked) {
            //                    let element = $(`#${that._.grid.id} .stt-approved, #${that._.grid.id} .stt-checked`);
            //                    if (element.length > 0) {
            //                        element.each(function (index) {
            //                            let tr = $(this).closest("tr");
            //                            that._.ui.grid.select(tr);
            //                            //const uid = $(tr).data("uid");
            //                            //that._.ui.grid.select("tr[data-uid='" + uid + "']");
            //                        });
            //                    }
            //                    else {
            //                        this.check(false);
            //                    }
            //                }
            //                else {
            //                    that._.ui.grid.clearSelection();
            //                }
            //            },
            //        }).data("kendoCheckBox");
            //    } catch (ex) {}
            //}
            /*if (callback2 && typeof callback2 === "function") { callback2(); } */
        },
        AddToolbar: function (Item) {
            /* 
             * Item.splice(2, 0, { type:"separator" }); dấu gạch dọc ngăn cách 2 item
             * Item.splice(2, 0, { type:"spacer" }); dấu gạch dọc đẩy item phía sau sang phải
             */
            return Item;
        },
        ToolbarEdit: function () {
            let Item = [];
            let u = this._.ToolbarEdit;
            for (let x in u) {
                if (x === "lock" || x === "Period" || x === "_this") { continue; }
                Item.push({
                    id: u[x].id,
                    type: "button",
                    hidden: u[x].hidden,
                    icon: `${u[x].icon}`,
                    overflow: u[x].overflow,
                    text: u[x].text,
                    attributes: { "class": "buttonToolbar", "tkey": `${u[x].id}` },
                    click: function (e) { u[x].click(this); }
                });
            }

            Item = this.AddToolbarEdit(Item);

            this._.SyncUI.PageUI.ToolbarEdit.map(function (x) {
                let find = Item.find(f => f.id == x.id);
                if (find !== undefined)
                    find.hidden = x.hidden;
            })

            if (!this._.ui.ToolbarEdit) {
                this._.ui.ToolbarEdit =
                    $(`#ToolbarEdit${this._.index}`)
                        .kendoToolBar({ items: Item })
                        .data("kendoToolBar");
            }
        },
        AddToolbarEdit: function (Item) {
            /* Item.splice(2, 0, { type:"separator" }); */
            return Item;
        },
        ToolbarTaskboard: function () {
            for (let key in this._.TaskBoard.itemToolbar) {
                if (key !== "ishidden" && key !== "hidden") {
                    let item = this._.TaskBoard.itemToolbar[key];
                    if (item && item.hiddenDefault !== undefined) {
                        item.hidden = item.hiddenDefault;
                    }
                }
            }
            this._.SyncUI.PageUI.ToolbarTaskboard.map((x) => {
                if (this._.TaskBoard.itemToolbar[x.key]) {
                    this._.TaskBoard.itemToolbar[x.key].hidden = x.hidden;
                }
            });
        },
        Notification: function () {
            if ($("#popupNotification").length === 0) {
                $("#" + this._.pageid).append(`<div id='popupNotification'></div>`);
            }
            if (!this._.ui.Notification) {
                this._.ui.Notification =
                    $("#popupNotification")
                        .kendoNotification({
                            autoHideAfter: 10000,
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
                            templates: [{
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
    Read = {
        _: this,
        Init: function () {
            return new Promise(async (resolve, reject) => {
                this.Before();
                this.ConfigByTrans();
                if (this._.isRead === true) {
                    /*Bắt đầu load dữ liệu*/
                    try {
                        let rs = await this.Execute();
                        if (this._.type !== "form") {
                            let id = $.fn.Request("id");
                            if (id !== undefined && id !== '' && id !== null) {
                                this._.Source.SelectById(id);
                                this._.Edit.Execute();
                            }
                        }
                        resolve(true);
                    } catch (er) {
                        reject(false);
                    }
                }
                else {
                    resolve(true);
                }
            });
        },
        Data: function () {
            return { MENU_ID: this._.MenuId, Condittion: "1=0" };
        },
        After: function () {
        },
        Before: function () {
        },
        Execute: function () {
            //let d = $.Deferred();
            //let that = this;
            return new Promise(async (resolve, reject) => {
                this.Progress(true);
                const dotNetHelper = dotNetBridge.JsBridge;
                if (dotNetHelper) {
                    try {
                        /*const url = "api/" + this._.Controller + "/" + this._.Action.Read;*/
                        let result = await dotNetHelper.invokeMethodAsync('DispatchRead', this._.ComponentName,
                            "api/" + this._.Controller + "/" + this._.Action.Read,
                            JSON.stringify(this.Data()));
                        this._.grid.isReadEnding = undefined;
                        this._.scheduler.isReadEnding = undefined;
                        if (result.ID === 0) {
                            try {
                                this._.DataSet = JSON.parse(result.DATA);
                            } catch (ex) {
                                this._.DataSet = [];
                            }
                        }
                        Object.keys(this._.sys).map((key) => {
                            let Arr = this._.sys[key];
                            if (Array.isArray(Arr) && this._.DataSet[key] === undefined)
                                this._.DataSet[key] = this._.sys[key];
                        });
                        if (this._.type === "scheduler") {
                            let rs_read = await this._.Source.SetScheduler(result[this._.TableName]);
                            this.After();
                            
                        }
                        else if (this._.type === "gantt") {
                            let rs_read = await this._.Source.SetGantt(result[this._.TableName]);
                            this.After();
                        }
                        else if (this._.type === "treelist") {
                            let rs_read = await this._.Source.SetTreeList(result[this._.TableName]);
                            if (this._.TaskBoard.active) {
                                this._.TaskBoard.Set(result[this._.TableName]);
                            }
                            this.After();
                        }
                        else {
                            let rs_read = await this._.Source.Set(result[this._.TableName]);
                            if (this._.ui.grid) {
                                if (this._.grid.Collapse.isload) {
                                    if (result[this._.TableName].length > 0) {
                                        $(`#${this._.grid.id} .k-grouping-row`).each(function () {
                                            this._.ui.grid.collapseGroup($(this));
                                        });
                                    }
                                }
                            }
                            if (this._.TaskBoard.active) {
                                this._.TaskBoard.Set(result[this._.TableName]);
                            }
                            this.After();
                        }
                        setTimeout(() => { this.Progress(false); }, 500);
                        resolve(result);
                    }
                    catch (er) {
                        this.Progress(false);
                        if (er) {
                            this._.fn.ErrorHandling(er);
                        }
                        reject(er);
                    }
                }
                else {
                    let error = "Tham chiếu DotNetHelper chưa sẵn sàng."
                    this.Progress(false);
                    this._.fn.ErrorHandling(error);
                    reject(error);
                }

            });
            
            
            //$.ajax({
            //    type: "GET",
            //    headers: { 'MENU_ID': this._.MenuId },
            //    url: "/" + this._.Controller + "/" + this._.Action.Read,
            //    contentType: "application/json; charset=utf-8",
            //    dataType: 'json',
            //    data: this.Data()
            //})
            //.done(async function (result) {
            //    that._.grid.isReadEnding = undefined;
            //    that._.scheduler.isReadEnding = undefined;
            //    that._.DataSet = result;
            //    Object.keys(that._.sys).map(function (key) {
            //        let Arr = that._.sys[key];
            //        if (Array.isArray(Arr) && that._.DataSet[key] === undefined)
            //            that._.DataSet[key] = that._.sys[key];
            //    });
            //    if (that._.type === "scheduler") {
            //        let rs_read = await that._.Source.SetScheduler(result[that._.TableName]);
            //        that.After();
            //        setTimeout(function () { that.Progress(false); }, 500);
            //        d.resolve(result);
            //    }
            //    else if (that._.type === "gantt") {
            //        let rs_read = await that._.Source.SetGantt(result[that._.TableName]);
            //        that.After();
            //        setTimeout(function () { that.Progress(false); }, 500);
            //        d.resolve(result);
            //    }
            //    else if (that._.type === "treelist") {
            //        let rs_read = await that._.Source.SetTreeList(result[that._.TableName]);
            //        if (that._.TaskBoard.active) {
            //            that._.TaskBoard.Set(result[that._.TableName]);
            //        }
            //        that.After();
            //        setTimeout(function () { that.Progress(false); }, 500);
            //        d.resolve(result);
            //    }
            //    else {
            //        let rs_read = await that._.Source.Set(result[that._.TableName]);
            //        if (that._.ui.grid) {
            //            if (that._.grid.Collapse.isload) {
            //                if (result[that._.TableName].length > 0) {
            //                    $(`#${that._.grid.id} .k-grouping-row`).each(function () {
            //                        that._.ui.grid.collapseGroup($(this));
            //                    });
            //                }
            //            }
            //        }
            //        if (that._.TaskBoard.active) {
            //            that._.TaskBoard.Set(result[that._.TableName]);
            //        }
            //        that.After();
            //        setTimeout(function () { that.Progress(false); }, 500);
            //        d.resolve(result);
            //    }
            //})
            //.fail(function (x) {
            //    that.Progress(false);
            //    if (x) {
            //        that._.fn.ErrorHandling(x);
            //    }
            //    d.reject(x);
            //});
            //return d.promise();
        },
        Progress: function (bool) {
            kendo.ui.progress($("#" + this._.datalist.id), bool);
        },
        Plugin: function (bui) {
            let _this = this;
            kendo.bind(this._.bindid, window[this._.model]);
            for (const i in bui) {
                const ui = bui[i];
                if (ui.id.trim() === "") { continue; }
                if (ui.tkey) {
                    if ($("#" + ui.tkey).length === 0)
                        $("#" + this._.pageid).append(`<label id= '${ui.tkey}' tkey='${ui.tkey}' style="display:none;">${ui.placeholder}</label>`);
                }
                else {
                    console.error(i + ": tkey is Empty");
                }


                if (ui.type === "kendoTextBox") {
                    if (!this._.ui[ui.id]) {
                        this._.ui[ui.id] =
                            $("#" + ui.id).kendoTextBox({
                                placeholder: $("#" + ui.tkey).text(),
                                readonly: ui.readonly
                                //label: {
                                //    floating: true,
                                //    content: $("#" + ui.tkey).text()
                                //}
                            }).data("kendoTextBox");
                        //if (this._.ui[ui.id])
                        //    this._.ui[ui.id].value(" ");
                        //this._.ui[ui.id].floatingLabel.refresh();
                    }
                }
                else if (ui.type === "kendoMaskedTextBox") {
                    if (!this._.ui[ui.id]) {
                        this._.ui[ui.id] =
                            $("#" + ui.id).kendoMaskedTextBox({
                                mask: $("#" + ui.tkey).text(),
                                readonly: ui.readonly
                            }).data("kendoMaskedTextBox");
                    }
                }
                else if (ui.type === "kendoNumericTextBox") {
                    if (!this._.ui[ui.id]) {
                        this._.ui[ui.id] =
                            $("#" + ui.id).kendoNumericTextBox({
                                readonly: ui.readonly,
                                format: (ui.format == undefined ||
                                    ui.format === "") ? this._.sysdefault.number : ui.format,
                            }).data("kendoNumericTextBox");
                    }
                }
                else if (ui.type === "kendoDateInput") {
                    if (!this._.ui[ui.id]) {
                        this._.ui[ui.id] =
                            $("#" + ui.id).kendoDateInput({
                                format: ui.format,
                                readonly: ui.readonly
                            }).data("kendoDateInput");
                    }
                }
                else if (ui.type === "kendoDatePicker") {
                    if (!this._.ui[ui.id]) {
                        this._.ui[ui.id] =
                            $("#" + ui.id).kendoDatePicker({
                                format: ui.format,
                                readonly: ui.readonly,
                                placeholder: $("#" + ui.tkey).text()
                            }).data("kendoDatePicker");
                    }
                }
                else if (ui.type === "kendoTimePicker") {
                    if (!this._.ui[ui.id]) {
                        this._.ui[ui.id] =
                            $("#" + ui.id).kendoTimePicker({
                                format: ui.format,
                                readonly: ui.readonly,
                                placeholder: $("#" + ui.tkey).text()
                            }).data("kendoTimePicker");
                    }
                }
                else if (ui.type === "kendoDateTimePicker") {
                    if (!this._.ui[ui.id]) {
                        this._.ui[ui.id] =
                            $("#" + ui.id).kendoDateTimePicker({
                                readonly: ui.readonly,
                                format: ui.format,
                                timeFormat: ui.timeFormat,
                                placeholder: $("#" + ui.tkey).text()
                            }).data("kendoDateTimePicker");
                    }
                }
                else if (ui.type === "kendoDateRangePicker") {
                    if (!this._.ui[ui.id]) {
                        this._.ui[ui.id] =
                            $("#" + ui.id).kendoDateRangePicker({
                                format: ui.format,
                                readonly: ui.readonly,
                                placeholder: $("#" + ui.tkey).text()
                            }).data("kendoDateRangePicker");
                    }
                }
                else if (ui.type === "kendoSelect") {
                    let source = [];
                    const arr = ui.dataSource.split(".");
                    if (arr.length == 2)
                        source = this._[arr[0]][arr[1]];

                    let template = `#= ${ui.dataTextField} #`;
                    try { const str = kendo.template(template); } catch (e) { template = ""; }

                    let templateText = `#= ${ui.dataTextField} #`;
                    try { const str = kendo.template(templateText); } catch (e) { templateText = ""; }

                    if (!this._.ui[ui.id]) {
                        this._.ui[ui.id] =
                            $("#" + ui.id).kendoSelect({
                                //editor: true,
                                readonly: ui.readonly,
                                id: ui.dataValueField,
                                dataSource: source,
                                title: $("#" + ui.tkey).text(),
                                placeholder: $("#" + ui.tkey).text(),
                                //group: { id: "PR_ORGANIZATION_ID", name: "PR_ORGANIZATION_NAME" },
                                template: template,
                                templateText: templateText,
                                filterArr: [`${ui.dataValueField}`, `${ui.dataTextField}`]

                            }).data("kendoSelect");
                    }
                }
                else if (ui.type === "kendoDropDownList") {
                    let source = [];
                    const arr = ui.dataSource.split(".");
                    if (arr.length == 2)
                        source = this._[arr[0]][arr[1]];

                    let optionLabel = {};
                    optionLabel[ui.dataValueField] = "";
                    optionLabel[ui.dataTextField] = $("#" + ui.tkey).text();


                    if (!this._.ui[ui.id]) {
                        this._.ui[ui.id] =
                            $("#" + ui.id).kendoDropDownList({
                                filter: "contains",
                                valuePrimitive: true,
                                dataSource: source,
                                readonly: ui.readonly,
                                dataValueField: ui.dataValueField,
                                dataTextField: ui.dataTextField,
                                optionLabel: optionLabel
                            }).data("kendoDropDownList");
                        this._.ui[ui.id].readonly(ui.readonly);
                    }
                }
                else if (ui.type === "kendoComboBox") {
                    let source = [];
                    const arr = ui.dataSource.split(".");
                    if (arr.length == 2)
                        source = this._[arr[0]][arr[1]];

                    if (!this._.ui[ui.id]) {
                        this._.ui[ui.id] =
                            $("#" + ui.id).kendoComboBox({
                                filter: "contains",
                                valuePrimitive: true,
                                dataSource: source,
                                readonly: ui.readonly,
                                dataValueField: ui.dataValueField,
                                dataTextField: ui.dataTextField,
                                placeholder: $("#" + ui.tkey).text()
                            }).data("kendoComboBox");
                        this._.ui[ui.id].readonly(ui.readonly);
                    }
                }
                else if (ui.type === "kendoMultiSelect") {
                    let source = [];
                    const arr = ui.dataSource.split(".");
                    if (arr.length == 2)
                        source = this._[arr[0]][arr[1]];

                    if (!this._.ui[ui.id]) {
                        this._.ui[ui.id] =
                            $("#" + ui.id).kendoMultiSelect({
                                autoClose: false,
                                filter: "contains",
                                valuePrimitive: true,
                                dataSource: source,
                                readonly: ui.readonly,
                                dataValueField: ui.dataValueField,
                                dataTextField: ui.dataTextField,
                                placeholder: $("#" + ui.tkey).text()
                            }).data("kendoMultiSelect");
                    }
                }
                else if (ui.type === "kendoTextArea") {
                    if (!this._.ui[ui.id]) {
                        this._.ui[ui.id] =
                            $("#" + ui.id).kendoTextArea({ readonly: ui.readonly, placeholder: $("#" + ui.tkey).text() }).data("kendoTextArea");
                    }
                }
                else if (ui.type === "kendoEditor") {
                    if (!this._.ui[ui.id]) {
                        this._.ui[ui.id] =
                            $("#" + ui.id).kendoEditor({
                                tools: this._.sysdefault.tools,
                                readonly: ui.readonly,
                                resizable: {
                                    content: true,
                                    toolbar: true
                                }
                            }).data("kendoEditor");
                    }
                }
                else if (ui.type === "Image") {
                    if (!this._.ui['file_' + ui.id]) {
                        this._.ui['file_' + ui.id] = $("#file_" + ui.id);
                        this._.ui['file_' + ui.id].bind("change",
                            function (e) {
                                if (e.target.files.length > 0) {
                                    let $img = $('#img_' + ui.id);
                                    let file = e.target.files[0];
                                    if (file.size > 1 * 1024 * 1024) {
                                        alert("Cỡ ảnh không được quá 1MB!");
                                        return;
                                    }
                                    if (/\.(jpe?g|png|gif)$/i.test(file.name)) {
                                        let reader = new FileReader();
                                        reader.addEventListener("load", function () {
                                            $img[0].src = this.result;
                                        }, false);
                                        reader.readAsDataURL(file);
                                    }
                                }
                            });
                    }
                }
                else if (ui.type === "Upload") {
                    if (!this._.ui[ui.id]) {
                        this._.ui[ui.id] = $("#" + ui.id);
                    }
                }
                else if (ui.type === "checkbox") {
                    if (!this._.ui[ui.id]) {
                        this._.ui[ui.id] = $("#" + ui.id);
                    }
                }
            }
            kendo.bind(this._.bindid, window[this._.model]);
        },
        ConfigByTrans: function () {
            //if (this._.ui.popup) {
            //    this._.ui.popup.title(TextKey('lbl_' + this._.popup.id));
            //}
            if (this._.ui.dl_ChatBox) {
                this._.ui.dl_ChatBox.title($('#lbl_ChatBox').text());
            }
            //if (this._.ui.ToolbarEdit) {
            //    if ($("#Is_using_chatbox").text() == 1) {
            //        this._.ui.ToolbarEdit.show($("#" + this._.ToolbarEdit.ChatBox.id));
            //    }
            //    else {
            //        this._.ui.ToolbarEdit.hide($("#" + this._.ToolbarEdit.ChatBox.id));
            //    }
            //}

            if ($("#Color_Labels").length > 0) {
                if ($("#Color_Labels").text() != "") {
                    //Tạo mảng các tkey của các label
                    var arrLabels = $("#Color_Labels").text().split(',');
                    for (var i = 0; i < arrLabels.length; i++) {
                        if ($(`label[tkey = "${arrLabels[i]}"`).length > 0) {
                            $(`label[tkey = "${arrLabels[i]}"`).css("color", $("#Color_Affect_Label").text());
                        }
                    }
                }
            }
        }
    }
    label = {
        _: this,
        item: [],
        Add: function () {
            this.item.push(
                { id: "lbl_" + this._.popup.id, name: "lbl_" + this._.popup.id },
                { id: "Is_using_chatbox", name: "0" },
                { id: "lbl_InitalChatBox", name: "Khởi tạo cuộc trò chuyện" },
                { id: "lbl_ChatBox", name: "Cuộc trò chuyện..." },
                { id: "lbl_Search_title" + this._.index, name: "Search" },
                { id: "FORM_TO", name: "Từ ... Đến" },
                { id: "ALL_YEAR", name: "Cả năm" },
                { id: "QYI", name: "Quý I" },
                { id: "QYII", name: "Quý II" },
                { id: "QYIII", name: "Quý III" },
                { id: "QYIV", name: "Quý IV" },
                { id: "F_SIX_MONTH", name: "Nửa năm đầu" },
                { id: "L_SIX_MONTH", name: "Nửa năm cuối" },
                { id: "MONTH_1", name: "Tháng 1" },
                { id: "MONTH_2", name: "Tháng 2" },
                { id: "MONTH_3", name: "Tháng 3" },
                { id: "MONTH_4", name: "Tháng 4" },
                { id: "MONTH_5", name: "Tháng 5" },
                { id: "MONTH_6", name: "Tháng 6" },
                { id: "MONTH_7", name: "Tháng 7" },
                { id: "MONTH_8", name: "Tháng 8" },
                { id: "MONTH_9", name: "Tháng 9" },
                { id: "MONTH_10", name: "Tháng 10" },
                { id: "MONTH_11", name: "Tháng 11" },
                { id: "MONTH_12", name: "Tháng 12" },
                { id: "lbl_choose_print", name: "Chọn loại mẫu in" },
                { id: "lbl_accept_title", name: "Xác nhận" },
                { id: "lbl_accept_accept", name: "Chứng từ đã xác nhận" },
                { id: "lbl_accept_approved", name: "Chứng từ đã phê duyệt" },
                { id: "lbl_approval_title", name: "Bạn muốn phê duyệt?" },
                { id: "lbl_approval_approved", name: "Chứng từ đã phê duyệt?" },
                { id: "lbl_InProgress_title", name: "Bắt đầu thực hiện xử lý?" },
                { id: "lbl_finish_title", name: "Bạn muốn đồng ý kết thúc?" },
                { id: "lbl_finish_finished", name: "Chứng từ đã hoàn thành?" },
                { id: "lbl_reject_title", name: "Bạn muốn từ chối?" },
                { id: "lbl_reject_reject", name: "Chứng từ đã bị từ chối?" },
                { id: "lbl_cancel_title", name: "Bạn muốn hủy duyệt?" },
                { id: "lbl_cancel_cancel", name: "Chứng từ đã hủy duyệt?" },
                { id: "lbl_check_title", name: "Bạn muốn xác nhận đồng ý?" },
                { id: "lbl_Accept_title", name: "Bạn muốn xác nhận đồng ý?" },
                { id: "lbl_Transfer_title", name: "Trao đổi?" },
                { id: "lbl_transfer_permission", name: "You have no permission?" },
                { id: "lbl_withdraw_title", name: "Bạn muốn rút lại đơn?" },
                { id: "lbl_submit_title", name: "Bạn muốn gửi đơn?" },
                { id: "lbl_forward_title", name: "Bạn muốn chuyển tiếp?" },                
                { id: "lbl_recheck_title", name: "Bạn muốn gửi lại đơn?" },
                { id: "lbl_reject_title", name: "Yêu cầu sửa lại đơn này?" },
                { id: "lbl_msg_empty", name: "Chọn ít nhất 1 dòng dữ liệu!" },
                { id: "lbl_only_must_select_1_row", name: "Bạn phải chọn duy nhất 1 dòng!" },
                { id: "msg_save_data_first", name: "Bạn phải lưu dữ liệu trước!" },
                { id: "msg_confirm_delete", name: "Bạn có chắc chắn muốn xóa? Thao tác xóa có thể mất hoàn toàn dữ liệu!" },
                { id: "lbl_success", name: "Lưu hoàn tất" },
                { id: "msg_Close_Save", name: "Bạn muốn lưu dữ liệu trước khi đóng?" },
                { id: "msg_assgin_to", name: "Yêu cầu chọn người nhận tin nhắn" },
                { id: "msg_assgin_msg", name: "Yêu cầu nhập tin nhắn" },
                { id: "msg_Check_Require", name: "" },
                { id: "msg_Cancel_Require", name: "" },
                { id: "msg_Accept_Require", name: "" },
                { id: "msg_Approval_Require", name: "" },
                { id: "msg_InProgress_Require", name: "" },
                { id: "msg_Finish_Require", name: "" },
                { id: "msg_Submit_Require", name: "" },
                { id: "msg_Forward_Require", name: "" },
                { id: "msg_Recheck_Require", name: "" },
                { id: "msg_Reject_Require", name: "" },
                { id: "msg_Withdraw_Require", name: "" },
                { id: "msg_Zalo_Require", name: "" },
                { id: "Color_Labels", name: "" },
                { id: "Color_Affect_Label", name: "red" },
                { id: "lbl_ChatBox_Title", name: "Cuộc trò chuyện" },
                { id: "msg_chat_do_you_want_create_room", name: "Bạn có muốn tạo mới cuộc trò chuyện" },
                { id: "lbl_message_recall", name: "Tin nhắn này đã được thu hồi" },
                { id: "msg_room_chat_exist", name: "Tab chat đang được mở sẵn!" },
                { id: "lbl_Email_title", name: "Chọn..." },
                { id: "msg_Email_question", name: "Bạn có chắc muốn gửi email?" },
                { id: "lbl_Zalo_title", name: "..." },
                { id: "msg_Zalo_question", name: "Bạn có chắc muốn gửi Zalo?" },
                { id: "lbl_attach_title", name: "Attachments" },
                { id: "lbl_media_title", name: "Media" },
                { id: "msg_media_not_support", name: "Browser Not support camera" },
                { id: "msg_camera_denined", name: "Bạn đã khóa quyền truy cập camera thiết bị. Vui lòng cấp quyền sử dụng bằng cách thủ công" },
                { id: "MSG_PERMISSION_ADMIN", name: "Permission Admin" },
                { id: "MSG_DATA_NOT_FOUND", name: "Dữ liệu không tồn tại" },
                { id: "MSG_STATUS_CANNOT_EXE", name: "Trạng thái đơn không thể thực hiện" },
                { id: "MSG_DUPLICATE_STATUS_APPROVED", name: "Trùng lặp với đơn đã duyệt" },
                { id: "MSG_TRANSACTION_HAS_BEEN_SUCCESS", name: "Giao dịch thực hiện thành công" },
                { id: "MSG_NO_PERMISSION", name: "Không có quyền thực hiện chức năng này!" },
                { id: "MSG_CANNOT_FIND_NEXT_CHECKER", name: "Không thể tìm thấy người duyệt tiếp theo!" },
                { id: "MSG_DELETE_SUCCESS", name: "Delete success" },
                { id: "MSG_SEND_EMAIL_SUCCESS", name: "Send Email success" },
                { id: "MSG_SEND_ZALO_SUCCESS", name: "Send Zalo success" },
                { id: "MSG_TRANSACTION_NOT_HAVE_PERMISSION", name: "Bạn không có quyền thực hiện tác vụ này" },
                { id: "MSG_TRANSACTION_HAS_BEEN_PREVIOUSLY_DRAFT", name: "Đơn là trạng thái: Nháp" },
                { id: "MSG_TRANSACTION_HAS_BEEN_PREVIOUSLY_CANCEL", name: "Đơn là trạng thái: Hủy" },
                { id: "MSG_TRANSACTION_HAS_BEEN_PREVIOUSLY_REJECT", name: "Đơn là trạng thái: Yêu cầu sửa chữa" },
                { id: "MSG_TRANSACTION_HAS_BEEN_PREVIOUSLY_WITHDRAW", name: "Đơn là trạng thái: Rút" },
                { id: "MSG_TRANSACTION_HAS_BEEN_PREVIOUSLY_APPROVED", name: "Đơn là trạng thái: Duyệt" },
                { id: "MSG_TRANSACTION_HAS_BEEN_PREVIOUSLY_CHECK", name: "Đơn là trạng thái: Đang kiểm tra" },
                { id: "MSG_TRANSACTION_HAS_BEEN_PREVIOUSLY_CHECKED", name: "Đơn là trạng thái: Đã kiểm tra" },
                { id: "MSG_TRANSACTION_HAS_BEEN_PREVIOUSLY_FINISH", name: "Đơn là trạng thái: Finish" },
                { id: "MSG_TRANSACTION_HAS_BEEN_PREVIOUSLY_INPROGRESS", name: "Đơn là trạng thái: InProgress" },
                { id: "MSG_TRANSACTION_HAS_BEEN_PREVIOUSLY_PENDING", name: "Đơn là trạng thái: Chờ tiếp nhận" },
                { id: "MSG_TRANSACTION_HAS_BEEN_PREVIOUSLY_RECEIVED", name: "Đơn là trạng thái: Đã tiếp nhận" },
                { id: "MSG_TRANSACTION_HAS_BEEN_PREVIOUSLY_REJECTED", name: "Đơn là trạng thái: Đã từ chối" },
                { id: "DUPLICATE_PRIMARY_KEY", name: "Duplicate primary key" },
                { id: "MSG_MAX_EXCEED", name: "Vượt quá số ký tự cho phép" },
                { id: "MSG_DESCRIPTION_EMPTY", name: "Yêu cầu nhập mô tả!" },
                { id: "MSG_INVALID_SIGNATURE", name: "Chữ ký không tồn tại..." },
                { id: "msg_file_size_exceed", name: "File size should not exceed 20MB?" },
                { id: "MSG_CHAT_ROOM_MEMBER_NULL", name: "Yêu cầu phòng chát phải 2 người trở lên?" },
                { id: "Msg_Unsaved_Not_Print", name: "Đơn chưa Lưu, Mẫu in chưa thể xem." },
                { id: "MSG_WRONG_DATE_IMPORT", name: "Sai định dạng ngày tháng import (yyyy/MM/dd HH:mm | yyyy-MM-dd HH:mm)" },
                { id: "Msg_must_job_tran_id", name: "Quy trình phải có khai mã nghiệp vụ" },
                { id: "msg_view_open_error", name: "Bạn muốn mở xem chi tiết lỗi?" },
                { id: "lbl_is_use_popup", name: "Mở tab mới" },
                { id: "lbl_is_internet", name: "Dùng internet" },
                { id: "lbl_is_lan", name: "Dùng mạng nội bộ" },
                { id: "lbl_view", name: "Xem" },
                { id: "lbl_close", name: "Đóng" },
                { id: "lbl_index_esign", name: "Signature" },
                { id: "lbl_auto_choose_checked", name: "Chọn những đơn cần rà xoát trên màn hình" },
                { id: "lbl_auto_choose_approved", name: "Chọn những đơn cần duyệt trên màn hình" },
                { id: "lbl_auto_choose_cancel", name: "Chọn những đơn cần hủy trên màn hình" },
                { id: "lbl_auto_choose_reject", name: "Chọn những đơn cần yêu cầu sửa đơn trên màn hình" },
                { id: "lbl_btnPreviewClose", name: "Close" },
                { id: "lbl_btnPreviewPrint", name: "Print" },
                { id: "lbl_btnPreviewExport", name: "Export" },
                { id: "pla_searchboard", name: "   " },
                { id: "pla_SearchBoardDrawer", name: "   " },
                { id: "lbl_btnImportApproved" + this._.index, name: "Import Approved" },
                { id: "lbl_btnImportDraft" + this._.index, name: "Import" },
                { id: "lbl_btnTemplate" + this._.index, name: "Template" },
                { id: "lbl_fw_ASSIGN_TO", name: "Chuyển tiếp cho" },
                { id: "lbl_fw_PrOrg", name: "Chọn phòng ban" },
                
            );
        },
        Create: function (pageid) {
            this.Add();
            this.item.map(function (x) {
                if ($("#" + x.id).length === 0)
                    $("#" + pageid).append(`<label id= '${x.id}' tkey='${x.id}' style="display:none;">${x.name}</label>`);
            });
        }
    }
    Edit = {
        _: this,
        Click: function () {
            this.Execute();
        },
        Rules: function (row) {
            let d = $.Deferred();
            if (1 === 1)
                d.resolve(row);
            else
                d.reject(row);

            return d.promise();
        },
        Default: function (row) {
            return row;
        },
        Execute: function (uid) {
            let row = null, tr = null;
            let that = this;
            if (this._.type === "form") {
                this._.FlagNew = false;
                let rows = this._.grid.dataSource.data();
                if (rows.length > 0) {
                    row = rows[0];
                    window[this._.model].set(this._.row, row);
                    row = this.Default(row);
                }
                return;
            }
            if (this._.type === "scheduler") {
                tr = this._.ui.scheduler.select();
                if (tr.length == 0 || tr.events.length === 0) {
                    return kendo.alert($("#lbl_msg_empty").text());
                }
                this._.IsApproval = false;
                uid = uid || tr.events[0].uid;
                row = this._.ui.scheduler.occurrenceByUid(uid);
            }
            else if (this._.type === "gantt") {
                tr = this._.ui.gantt.select();
                if (tr.length === 0) {
                    return kendo.alert($("#lbl_msg_empty").text());
                }
                this._.IsApproval = false;
                row = this._.ui.gantt.dataItem(tr);
            }
            else if (this._.type === "treelist") {
                tr = this._.ui.treelist.select();
                if (tr.length === 0) {
                    return kendo.alert($("#lbl_msg_empty").text());
                }
                this._.IsApproval = false;
                row = this._.ui.treelist.dataItem(tr);
            }
            else
            {
                tr = this._.ui.grid.select();
                if (tr.length === 0) {
                    return console.warn($("#lbl_msg_empty").text());
                }
                this._.IsApproval = false;
                row = this._.ui.grid.dataItem(tr);
            }
            this._.FlagNew = row.isNew() ? true : false;
            window[this._.model].set(this._.row, row);
            if (this._.GetManagerStep.isLoadEdit) {
                this._.GetManagerStep.Execute(row).done(function (data) {
                    row = that.Default(row);
                    if (that._.ui.ToolbarEdit) {
                        let button = that._.ui.ToolbarEdit.options.items.find(x => x.id == that._.ToolbarEdit.ChatBox.id);
                        if (!button.hidden && row.PR_KEY != undefined && row.PR_KEY != null && row.PR_KEY != "") {
                            that._.ChatBox.Message.Unread(row.PR_KEY);
                        }
                    }
                    that.Rules(row).done(function (row) {
                        if (that._.type == "popup" || that._.type == "treelist" || that._.type == "gantt" || that._.type == "scheduler" || that._.popup.isUsing) {
                            return that._.ui.popup.open();
                        }
                        return true;
                    }).fail(function (row) { return false; });
                });
            }
            else {
                row = this.Default(row);
                if (that._.ui.ToolbarEdit) {
                    let button = that._.ui.ToolbarEdit.options.items.find(x => x.id == that._.ToolbarEdit.ChatBox.id);
                    if (!button.hidden && row.PR_KEY != undefined && row.PR_KEY != null && row.PR_KEY != "") {
                        that._.ChatBox.Message.Unread(row.PR_KEY);
                    }
                }
                that.Rules(row).done(function (row) {
                    if (that._.type == "popup" || that._.type == "treelist" || that._.type == "gantt" || that._.type == "scheduler" || that._.popup.isUsing) {
                        return that._.ui.popup.open();
                    }
                    return true;
                }).fail(function (row) { return false; });
            }
        },
    }
    Create = {
        _: this,
        isServer: false,
        isSuccess: false,
        Default: function (row) {
            return row;
        },
        Copy: function (row, rowCopied) {
            return row;
        },
        AddRows: function (ev) {
            let _this = this, that = this._;
            this.isSuccess = false;
            return new Promise(async (resolve, reject) => {
                let rs = null;
                if (this._.type === "form") {
                    try {
                        rs = await this.AddForm(ev);
                        resolve(rs);
                    } catch (ex) { reject(ex); }
                }
                else if (this._.type === "popup") {
                    try {
                        rs = await this.AddPopup(ev);
                        resolve(rs);
                    } catch (ex) { reject(ex); }
                }
                else if (this._.type === "scheduler") {
                    try {
                        rs = await this.AddScheduler(ev);
                        resolve(rs);
                    } catch (ex) { reject(ex); }
                }
                else if (this._.type === "gantt") {
                    try {
                        rs = await this.AddGantt(ev);
                        resolve(rs);
                    } catch (ex) { reject(ex); }
                }
                else if (this._.type === "treelist") {
                    try {
                        rs = await this.AddTreeList(ev);
                        resolve(rs);
                    } catch (ex) { reject(ex); }
                }
                else {
                    this.AddNewRow(ev).done((dt) => {
                        for (let i = 0; i < dt.length; i++) {
                            let row = this.MergeRow(dt[i]);
                            this._.ui.grid.dataSource.insert(0, row);
                            if (kendo.version == "2021.3.914") {
                                $(`tr[data-uid="${row.uid}"]`).addClass("k-state-selected").addClass("k-selected");
                            }
                            else {
                                $(`tr[data-uid="${row.uid}"]`).addClass("k-selected");
                            }

                        }
                        this.isSuccess = true;
                        if (this._.popup.isUsing && dt.length == 1) {
                            this._.ui.popup.open();
                        }
                        return resolve(this.isSuccess);
                    }).fail((x) => { console.log(x); reject(x); });
                }
            });
        },
        Execute: async function (ev) {
            try {
               let rs = await this.AddRows(ev);
            }
            catch (ex) {
                if (ex.responseText) {
                    this._.fn.ErrorHandling(ex);
                }
            }
            this.isUpdateData = false;
        },
        MergeRow: function (item) {
            let row = null;
            if (this._.type === "scheduler") {
                row = new this._.scheduler.source.define();
            }
            else if (this._.type === "gantt") {
                row = new this._.gantt.source.define();
            }
            else if (this._.type === "treelist") {
                row = new this._.treelist.source.define();
                row.idField = this._.IdField;
                row.parentIdField = this._.treelist.source.parentId;
                row._defaultParentId = null;
                row.hasChildren = false;
                row.expanded = false;
            }
            else {
                row = new this._.grid.source.define();
            }
            row.id = null;
            row._defaultId = null;
            row.__proto__._defaultId = null;
            if (item !== undefined && item !== null) {
                item = this._.fn.SetFormatItem(item);
                $.extend(row, item);
                $.extend(row, this._.sysdefault.row);
            }
            row.STATUS_ROWS = true;
            window[this._.model].set(this._.row, row);
            row = this.Default(row);
            if (this._.isCopy) { 
                row = this.Copy(row, this._.rowCopied); //Gọi hàm Copy dữ liệu
                this._.isCopy = false;
            }
            row.set("id", row[this._.IdField]);
            row.id = row[this._.IdField];
            row._defaultId = row[this._.IdField];
            row.__proto__._defaultId = row[this._.IdField];
            return row;
        },
        Progress: function (bool) { /* xử lý khóa màn hình */
            kendo.ui.progress($(`#${this._.pageid}`), bool);
            kendo.ui.progress($(`#${this._.popup.id}`), bool);
        },
        Data: function () {
            return {
                isNotSession: true,
                MENU_ID: this._.MenuId
            };
        },
        AddNewRow: function (ev) {
            let _this = this;
            let d = $.Deferred();
            this.Progress(true);
            $.post(`/${this._.Controller}/${this._.Action.AddNewRow}`, this.Data(ev))
                .done(function (dt) {
                    try {
                        dt = JSON.parse(dt);
                    }
                    catch (e) {
                        dt = [];
                    }
                    _this.Progress(false);
                    d.resolve(dt);
                })
                .fail(function (x) {
                    _this.Progress(false);
                    d.reject(x);
                })
            return d.promise();
        },
        SetNewRow: function (data) {
            let _this = this._;
            if (_this.type === "form") {
                let row = new _this.grid.source.define();
                if (Array.isArray(data)) {
                    $.extend(row, data[0]);
                }
                else {
                    $.extend(row, data);
                }
                window[_this.model].set(_this.row, row);
                row = this.Default(window[_this.model].get(_this.row));
                row.id = row[_this.IdField];
                row.__proto__._defaultId = row[_this.IdField];
                _this.FlagNew = true;
            }
            else if (this._.grid.editable === "popup") {

            }
            else if (this._.grid.editable || this._.grid.editable === "inline") {
                let IdField = this._.IdField;
                let item = this._.grid.source.schema[IdField];
                if (item != undefined && (item.DataType === "string" || item.DataType === "number")) {
                    let row = new _this.grid.source.define();
                    row.STATUS_ROWS = true;
                    if (Array.isArray(data))
                        $.extend(row, data[0]);
                    else
                        $.extend(row, data);
                    window[_this.model].set(_this.row, row);
                    row = _this.Create.Default(window[_this.model].get(_this.row));
                    _this.ui.grid.dataSource.insert(0, row).set("dirty", true);
                    _this.ui.grid.select("tr:eq(0)");
                    return;
                }
                this.AddNewRow()
                    .done(function (dt) {
                        let row = new _this.grid.source.define();
                        $.extend(row, dt[0]);
                        row.STATUS_ROWS = true;
                        if (Array.isArray(data))
                            $.extend(row, data[0]);
                        else
                            $.extend(row, data);
                        window[_this.model].set(_this.row, row);
                        row = _this.Create.Default(window[_this.model].get(_this.row));
                        _this.ui.grid.dataSource.insert(0, row).set("dirty", true);
                        _this.ui.grid.select("tr:eq(0)");
                    })
                    .fail(function (x) {
                        console.log(x);
                    });
            }
        },
        AddForm: function (ev) {
            let IdField = this._.IdField;
            return new Promise((resolve, reject) => {
                let item = this._.grid.source.schema[IdField];

                if (item != undefined && item.DataType === "string") {
                    let row = this.MergeRow();
                    this._.FlagNew = true;
                    this.isSuccess = true;
                    resolve(this.isSuccess);
                }
                else {
                    this.AddNewRow(ev).done((dt) => {
                        let row = this.MergeRow(dt[0]);
                        this._.FlagNew = true;
                        this.isSuccess = true;
                        resolve(this.isSuccess);
                    }).fail((x) => {
                        console.log(x);
                        reject(x);
                    });
                }
            });
        },
        AddPopup: function (ev) {
            debugger;
            let IdField = this._.IdField;
            return new Promise((resolve, reject) => {
                let item = this._.grid.source.schema[IdField];
                if (!this.isServer) {
                    if (item != undefined && (item.DataType === "string" || item.DataType === "number")) {
                        let row = this.MergeRow();
                        this._.ui.grid.dataSource.insert(0, row);
                        $(`tr[data-uid="${row.uid}"]`).addClass("k-state-selected").addClass("k-selected");
                        this._.FlagNew = true;
                        this.isSuccess = true;
                        this._.ui.popup.open();
                        return resolve(this.isSuccess);
                    }
                }
                this.AddNewRow(ev).done((dt) => {
                    let row = this.MergeRow(dt[0]);
                    this._.ui.grid.dataSource.insert(0, row);
                    $(`tr[data-uid="${row.uid}"]`).addClass("k-state-selected").addClass("k-selected");
                    this._.FlagNew = true;
                    this.isSuccess = true;
                    this._.ui.popup.open();
                    resolve(this.isSuccess);
                }).fail((x) => {
                    console.log(x);
                    reject(x);
                });
            });
        },
        AddScheduler: function (ev) {
            let IdField = this._.IdField;
            return new Promise((resolve, reject) => {
                let item = this._.grid.source.schema[IdField];

                if (item != undefined && item.DataType === "string") {
                    let row = this.MergeRow();
                    this._.ui.scheduler.dataSource.insert(0, row);
                    this._.ui.scheduler.select([row.uid]);
                    this._.FlagNew = true;
                    this.isSuccess = true;
                    this._.ui.popup.open();
                    return resolve(this.isSuccess);
                }
                this.AddNewRow(ev).done((dt) => {
                    let row = this.MergeRow(dt[0]);
                    //this._.ui.scheduler.dataSource.insert(0, row);
                    let event = this._.ui.scheduler.dataSource.add(row);
                    this._.ui.scheduler.select([row.uid]);
                    this._.FlagNew = true;
                    this.isSuccess = true;
                    this._.ui.popup.open();
                    resolve(this.isSuccess);
                })
                .fail((x) => {
                    console.log(x);
                    reject(x);
                });
            });
        },
        AddGantt: function (ev) {
            let IdField = this._.IdField;
            return new Promise((resolve, reject) => {
                let item = this._.gantt.source.schema[IdField];
                if (item != undefined && item.DataType === "string") {
                    let row = this.MergeRow();
                    this._.ui.gantt.dataSource.insert(0, row);
                    this._.ui.gantt.select(`tr[data-uid="${row.uid}"]`);
                    this._.FlagNew = true;
                    this.isSuccess = true;
                    this._.ui.popup.open();
                    return resolve(this.isSuccess);
                }
                this.AddNewRow(ev)
                    .done((dt) => {
                        let row = this.MergeRow(dt[0]);
                        this._.ui.gantt.dataSource.insert(0, row);
                        this._.ui.gantt.select(`tr[data-uid="${row.uid}"]`);
                        this._.FlagNew = true;
                        this.isSuccess = true;
                        this._.ui.popup.open();
                        resolve(this.isSuccess);
                    })
                    .fail((x) => {
                        console.log(x);
                        reject(x);
                    });
            });
        },
        AddTreeList: function (ev) {
            let IdField = this._.IdField;
            return new Promise((resolve, reject) => {
                let item = this._.treelist.source.schema[IdField];

                if (item != undefined && item.DataType === "string") {
                    let row = this.MergeRow();
                    let newrow = this._.ui.treelist.dataSource.insert(0, row);
                    row = newrow;
                    window[this._.model].set(this._.row, newrow);
                    $(`tr[data-uid="${row.uid}"]`).addClass("k-state-selected").addClass("k-selected");
                    this._.FlagNew = true;
                    this.isSuccess = true;
                    this._.ui.popup.open();
                    return resolve(this.isSuccess);
                }
                this.AddNewRow(ev).done((dt) => {
                    let row = this.MergeRow(dt[0]);
                    this._.ui.treelist.dataSource.insert(0, row);
                    $(`tr[data-uid="${row.uid}"]`).addClass("k-state-selected").addClass("k-selected");
                    this._.FlagNew = true;
                    this.isSuccess = true;
                    this._.ui.popup.open();
                    resolve(this.isSuccess);
                }).fail((x) => {
                    console.log(x);
                    reject(x);
                });
            });
        },
        getMangerDefault: function (row) {
            let _this = this._;
            var Default = [];
            var Source = [];
            if (_this.ui.EMPLOYEE_ID_CHECK && row.EMPLOYEE_ID_CHECK != undefined) {
                if (_this.sys.DM_CHECKER != undefined) {
                    Source = _this.sys.DM_CHECKER.filter(x => x.STEP_ID == 1);
                    _this.ui.EMPLOYEE_ID_CHECK.setDataSource(Source);
                    if (Source != undefined && Source.length > 0) {
                        Default = Source.filter(x => x.IS_DEFAUT == true);
                        if (Default.length > 0) {
                            _this.ui.EMPLOYEE_ID_CHECK.value(Default[0].STEP_EMPLOYEE_ID);
                            row.set("EMPLOYEE_ID_CHECK", Default[0].STEP_EMPLOYEE_ID);
                        }
                        else {
                            _this.ui.EMPLOYEE_ID_CHECK.value(Source[0].STEP_EMPLOYEE_ID);
                            row.set("EMPLOYEE_ID_CHECK", Source[0].STEP_EMPLOYEE_ID);
                        }
                    }
                }
            }
            if (_this.ui.EMPLOYEE_ID_APPROVED && row.EMPLOYEE_ID_APPROVED != undefined) {
                if (_this.sys.DM_APPROVER != undefined) {
                    Source = _this.sys.DM_APPROVER;
                    _this.ui.EMPLOYEE_ID_APPROVED.setDataSource(Source);
                    if (Source != undefined && Source.length > 0) {
                        Default = Source.filter(x => x.IS_DEFAUT == true);
                        if (Default.length > 0) {
                            _this.ui.EMPLOYEE_ID_APPROVED.value(Default[0].STEP_EMPLOYEE_ID);
                            row.set("EMPLOYEE_ID_APPROVED", Default[0].STEP_EMPLOYEE_ID);
                        }
                        else {
                            _this.ui.EMPLOYEE_ID_APPROVED.value(Source[0].STEP_EMPLOYEE_ID);
                            row.set("EMPLOYEE_ID_APPROVED", Source[0].STEP_EMPLOYEE_ID);
                        }
                    }
                }
            }
            return row;
        }
    }
    GetManagerStep = {
        _: this,
        isLoadEdit: false,
        Data: function (row) {
            return {
                MENU_ID: this._.MenuId,
                fr_key_step: row.FR_KEY_STEP || "00000000-0000-0000-0000-000000000000",
                employee_id: row.EMPLOYEE_ID || "",
            }
        },
        url() {
            return "/Share/GetManagerStep";
        },
        Execute: function (row, isbinding = true) {
            let _this = this._;
            let d = $.Deferred();
            $.ajax({
                url: this.url(),
                async: false,
                type: "POST",
                dataType: "json",
                headers: { 'MENU_ID': _this.MenuId },
                data: this.Data(row)
            })
            .done(function (data) {
                kendo.ui.progress($("#" + _this.popup.id), false);
                if (data.Errors) {
                    var msg = data.Errors.SERVER.errors[0];
                    _this.ui.Notification.error(msg);
                    d.reject(msg);
                    return;
                }
                _this.GetManagerStep.After(data, row, isbinding);
                d.resolve(data);
            })
            .fail(function (xhr) {
                kendo.ui.progress($("#" + _this.popup.id), false);
                _this.fn.ErrorHandling(xhr);
                /*_this.ui.Notification.error(_this.Update.Error(xhr));*/
                d.reject(xhr);
            });
            return d.promise();
        },
        After: function (data, row, isbinding) {
            let _this = this._;
            if (data.CONFIG_EMPLOYEE_STEP != undefined) {
                if (row && (row.LIST_STEP == null || row.LIST_STEP.trim() == "")) {
                    let ArrayStep = data.CONFIG_EMPLOYEE_STEP.map(x => ({ STEP_ID: x.STEP_ID, STEP_EMPLOYEE_ID: x.STEP_EMPLOYEE_ID, JOB_TRAN_STATUS_ID: x.JOB_TRAN_STATUS_ID, IS_OVER_STEP: x.IS_OVER_STEP ? 1 : 0, IS_DEFAUT: x.IS_DEFAUT ? 1 : 0, IS_AUTHORIZED: x.IS_AUTHORIZED ? 1 :0 , STATUS_AUTHORIZED: x.STATUS_AUTHORIZED, ACTIVE: x.ACTIVE ? 1 : 0 }));
                    row.LIST_STEP = JSON.stringify(ArrayStep);
                }
                _this.DataSet["CONFIG_EMPLOYEE_STEP"] = data.CONFIG_EMPLOYEE_STEP;
                _this.DataSet["DM_CHECKER_STEP"] = data.DM_CHECKER_STEP;
                _this.DataSet["DM_APPROVER_STEP"] = data.DM_APPROVER_STEP;
                if (isbinding) {
                    if (_this.ui.EMPLOYEE_ID_CHECK && row.EMPLOYEE_ID_CHECK != undefined) {
                        _this.ui.EMPLOYEE_ID_CHECK.setDataSource(data.DM_CHECKER_STEP.filter(x => x.STEP_ID == 1));
                        _this.ui.EMPLOYEE_ID_CHECK.value(row.EMPLOYEE_ID_CHECK);
                    }
                    if (_this.ui.EMPLOYEE_ID_APPROVED && row.EMPLOYEE_ID_APPROVED != undefined) {
                        _this.ui.EMPLOYEE_ID_APPROVED.setDataSource(data.DM_APPROVER_STEP);
                        _this.ui.EMPLOYEE_ID_APPROVED.value(row.EMPLOYEE_ID_APPROVED);
                    }
                    if (_this.ui.APPROVED_EMPLOYEE_ID && row.APPROVED_EMPLOYEE_ID != undefined) {
                        _this.ui.APPROVED_EMPLOYEE_ID.setDataSource(data.DM_APPROVER_STEP);
                        _this.ui.APPROVED_EMPLOYEE_ID.value(row.APPROVED_EMPLOYEE_ID);
                    }
                    if (_this.ui.NEXT_EMPLOYEE_ID && row.NEXT_EMPLOYEE_ID != undefined) {
                        let stepNow = _this.DataSet["CONFIG_EMPLOYEE_STEP"].filter(x => x.STEP_ID == (row.STEP_ID + 1));
                        _this.ui.NEXT_EMPLOYEE_ID.setDataSource(stepNow);
                        _this.ui.NEXT_EMPLOYEE_ID.value(row.NEXT_EMPLOYEE_ID);
                    }
                }
            }
        }
    }
    ChangeButton = {
        _: this,
        TypeLoad: "",
        Execute: function (row) {
            let _this = this._;
            var status_id = row.JOB_TRAN_STATUS_ID;
            if (this.TypeLoad == "Register") {
                _this.ui.ToolbarEdit.hide($("#" + _this.ToolbarEdit.Submit.id));
                _this.ui.ToolbarEdit.hide($("#" + _this.ToolbarEdit.Update.id));
                _this.ui.ToolbarEdit.hide($("#" + _this.ToolbarEdit.Withdraw.id));
                if (status_id == "DRAFT") {
                    _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Update.id));
                    _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Submit.id));
                }
                else if (status_id == "CHECK") {
                    _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Withdraw.id));
                }
                else if (status_id == "CHECKED" || status_id == "APPROVED" || status_id == "ACCEPT" || status_id == "CANCEL") {
                }
            }
            else {
                var approver = [];
                var checker = [];
                _this.ui.ToolbarEdit.hide($("#" + _this.ToolbarEdit.Cancel.id));
                _this.ui.ToolbarEdit.hide($("#" + _this.ToolbarEdit.Accept.id));
                _this.ui.ToolbarEdit.hide($("#" + _this.ToolbarEdit.Check.id));
                _this.ui.ToolbarEdit.hide($("#" + _this.ToolbarEdit.Approval.id));
                if (_this.ui.EMPLOYEE_ID_CHECK && _this.DataSet.STEP_PERMISSION != undefined) {
                    checker = _this.DataSet.STEP_PERMISSION.filter(x => x.FR_KEY_STEP === row.FR_KEY_STEP && x.JOB_TRAN_STATUS_ID == "CHECKED");
                }
                if (_this.ui.EMPLOYEE_ID_APPROVED && _this.DataSet.STEP_PERMISSION != undefined) {
                    approver = _this.DataSet.STEP_PERMISSION.filter(x => x.FR_KEY_STEP === row.FR_KEY_STEP && x.JOB_TRAN_STATUS_ID == "APPROVED");
                }
                if (checker.length > 0 && approver.length > 0) {

                    if (status_id == "CHECK" || status_id == "CHECKED") {
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Check.id));
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Accept.id));
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Approval.id));
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Cancel.id));
                    }
                    else if (status_id == "CANCEL") {
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Check.id));
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Accept.id));
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Approval.id));
                    }
                    else if (status_id == "ACCEPT") {
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Cancel.id));
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Approval.id));
                    }
                    else if (status_id == "APPROVED") {
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Cancel.id));
                    }
                    else if (status_id == "WITHDRAW") {
                    }
                }
                else if (checker.length > 0) {
                    if (status_id == "CHECK" || status_id == "CHECKED") {
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Check.id));
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Cancel.id));
                    }
                    else if (status_id == "CANCEL") {
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Check.id));
                    }
                    else if (status_id == "ACCEPT" || status_id == "APPROVED" || status_id == "WITHDRAW") {
                    }
                }
                else if (approver.length > 0) {
                    _this.ui.ToolbarEdit.hide($("#" + _this.ToolbarEdit.Check.id));
                    if (status_id == "CHECK" || status_id == "CHECKED") {
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Approval.id));
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Accept.id));
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Cancel.id));
                    }
                    else if (status_id == "CANCEL") {
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Approval.id));
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Accept.id));
                    }
                    else if (status_id == "ACCEPT") {
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Approval.id));
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Cancel.id));
                    }
                    else if (status_id == "APPROVED") {
                        _this.ui.ToolbarEdit.show($("#" + _this.ToolbarEdit.Cancel.id));
                    }
                    else if (status_id == "WITHDRAW") {
                    }
                }
            }
            this.After(row);
        },
        After: function (row) {
            //
        }
    }
    Update = {
        _: this,
        isSaveDraft: false,
        Data: function (ev) {
            if (!this._.grid.editable || this._.grid.editable === "popup" || this._.type === "form" || this._.type === "scheduler" || this._.type === "gantt" || this._.type === "treelist") {
                return {
                    MENU_ID: this._.MenuId,
                    models: kendo.stringify(this._.setRow),
                    isSaveDraft: this.isSaveDraft
                };
            }
            return {
                MENU_ID: this._.MenuId,
                setAdded: kendo.stringify(this._.setAdded),
                setModified: kendo.stringify(this._.setModified),
                setDeleted: kendo.stringify(this._.setDeleted),
                isSaveDraft: this.isSaveDraft
            };
        },
        Rules: function (row, line) {/* Check điều kiện update */
            /*
           if (row.USER_GROUP_ID == '' || row.USER_GROUP_ID == undefined)
               return { message: MSG_DATA_EMPTY_FIELD, id: 'USER_GROUP_ID', pass: false };
           if (row.USER_GROUP_NAME == '' || row.USER_GROUP_NAME == undefined)
               return { message: MSG_DATA_EMPTY_FIELD, id: 'USER_GROUP_NAME', pass: false };
               */
            return { pass: true };
        },
        After: function (rs) {
            this.SaveChanges(rs);
            //this._.Read.Execute();
        },
        Before: function (e) {
            if (this._.type === "popup" || this._.type === "form" || this._.type === "scheduler" || this._.type === "gantt" || this._.type === "treelist" || (e && e.action == "UpdateOnly")) {
                let defaults = {};
                const row = window[this._.model].get(this._.row);
                if (row.defaults !== undefined) {
                    const def = row.defaults;
                    for (let key in def) { defaults[key] = row[key]; }
                }
                this._.setRow = [];
                this._.setRow.push(defaults);
                for (let i = 0; i < this._.setRow.length; i++) {
                    this.Default(this._.setRow[i]);
                }
                this.Format(e);
                this._.rowCopied = this._.setRow[0];
                return;
            }
            let setAdded = [];
            let setModified = [];
            let grid = this.Grid();
            let ob = grid.dataSource.data();
            for (let prop = 0; prop < ob.length; prop++) {
                this.Default(ob[prop]);
                if (ob[prop]["STATUS_ROWS"] == true) {
                    const rowadd = this.ToObject(ob[prop]);
                    setAdded.push(rowadd);
                }
                else {
                    if (ob[prop].dirty == true) {
                        const rowmod = this.ToObject(ob[prop]);
                        setModified.push(rowmod);
                    }
                }
            }
            this._.setAdded = setAdded;
            this._.setModified = setModified;
            this.Format(e);
        },
        ToObject: function (row) {
            let defaults = {};
            if (row.defaults !== undefined) {
                const def = row.defaults;
                for (let key in def) { defaults[key] = row[key]; }
            }
            return defaults;
        },
        Format: function (e) {
            let dt = this._.Source.Data();
            for (var i = 0; i < dt.length; i++) {
                const field = dt[i]["COLUMN_NAME"];
                const DataType = dt[i]["DATA_TYPE"];
                const format = dt[i]["FORMAT"];
                if (DataType == "date") {
                    if (format.trim() === "{0:HH:mm}" ||
                        format.trim() === "{0:dd/MM/yyyy HH:mm}" || format.trim() === "{0:dd/MM/yyyy HH:mm:ss}" ||
                        format.trim() === "{0:MM/dd/yyyy HH:mm}" || format.trim() === "{0:MM/dd/yyyy HH:mm:ss}") {
                        if (this._.type === "popup" || this._.type === "scheduler" || this._.type === "gantt" || this._.type === "treelist" || (e && e.action == "UpdateOnly")) {
                            this._.setRow.map(function (a) { a[field] = GetDateTime(a[field]); });
                        }
                        else {
                            this._.setAdded.map(function (a) { a[field] = GetDateTime(a[field]); });
                            this._.setModified.map(function (a) { a[field] = GetDateTime(a[field]); });
                            this._.setDeleted.map(function (a) { a[field] = GetDateTime(a[field]); });
                        }
                    }
                    else {
                        if (this._.type === "popup" || this._.type === "scheduler" || this._.type === "gantt" || this._.type === "treelist" || (e && e.action == "UpdateOnly")) {
                            this._.setRow.map(function (a) { a[field] = GetDate(a[field]); });
                        }
                        else {
                            this._.setAdded.map(function (a) { a[field] = GetDate(a[field]); });
                            this._.setModified.map(function (a) { a[field] = GetDate(a[field]); });
                            this._.setDeleted.map(function (a) { a[field] = GetDate(a[field]); });
                        }
                    }
                }
            }
        },
        Default: function (row) { },
        Execute: async function (ev) {
            let d = $.Deferred();
            if (!this._.grid.editable || this._.type === "form" || this._.type === "scheduler" || this._.type === "gantt" || this._.type === "treelist" ||
                this._.grid.editable === "popup") {
                this.UpdateOnly(ev)
                    .then(
                        function (data) { d.resolve(data); },
                        function (x) { d.reject(x); }
                    );
                    //.done(data => d.resolve(data))
                    //.fail(x => d.reject(x));
            }
            else {
                this.UpdateData(ev)
                    .done(data => d.resolve(data))
                    .fail(x => d.reject(x));
            }
            return d.promise();
        },
        Error: function (xhr) {
            let msg = xhr.statusText;
            const s = xhr.responseText.indexOf("<title>");
            const e = xhr.responseText.indexOf("</title>");
            if (s !== -1) {
                msg = xhr.responseText.substring(s + 7, e);
            }
            if (msg === "403") {
                msg = "MSG_SESSION_TIMEOUT";
            }
            return msg;
        },
        MsgError: function (data) {
            if (data.Errors)
                this._.ui.Notification.error(data.Errors.SERVER.errors[0]);
            else
                this._.ui.Notification.success($("#lbl_success").text());
        },
        UpdateOnly: async function (ev) {
            let that = this;
            let d = $.Deferred();
            this.FocusOut();
            var val = this.Rules(window[this._.model].get(this._.row));
            if (val.pass == false) {
                if (val.id == '' || val.id == undefined) {
                    that._.ui.Notification.hide();
                    that._.ui.Notification.warning(val.message);
                }
                else {
                    ShowTooltip(val);
                }
                return d.reject(val.message);
            }
            if (Object.keys(this._.grid.fieldRequire).length > 0)
            {
                let requirer = this.Requires(window[this._.model].get(this._.row));
                if (!requirer.is) {
                    that._.ui.Notification.hide();
                    that._.ui.Notification.warning(requirer.msg);
                    return d.reject(requirer.msg);
                }
            }
            if (ev) { ev.action = "UpdateOnly"; }
            this.Before(ev);
            this.Progress(true);
            let url = "";
            if (that._.FlagNew)
                url = "/" + that._.Controller + "/" + that._.Action.Create;
            else
                url = "/" + that._.Controller + "/" + that._.Action.UpdateOnly;
            $.ajax({
                url: url,
                type: "POST",
                dataType: "json",
                headers: { 'MENU_ID': that._.MenuId },
                data: this.Data(ev)
            })
            .done(function (data) {
                that.Progress(false);
                if (data.Errors) {
                    let msg = data.Errors.SERVER.errors[0];
                    try {
                        if ($("#" + msg).length === 1) {
                            msg = $("#" + msg).text();
                            if (data && data.Errors && data.Errors.SERVER && data.Errors.SERVER.Data && (typeof data.Errors.SERVER.Data === 'string' || data.Errors.SERVER.Data instanceof String))
                                msg = msg + " " + data.Errors.SERVER.Data;
                        }
                    }
                    catch (ex) { }
                    that._.ui.Notification.error(msg);
                    d.reject(msg);
                    return;
                }
                if (data.ID && data.ID !== 0) {
                    let content = data.MSG;
                    try {
                        if ($("#" + content).length === 1) {
                            content = $("#" + content).text();
                        }
                        if (data.DATA)
                            content = content + ": " + data.DATA;
                    }
                    catch (ex) { }
                    that._.ui.Notification.error(content);
                    d.reject(content);
                    return;
                }
                that.NotifySuccess();
                if (that._.type !== "form") {
                    if (that._.type === "scheduler") {
                        // Tạm thời để trống, xử lý dưới hàm Update.After
                    }
                    else if (that._.type === "gantt") {
                        // Tạm thời để trống, xử lý dưới hàm Update.After
                    }
                    else if (that._.type === "treelist") {
                        // Tạm thời để trống, xử lý dưới hàm Update.After
                    }
                    else {
                        that._.ui.grid.saveRow();
                    }
                }
                that._.Update.After(data);
                that._.FlagNew = false;
                d.resolve(data);
            })
            .fail(function (xhr) {
                that.Progress(false);
                that._.fn.ErrorHandling(xhr);
                //that._.ui.Notification.error(that._.Update.Error(xhr));
                d.reject(xhr);
            });
            return d.promise();
        },
        UpdateData: function (ev) {
            let that = this;
            let d = $.Deferred();
            let grid = this.Grid();
            let obj = grid.dataSource.data();
            for (let prop = 0; prop < obj.length; prop++) {
                const line = prop + 1;
                let val = this.Rules(obj[prop], line);
                if (val.pass === false) {
                    var columns = $("#" + this._.grid.id + "thead tr th");
                    let index = 0;
                    for (let i = 1; i < columns.length; i++) {
                        if ($(columns[i]).data("field") === val.id) {
                            index = i;
                            let fil = $("#" + this._.grid.id).find(".k-grid-content tbody tr");
                            for (var j = 0; j < fil.length; j++) {
                                if ($(fil[j]).data("uid") === obj[prop].uid) {
                                    var ele = $(fil[j]).find("td:eq(" + index + ")");
                                    if (val.id === '' || val.id === undefined) {
                                        that._.ui.Notification.warning(val.message);
                                        return d.reject(val.message);
                                    }
                                    else {
                                        ShowTooltipInline(ele, val);
                                        return d.reject(val.message);
                                    }
                                }
                            }
                            break;
                        }
                    }
                    that._.ui.Notification.warning(val.message);
                    return d.reject(val.message);
                }
                if (Object.keys(this._.grid.fieldRequire).length > 0) {
                    let requirer = this.Requires(obj[prop], line);
                    if (!requirer.is) {
                        that._.ui.Notification.hide();
                        that._.ui.Notification.warning(requirer.msg);
                        return d.reject(requirer.msg);
                    }
                }
            }
            that.Progress(true);
            if (ev) { ev.action = "UpdateData"; }
            this.Before(ev);
            $.ajax({
                type: "POST",
                dataType: "json",
                url: "/" + this._.Controller + "/" + this._.Action.Update,
                headers: { 'MENU_ID': this._.MenuId },
                data: this.Data(ev),
                success: function (data, textStatus, jqXHR) {
                    that.Progress(false);
                    /* Thông báo lỗi */
                    if (data.Errors) {
                        let msg = data.Errors.SERVER.errors[0];
                        try {
                            if ($("#" + msg).length === 1) {
                                msg = $("#" + msg).text();
                                if (data && data.Errors && data.Errors.SERVER && data.Errors.SERVER.Data && (typeof data.Errors.SERVER.Data === 'string' || data.Errors.SERVER.Data instanceof String))
                                    msg = msg + " " + data.Errors.SERVER.Data;
                            }
                            else {
                                if (data && data.Errors && data.Errors.SERVER && data.Errors.SERVER.Data && (typeof data.Errors.SERVER.Data === 'string' || data.Errors.SERVER.Data instanceof String))
                                    msg = msg + " " + data.Errors.SERVER.Data;
                            }
                        }
                        catch (ex) { }
                        that._.ui.Notification.error(msg);
                        d.reject(msg);
                        return;
                    }
                    if (data.ID && data.ID !== 0) {
                        let content = data.MSG;
                        try {
                            if ($("#" + content).length === 1) {
                                content = $("#" + content).text();
                                if (data.DATA)
                                    content = content + ": " + data.DATA;
                            }
                            else {
                                if (data.DATA)
                                    content = content + ": " + data.DATA;
                            }
                        }
                        catch (ex) { }
                        that._.ui.Notification.error(content);
                        d.reject(content);
                        return;
                    }
                    that.NotifySuccess();
                    that.After(data);
                    that._.setAdded = [];
                    that._.setModified = [];
                    that._.setDeleted = [];
                    d.resolve(data);
                },
                error: function (xhr) {
                    that.Progress(false);
                    that._.ui.Notification.error(that.Error(xhr));
                    d.reject(xhr);
                }
            });
            return d.promise();
        },
        SaveChanges: async function (rs) {
            let that = this;
            if (!rs.Errors) {
                if (!this._.grid.editable) {

                }
                else if (this._.type === "form") {

                }
                else if (this._.type === "popup") {
                    if (!rs.Errors) {
                        this._.FlagNew = false;
                    }
                    if (rs && rs.EXCEPTION_DATA && (rs.EXCEPTION_DATA.length > 1 || (rs.EXCEPTION_DATA.length == 1 && window[this._.model][this._.row] == null))) {
                        let source = this._.ui.grid.dataSource.data();
                        let dtype = this._.Source.Data();
                        let rows = rs.EXCEPTION_DATA;
                        for (let i = 0; i < rows.length; i++) {
                            const id = rows[i][this._.IdField];
                            if (id == null)
                                continue;
                            let item = source.find(x => x[this._.IdField] === id);
                            if (item !== undefined) {
                                for (let x = 0; x < dtype.length; x++) {
                                    let field = dtype[x]["COLUMN_NAME"];
                                    let DataType = dtype[x]["DATA_TYPE"];
                                    if (DataType == "date") {
                                        if (rows[i][field] == null)
                                            item[field] = rows[i][field];
                                        else
                                            item[field] = new Date(rows[i][field]);
                                    }
                                    else {
                                        item[field] = rows[i][field];
                                    }
                                }
                                item.STATUS_ROWS = false;
                                if (item && item.__proto__) {
                                    if (item.id)
                                        item.id = null;
                                    if (item._defaultId)
                                        item._defaultId = null;
                                    if (item.__proto__._defaultId)
                                        item.__proto__._defaultId = null;
                                }
                                item.accept();
                            }
                        }
                        this._.ui.grid.saveChanges();
                    }
                    else {
                        this.SetFormat(rs);
                        let row = window[this._.model][this._.row];
                        if (row && row.__proto__) {
                            if (row.id)
                                row.id = null;
                            if (row._defaultId)
                                row._defaultId = null;
                            if (row.__proto__._defaultId)
                                row.__proto__._defaultId = null;
                            row.accept();
                            await this._.ui.grid.acceptChanges();
                            that._.Source.SelectByUid(row);
                        }
                    }
                    if (this._.TaskBoard.active) {
                        let sr = this._.ui.grid.dataSource.data();
                        sr = [...sr];
                        this._.TaskBoard.Set(sr);
                    }
                }
                else if (this._.type === "treelist") {
                    if (!rs.Errors) {
                        this._.FlagNew = false;
                    }
                    this.SetFormat(rs);
                    let row = window[this._.model][this._.row];
                    if (row && row.__proto__) {
                        if (row.id)
                            row.id = null;
                        if (row._defaultId)
                            row._defaultId = null;
                        if (row.__proto__._defaultId)
                            row.__proto__._defaultId = null;
                        row.accept();
                        this._.ui.treelist.saveChanges();
                        setTimeout(function () {
                            that._.Source.SelectByUid(row);
                        }, 100);
                    }
                    if (this._.TaskBoard.active) {
                        let sr = this._.ui.treelist.dataSource.data();
                        sr = [...sr];
                        this._.TaskBoard.Set(sr);
                    }
                }
                else if (this._.type === "scheduler") {
                    if (!rs.Errors) {
                        this._.FlagNew = false;
                    }
                    this.SetFormat(rs);
                    let row = window[this._.model][this._.row];
                    if (row && row.__proto__) {
                        if (row.id)
                            row.id = null;
                        if (row._defaultId)
                            row._defaultId = null;
                        if (row.__proto__._defaultId)
                            row.__proto__._defaultId = null;
                        row.accept();
                        this._.ui.scheduler.saveEvent();
                        setTimeout(function () {
                            that._.Source.SelectByUid(row);
                        }, 100);
                    }
                }
                else if (this._.type === "gantt") {
                    if (!rs.Errors) {
                        this._.FlagNew = false;
                    }
                    let rowdata = (rs && rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length > 0) ? rs.EXCEPTION_DATA : rs;
                    if (Array.isArray(rowdata) && (rowdata.length > 1 || (rowdata.length == 1 && window[this._.model][this._.row] == null))) {
                        let source = this._.ui.gantt.dataSource.data();
                        let dtype = this._.Source.Data();
                        let rows = rowdata;
                        for (let i = 0; i < rows.length; i++) {
                            const id = rows[i][this._.IdField];
                            if (id == null)
                                continue;
                            let item = source.find(x => x[this._.IdField] === id);
                            if (item !== undefined) {
                                for (let x = 0; x < dtype.length; x++) {
                                    let field = dtype[x]["COLUMN_NAME"];
                                    let DataType = dtype[x]["DATA_TYPE"];
                                    if (DataType == "date") {
                                        if (rows[i][field] == null)
                                            item[field] = rows[i][field];
                                        else
                                            item[field] = new Date(rows[i][field]);
                                    }
                                    else {
                                        item[field] = rows[i][field];
                                    }
                                }
                                item.STATUS_ROWS = false;
                                if (item && item.__proto__) {
                                    if (item.id)
                                        item.id = null;
                                    if (item._defaultId)
                                        item._defaultId = null;
                                    if (item.__proto__._defaultId)
                                        item.__proto__._defaultId = null;
                                }
                                item.accept();
                            }
                        }
                        this._.ui.gantt.saveTask();
                        this._.ui.gantt.list.refresh();
                        this._.ui.gantt.refresh();

                    } else {

                        this.SetFormat(rs);
                        let row = window[this._.model][this._.row];
                        if (row && row.__proto__) {
                            if (row.id)
                                row.id = null;
                            if (row._defaultId)
                                row._defaultId = null;
                            if (row.__proto__._defaultId)
                                row.__proto__._defaultId = null;
                            row.accept();
                            this._.ui.gantt.saveTask();
                            this._.ui.gantt.list.refresh();
                            this._.ui.gantt.refresh();
                            setTimeout(function () {
                                that._.Source.SelectByUid(row);
                            }, 100);
                        }

                    }
                    
                }
                else {
                    let rowdata = (rs && rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length > 0) ? rs.EXCEPTION_DATA : rs;
                    if (this._.popup.isUsing && rowdata && rowdata.length == 1 && this._.ui.popup && this._.ui.popup.element.is(":hidden") == false) {
                        this.SetFormat(rowdata);
                        let row = window[this._.model][this._.row];
                        if (row && row.__proto__) {
                            if (row.id)
                                row.id = null;
                            if (row._defaultId)
                                row._defaultId = null;
                            if (row.__proto__._defaultId)
                                row.__proto__._defaultId = null;
                            row.accept();
                            //this._.ui.grid.saveChanges();
                            //setTimeout(function () {
                            //    that._.Source.SelectByUid(row);
                            //}, 100);
                            await this._.ui.grid.acceptChanges();
                            that._.Source.SelectByUid(row);
                        }
                        else {
                            await this._.ui.grid.acceptChanges();
                        }
                        //this._.ui.grid.saveChanges();
                    }
                    else
                    {
                        let source = this._.grid.dataSource.data();
                        let dtype = this._.Source.Data();
                        for (let i = 0; i < this._.setAdded.length; i++) {
                            const id = this._.setAdded[i][this._.IdField];
                            if (id == null)
                                continue;
                            let item = source.find(x => x[this._.IdField] === id);
                            if (item !== undefined) {
                                let row = rowdata.find(x => x[this._.IdField] === id);
                                if (!row) {
                                    row = item;
                                }
                                for (let x = 0; x < dtype.length; x++) {
                                    let field = dtype[x]["COLUMN_NAME"];
                                    let DataType = dtype[x]["DATA_TYPE"];
                                    if (DataType == "date") {
                                        if (row[field] == null)
                                            item[field] == row[field];
                                        else
                                            item[field] = new Date(row[field]);
                                    }
                                    else {
                                        item[field] = row[field];
                                    }
                                }
                                item.STATUS_ROWS = false;
                                if (item && item.__proto__) {
                                    if (item.id)
                                        item.id = null;
                                    if (item._defaultId)
                                        item._defaultId = null;
                                    if (item.__proto__._defaultId)
                                        item.__proto__._defaultId = null;
                                }
                                item.accept();
                            }
                        }
                        for (let i = 0; i < this._.setModified.length; i++) {
                            const id = this._.setModified[i][this._.IdField];
                            if (id == null)
                                continue;
                            let item = source.find(x => x[this._.IdField] === id);
                            if (item !== undefined) {
                                let row = rowdata.find(x => x[this._.IdField] === id);
                                if (!row) {
                                    row = item;
                                }
                                for (let x = 0; x < dtype.length; x++) {
                                    let field = dtype[x]["COLUMN_NAME"];
                                    let DataType = dtype[x]["DATA_TYPE"];
                                    if (DataType == "date") {
                                        if (row[field] == null)
                                            item[field] = row[field];
                                        else
                                            item[field] = new Date(row[field]);
                                    }
                                    else {
                                        item[field] = row[field];
                                    }
                                }
                                item.STATUS_ROWS = false;
                                item.accept();
                            }
                        }
                        if (this._.setAdded.length == 0 && this._.setModified.length == 0) {
                            if (rs && rs.DATA && rs.DATA.length > 0) {
                                let source = this._.ui.grid.dataSource.data();
                                let dtype = this._.Source.Data();
                                let rows = rs.DATA;
                                for (let i = 0; i < rows.length; i++) {
                                    const id = rows[i][this._.IdField];
                                    if (id == null)
                                        continue;
                                    let item = source.find(x => x[this._.IdField] === id);
                                    if (item !== undefined) {
                                        for (let x = 0; x < dtype.length; x++) {
                                            let field = dtype[x]["COLUMN_NAME"];
                                            let DataType = dtype[x]["DATA_TYPE"];
                                            if (DataType == "date") {
                                                if (rows[i][field] == null)
                                                    item[field] = rows[i][field];
                                                else
                                                    item[field] = new Date(rows[i][field]);
                                            }
                                            else {
                                                item[field] = rows[i][field];
                                            }
                                        }
                                        item.STATUS_ROWS = false;
                                        if (item && item.__proto__) {
                                            if (item.id)
                                                item.id = null;
                                            if (item._defaultId)
                                                item._defaultId = null;
                                            if (item.__proto__._defaultId)
                                                item.__proto__._defaultId = null;
                                        }
                                        item.accept();
                                    }
                                }
                            }
                        }
                        this._.ui.grid.saveChanges();
                    }
                    if (this._.TaskBoard.active) {
                        let sr = this._.ui.grid.dataSource.data();
                        sr = [...sr];
                        this._.TaskBoard.Set(sr);
                    }
                }
            }
        },
        SetFormat: function (rs) {
            let ro = (rs && rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length > 0) ? rs.EXCEPTION_DATA : rs;
            if (ro.length != 0) {
                let dt = this._.Source.Data();
                for (var i = 0; i < dt.length; i++) {
                    const field = dt[i]["COLUMN_NAME"];
                    const DataType = dt[i]["DATA_TYPE"];
                    if (this._.type === "popup" || this._.type === "treelist" || this._.type === "scheduler" || this._.type === "gantt" || this._.popup.isUsing) {
                        if (DataType == "date") {
                            if (ro[0][field] === null) {
                                window[this._.model][this._.row].set(field, ro[0][field]);
                            }
                            else {
                                window[this._.model][this._.row].set(field, new Date(ro[0][field]));
                            }
                        }
                        else {
                            window[this._.model][this._.row].set(field, ro[0][field]);
                        }
                    }
                }
            }
        },
        Empty: function (id, row) {
            if (row && row[id]) {
                const value = String(row[id] || "").trim();
                if (value === "") {
                    return true;
                }
                return false;
            }
            return true;
        },
        Exceed: function (id, row) {
            if (row && row[id]) {
                const value = row[id];
                let schema = this._.grid.source.schema;
                if (schema[id] && schema[id].type && schema[id].type === 'string') {
                    if (schema[id].maxl && value.length > Number(schema[id].maxl)) {
                        return true;
                    }
                }
                else if (schema[id] && schema[id].type && schema[id].type === 'number') {
                    if (schema[id].maxl && value > schema[id].maxl) {
                        return true;
                    }
                }
                return false;
            }
            return true;
        },
        Requires: function (row, line) {
            /* Check điều kiện update */
            if (row.STATUS_ROWS || row.dirty == true) {
                for (let field in this._.grid.fieldRequire) {
                    if (this._.grid.fieldRequire[field] == 1 && this.Empty(field, row)) {
                        const idrequire = "lbl_" + field.toUpperCase() + "_EMPTY" + this._.index;
                        let msg = (line) ? "(" + line + "): " : "";
                        msg = msg + TextKey(idrequire);
                        return { is: false, msg: msg };
                    }
                }
            }
            return { is: true };
        },
        Progress: function (bool) {/* xử lý khóa màn hình */
            kendo.ui.progress($(`#${this._.pageid}`), bool);
            if ($(`#${this._.popup.id}`).length > 0) {
                kendo.ui.progress($(`#${this._.popup.id}`), bool);
            }
        },
        NotifySuccess: function () {
            this._.ui.Notification.success($("#lbl_success").text());
        },
        FocusOut: function () {
            for (let field in this._.grid.source.schema) {
                if (this._.ui[field]) {
                    if (typeof this._.ui[field]._focusout === "function")
                        this._.ui[field]._focusout();
                }
            }
        },
        Grid: function () {
            let grid = this._.ui.grid;
            if (this._.type === "scheduler") {
                grid = this._.ui.scheduler;
            }
            else if (this._.type === "gantt") {
                grid = this._.ui.gantt;
            }
            else if (this._.type === "treelist") {
                grid = this._.ui.treelist;
            }
            return grid;
        }
    }
    Destroy = {
        _: this,
        Data: function (rows) {  /* Tạo dữ liệu đẩy xuống server */
            return {
                MENU_ID: this._.MenuId,
                pr_key_str: rows.map(x => x[this._.IdField]).join(","),
            }
        },
        Rules: function (rows) {
            return true;
        },
        ToObject: function (row) {
            let defaults = {};
            if (row.defaults !== undefined) {
                const def = row.defaults;
                for (let key in def) { defaults[key] = row[key]; }
            }
            return defaults;
        },
        Execute: function (ev) {
            /* Bắt đầu xóa chọn ít nhất 1 dòng*/
            let _this = this,
                trs = null,
                rows = [];
            let grid = this._.ui.grid;
            if (this._.type === "scheduler") {
                let scheduler = this._.ui.scheduler;
                trs = scheduler.select();
                if (trs.events.length === 0) {
                    return this._.ui.Notification.warning($("#lbl_msg_empty").text());
                }
                for (let i = 0; i < trs.events.length; i++) {
                    let row = trs.events[i];
                    if (row.isNew() === true) {
                        scheduler.dataSource.remove(row);
                        continue;
                    }
                    rows[i] = row;
                }
            }
            else if (this._.type === "gantt") {
                let gantt = this._.ui.gantt;
                trs = gantt.select();
                if(trs.length == 0) {
                    return this._.ui.Notification.warning($("#lbl_msg_empty").text());
                }
                for (let i = 0; i < trs.length; i++) {
                    let row = gantt.dataItem(trs[i]);
                    if (row.isNew() === true) {
                        gantt.dataSource.remove(row);
                        continue;
                    }
                    rows[i] = row;
                }
            }
            else if (this._.type === "treelist") {
                let treelist = this._.ui.treelist;
                trs = treelist.select();
                if (trs.length == 0) {
                    return this._.ui.Notification.warning($("#lbl_msg_empty").text());
                }
                for (let i = 0; i < trs.length; i++) {
                    let row = treelist.dataItem(trs[i]);
                    if (row.isNew() === true) {
                        this._.ui.treelist.dataSource.remove(row);
                        continue;
                    }
                    rows[i] = row;
                }
            }
            else {
                trs = grid.select();
                if (trs.length == 0) {
                    return this._.ui.Notification.warning($("#lbl_msg_empty").text());
                }
                let items = this._.grid.ItemSelect();
                let assignItems = [...items];
                for (let i = 0; i < assignItems.length; i++) {
                    let row = assignItems[i];
                    if (row.isNew() === true) {
                        this._.ui.grid.dataSource.remove(row);
                        continue;
                    }
                    rows.push(row);
                }
            }
            
            if (rows.length === 0) { return; }
            /* Kiểm tra điều kiên xóa */
            if (!this.Rules(rows)) {
                return;
            }
            /* xác nhận trước khi xóa grid */
            kendo.confirm($("#msg_confirm_delete").text()).then(function () {
                if (_this._.type === "popup" || _this._.type === "scheduler" || _this._.type === "gantt" || _this._.type === "treelist" || (ev && ev.action == "DeleteAjax")) {
                    _this.DeleteAjax(rows);
                    return;
                }
                let id = "";
                for (let i = 0; i < rows.length; i++) {
                    grid.dataSource.remove(rows[i]);
                    if (rows[i]["STATUS_ROWS"] != true) {
                        const rowdelete = _this.ToObject(rows[i]);
                        _this._.setDeleted.push(rowdelete);
                    }
                    id += (id === "") ? rows[i][_this._.IdField] : "," + rows[i][_this._.IdField];
                }
                if (_this._.IsOnline) {
                    $.post(`/${_this._.Controller}/SetSession`, { id: id, state: "Deleted" })
                        .done(function (data) {
                            data = JSON.parse(data);
                            if (data.Errors) {
                                kendo.alert(data.Errors.SERVER.errors[0]);
                                return;
                            }
                        })
                        .fail(function (xhr) {
                            kendo.alert(xhr);
                        });
                    return;
                }
            }, function () { return false; });
        },
        After: function (rs) {
        },
        DeleteAjax: function (rows) {
            let _this = this._;
            kendo.ui.progress($("#" + this._.pageid), true);
            $.ajax({
                dataType: "json",
                type: "POST",
                url: "/" + this._.Controller + "/" + this._.Action.Destroy,
                headers: { 'MENU_ID': this._.MenuId },
                data: this.Data(rows),
                success: function (data, textStatus, jqXHR) {
                    kendo.ui.progress($("#" + _this.pageid), false);
                    if (data.EXCEPTION_ID > 0) {
                        let content = data.EXCEPTION_MESSAGE;
                        try {
                            if ($("#" + content).length === 1) {
                                content = $("#" + content).text(); 
                            }
                            if (data.EXCEPTION_DATA)
                                content = content + ": " + data.EXCEPTION_DATA;
                        }
                        catch (ex) { }
                        _this.ui.Notification.error(content);
                        return;
                    }
                    if (_this.type === "scheduler")
                    {
                        rows.map(x => { _this.ui.scheduler._removeEvent(x); })
                    }
                    else if (_this.type === "gantt")
                    {
                        rows.map(x => { _this.ui.gantt._removeTask(x); })
                    }
                    else if (_this.type === "treelist") {
                        _this.treelist.dataSource.pushDestroy(rows);
                    }
                    else
                    {
                        _this.grid.dataSource.pushDestroy(rows);
                    }
                    if (_this.TaskBoard.active && _this.ui.taskboard) {
                        //let uids = [];
                        //rows.map(x => {
                        //    if (uids.indexOf(x.uid) == -1) {
                        //        uids.push(x.uid);
                        //    }
                        //});
                        //let items = _this.ui.taskboard.items();
                        //if (items.length > 0) {
                        //    let cardDelete = _this.ui.taskboard.items().filter((x, y) => {
                        //        return y.dataset && y.dataset.uid && uids.indexOf(y.dataset.uid) != -1
                        //    });
                        //    cardDelete.map((x, y) => { _this.ui.taskboard.deleteCard(y); });
                        //}
                        let arrIds = [];
                        rows.map(x => {
                            if (arrIds.indexOf(x[_this.IdField]) == -1) {
                                arrIds.push(x[_this.IdField]);
                            }
                        });
                        _this.DataSet[_this.TableName] = _this.DataSet[_this.TableName].filter(x => arrIds.indexOf(x[_this.IdField]) == -1);
                        let sr = _this.DataSet[_this.TableName];
                        _this.TaskBoard.Set(sr);

                    }
                    _this.Destroy.After(data);
                    _this.ui.Notification.success($("#MSG_DELETE_SUCCESS").text());
                },
                error: function (xhr, ajaxOptions, thrownError) {
                    kendo.ui.progress($("#" + _this.pageid), false);
                    console.log(thrownError)
                }
            });
        },
    }
    Source = {
        _: this,
        Where: function (d) {
            return d;
        },
        Set: function (d) {
            return new Promise((resolve, reject) => {
                d = this.Where(d);
                this._.grid.isReadEnding = undefined;
                this._.grid.source.define = kendo.data.Model.define({
                    id: this._.IdField,
                    fields: this._.grid.source.schema
                });
                const pageSize = (this._.SyncUI.PageUI.isPageSizeAll) ? ((d.length > 100) ? d.length : 100) : this._.grid.source.pageSize;
                this._.grid.pageable = (this._.SyncUI.PageUI.isPageSizeAll) ? false : this._.grid.pageable;
                this._.grid.dataSource = new kendo.data.DataSource({
                    data: d,
                    filter: this._.grid.source.filter,
                    batch: true,
                    schema: {
                        errors: "Errors",
                        model: this._.grid.source.define
                    },
                    group: this._.grid.source.group,
                    aggregate: this._.grid.source.aggregate,
                    sort: this._.grid.source.sorts,
                    pageSize: pageSize
                });

                this._.grid.dataSource.read().then(() => {
                    if (this._.type === "form") {
                        if (this._.FlagNew)
                            this._.Create.Execute();
                        else
                            this._.Edit.Execute();
                    }
                    else {
                        this.Grid();
                    }
                    this._.grid.isReadEnding = 1;
                    resolve(this._.grid.isReadEnding);
                });
                /*reject(ex);*/
            }); 
        },        
        Init: function () {
            let _this = this;
            const dataSource = this.Data().sort((a, b) => { return a.VISIBLEINDEX - b.VISIBLEINDEX });
            let fieldsModel = {};
            let GridConfig = [];
            let aggregates = [];
            let sorts = [];
            let lockSTT = false;
            let colSelect = null;
            this._.grid.source.group = [];
            let Schema = this._.grid.source.schema;
            if (this._.type === "treelist") {
                Schema = this._.treelist.source.schema;
            }
            else if (this._.type === "scheduler") {
                Schema = this._.scheduler.source.schema;
            }
            else if (this._.type === "gantt") {
                Schema = this._.gantt.source.schema;
            }

            for (let i = 0; i < dataSource.length; i++) { if (dataSource[i].FIXCOLUMN == 1) { lockSTT = true; break; } }
            if (this._.grid.stt && this._.type !== "gantt" && this._.type !== "scheduler" && this._.type !== "treelist") {
                GridConfig.push({ field: "STT", title: " ", template: function (dataItem) { const stt = ++record; return _this.TemplateDisplay(dataItem, "STT", stt); }, width: 45, attributes: { class: "align-right" }, locked: lockSTT, editable: () => false, filterable: false, exportable: { excel: false } });
            }
            if (this._.type === "treelist" && this._.treelist.stt) {
                GridConfig.push({
                    field: "STT", width: 45, title: " ", locked: lockSTT, attributes: { class: "k-command-cell align-right" }, filterable: false, editable: () => false, exportable: { excel: false },
                    template: function (item) { const stt = ++record; return _this.TemplateDisplay(item, "STT", stt); }
                });
            }
            if (this._.type === "gantt" && this._.gantt.stt) {
                GridConfig.push({
                    field: "STT", width: 50, title: " ", locked: lockSTT, attributes: { class: "k-command-cell align-right" }, filterable: false, editable: () => false, exportable: { excel: false },
                    template: function (item) { return _this.TemplateDisplay(item, "STT", Arecord[item.uid]); }
                });
            }
            if (this._.grid.checkbox || this._.gantt.checkbox || this._.treelist.checkbox) {
                if (this._.SyncUI.PageUI.isCheckboxAllApprove) {
                    colSelect = {
                        selectable: true, includeChildren: this._.includeChildren, width: 45, locked: lockSTT,
                        attributes: { "class": "select-only checkbox-align align-center " },
                        headerAttributes: { "class": "select-all checkbox-align k-header k-table-th k-title align-center" },
                        headerTemplate: `<input class="k-select-checkbox k-checkbox k-checkbox-sm k-rounded-md" aria-label="Deselect all rows" aria-checked="true" type="checkbox">`,
                        exportable: { excel: false }
                    };
                    GridConfig.push(colSelect);
                }
                else {
                    colSelect = {
                        selectable: true, includeChildren: this._.includeChildren, width: 45, locked: lockSTT,
                        attributes: { "class": "select-only checkbox-align align-center " },
                        headerAttributes: { "class": "select-all checkbox-align k-header k-table-th k-title align-center" },
                        exportable: { excel: false }
                    };
                    GridConfig.push(colSelect);
                }
            }
            const index_expandable = GridConfig.length;
            for (let i = 0; i < dataSource.length; i++) {
                const field = dataSource[i]["COLUMN_NAME"];
                const title = dataSource[i]["TITLE"];
                let DataType = dataSource[i]["DATA_TYPE"];
                const width = dataSource[i]["WIDTH"];
                const visible = dataSource[i]["VISIBLE"];
                const aggregate = dataSource[i]["AGGREGATE"];
                const sort = dataSource[i]["SORT"];
                const format = dataSource[i]["FORMAT"];
                const fixcol = dataSource[i]["FIXCOLUMN"];
                const IsGroup = dataSource[i]["IS_GROUP"];
                const type = dataSource[i]["EDITOR_TYPE"];
                const minl = (dataSource[i]["MIN_L"] !== null && dataSource[i]["MIN_L"] !== "") ? dataSource[i]["MIN_L"] : undefined;
                const maxl = (dataSource[i]["MAX_L"] !== null && dataSource[i]["MAX_L"] !== "") ? dataSource[i]["MAX_L"] : undefined;
                let defaultvalue = dataSource[i]["DEFAULT_VALUE"] === undefined ? "" : dataSource[i]["DEFAULT_VALUE"];
                const isrequire = dataSource[i]["REQUIRE"];
                if (isrequire) {
                    this._.grid.fieldRequire[field] = 1;
                    const idrequire = "lbl_" + field.toUpperCase() + "_EMPTY" + this._.index;
                    if ($("#" + idrequire).length === 0)
                        $("#" + this._.pageid).append(`<label id='${idrequire}' tkey='${idrequire}' style="display:none;">${idrequire}</label>`);
                }
                let gridCol = {};
                if (this._.type === "gantt" && this._.gantt.editable && this._.gantt.editable.update) {
                    gridCol.editable = true;
                }

                /*------- set IdField --------*/
                if (dataSource[i]["IS_PRIMARY_KEY"] === 1 || dataSource[i]["IS_PRIMARY_KEY"] === true) {
                    if (this._.IdField === "")
                        this._.IdField === field;
                }
                /*----------Sửa Schema-------*/
                if (DataType === "date") {
                    let def = null;
                    if (defaultvalue === null) { def = null }
                    else if (defaultvalue === "") { def = new Date(); }
                    else { def = new Date(defaultvalue) }
                    fieldsModel[field] = {
                        type: DataType,
                        defaultValue: def,
                        DataType: DataType,
                        format: (format !== "") ? format.replace("{0:", "").replace("}", "") : this._.sysdefault.date,
                    };
                    if (defaultvalue != "") this._.sysdefault.row[field] = new Date(defaultvalue);
                }
                else if (DataType === "guid") {
                    fieldsModel[field] = { type: "string", defaultValue: null, DataType: DataType };
                }
                else if (DataType === "number") {
                    fieldsModel[field] = {
                        type: DataType,
                        defaultValue: (defaultvalue != "") ? Number(defaultvalue) : 0,
                        DataType: DataType,
                        minl: minl,
                        maxl: maxl,
                        validation: {
                            min: minl,
                            max: maxl,
                        },
                        format: (format !== "") ? format.replace("{0:", "").replace("}", "") : this._.sysdefault.number,
                    };
                    if (defaultvalue != "") this._.sysdefault.row[field] = Number(defaultvalue);
                }
                else if (DataType === "boolean") {
                    fieldsModel[field] = {
                        type: DataType,
                        DataType: DataType,
                        minl: 0,
                        maxl: 1,
                    }
                    if (defaultvalue != "") {
                        if (defaultvalue != null) {
                            if (defaultvalue == 1 || defaultvalue.toLowerCase() == "true") {
                                this._.sysdefault.row[field] = true;
                                fieldsModel[field].defaultvalue = true;
                            }
                            else if (defaultvalue == 0 || defaultvalue.toLowerCase() == "false") {
                                this._.sysdefault.row[field] = false;
                                fieldsModel[field].defaultvalue = false;
                            }
                        }
                    }
                }                
                else {
                    fieldsModel[field] = {
                        type: DataType,
                        DataType: DataType,
                        minl: minl,
                        maxl: maxl,
                        validation: {
                            maxlength: maxl
                        },
                        defaultValue: defaultvalue || "",
                    }
                    if (defaultvalue != null && defaultvalue != "") this._.sysdefault.row[field] = defaultvalue;
                }
                //Sửa Schema
                if (Schema[field] != undefined) {
                    let subkey = Object.keys(Schema[field]);
                    for (var j = 0; j < subkey.length; j++) {
                        const key = subkey[j];
                        const value = Schema[field][key];
                        fieldsModel[field][key] = value;
                    }
                    DataType = fieldsModel[field].type;
                }
                // sum, count
                if (aggregate.length > 0) { aggregates.push({ field: field, aggregate: aggregate }); }
                // sắp xếp
                if (sort.length > 0) { sorts.push({ field: field, dir: sort }); }
                /*------- grid group --------*/
                if (IsGroup === 1 || IsGroup === true) {
                    if (this._.grid.source.group === undefined)
                        this._.grid.source.group = [];
                    if (sort.length > 0) {
                        this._.grid.source.group.push({ field: field, dir: sort, aggregates: aggregates });
                    }
                    else {
                        this._.grid.source.group.push({ field: field, aggregates: aggregates });
                    }
                }
                if (visible != 0 || IsGroup != 0) {
                    if (((this._.type === "treelist" && this._.treelist.stt) || (this._.type === "gantt" && this._.gantt.stt)) &&
                        (visible === 1 || visible === true) &&
                        GridConfig.length == index_expandable)
                        gridCol.expandable = true;

                    if (visible === 0 || visible === false)
                        gridCol.hidden = true;
                    gridCol.field = field;
                    gridCol.title = title;
                    let tkey = (!this._.langheader) ? ("" + field + "") : ("lbl_grid_" + field + this._.index);
                    let titlelang = TextKey(tkey);
                    if (titlelang !== undefined && titlelang !== null && titlelang !== "") {
                        gridCol.title = TextKey(tkey);
                    }
                    gridCol.headerAttributes = { class: "k-title", tkey: tkey };
                    gridCol.width = width;
                    if (fixcol == 1) { gridCol.locked = true; }
                    if (DataType == "boolean") { gridCol.attributes = { class: "k-table-td align-center" }; gridCol.template = '<input type="checkbox" #=' + field + ' ? "checked=checked" : "" # disabled="disabled" ></input>'; }
                    if (DataType === "number") {
                        gridCol.format = (format !== "") ? format : "{0:" + this._.sysdefault.number + "}";
                        gridCol.attributes = { class: "align-right" };
                        if (aggregate.length > 0) {
                            const templateformat = (format) ? format.replaceAll('{0:','').replaceAll('}','').replaceAll("#", '\\#') : '\\#,\\#.\\#\\#\\#\\#\\#\\#';
                            gridCol.groupHeaderColumnTemplate = `<div style='float: right'>#= kendo.toString(${aggregate}, '${templateformat}') # `;
                            gridCol.footerTemplate = `<div style='float: right'>#= kendo.toString(${aggregate}, '${templateformat}') # `;
                        };
                        gridCol.filterable = { multi: true, search: true };
                    }
                    if (DataType == "date") {
                        gridCol.format = (format != "") ? format : "{0:" + this._.sysdefault.date + "}";
                        gridCol.attributes = { class: "align-center" };
                        gridCol.filterable = { multi: true, search: true };
                    }
                    if (DataType == "string" || DataType == "guid") {
                        if (type === "password") {
                            gridCol.template = '********************';
                            gridCol.filterable = false;
                        }
                        else {
                            gridCol.filterable = {
                                multi: true,
                                search: true,
                                cell: { operator: "contains", suggestionOperator: "contains", enabled: true, extra: false }
                            };
                        }
                        if (aggregate.length > 0) { gridCol.footerTemplate = "<div style='float: right'>#= kendo.toString(" + aggregate + ", 'n0') # "; }
                        if (width == 0) { delete gridCol.width; }
                    }
                    if (dataSource[i]["EDITOR_TYPE"] !== undefined && dataSource[i]["EDITOR_TYPE"] !== null && dataSource[i]["EDITOR_TYPE"] !== "") {
                        gridCol.editor = function (container, options) { _this.Editor(container, options, _this._); }
                    }
                    if (dataSource[i]["IS_SHOW_NAME"] === 1 || dataSource[i]["IS_SHOW_NAME"] === 2) {
                        try {
                            let Arr = JSON.parse(dataSource[i]["EDITOR"]);
                            if (Arr != undefined) {
                                let dt = Object.keys(Arr)[0];
                                if (Arr[dt].length > 1) {
                                    let value = Arr[dt][0].from;
                                    let text = Arr[dt][1].from;
                                    let item = { field: gridCol.field, source: function () { return _this._.DataSet[dt] }, id: value, name: text, is_show_name: dataSource[i]["IS_SHOW_NAME"], type: dataSource[i]["EDITOR_TYPE"] };
                                    //let output = this._.DataSet[dt].map(x => ({ value: x[value], text: x[text] }));
                                    //gridCol.values = output;
                                    if (dataSource[i]["IS_SHOW_NAME"] === 2) {
                                        gridCol.filterable.cell.dataSource = new kendo.data.DataSource({
                                            data: function () { return _this._.DataSet[dt].map(x => ({ display: x[value] + " - " + x[text] })); }
                                        });
                                    }
                                    else if (dataSource[i]["IS_SHOW_NAME"] === 1) {
                                        gridCol.filterable.cell.dataSource = new kendo.data.DataSource({
                                            data: function () { return _this._.DataSet[dt].map(x => ({ display: x[text] })); }
                                        });
                                    }
                                    gridCol.filterable.cell.dataTextField = "display";
                                    gridCol.template = function (dataItem) {
                                        return _this.TemplateDisplay(dataItem, field, _this.Template(dataItem, item));
                                    }
                                }
                            }
                        }
                        catch (error) { }
                    }
                    else {
                        if (!gridCol.template) {
                            if (fieldsModel[field] && fieldsModel[field].type == "string") {
                                gridCol.template = (dataItem) => {
                                    return _this.TemplateDisplay(dataItem, field, dataItem[field]);
                                }
                            }
                            else if (fieldsModel[field] && fieldsModel[field].type == "number") {
                                gridCol.template = (dataItem) => {
                                    return _this.TemplateDisplay(dataItem, field, kendo.toString(dataItem[field], fieldsModel[field].format, kendo.culture().name));
                                }
                            }
                            else if (fieldsModel[field] && fieldsModel[field].type == "date") {
                                gridCol.template = (dataItem) => {
                                    return _this.TemplateDisplay(dataItem, field, kendo.toString(dataItem[field], fieldsModel[field].format, kendo.culture().name));
                                }
                            }
                        }
                    }
                    if (IsGroup === 1 || IsGroup === true) {
                        const agg = aggregates.find(x => x.field === field);
                        if (this._.grid.checkbox)
                        {
                            const path = this._.grid.source.group.map(item => item.field);
                            if (agg !== undefined) {
                                gridCol.groupHeaderTemplate = dataItem => {
                                    const value = (fieldsModel[field].type === "date") ? kendo.toString(dataItem.value, fieldsModel[field].format) : dataItem.value;
                                    const groupstring = this._.fn.GroupItemToText(dataItem, fieldsModel, [], path);
                                    return `<input type="checkbox" class="k-group-checkbox k-select-checkbox k-checkbox k-checkbox-sm k-rounded-md" data-group-field="${dataItem.field}" data-group="${groupstring}" data-group-value="${value}" style="margin-right: 5px;" /> ${value}: ${dataItem[dataItem.field][agg.aggregate]}`
                                };
                            } 
                            else
                            {
                                gridCol.groupHeaderTemplate = dataItem => {
                                    const value = (fieldsModel[field].type === "date") ? kendo.toString(dataItem.value, fieldsModel[field].format) : dataItem.value;
                                    const groupstring = this._.fn.GroupItemToText(dataItem, fieldsModel, [], path);
                                    return `<input type="checkbox" class="k-group-checkbox k-select-checkbox k-checkbox k-checkbox-sm k-rounded-md" data-group-field="${dataItem.field}" data-group='${groupstring}' data-group-value="${value}" style="margin-right: 5px;" /> ${value}`;
                                }
                            }
                        }
                        else
                        {
                            if (fieldsModel[field].type === "date") {
                                const valuegroup = (agg !== undefined) ? `#= value #: #=${agg.aggregate}#` : `#= kendo.toString(value, "${fieldsModel[field].format}") #`;
                                gridCol.groupHeaderTemplate = `${valuegroup}`;
                            }
                            else {
                                const valuegroup = (agg !== undefined) ? `#= value #: #=${agg.aggregate}#` : `#= value #`;
                                gridCol.groupHeaderTemplate = `${valuegroup}`;
                            }
                        }
                    }
                    //$.each(_this.Definition, function (idx, item) {
                    //    if (field == item.field) {
                    //        gridCol.template = function (dataItem) {
                    //            return _this.Template(dataItem, item);
                    //        }
                    //    }
                    //});
                    GridConfig.push(gridCol);
                }
                this.Expresstion(field, dataSource[i]["EXPRESSION"]);
            }
            if (!fieldsModel.hasOwnProperty('STATUS_ROWS')) {
                fieldsModel["STATUS_ROWS"] = { type: "boolean", defaultValue: false };
            };

            //Thêm cột trạng thái
            GridConfig.push({ field: "STATUS_ROWS", width: 120, hidden: true, attributes: { class: "align-center" }, exportable: { excel: false } });
            if (this._.grid.source.group.length > 0 && colSelect != null) {
                const path = this._.grid.source.group.map(item => item.field);
                colSelect.attributes = dataItem => {
                    const groupArr = [];
                    if (dataItem !== undefined && dataItem !== null) {
                        for (let f of path) {
                            const value = (fieldsModel[f].type === "date") ? kendo.toString(dataItem[f], fieldsModel[f].format) : dataItem[f];
                            groupArr.push(value);
                        }
                        const AttGroup = "[" + groupArr.join("][") + "]";
                        return {
                            "class": "select-only checkbox-align align-center",
                            "data-group": AttGroup,
                        }
                    }
                };
            }
            this.Group();
            //GridConfig bằng tay
            this.Columns(GridConfig);
            this.Sorts(sorts);
            this.Aggregate(aggregates);
            this.Schema(fieldsModel);
            /*this._.grid.source.schema = fieldsModel;*/
        },
        Data: function () {
            if (this._.sys.MODEL_SOURCE === undefined) {
                return [];
            }
            return (this._.sys.MODEL_SOURCE.filter(x => x.GRID_NAME === this._.TableName));
        },
        Grid: function () {
            let _this = this;
            //this.GridRowTemplate(this);
            //**************************************************************//
            window.record = 0;
            if (this._.ui.grid) {
                this._.ui.grid.setDataSource(this._.grid.dataSource);
            }
            else {
                //$("#" + this.grid.id).kendoGrid({});
                //$("#" + this.grid.id).kendoGrid('destroy').empty();
                this._.ui.grid =
                    $("#" + this._.grid.id).kendoGrid({
                        refresh: true,
                        size: "small",
                        navigatable: true,
                        sort: this._.grid.sort,
                        width: this._.grid.width,
                        height: this._.grid.height,
                        filter: this._.grid.filter,
                        contextMenu: this._.grid.contextMenu,
                        columnMenu: this._.grid.columnMenu,
                        persistSelection: this._.grid.persistSelection,
                        scrollable: this._.grid.scrollable,
                        change: function (e) {
                            _this._.grid.change(e, _this._);
                        },
                        excel: { allPages: true },
                        columns: this._.grid.columns,
                        dataSource: this._.grid.dataSource,
                        selectable: this._.grid.selectable,
                        editable: this._.grid.editable,
                        sortable: this._.grid.sortable,
                        pageable: this._.grid.pageable,
                        page: this._.grid.page,
                        groupable: this._.grid.groupable,
                        dataBound: this._.grid.dataBound,
                        resizable: this._.grid.resizable,
                        filterable: this._.grid.filterable,
                        reorderable: this._.grid.reorderable,
                        detailInit: this._.grid.detailInit,
                        detailTemplate: this._.grid.detailTemplate,
                        dataBinding: function (e) {
                            let pagesize = (this.dataSource.pageSize() === undefined || this.dataSource.pageSize() === null) ? 0 : this.dataSource.pageSize();
                            window.record = (this.dataSource.page() - 1) * pagesize;
                            if (e.sender && e.sender.base) {
                                let that = e.sender.base;
                                if (that.SyncUI.PageUI.isCheckboxAllApprove) {
                                    if (that.grid.checkbox) {
                                        let $allcheck = $(`#${that.grid.id} .select-all > input.k-select-checkbox`);
                                        let isCheck = $allcheck.is(":checked");
                                        if (isCheck) {
                                            $allcheck.prop("checked", false);
                                        }
                                    }
                                }
                            }
                        },
                        edit: function (e) {
                            if (e.model.isNew() && !e.model.dirty) {
                                e.model.set("STATUS_ROWS", true);
                                _this.Default(e);
                            }
                            let field = e.container.find("input").attr("name");
                            if (e.container.find("input").length > 1) {
                                for (var i = 0; i < e.container.find("input").length; i++) {
                                    field = $(e.container.find("input")[i]).attr("name");
                                    if (field != undefined && field != "" && field != null) {
                                        break;
                                    }
                                }
                            }
                            e.field = field;
                            _this.EditInline(e, _this._);
                        },
                        save: function (e) {
                            var key = Object.keys(e.values)[0];
                            e.field = key;
                            if (e.values[key] !== undefined) {
                                if (e.values[key] === null)
                                    e.values[key] = "";

                                e.model[key] = e.values[key];
                                _this.Calc(e, _this._)
                                    .done(function (dt) {
                                        if (!e.model.isNew() && _this.IsOnline) {
                                            _this.SetModel(e, key, _this._);
                                        }
                                    })
                                    .fail(function (rs) {
                                        kendo.alert(xhr);
                                    });

                                _this.Calculate(e, key);
                                setTimeout(function () {
                                    if (e.sender.dataSource._aggregateResult[key] != undefined) {
                                        let aggkey = Object.keys(e.sender.dataSource._aggregateResult[key]);
                                        let Result = e.sender.dataSource._aggregateResult[key][aggkey];
                                        let footer = $(`#${_this._.grid.id} tr.k-footer-template`);
                                        let columns = $(`#${_this._.grid.id}.k-grid thead tr th`);
                                        columns.map(function (a) {
                                            if ($(columns[a]).data("field") == key) {
                                                var idx = $(columns[a]).data("index");
                                                var aggregate = $($(footer).children('td')[idx]).find("div");
                                                $(aggregate).text(Result);
                                                return
                                            }
                                        });
                                    }
                                }, 200);
                            }
                        },
                        columnResize: function (e) {
                            let column = (e.column.length > 0) ? e.column[0] : e.column;
                            let item = _this.Data().find(x => x.GRID_NAME === _this._.TableName && x.COLUMN_NAME === column.field);
                            if (item !== undefined) {
                                item.WIDTH = e.newWidth;
                            }
                        },
                        columnReorder: function (e) {
                            let u = e;
                            let field_a = e.column.field;
                            let field_b = e.sender.columns[e.newIndex].field;
                            if (field_a === undefined || field_b === undefined || e.oldIndex === 0 || e.newIndex === 0) {
                                setTimeout(function (e) {
                                    u.sender.reorderColumn(u.oldIndex, u.column);
                                }, 1);
                                return;
                            }
                            setTimeout(function (e) {
                                let sr = _this.Data().filter(x => (x.VISIBLE === 1 || x.VISIBLE === true));
                                sr.map(function (x) {
                                    let i = u.sender.columns.findIndex(a => a.field === x.COLUMN_NAME);
                                    if (i !== -1)
                                        x.VISIBLEINDEX = i
                                });
                            }, 500);
                        },
                        rowTemplate: this._.grid.rowTemplate,
                        filterMenuInit: function (e) {
                            _this._.grid.filterMenuInit(e, _this._);
                        }
                    }).data("kendoGrid");
                this._.ui.grid.base = this._;
                this._.ui.grid.base.grid.previousPage = (this._.ui.grid.dataSource) ? this._.ui.grid.dataSource.page() : this._.grid.dataSource.page();
                this._.ui.grid.base.grid.previousPageSize = (this._.ui.grid.dataSource) ? this._.ui.grid.dataSource.pageSize() : this._.grid.dataSource.pageSize();
                
                if (!this._.ui.grid.acceptChanges) {
                    this._.ui.grid.acceptChanges = async function () {
                        var SAVECHANGES = (SAVECHANGES) || 'saveChanges';
                        var that = this;
                        var valid = that.editable && that.editable.end();

                        if ((valid || !that.editable) && !that.trigger(SAVECHANGES)) {
                            await that.dataSource.sync();
                        } else if (!valid) {
                            that._scrollVirtualWrapper();
                        }
                    }
                }
                this.Tooltip();
                if (this._.grid.contextMenu) {
                    this._.grid.contextCommand();
                }
                if (this._.type === "popup") {
                    if (kendo.version == "2021.3.914") {
                        $("#" + this._.grid.id)
                            .off("dblclick", "tr.k-state-selected")
                            .on("dblclick", "tr.k-state-selected", function () {
                                if (!_this._.SyncUI.PageUI.isCheckboxAllApprove) {
                                    _this._.Edit.Execute();
                                }
                            });
                    }
                    $("#" + this._.grid.id)
                        .off("dblclick", "tr.k-selected")
                        .on("dblclick", "tr.k-selected", function () {
                            if (!_this._.SyncUI.PageUI.isCheckboxAllApprove) {
                                _this._.Edit.Execute();
                            }
                        });
                }
                $("#" + this._.grid.id)
                    .off("click", '.k-grid-content-locked [aria-label="Collapse"]')
                    .on("click", '.k-grid-content-locked [aria-label="Collapse"]', function (e) {
                        e.preventDefault();
                        _this._.ui.grid.collapseGroup($(this).closest(".k-grouping-row"));
                    });
                $("#" + this._.grid.id)
                    .off("click", '.k-grid-content-locked [aria-label="Expand"]')
                    .on("click", '.k-grid-content-locked [aria-label="Expand"]', function (e) {
                        e.preventDefault();
                        _this._.ui.grid.expandGroup($(this).closest(".k-grouping-row"));
                    });
                $("#" + this._.grid.id)
                    .off("dblclick", '.k-grid-header table thead th.k-header')
                    .on("dblclick", '.k-grid-header table thead th.k-header', function (e) {
                        let that = _this._;
                        if (that.SyncUI.PageUI.isCheckboxAllApprove) {
                            let $allcheck = $(`#${that.grid.id} .select-all > input.k-select-checkbox`);
                            let isCheck = $allcheck.is(":checked");
                            if (isCheck) {
                                e.preventDefault();
                                return;
                            }
                            let $groupcheck = $(`#${that.grid.id} .k-group-checkbox`);
                            if ($groupcheck.length > 0) {
                                let hasGroupChecked = $groupcheck.is(":checked");
                                if (hasGroupChecked) {
                                    e.preventDefault();
                                    return;
                                }
                            }
                        }
                        const whitespace = $(this).css("white-space");
                        if (whitespace === "nowrap") {
                            $("#" + _this._.grid.id + " .k-grid-header table thead th.k-header").css("white-space", "normal");
                        }
                        else {
                            $("#" + _this._.grid.id + " .k-grid-header table thead th.k-header").css("white-space", "nowrap");
                        }
                        if (_this._.ui.grid.lockedHeader) {
                            setTimeout(function () {
                                const list_header = $(_this._.ui.grid.thead).find("th.k-header:not([style*='display:'])");
                                if (list_header.length > 0) {
                                    const height = $(list_header[0]).innerHeight() - $(list_header[0]).css('padding-top').replace("px", "") - $(list_header[0]).css('padding-bottom').replace("px", "");
                                    _this._.ui.grid.lockedHeader.find("table thead th.k-header").css({ "height": height + "px" });
                                }
                                _this._.ui.grid.refresh();
                            }, 100);
                        }
                        else {
                            setTimeout(function () {
                                _this._.ui.grid.refresh();
                            }, 100);
                        }
                    });
                
                $("#" + this._.grid.id).off("click", '.k-grid-stt').on("click", '.k-grid-stt', (e) => {
                    e.preventDefault();
                    const uid = $(e.target).data("trid");
                    this._.ui.grid.clearSelection();
                    this._.ui.grid.select(`tr[data-uid=${uid}]`);
                    let item = this._.ui.grid.dataItem(this._.ui.grid.select());
                    window[this._.model].set(this._.row, item);
                    this._.Edit.Click();

                    if (this._.SyncUI.PageUI.isCheckboxAllApprove) {
                        /* bỏ check header */
                        if (this._.grid.checkbox) {
                            let $allcheck = $(`#${this._.grid.id} .select-all > input.k-select-checkbox`);
                            let isCheck = $allcheck.is(":checked");
                            if (isCheck) {
                                $allcheck.prop("checked", false);
                            }
                        }
                    }
                    if (this._.grid.checkbox) {
                        this._.grid.groupSelect(false);
                        this._.grid.groupSelected(true);
                    }
                });

                $("#" + this._.grid.id).off("change", ".select-all > .k-select-checkbox").on("change", ".select-all > .k-select-checkbox", (e) => {
                    setTimeout(() => {
                        if (this._.SyncUI.PageUI.isCheckboxAllApprove) {
                            if (e.target.checked) {
                                let elements = $(`#${this._.grid.id} .stt-approved, #${this._.grid.id} .stt-checked`);
                                if (elements.length > 0) {
                                    let uids = [];
                                    for (let i = 0; i < elements.length; i++) {
                                        let element = elements[i];
                                        let tr = $(element).closest("tr");
                                        uids[i] = $(tr).data("uid");
                                    }
                                    this._.grid.clearSelect();
                                    this._.grid.addSelect(uids);
                                }
                                else {
                                    this._.grid.clearSelect();
                                }
                            }
                            else {
                                this._.grid.clearSelect();
                            }
                            this._.grid.groupSelected(e.target.checked);
                        }
                        else {
                            this._.grid.groupSelect(e.target.checked);
                        }
                    }, 150);
                });
                $("#" + this._.grid.id).off("change", ".k-group-checkbox.k-select-checkbox").on("change", ".k-group-checkbox.k-select-checkbox", (e) => {
                    setTimeout(() => {
                        let uids = [];
                        const field = $(e.target).data("group-field");
                        const value = $(e.target).data("group-value");
                        const group = $(e.target).data("group");
                        let tdGroup = $(`#${this._.grid.id} td[data-group^="${group}"]`);
                        if (tdGroup.length > 0) {
                            for (let i = 0; i < tdGroup.length; i++) {
                                let element = tdGroup[i];
                                let tr = $(element).closest("tr");
                                if (this._.SyncUI.PageUI.isCheckboxAllApprove) {
                                    const hasApprovedOrChecked = tr.find('.stt-approved, .stt-checked');
                                    if (hasApprovedOrChecked.length > 0) {
                                        uids[i] = $(tr).data("uid");
                                    }
                                }
                                else {
                                    uids[i] = $(tr).data("uid");
                                }
                            }
                        }
                        let subGroup = $(`#${this._.grid.id} input.k-group-checkbox[data-group^="${group}"]`);
                        if (subGroup.length > 0) {
                            subGroup.prop("checked", e.target.checked);
                        }
                        if (uids.length > 0) {
                            if (e.target.checked) {
                                this._.grid.addSelect(uids);
                            }
                            else {
                                this._.grid.clearSelect(uids);
                            }
                        }

                        /* Tách chuỗi thành mảng các phần tử. Loại bỏ dấu [ và ] */
                        let parts = group.split('][').map(part => part.replace(/^\[|\]$/g, ''));
                        /* Tạo mảng giảm dần */
                        let result = [];
                        for (let i = parts.length; i >= 1; i--) {
                            result.push('[' + parts.slice(0, i).join('][') + ']');
                        }
                        /* Tích và bỏ tích các group */
                        for (let g of result) {
                            let parentGroup = $(`#${this._.grid.id} input.k-group-checkbox[data-group="${g}"]`);
                            if (parentGroup.length > 0) {
                                let allcheck = $(`#${this._.grid.id} td.select-only[data-group^="${g}"] > input.k-select-checkbox`);
                                let selectcheck = $();
                                if (this._.SyncUI.PageUI.isCheckboxAllApprove) {
                                    for (let i = 0; i < allcheck.length; i++) {
                                        let ctr = $(allcheck[i]).closest("tr");
                                        const hasApprovedOrChecked = ctr.find('.stt-approved, .stt-checked');
                                        if (hasApprovedOrChecked.length > 0) {
                                            let selectonly = ctr.find(`td.select-only[data-group^="${g}"] > input.k-select-checkbox`);
                                            if (selectonly.length > 0) {
                                                selectcheck.push(selectonly[0]);
                                            }
                                        }
                                    }
                                }
                                else {
                                    selectcheck = allcheck;
                                }
                                let hasUnchecked = selectcheck.filter(':not(:checked)').first();
                                if (hasUnchecked.length == 0 && selectcheck.length > 0) {
                                    parentGroup.prop("checked", true);
                                }
                                else {
                                    parentGroup.prop("checked", false);
                                }
                            }
                        }

                    }, 150);

                });
                $("#" + this._.grid.id).off("change", ".select-only > .k-select-checkbox").on("change", ".select-only > .k-select-checkbox", (e) => {
                    setTimeout(() => {
                        let uids = [];
                        let tdSelect = $(e.target).closest("td.select-only");
                        const field = tdSelect.data("group-field");
                        const value = tdSelect.data("group-value");
                        const group = tdSelect.data("group");
                        if (group) {
                            /* Tách chuỗi thành mảng các phần tử. Loại bỏ dấu [ và ] */
                            let parts = group.split('][').map(part => part.replace(/^\[|\]$/g, ''));
                            /* Tạo mảng giảm dần */
                            let result = [];
                            for (let i = parts.length; i >= 1; i--) {
                                result.push('[' + parts.slice(0, i).join('][') + ']');
                            }
                            let allinput = $(`#${this._.grid.id} td.select-only[data-group="${group}"] > input.k-select-checkbox`);
                            let subGroup = $(`#${this._.grid.id} input.k-group-checkbox[data-group="${group}"]`);
                            if (subGroup.length > 0) {
                                // Kiểm tra xem có input chưa được tích hay không
                                let firstUnchecked = allinput.filter(':not(:checked)').first();
                                if (firstUnchecked.length == 0) {
                                    /* Tích vào group */
                                    subGroup.prop("checked", true);
                                }
                                else {
                                    /* Bỏ tích group */
                                    subGroup.prop("checked", false);
                                }
                                /* Tích và bỏ tích các group */
                                for (let g of result) {
                                    let parentGroup = $(`#${this._.grid.id} input.k-group-checkbox[data-group="${g}"]`);
                                    if (parentGroup.length > 0) {
                                        let allcheck = $(`#${this._.grid.id} td.select-only[data-group^="${g}"] > input.k-select-checkbox`);
                                        let hasUnchecked = allcheck.filter(':not(:checked)').first();
                                        if (hasUnchecked.length == 0) {
                                            parentGroup.prop("checked", true);
                                        }
                                        else {
                                            parentGroup.prop("checked", false);
                                        }
                                    }
                                }
                            }
                        }
                    }, 150);

                });
                
            }
            this.After();
        },
        Calc: function (e, o) {
            let d = $.Deferred();
            let row = e.container;
            let item = o.Source.Data()
                .find(
                    x => x.EXPRESSION.trim() !== "" && x.EXPRESSION !== null && x.EXPRESSION !== undefined &&
                        JSON.parse(x.EXPRESSION) !== undefined &&
                        ("," + JSON.parse(x.EXPRESSION).INPUT + ",").indexOf("," + e.field + ",") !== -1
                );
            if (item !== undefined) {
                o.Calcular.SetExpression(e, item, o)
                    .done(function (dt) {
                        if (dt.length > 0)
                            e.model.set(item.COLUMN_NAME, dt[0][item.COLUMN_NAME]);
                        d.resolve(dt);
                    })
                    .fail(function (xhr) {
                        d.reject(xhr);
                    });
            }
            else {
                d.resolve([]);
            }
            //e.model.UnitsInStock = e.model.ProductID * e.model.UnitPrice;
            //e.model.bind("change", function (j) {
            //    row.find("td.result").html("Tính toán");
            //    //e.model.set("UnitsInStock", e.model.ProductID * e.model.UnitPrice);
            //});
            return d.promise();
        },
        Sorts: function (sorts) {
            this._.grid.source.sorts = sorts;
            if (this._.type == "treelist") {
                this._.treelist.source.sorts = sorts;
            }
        },
        Tooltip: function () {
            /* tooltip cho grid */
        },
        Default: function (e) {
            if (e.model && e.model.ACTIVE !== undefined)
                e.model.set("ACTIVE", 1);
            if (e.model && e.model.USER_ID !== undefined)
                e.model.set("USER_ID", sessionStorage.USER_ID);
        },
        Columns: function (GridConfig) {
            this._.grid.columns = GridConfig;
            this._.gantt.columns = GridConfig;
            this._.treelist.columns = GridConfig;
        },
        isNowStepCheck: function (stepnow, item) {
            if (item.JOB_TRAN_STATUS_ID !== "APPROVED" &&
                (
                    stepnow.indexOf('STEP_ID:' + (item.STEP_ID + 1) + ',STEP_EMPLOYEE_ID:"' + sessionStorage.EMPLOYEE_ID + '",JOB_TRAN_STATUS_ID:"CHECKED"') != -1 ||
                    stepnow.indexOf('"STEP_ID":' + (item.STEP_ID + 1) + ',"STEP_EMPLOYEE_ID":"' + sessionStorage.EMPLOYEE_ID + '","JOB_TRAN_STATUS_ID":"CHECKED"') != -1
                )
            )
                return true;
            else
                return false;
        },
        isOverStepCheck: function (stepnow, item) {
            if (this._.SyncUI.PageUI.isIgnoreOverStep) {
                return false;
            }
            if (item.JOB_TRAN_STATUS_ID !== "APPROVED" &&
                (
                    stepnow.indexOf('STEP_ID:' + (item.STEP_ID + 1) + ',STEP_EMPLOYEE_ID:"' + sessionStorage.EMPLOYEE_ID + '",JOB_TRAN_STATUS_ID:"CHECKED"') == -1 &&
                    stepnow.indexOf('STEP_EMPLOYEE_ID:"' + sessionStorage.EMPLOYEE_ID + '",JOB_TRAN_STATUS_ID:"CHECKED"') != -1
                ) ||
                (
                    stepnow.indexOf('"STEP_ID":' + (item.STEP_ID + 1) + ',"STEP_EMPLOYEE_ID":"' + sessionStorage.EMPLOYEE_ID + '","JOB_TRAN_STATUS_ID":"CHECKED"') == -1 &&
                    stepnow.indexOf('"STEP_EMPLOYEE_ID":"' + sessionStorage.EMPLOYEE_ID + '","JOB_TRAN_STATUS_ID":"CHECKED"') != -1
                )
            )
                return true;
            else
                return false;
        },
        isNowStepApp: function (stepnow, item) {
            if (item.JOB_TRAN_STATUS_ID !== "APPROVED" &&
                (
                    stepnow.indexOf('STEP_ID:' + (item.STEP_ID + 1) + ',STEP_EMPLOYEE_ID:"' + sessionStorage.EMPLOYEE_ID + '",JOB_TRAN_STATUS_ID:"APPROVED"') != -1 ||
                    stepnow.indexOf('"STEP_ID":' + (item.STEP_ID + 1) + ',"STEP_EMPLOYEE_ID":"' + sessionStorage.EMPLOYEE_ID + '","JOB_TRAN_STATUS_ID":"APPROVED"') != -1
                )
            )
                return true;
            else
                return false;
        },
        isOverStepApp: function (stepnow, item) {
            if (this._.SyncUI.PageUI.isIgnoreOverStep) {
                return false;
            }
            if (item.JOB_TRAN_STATUS_ID !== "APPROVED" &&
                (
                    stepnow.indexOf('STEP_ID:' + (item.STEP_ID + 1) + ',STEP_EMPLOYEE_ID:"' + sessionStorage.EMPLOYEE_ID + '",JOB_TRAN_STATUS_ID:"APPROVED"') == -1 &&
                    stepnow.indexOf('STEP_EMPLOYEE_ID:"' + sessionStorage.EMPLOYEE_ID + '",JOB_TRAN_STATUS_ID:"APPROVED"') != -1
                ) ||
                (
                    stepnow.indexOf('"STEP_ID":' + (item.STEP_ID + 1) + ',"STEP_EMPLOYEE_ID":"' + sessionStorage.EMPLOYEE_ID + '","JOB_TRAN_STATUS_ID":"APPROVED"') == -1 &&
                    stepnow.indexOf('"STEP_EMPLOYEE_ID":"' + sessionStorage.EMPLOYEE_ID + '","JOB_TRAN_STATUS_ID":"APPROVED"') != -1
                )
            )
                return true;
            else
                return false;
        },
        TemplateDisplay: function (item, field, value) {
            if (field == "STT" && item && item.JOB_TRAN_STATUS_ID) {
                if (item.JOB_TRAN_STATUS_ID === "CANCEL")
                    return `<span class="k-grid-stt cls-template k-badge k-badge-solid k-badge-outline k-badge-md k-rounded-md" data-trid='${item.uid}'>${value}</span>`;
                let stepnow = item.STEP_NOW || "";
                stepnow = stepnow.replaceAll(" ", "");
                if (stepnow && (this.isNowStepApp(stepnow, item) || this.isOverStepApp(stepnow, item)))
                    return `<span class="k-grid-stt cls-template k-badge k-badge-solid k-badge-solid-error k-badge-md k-rounded-md stt-approved" data-trid='${item.uid}'>${value}</span>`;
                else if (stepnow && (this.isNowStepCheck(stepnow, item) || this.isOverStepCheck(stepnow, item)))
                    return `<span class="k-grid-stt cls-template k-badge k-badge-solid k-badge-solid-error k-badge-md k-rounded-md stt-checked" data-trid='${item.uid}'>${value}</span>`;
                else
                    return `<span class="k-grid-stt cls-template k-badge k-badge-solid k-badge-outline k-badge-md k-rounded-md" data-trid='${item.uid}'>${value}</span>`;
            }
            return value;
        },
        Template: function (dataItem, item) {
            if (dataItem[item.field] === "" || dataItem[item.field] === null) {
                return "";
            }
            const SourceArr = (typeof item.source === "function") ? item.source() : item.source;
            if (item.type === "kendoMultiSelect") {
                let arr = null;
                if (Array.isArray(dataItem[item.field])) {
                    arr = dataItem[item.field];
                }
                else {
                    arr = dataItem[item.field].split(',');
                }
                let its = SourceArr.filter(function (p) { return arr.indexOf(p[item.id]) !== -1 });
                if (its.length > 0) {
                    if (item.is_show_name !== undefined && item.is_show_name !== null && item.is_show_name !== "") {
                        if (item.is_show_name === 0) {
                            its = its.map(x => x[item.id]);
                            return its.join(",");
                        }
                        else if (item.is_show_name === 1) {
                            its = its.map(x => x[item.name]);
                            return its.join(",");
                        }
                        else if (item.is_show_name === 2) {
                            its = its.map(x => (x[item.id] + ' - ' + x[item.name]));
                            return its.join(",");
                        }
                    }
                }
                return dataItem[item.field];
            }
            else {
                let findArr = SourceArr.find(function (p) { return dataItem[item.field] === p[item.id]; });
                if (findArr !== undefined) {
                    if (item.is_show_name !== undefined && item.is_show_name !== null && item.is_show_name !== "") {
                        if (item.is_show_name === 0)
                            return findArr[item.id];
                        else if (item.is_show_name === 1)
                            return findArr[item.name];
                        else if (item.is_show_name === 2)
                            return findArr[item.id] + " - " + findArr[item.name];
                        else
                            return findArr[item.id];
                    }
                    return findArr[item.id] + " - " + findArr[item.name];
                }
                else {
                    return dataItem[item.field];
                }
            }
        },
        Aggregate: function (agg) {
            this._.grid.source.aggregate = agg;
        },
        Schema: function (fieldsModel) {
            this._.grid.source.schema = fieldsModel;

            if (this._.type === "scheduler") {
                let pairing = this._.scheduler.source.pairing;
                for (let key in pairing) {
                    if (fieldsModel[key] == undefined || fieldsModel[key] == null) {
                        let fieldname = pairing[key];
                        fieldsModel[key] = fieldsModel[fieldname];
                    }
                }
                this._.scheduler.source.schema = fieldsModel;
            }
            else if (this._.type === "gantt") {
                let pairing = this._.gantt.source.pairing;
                for (let key in pairing) {
                    if (fieldsModel[key] == undefined || fieldsModel[key] == null) {
                        let fieldname = pairing[key];
                        fieldsModel[key] = fieldsModel[fieldname];
                        if (key == "parentId")
                            fieldsModel[key]["defaultValue"] = null;
                    }
                }
                this._.gantt.source.schema = fieldsModel;
            }
            else if (this._.type === "treelist") {
                this._.treelist.source.schema = fieldsModel;
            }
            this._.isReadSchema = true;
        },
        Calculate: function (e, k) {

        },
        EditInline: function (e, o) {
            let field = e.field;
            if (!e.model.isNew()) {
                if (field === o.IdField) { o.ui.grid.closeCell(); }
            }
            let item = o.Source.Data().find(x => x.COLUMN_NAME === field && (x.IS_READONLY === 1 || x.IS_READONLY === true));
            if (item !== undefined) { o.ui.grid.closeCell(); }
        },
        Expresstion: function (field, expression) {
            if (expression !== null && expression.trim() !== "" && expression !== undefined) {
                try {
                    let json = JSON.parse(expression);
                    json.OUTPUT = field;
                    this.grid.expression.push(json);
                    //this.treelist.expression.push(json);
                }
                catch (er) {
                }
            }
        },
        SetModel: function (e, key, _this) {
            let arr = {};
            _this.DataSet.MODEL_SOURCE
                .filter(x => x.GRID_NAME == _this.TableName)
                .map(function (a) {
                    arr[a.COLUMN_NAME] = _this.Format(a.DATA_TYPE, a.FORMAT, e.model[a.COLUMN_NAME]);
                });
            this.SetSession(_this, arr)
                .done(function (dt) {
                    if (dt.Errors) {
                        kendo.alert(dt.Errors.SERVER.errors[0]);
                        return;
                    }
                    //t.Fetch(t, dt);
                    //t.ui.grid.setDataSource(t.DataTable);
                    //t.ui.grid.dataSource.get(e.model.id).set("dirty", true);
                    //dt = JSON.parse(dt);
                    //e.model[key] = dt[key];
                })
                .fail(function (xhr) {
                    kendo.alert(xhr);
                });
        },
        SetSession: function (_this, arr, state) {
            let d = $.Deferred();
            $.post(`/${_this.Controller}/SetSession`,
                {
                    models: JSON.stringify([arr]),
                    state: state
                })
                .done(function (dt) {
                    dt = JSON.parse(dt);
                    d.resolve(dt);
                })
                .fail(function (xhr) {
                    d.reject(xhr);
                });
            return d.promise();
        },
        Editor: function (container, options, _this) {
            if (options.field) {
                let item = this.Data().find(x => x.COLUMN_NAME === options.field);
                if (item !== undefined && item.EDITOR_TYPE !== "") {
                    try {
                        if (item.EDITOR_TYPE === "kendoNumericTextBox") {
                            let max = undefined, min = undefined;
                            if (item.DATA_TYPE === "number") {
                                if (item.MAX_L !== undefined && item.MAX_L !== null && item.MAX_L.trim() !== "") {
                                    max = (Number(item.MAX_L) == "NaN") ? undefined : Number(item.MAX_L);
                                }
                                if (item.MIN_L !== undefined && item.MIN_L !== null && item.MIN_L.trim() !== "") {
                                    min = (Number(item.MIN_L) == "NaN") ? undefined : Number(item.MIN_L);
                                }
                            }
                            _this.ui[options.field] =
                                $('<input name=' + options.field + ' data-bind="value:' + options.field + '" />')
                                    .appendTo(container)
                                    .kendoNumericTextBox({
                                        max: max,
                                        min: min,
                                        format: (item.FORMAT.trim() === "") ? this._.sysdefault.number : item.FORMAT,
                                    })
                                    .data("kendoNumericTextBox");
                            _this.Source.Events(options);
                        }
                        else if (item.EDITOR_TYPE === "kendoDatePicker") {
                            _this.ui[options.field] =
                                $('<input name=' + options.field + ' data-bind="value:' + options.field + '" />').appendTo(container).kendoDatePicker({
                                        format: (item.FORMAT.trim() === "") ? this._.sysdefault.date : item.FORMAT
                                }).data("kendoDatePicker");
                            _this.Source.Events(options);
                        }
                        else if (item.EDITOR_TYPE === "kendoDateTimePicker") {
                            _this.ui[options.field] =
                                $('<input name=' + options.field + ' data-bind="value:' + options.field + '" />')
                                    .appendTo(container)
                                    .kendoDateTimePicker({
                                        format: (item.FORMAT.trim() === "") ? this._.sysdefault.date : item.FORMAT,
                                        timeFormat: this._.sysdefault.time,
                                    })
                                    .data("kendoDateTimePicker");
                            _this.Source.Events(options);
                        }
                        else if (item.EDITOR_TYPE === "kendoTimePicker") {
                            _this.ui[options.field] =
                                $('<input name=' + options.field + ' data-bind="value:' + options.field + '" />')
                                    .appendTo(container)
                                    .kendoTimePicker({
                                        format: (item.FORMAT.trim() === "") ? this._.sysdefault.date : item.FORMAT,
                                        timeFormat: (item.FORMAT.trim() === "") ? this._.sysdefault.date : item.FORMAT
                                    }).data("kendoTimePicker");
                            _this.Source.Events(options);
                        }
                        else if (item.EDITOR_TYPE === "kendoDropDownList") {
                            let arr = JSON.parse(item.EDITOR);
                            let dt = Object.keys(arr)[0];
                            let Source = (dt === "" || _this.DataSet[dt] === undefined) ? [] : _this.DataSet[dt];
                            let ID = arr[dt][0].from; ID = (ID === undefined || ID === null || ID === "") ? "ID" : ID;
                            let NAME = arr[dt][1].from; NAME = (NAME === undefined || NAME === null || NAME === "") ? "NAME" : NAME;
                            _this.ui[options.field] =
                                $('<input name=' + options.field + ' data-bind="value:' + options.field + '" />')
                                    .appendTo(container)
                                    .kendoDropDownList({
                                        value: "",
                                        valuePrimitive: true,
                                        dataSource: Source,
                                        dataValueField: ID,
                                        dataTextField: NAME,
                                        optionLabel: "...",
                                        filter: "contains",
                                        template: `#:${ID}# - #:${NAME}#`,
                                        valueTemplate: `#:${ID}# - #:${NAME}#`,
                                        change: function (e) {
                                            let item = e.sender.dataItem(e.sender.select());
                                            if (item !== undefined) {
                                                if (arr[dt].length > 0) {
                                                    arr[dt].map(function (x) {
                                                        if (options.model[x.to] !== undefined)
                                                            options.model.set(x.to, item[x.from]);
                                                    });
                                                }
                                            }
                                            else {
                                                if (arr[dt].length > 0) {
                                                    arr[dt].map(function (x) {
                                                        if (options.model[x.to] !== undefined)
                                                            options.model.set(x.to, "");
                                                    });
                                                }
                                            }
                                        },
                                        filtering: function (ev) {
                                            var filterValue = ev.filter !== undefined ? ev.filter.value : "";
                                            ev.preventDefault();

                                            this.dataSource.filter({
                                                logic: "or",
                                                filters: [
                                                    { field: ID, operator: "contains", value: filterValue },
                                                    { field: NAME, operator: "contains", value: filterValue }
                                                ]
                                            });
                                        }
                                    })
                                    .data("kendoDropDownList");
                            _this.Source.Events(options);
                        }
                        else if (item.EDITOR_TYPE === "kendoComboBox") {
                            let arr = JSON.parse(item.EDITOR);
                            let dt = Object.keys(arr)[0];
                            let Source = (dt === "" || _this.DataSet[dt] === undefined) ? [] : _this.DataSet[dt];
                            let ID = arr[dt][0].from; ID = (ID === undefined || ID === null || ID === "") ? "ID" : ID;
                            let NAME = arr[dt][1].from; NAME = (NAME === undefined || NAME === null || NAME === "") ? "NAME" : NAME;
                            _this.ui[options.field] =
                                $('<input name=' + options.field + ' data-bind="value:' + options.field + '" />')
                                    .appendTo(container)
                                    .kendoComboBox({
                                        value: "",
                                        valuePrimitive: true,
                                        dataSource: Source,
                                        dataValueField: ID,
                                        dataTextField: NAME,
                                        optionLabel: "...",
                                        filter: "contains",
                                        template: `#:${ID}# - #:${NAME}#`,
                                        valueTemplate: `#:${ID}# - #:${NAME}#`,
                                        change: function (e) {
                                            let item = e.sender.dataItem(e.sender.select());
                                            if (item !== undefined) {
                                                if (arr[dt].length > 0) {
                                                    arr[dt].map(function (x) {
                                                        if (options.model[x.to] !== undefined)
                                                            options.model.set(x.to, item[x.from]);
                                                    });
                                                }
                                            }
                                            else {
                                                if (arr[dt].length > 0) {
                                                    arr[dt].map(function (x) {
                                                        if (options.model[x.to] !== undefined)
                                                            options.model.set(x.to, "");
                                                    });
                                                }
                                            }
                                        },
                                        filtering: function (ev) {
                                            var filterValue = ev.filter !== undefined ? ev.filter.value : "";
                                            ev.preventDefault();

                                            this.dataSource.filter({
                                                logic: "or",
                                                filters: [
                                                    { field: ID, operator: "contains", value: filterValue },
                                                    { field: NAME, operator: "contains", value: filterValue }
                                                ]
                                            });
                                        }
                                    })
                                    .data("kendoDropDownList");
                            _this.Source.Events(options);
                        }
                        else if (item.EDITOR_TYPE === "kendoMultiSelect") {
                            let arr = JSON.parse(item.EDITOR);
                            let dt = Object.keys(arr)[0];
                            let Source = (dt === "" || _this.DataSet[dt] === undefined) ? [] : _this.DataSet[dt];
                            let ID = arr[dt][0].from; ID = (ID === undefined || ID === null || ID === "") ? "ID" : ID;
                            let NAME = arr[dt][1].from; NAME = (NAME === undefined || NAME === null || NAME === "") ? "NAME" : NAME;
                            _this.ui[options.field] =
                                $('<input name=' + options.field + ' data-bind="value:' + options.field + '" />')
                                    .appendTo(container)
                                    .kendoMultiSelect({
                                        autoBind: false,
                                        valuePrimitive: true,
                                        dataSource: Source,
                                        dataValueField: ID,
                                        dataTextField: NAME,
                                        //optionLabel: "...",
                                        filter: "contains",
                                        template: `#:${ID}# - #:${NAME}#`,
                                        valueTemplate: `#:${ID}# - #:${NAME}#`,
                                        filtering: function (ev) {
                                            var filterValue = ev.filter !== undefined ? ev.filter.value : "";
                                            ev.preventDefault();

                                            this.dataSource.filter({
                                                logic: "or",
                                                filters: [
                                                    { field: ID, operator: "contains", value: filterValue },
                                                    { field: NAME, operator: "contains", value: filterValue }
                                                ]
                                            });
                                        }
                                    })
                                    .data("kendoMultiSelect");
                            options.model[options.field] = GetDataMuiti(options.model[options.field]);
                            _this.ui[options.field].value(options.model[options.field]);
                            _this.Source.Events(options);
                        }
                        else if (item.EDITOR_TYPE === "kendoSelect") {
                            let arr = JSON.parse(item.EDITOR);
                            let dt = Object.keys(arr)[0];
                            let Source = (dt === "" || _this.DataSet[dt] === undefined) ? [] : _this.DataSet[dt];
                            let ID = arr[dt][0].from; ID = (ID === undefined || ID === null || ID === "") ? "ID" : ID;
                            let NAME = arr[dt][1].from; NAME = (NAME === undefined || NAME === null || NAME === "") ? "NAME" : NAME;
                            _this.ui[options.field] =
                                $('<input name=' + options.field + ' class="k-selectbox" style="width:100%" data-bind="value:' + options.field + '" />')
                                    .appendTo(container)
                                    .kendoSelect({
                                        id: ID,
                                        //editor: true,
                                        dataSource: Source,
                                        dataValueField: ID,
                                        dataTextField: NAME,
                                        template: `#:${ID}# - #:${NAME}#`,
                                        valueTemplate: `#:${ID}# - #:${NAME}#`,
                                        filterArr: [ID, NAME],
                                        change: function (e) {
                                            let item = e.item;
                                            if (e.item !== undefined) {
                                                if (arr[dt].length > 0) {
                                                    arr[dt].map(function (x) {
                                                        if (options.model[x.to] !== undefined)
                                                            options.model.set(x.to, item[x.from]);
                                                    });
                                                }
                                            }
                                            else {
                                                if (arr[dt].length > 0) {
                                                    arr[dt].map(function (x) {
                                                        if (options.model[x.to] !== undefined)
                                                            options.model.set(x.to, "");
                                                    });
                                                }
                                            }
                                        },
                                    }).data("kendoSelect");
                            //_this.ui[options.field]._text.click();
                            _this.Source.Events(options);
                        }
                        else if (item.EDITOR_TYPE === "password") {
                            _this.ui[options.field] =
                                $('<input type="password" class="k-textbox" name=' + options.field + ' data-bind="value:' + options.field + '" />')
                                    .appendTo(container)
                                    .change(function (e) {
                                        kendo.ui.progress($("#" + _this.pageid), true);
                                        $.post(`/${_this.Controller}/Encrypt`,
                                            { id: encodeURIComponent($(e.target).val()) },
                                            function (res) {
                                                options.model.set(options.field, res)
                                                kendo.ui.progress($("#" + _this.pageid), false);
                                            }
                                        )
                                    });
                            _this.Source.Events(options);
                        }
                    }
                    catch (error) { }
                }
            }
        },
        GetSelect: function () {
            if (this._.type === "scheduler") {
                if (this._.ui.scheduler != undefined) {
                    return this._.ui.scheduler.select();
                }
            }
            else if (this._.type === "gantt") {
                if (this._.ui.gantt != undefined) {
                    return this._.ui.gantt.select();
                }
            }
            else if (this._.type === "treelist") {
                if (this._.ui.treelist != undefined) {
                    return this._.ui.treelist.select();
                }
            }
            else {
                if (this._.ui.grid != undefined) {
                    return this._.ui.grid.select();
                }
            }
            return [];
        },
        GetDataItem: function (tr) {
            if (this._.type === "scheduler") {
                if (this._.ui.scheduler != undefined) {
                    return this._.ui.scheduler.dataItem(tr);
                }
            }
            else if (this._.type === "gantt") {
                if (this._.ui.gantt != undefined) {
                    return this._.ui.gantt.dataItem(tr);
                }
            }
            else if (this._.type === "treelist") {
                if (this._.ui.treelist != undefined) {
                    return this._.ui.treelist.dataItem(tr);
                }
            }
            else {
                if (this._.ui.grid != undefined) {
                    return this._.ui.grid.dataItem(tr);
                }
            }
            return undefined;
        },
        SelectById: function (id) {
            if (this._.type === "scheduler")
            {
                if (this._.ui.scheduler != undefined) {
                    const item = this._.ui.scheduler.dataSource.get(id);
                    if (item !== undefined) {
                        this._.ui.scheduler.select([item.uid]);
                    }
                }
            }
            else if (this._.type === "gantt") {
                if (this._.ui.gantt != undefined) {
                    const item = this._.ui.gantt.dataSource.get(id);
                    if (item !== undefined) {
                        this._.ui.gantt.select("tr[data-uid='" + item.uid + "']");
                    }
                }
            }
            else if (this._.type === "treelist") {
                if (this._.ui.treelist != undefined) {
                    const item = this._.ui.treelist.dataSource.get(id);
                    if (item !== undefined) {
                        this._.ui.treelist.dataSource.remove(item);
                        let rowinsert = this._.ui.treelist.dataSource.insert(0, item);
                        let uid = item.uid;
                        if (rowinsert) {
                            uid = rowinsert.uid;
                        }
                        if (kendo.version === "2021.3.914")
                            this._.ui.treelist.select("tr[data-uid='" + uid + "']");
                        else
                            this._.ui.treelist.select($("tr[data-uid='" + uid + "']"));
                    }
                }
            }
            else
            {
                if (this._.ui.grid != undefined) {
                    let item = this._.ui.grid.dataSource.get(id);
                    if (item !== undefined) {
                        this._.ui.grid.dataSource.remove(item);
                        this._.ui.grid.dataSource.insert(0, item);
                        this._.ui.grid.select("tr[data-uid='" + item.uid + "']");
                    }
                }
            }
        },
        SelectByUid: function (row) {
            if (this._.type === "scheduler") {
                this._.ui.scheduler.select([row.uid]);
            }
            else if (this._.type === "gantt") {
                this._.ui.gantt.select("tr[data-uid='" + row.uid + "']");
            }
            else if (this._.type === "treelist") {
                if (kendo.version === "2021.3.914")
                    this._.ui.treelist.select("tr[data-uid='" + row.uid + "']");
                else
                    this._.ui.treelist.select($("tr[data-uid='" + row.uid + "']"));
            }
            else {
                this._.ui.grid.select("tr[data-uid='" + row.uid + "']");
            }
        },
        Events: function (op) { },
        After: function () { },
        Group: function () {
            //this._.grid.source.group.push({ field: "PR_ORGANIZATION_NAME" });
        },
        SetScheduler: function (d) {
            let that = this;
            return new Promise((resolve, reject) => {
                this._.scheduler.isReadEnding = undefined;
                let pairing = this._.scheduler.source.pairing;
                d.map(function (x) {
                    x.title = x[pairing.title];
                    x.start = x[pairing.start];
                    x.end = x[pairing.end];
                    x.description = x[pairing.description];
                });
                this._.scheduler.source.define = kendo.data.SchedulerEvent.define({
                    id: this._.IdField,
                    fields: this._.grid.source.schema
                });
                this._.scheduler.dataSource = new kendo.data.SchedulerDataSource({
                    data: d,
                    batch: false,
                    schema: {
                        model: this._.scheduler.source.define
                    },
                });
                this._.scheduler.dataSource.read().then(() => {
                    this.Scheduler();
                    this._.scheduler.isReadEnding = 1;
                    resolve(this._.scheduler.isReadEnding);
                });
            });
            
        },
        Scheduler: function () {
            let _this = this, that = this._;
            window.record = 0;
            if (this._.ui.scheduler) {
                this._.ui.scheduler.setDataSource(this._.scheduler.dataSource);
                let id = $.fn.Request("id");
                if (id !== "" && id !== null && id !== undefined)
                {
                    let dt = this._.scheduler.dataSource.data();
                    if (dt.length > 0) {
                        this._.ui.scheduler.date(dt[0].start);
                    }
                }
            }
            else {
                this._.ui.scheduler = $("#" + this._.scheduler.id).kendoScheduler({
                    editable: this._.scheduler.editable,
                    date: this._.scheduler.date,
                    //startTime: this._.scheduler.startTime,
                    //endTime: this._.scheduler.startTime,
                    majorTimeHeaderTemplate: this._.scheduler.majorTimeHeaderTemplate,
                    height: this._.scheduler.height,
                    selectable: this._.scheduler.selectable,
                    views: [
                        this._.scheduler.views.day,
                        this._.scheduler.views.week,
                        this._.scheduler.views.month,
                        this._.scheduler.views.agenda,
                    ],
                    //timezone: "Etc/UTC",
                    dataSource: this._.scheduler.dataSource,
                    resources: this._.scheduler.resources,
                    dataBound: this._.scheduler.dataBound,
                    navigate: function (e) {
                        that.scheduler.navigate(e);
                    },
                }).data("kendoScheduler");

                if (this._.scheduler.views.month.selected)
                {
                    this._.ui.scheduler.view("month");
                    if (this._.ui.fromDate) {
                        this._.scheduler.startDate = this._.ui.scheduler.view().startDate();
                        this._.ui.fromDate.value(this._.scheduler.startDate);
                    }
                    if (this._.ui.thruDate) {
                        this._.scheduler.endDate = this._.ui.scheduler.view().endDate();
                        this._.ui.thruDate.value(this._.scheduler.endDate);
                    }
                }

                $("#" + this._.scheduler.id).on("dblclick", ".k-event, .k-scheduler-table .k-task", function (e) {
                    //var event = _this._.ui.scheduler.occurrenceByUid($(this).data("uid"));
                    //if (this._.ui.scheduler.viewName() == "month") {
                    //    this._.ui.scheduler.editEvent(event);
                    //}
                    _this._.Edit.Execute($(this).data("uid"));
                });

            }
            let $knavcurrrent = $("#" + this._.scheduler.id + " .k-scheduler-toolbar .k-nav-current .k-button-text");
            if ($knavcurrrent.length > 0) {
                $knavcurrrent.text(this._.ui.scheduler._model.formattedDate);
            }
        },
        SetGantt: function (d) {
            let that = this;
            return new Promise((resolve, reject) => {
                this._.gantt.isReadEnding = undefined;
                let pairing = this._.gantt.source.pairing;
                d.map((x) => {
                    x.title = x[pairing.title];
                    x.orderId = x[pairing.orderId];
                    x.parentId = x[pairing.parentId];
                    x.start = x[pairing.start];
                    x.end = x[pairing.end];
                    if (this._.gantt.showPlannedTasks && pairing.plannedStart)
                        x.plannedStart = x[pairing.plannedStart];
                    if (this._.gantt.showPlannedTasks && pairing.plannedEnd)
                        x.plannedEnd = x[pairing.plannedEnd];
                    x.percentComplete = x[pairing.percentComplete];
                    x.summary = x[pairing.summary];
                    x.expanded = x[pairing.expanded];
                });
                this._.gantt.source.define = kendo.data.GanttTask.define({
                    id: this._.IdField,
                    fields: this._.gantt.source.schema
                });
                this._.gantt.dataSource = new kendo.data.GanttDataSource({
                    autoSync: false,
                    data: d,
                    schema: {
                        model: this._.gantt.source.define
                    },
                });
                this._.gantt.dependencies = new kendo.data.GanttDependencyDataSource({
                    transport: {
                        read: {
                            url: "/" + this._.Controller + "/GanttDependencies",
                            dataType: "json",
                            beforeSend: function (req) {
                                req.setRequestHeader('MENU_ID', that._.MenuId);
                            }
                        },
                        create: {
                            url: "/" + this._.Controller + "/GanttDependencies_Create",
                            dataType: "json",
                            beforeSend: function (req) {
                                req.setRequestHeader('MENU_ID', that._.MenuId);
                            }
                        },
                        update: {
                            url: "/" + this._.Controller + "/GanttDependencies_Update",
                            dataType: "json",
                            beforeSend: function (req) {
                                req.setRequestHeader('MENU_ID', that._.MenuId);
                            }
                        },
                        destroy: {
                            url: "/" + this._.Controller + "/GanttDependencies_Destroy",
                            dataType: "json",
                            beforeSend: function (req) {
                                req.setRequestHeader('MENU_ID', that._.MenuId);
                            }
                        },
                        parameterMap: function (options, operation) {
                            if (operation !== "read") {
                                let models = options.models || [options];
                                for (let i in models) {
                                    models[i]["FR_KEY"] = that._.FrKeyRef;
                                    models[i]["TABLE_NAME"] = that._.TableNameRef;
                                }
                                return {
                                    Action: operation,
                                    FR_KEY: that._.FrKeyRef,
                                    TABLE_NAME: that._.TableNameRef,
                                    MENU_ID: that._.MenuId,
                                    models: kendo.stringify(models)
                                };
                            }
                            else {
                                return {
                                    Action: operation,
                                    FR_KEY: that._.FrKeyRef,
                                    TABLE_NAME: that._.TableNameRef,
                                    MENU_ID: that._.MenuId,
                                };
                            }
                        }
                    },
                    schema: {
                        model: {
                            id: "id",
                            fields: {
                                id: { from: "PR_KEY", type: "string" },
                                TABLE_NAME: { from: "TABLE_NAME", type: "string" },
                                FR_KEY: { from: "FR_KEY", type: "string" },
                                predecessorId: { from: "PREDECESSOR_ID", type: "string" },
                                successorId: { from: "SUCCESSOR_ID", type: "string" },
                                type: { from: "TYPE", type: "number" },
                            }
                        }
                    },
                    requestEnd: function (e) {
                        let rs = e.response;
                        if (rs && rs.EXCEPTION_ID > 0) {
                            that._.ui.Notification.error(rs.EXCEPTION_MESSAGE);
                        }
                        that._.ui.gantt.refreshDependencies();
                    }
                });
                this._.gantt.dataSource.read().then(() => {
                    this.Gantt();
                    this._.gantt.isReadEnding = 1;
                    resolve(this._.gantt.isReadEnding);
                });
            });
            
        },
        Gantt: function () {
            let _this = this, that = this._;
            window.record = 0;
            window.Arecord = [];
            if (this._.ui.gantt) {
                this._.ui.gantt.setDataSource(this._.gantt.dataSource);
                setTimeout(() => { $(".k-task-wrap").css("height", "auto"); }, 1000);
            }
            else {
                this._.ui.gantt = $("#" + this._.gantt.id).kendoGantt({
                    date: this._.gantt.date,
                    editable: this._.gantt.editable,
                    filterable: this._.gantt.filterable,
                    resizable: this._.gantt.resizable,
                    columns: this._.gantt.columns,
                    currentTimeMarker: this._.gantt.currentTimeMarker,
                    height: this._.gantt.height,
                    selectable: this._.gantt.selectable,
                    reorderable: this._.gantt.reorderable,
                    navigatable: this._.gantt.navigatable,
                    snap: this._.gantt.snap,
                    showWorkDays: this._.gantt.showWorkDays,
                    showPlannedTasks: this._.gantt.showPlannedTasks,
                    taskTemplate: this._.gantt.taskTemplate,
                    toolbar: this._.gantt.toolbar,
                    tooltip: this._.gantt.tooltip,
                    rowHeight: this._.gantt.rowHeight,
                    views: [
                        this._.gantt.views.day,
                        this._.gantt.views.week,
                        this._.gantt.views.month
                    ],
                    listWidth: this._.gantt.listWidth,
                    dataSource: this._.gantt.dataSource,
                    dependencies: this._.gantt.dependencies,
                    resources: this._.gantt.resources,
                    dataBound: this._.gantt.dataBound,
                    navigate: this._.gantt.navigate,
                    columnResize: function (e) {
                        let column = (e.column.length > 0) ? e.column[0] : e.column;
                        let item = _this.Data().find(x => x.GRID_NAME === _this._.TableName && x.COLUMN_NAME === column.field);
                        if (item !== undefined) {
                            item.WIDTH = e.newWidth;
                        }
                    },
                    columnReorder: function (e) {
                        let u = e;
                        let field_a = e.column.field;
                        let field_b = e.sender.list.columns[e.newIndex].field;
                        if (field_a === undefined || field_b === undefined || e.oldIndex === 0 || e.newIndex === 0) {
                            setTimeout(function (e) {
                                u.sender.reorderColumn(u.oldIndex, u.column);
                            }, 1);
                            return;
                        }
                        setTimeout(function (e) {
                            let sr = _this.Data().filter(x => (x.VISIBLE === 1 || x.VISIBLE === true));
                            sr.map(function (x) {
                                let i = u.sender.list.columns.findIndex(a => a.field === x.COLUMN_NAME);
                                if (i !== -1)
                                    x.VISIBLEINDEX = i
                            });
                        }, 500);
                    },
                    dataBinding: function () {
                        this.dataSource.view().map(function (x, y) {
                            window.Arecord[x.uid] = y + 1;
                        });
                    },
                    edit: this._.gantt.edit,
                    save: this._.gantt.save,
                    add: this._.gantt.add,
                }).data("kendoGantt");
                this._.ui.gantt.base = this._;
                $("#" + this._.gantt.id)
                    .off("dblclick", "tr.k-state-selected, .k-task.k-state-selected")
                    .on("dblclick", "tr.k-state-selected, .k-task.k-state-selected", function () {
                        _this._.Edit.Execute();
                    });
                $("#" + this._.gantt.id)
                    .off("click", ".k-stt")
                    .on("click", ".k-stt", function (e) {
                        let that = _this._;
                        const row = _this._.row;
                        const model = _this._.model;
                        that.ui.gantt.clearSelection();
                        that.ui.gantt.select($(e.currentTarget).closest("tr"));
                        let item = that.ui.gantt.dataItem($(e.currentTarget).closest("tr"));
                        window[model].set(row, item);
                        that.Edit.Execute();
                    });
                $("#" + this._.gantt.id)
                    .on("click", ".k-grid-content", (e) => {
                        if (!$(e.target).hasClass("k-table-td") && 
                            $(e.target).closest(".k-table-td").length == 0 &&
                            $(e.target).closest("tr.k-table-row").length == 0)
                        {
                            let gantt = this._.ui.gantt;
                            let editedCells = gantt.list.tbody.find(".k-grid-edit-row td[data-container-for]");
                            if (editedCells.length > 0) {
                                editedCells.each(function () {
                                    let cell = $(this);
                                    let row = cell.closest("tr");
                                    let dataItem = gantt.list.dataItem(row);
                                    let columnIndex = cell.index();
                                    let column = gantt.list.columns[columnIndex];

                                    // Khôi phục template HTML cho ô
                                    if (column.template) {
                                        var template = kendo.template(column.template);
                                        var htmlContent = template(dataItem);
                                        cell.html(htmlContent);
                                    }
                                });
                            }
                        }
                    });
                $(document)
                    .off("mousedown", '[data-type="insert-before"]')
                    .on("mousedown", '[data-type="insert-before"]', function (e) {
                        let parentuid = $(this).data("parentuid");
                        let $btn = $("#" + _this._.gantt.id + ` [data-uid="${parentuid}"]`);
                        if ($btn.length == 1) {
                            _this._.ui.gantt.actionAdd = "insert-before";
                        }
                        else {
                            _this._.ui.gantt.actionAdd = "add";
                        }
                    });
                $(document)
                    .off("mousedown", '[data-type="insert-after"]')
                    .on("mousedown", '[data-type="insert-after"]', function (e) {
                        let parentuid = $(this).data("parentuid");
                        let $btn = $("#" + _this._.gantt.id + ` [data-uid="${parentuid}"]`);
                        if ($btn.length == 1) {
                            _this._.ui.gantt.actionAdd = "insert-after";
                        }
                        else {
                            _this._.ui.gantt.actionAdd = "add";
                        }
                    });
                
                setTimeout(() => { $(".k-task-wrap").css("height", "auto"); }, 1000);
                //if (this._.gantt.views.month.selected) {
                //    this._.ui.gantt.view("month");
                //    if (this._.ui.fromDate) {
                //        this._.gantt.startDate = this._.ui.gantt.view().startDate();
                //        this._.ui.fromDate.value(this._.gantt.startDate);
                //    }
                //    if (this._.ui.thruDate) {
                //        this._.gantt.endDate = this._.ui.gantt.view().endDate();
                //        this._.ui.thruDate.value(this._.gantt.endDate);
                //    }
                //}

                //$("#" + this._.gantt.id).on("dblclick", ".k-event", function (e) {
                //    //var event = _this._.ui.scheduler.occurrenceByUid($(this).data("uid"));
                //    //if (this._.ui.scheduler.viewName() == "month") {
                //    //    this._.ui.scheduler.editEvent(event);
                //    //}
                //    _this._.Edit.Execute($(this).data("uid"));
                //});

            }
        },
        SetTreeList: function (d) {
            let _this = this;
            return new Promise((resolve, reject) => {
                this._.treelist.isReadEnding = undefined;
                if (this._.treelist.source.schema) {

                    if (!this._.treelist.source.schema.id) {
                        this._.treelist.source.schema.id = {};
                    }
                    if (this._.treelist.source.schema[this._.IdField].type !== undefined) {
                        this._.treelist.source.schema.id.type = this._.treelist.source.schema[this._.IdField].type;
                    }
                    if (this._.treelist.source.schema[this._.IdField].defaultValue !== undefined) {
                        this._.treelist.source.schema.id.defaultValue = this._.treelist.source.schema[this._.IdField].defaultValue;
                    }

                    const parentId = this._.treelist.source.parentId;
                    if (!this._.treelist.source.schema.parentId) {
                        this._.treelist.source.schema.parentId = {};
                    }
                    if (this._.treelist.source.schema[parentId].type != undefined) {
                        this._.treelist.source.schema.parentId.type = this._.treelist.source.schema[parentId].type;
                    }
                    if (this._.treelist.source.schema[parentId].defaultValue !== undefined) {
                        this._.treelist.source.schema.parentId.defaultValue = this._.treelist.source.schema[parentId].defaultValue;
                    }
                    if (this._.treelist.source.schema[parentId].nullable !== undefined) {
                        this._.treelist.source.schema.parentId.nullable = this._.treelist.source.schema[parentId].nullable;
                    }

                }
                this._.treelist.source.define = kendo.data.TreeListModel.define({
                    id: this._.IdField,
                    parentId: this._.treelist.source.parentId,
                    fields: this._.treelist.source.schema,
                    expanded: this._.treelist.source.expanded,
                });
                if (!this._.treelist.source.define.id) {
                    this._.treelist.source.define.id = this._.IdField;
                    this._.treelist.source.define.parentId = this._.treelist.source.parentId;
                }
                this._.treelist.dataSource = new kendo.data.TreeListDataSource({
                    data: d,
                    filter: this._.treelist.source.filter,
                    batch: true,
                    schema: {
                        errors: "Errors",
                        model: this._.treelist.source.define
                    },
                    aggregate: this._.treelist.source.aggregate,
                    sort: this._.treelist.source.sorts
                });

                this._.treelist.dataSource.read().then(() => {
                    this.TreeList();
                    this._.treelist.isReadEnding = 1;
                    resolve(this._.treelist.isReadEnding);
                });
            });
        },
        TreeList: function () {
            let _this = this;
            //**************************************************************//
            window.record = 0;
            if (this._.ui.treelist) {
                this._.ui.treelist.setDataSource(this._.treelist.dataSource);
            }
            else {
                this._.ui.treelist =
                    $("#" + this._.treelist.id).kendoTreeList({
                        refresh: true,
                        navigatable: true,
                        width: this._.treelist.width,
                        height: this._.treelist.height,
                        scrollable: this._.treelist.scrollable,
                        change: function (e) {
                            _this._.treelist.change(e, _this._);
                        },
                        excel: { allPages: true },
                        columns: this._.treelist.columns,
                        dataSource: this._.treelist.dataSource,
                        selectable: this._.treelist.selectable,
                        editable: this._.treelist.editable,
                        sortable: this._.treelist.sortable,
                        pageable: this._.treelist.pageable,
                        dataBound: this._.treelist.dataBound,
                        resizable: this._.treelist.resizable,
                        filterable: this._.treelist.filterable,
                        reorderable: this._.treelist.reorderable,
                        dataBinding: function () {
                            let pagesize = (this.options.pageable.pageSize === undefined || this.options.pageable.pageSize === null) ? 0 : this.options.pageable.pageSize;
                            window.record = (this.pager.totalPages() - 1) * pagesize;
                        },
                        collapse: function (e) {
                            let pagesize = (this.options.pageable.pageSize === undefined || this.options.pageable.pageSize === null) ? 0 : this.options.pageable.pageSize;
                            window.record = (this.pager.totalPages() - 1) * pagesize;
                        },
                        expand: function (e) {
                            let pagesize = (this.options.pageable.pageSize === undefined || this.options.pageable.pageSize === null) ? 0 : this.options.pageable.pageSize;
                            window.record = (this.pager.totalPages() - 1) * pagesize;
                        },
                        edit: function (e) {
                            if (e.model.isNew() && !e.model.dirty) {
                                e.model.set("STATUS_ROWS", true);
                                _this.Default(e);
                            }
                            let field = e.container.find("input").attr("name");
                            if (e.container.find("input").length > 1) {
                                for (var i = 0; i < e.container.find("input").length; i++) {
                                    field = $(e.container.find("input")[i]).attr("name");
                                    if (field != undefined && field != "" && field != null) {
                                        break;
                                    }
                                }
                            }
                            e.field = field;
                            _this.EditInline(e, _this._);
                        },
                        save: function (e) {
                            var key = Object.keys(e.values)[0];
                            e.field = key;
                            if (e.values[key] !== undefined) {
                                if (e.values[key] === null)
                                    e.values[key] = "";

                                e.model[key] = e.values[key];
                                _this.Calc(e, _this._)
                                    .done(function (dt) {
                                        if (!e.model.isNew() && _this.IsOnline) {
                                            _this.SetModel(e, key, _this._);
                                        }
                                    })
                                    .fail(function (rs) {
                                        kendo.alert(xhr);
                                    });

                                _this.Calculate(e, key);
                                setTimeout(function () {
                                    if (e.sender.dataSource._aggregateResult[key] != undefined) {
                                        let aggkey = Object.keys(e.sender.dataSource._aggregateResult[key]);
                                        let Result = e.sender.dataSource._aggregateResult[key][aggkey];
                                        let footer = $(`#${_this._.treelist.id} tr.k-footer-template`);
                                        let columns = $(`#${_this._.treelist.id}.k-grid thead tr th`);
                                        columns.map(function (a) {
                                            if ($(columns[a]).data("field") == key) {
                                                var idx = $(columns[a]).data("index");
                                                var aggregate = $($(footer).children('td')[idx]).find("div");
                                                $(aggregate).text(Result);
                                                return
                                            }
                                        });
                                    }
                                }, 200);
                            }
                        },
                        columnResize: function (e) {
                            let column = (e.column.length > 0) ? e.column[0] : e.column;
                            let item = _this.Data().find(x => x.GRID_NAME === _this._.TableName && x.COLUMN_NAME === column.field);
                            if (item !== undefined) {
                                item.WIDTH = e.newWidth;
                            }
                        },
                        columnReorder: function (e) {
                            let u = e;
                            let field_a = e.column.field;
                            let field_b = e.sender.columns[e.newIndex].field;
                            if (field_a === undefined || field_b === undefined || e.oldIndex === 0 || e.newIndex === 0) {
                                setTimeout(function (e) {
                                    u.sender.reorderColumn(u.oldIndex, u.column);
                                }, 1);
                                return;
                            }
                            setTimeout(function (e) {
                                let sr = _this.Data().filter(x => (x.VISIBLE === 1 || x.VISIBLE === true));
                                sr.map(function (x) {
                                    let i = u.sender.columns.findIndex(a => a.field === x.COLUMN_NAME);
                                    if (i !== -1)
                                        x.VISIBLEINDEX = i
                                });
                            }, 500);
                        },
                        //rowTemplate: this._.treelist.rowTemplate,
                        //filterMenuInit: function (e) {
                        //    _this._.treelist.filterMenuInit(e, _this._);
                        //}
                    }).data("kendoTreeList");
                this.Tooltip();
                if (this._.type === "treelist") {
                    $("#" + this._.treelist.id)
                        .off("dblclick", "tr.k-state-selected")
                        .on("dblclick", "tr.k-state-selected", function () {
                            _this._.Edit.Execute();
                        });
                    $("#" + this._.treelist.id)
                        .off("dblclick", "tr.k-selected")
                        .on("dblclick", "tr.k-selected", function () {
                            _this._.Edit.Execute();
                        });
                    $("#" + this._.treelist.id)
                        .off("click", ".k-stt")
                        .on("click", ".k-stt", function (e) {
                            let that = _this._;
                            const row = _this._.row;
                            const model = _this._.model;
                            that.ui.treelist.clearSelection();
                            that.ui.treelist.select($(e.currentTarget).closest("tr"));
                            let item = that.ui.treelist.dataItem($(e.currentTarget).closest("tr"));
                            window[model].set(row, item);
                            that.Edit.Execute();
                        });
                }
            }
            if (this._.treelist.pageable.alwaysVisible) {
                setTimeout(function () {
                    const heighHeader = $(_this._.ui.treelist.thead).outerHeight();
                    const heighPager = $(_this._.ui.treelist.pager.element).outerHeight();
                    $(_this._.ui.treelist.content).height(_this._.treelist.height - heighHeader - heighPager);
                }, 200);
            }
            this.After();
        },
    }
    Server = {
        _: this,
        isRules: false,
        column: 'BUTTON',
        Rules: function (ev) {
            let that = this;
            let d = $.Deferred();
            let grid = this._.Update.Grid();
            let obj = grid.dataSource.data();
            for (let prop = 0; prop < obj.length; prop++) {
                const line = prop + 1;
                if (Object.keys(this._.grid.fieldRequire).length > 0) {
                    let json = {};
                    try { json = JSON.parse(obj[prop][this.column]); } catch (e) { }

                    if (obj[prop].STATUS_ROWS || obj[prop].dirty == true) {
                        for (let field in this._.grid.fieldRequire) {
                            if (this._.grid.fieldRequire[field] == 1 && this._.Update.Empty(field, obj[prop])) {
                                const idrequire = "lbl_" + field.toUpperCase() + "_EMPTY" + this._.index;
                                let msg = (line) ? "(" + line + "): " : "";
                                msg = msg + TextKey(idrequire);
                                json[field] = json[field] || [];
                                json[field].push(msg);
                            }
                        }
                    }
                }
            }
            this.Progress(true);
            if (ev) { ev.action = "UpdateData"; }
            this._.Update.Before(ev);
            $.ajax({
                type: "POST",
                dataType: "json",
                url: "/" + this._.Controller + "/" + this._.Action.Rules,
                headers: { 'MENU_ID': this._.MenuId },
                data: this._.Update.Data(ev),
                success: (rs, textStatus, jqXHR) => {
                    this.Progress(false);
                    /* Thông báo lỗi */
                    if (rs.ID && rs.ID !== 0) {
                        let content = rs.MSG;
                        try {
                            if ($("#" + content).length === 1) {
                                content = $("#" + content).text();
                                if (rs.DATA)
                                    content = content + ": " + rs.DATA;
                            }
                            else {
                                if (rs.DATA)
                                    content = content + ": " + rs.DATA;
                            }
                        }
                        catch (ex) { }
                        this._.ui.Notification.error(content);
                        d.reject(content);
                        return;
                    }
                    this.SaveChanges(rs);
                    this._.setAdded = [];
                    this._.setModified = [];
                    this._.setDeleted = [];
                    d.resolve(rs);
                },
                error: (xhr) => {
                    this.Progress(false);
                    this._.ui.Notification.error(this._.Update.Error(xhr));
                    d.reject(xhr);
                }
            });
            return d.promise();
        },
        SaveChanges: async function (rs) {
            let that = this;
            if (!rs.Errors) {
                if (!this._.grid.editable) {

                }
                else if (this._.type === "form") {

                }
                else if (this._.type === "popup") {
                    if (!rs.Errors) {
                        this._.FlagNew = false;
                    }
                    if (rs && rs.EXCEPTION_DATA && (rs.EXCEPTION_DATA.length > 1 || (rs.EXCEPTION_DATA.length == 1 && window[this._.model][this._.row] == null))) {
                        let source = this._.ui.grid.dataSource.data();
                        let dtype = this._.Source.Data();
                        let rows = rs.EXCEPTION_DATA;
                        for (let i = 0; i < rows.length; i++) {
                            const id = rows[i][this._.IdField];
                            if (id == null)
                                continue;
                            let item = source.find(x => x[this._.IdField] === id);
                            if (item !== undefined) {
                                for (let x = 0; x < dtype.length; x++) {
                                    let field = dtype[x]["COLUMN_NAME"];
                                    let DataType = dtype[x]["DATA_TYPE"];
                                    if (DataType == "date") {
                                        if (rows[i][field] == null)
                                            item[field] = rows[i][field];
                                        else
                                            item[field] = new Date(rows[i][field]);
                                    }
                                    else {
                                        item[field] = rows[i][field];
                                    }
                                }
                                item.STATUS_ROWS = item.STATUS_ROWS;
                                if (item && item.__proto__) {
                                    if (item.id)
                                        item.id = null;
                                    if (item._defaultId)
                                        item._defaultId = null;
                                    if (item.__proto__._defaultId)
                                        item.__proto__._defaultId = null;
                                }
                                item.accept();
                            }
                        }
                        this._.ui.grid.saveChanges();
                    }
                    else {
                        this.SetFormat(rs);
                        let row = window[this._.model][this._.row];
                        if (row && row.__proto__) {
                            if (row.id)
                                row.id = null;
                            if (row._defaultId)
                                row._defaultId = null;
                            if (row.__proto__._defaultId)
                                row.__proto__._defaultId = null;
                            row.accept();
                            await this._.ui.grid.acceptChanges();
                            that._.Source.SelectByUid(row);
                        }
                    }
                    if (this._.TaskBoard.active) {
                        let sr = this._.ui.grid.dataSource.data();
                        sr = [...sr];
                        this._.TaskBoard.Set(sr);
                    }
                }
                else if (this._.type === "treelist") {
                    if (!rs.Errors) {
                        this._.FlagNew = false;
                    }
                    this.SetFormat(rs);
                    let row = window[this._.model][this._.row];
                    if (row && row.__proto__) {
                        if (row.id)
                            row.id = null;
                        if (row._defaultId)
                            row._defaultId = null;
                        if (row.__proto__._defaultId)
                            row.__proto__._defaultId = null;
                        row.accept();
                        this._.ui.treelist.saveChanges();
                        setTimeout(function () {
                            that._.Source.SelectByUid(row);
                        }, 100);
                    }
                    if (this._.TaskBoard.active) {
                        let sr = this._.ui.treelist.dataSource.data();
                        sr = [...sr];
                        this._.TaskBoard.Set(sr);
                    }
                }
                else if (this._.type === "scheduler") {
                    if (!rs.Errors) {
                        this._.FlagNew = false;
                    }
                    this.SetFormat(rs);
                    let row = window[this._.model][this._.row];
                    if (row && row.__proto__) {
                        if (row.id)
                            row.id = null;
                        if (row._defaultId)
                            row._defaultId = null;
                        if (row.__proto__._defaultId)
                            row.__proto__._defaultId = null;
                        row.accept();
                        this._.ui.scheduler.saveEvent();
                        setTimeout(function () {
                            that._.Source.SelectByUid(row);
                        }, 100);
                    }
                }
                else if (this._.type === "gantt") {
                    if (!rs.Errors) {
                        this._.FlagNew = false;
                    }
                    let rowdata = (rs && rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length > 0) ? rs.EXCEPTION_DATA : rs;
                    if (Array.isArray(rowdata) && (rowdata.length > 1 || (rowdata.length == 1 && window[this._.model][this._.row] == null))) {
                        let source = this._.ui.gantt.dataSource.data();
                        let dtype = this._.Source.Data();
                        let rows = rowdata;
                        for (let i = 0; i < rows.length; i++) {
                            const id = rows[i][this._.IdField];
                            if (id == null)
                                continue;
                            let item = source.find(x => x[this._.IdField] === id);
                            if (item !== undefined) {
                                for (let x = 0; x < dtype.length; x++) {
                                    let field = dtype[x]["COLUMN_NAME"];
                                    let DataType = dtype[x]["DATA_TYPE"];
                                    if (DataType == "date") {
                                        if (rows[i][field] == null)
                                            item[field] = rows[i][field];
                                        else
                                            item[field] = new Date(rows[i][field]);
                                    }
                                    else {
                                        item[field] = rows[i][field];
                                    }
                                }
                                item.STATUS_ROWS = item.STATUS_ROWS;
                                if (item && item.__proto__) {
                                    if (item.id)
                                        item.id = null;
                                    if (item._defaultId)
                                        item._defaultId = null;
                                    if (item.__proto__._defaultId)
                                        item.__proto__._defaultId = null;
                                }
                                item.accept();
                            }
                        }
                        this._.ui.gantt.saveTask();
                        this._.ui.gantt.list.refresh();
                        this._.ui.gantt.refresh();

                    } else {

                        this.SetFormat(rs);
                        let row = window[this._.model][this._.row];
                        if (row && row.__proto__) {
                            if (row.id)
                                row.id = null;
                            if (row._defaultId)
                                row._defaultId = null;
                            if (row.__proto__._defaultId)
                                row.__proto__._defaultId = null;
                            row.accept();
                            this._.ui.gantt.saveTask();
                            this._.ui.gantt.list.refresh();
                            this._.ui.gantt.refresh();
                            setTimeout(function () {
                                that._.Source.SelectByUid(row);
                            }, 100);
                        }

                    }

                }
                else {
                    let rowdata = (rs && rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length > 0) ? rs.EXCEPTION_DATA : rs;
                    if (this._.popup.isUsing && rowdata && rowdata.length == 1 && this._.ui.popup && this._.ui.popup.element.is(":hidden") == false) {
                        this.SetFormat(rowdata);
                        let row = window[this._.model][this._.row];
                        if (row && row.__proto__) {
                            if (row.id)
                                row.id = null;
                            if (row._defaultId)
                                row._defaultId = null;
                            if (row.__proto__._defaultId)
                                row.__proto__._defaultId = null;
                            row.accept();
                            //this._.ui.grid.saveChanges();
                            //setTimeout(function () {
                            //    that._.Source.SelectByUid(row);
                            //}, 100);
                            await this._.ui.grid.acceptChanges();
                            that._.Source.SelectByUid(row);
                        }
                        else {
                            await this._.ui.grid.acceptChanges();
                        }
                        //this._.ui.grid.saveChanges();
                    }
                    else {
                        let source = this._.grid.dataSource.data();
                        let dtype = this._.Source.Data();
                        for (let i = 0; i < this._.setAdded.length; i++) {
                            const id = this._.setAdded[i][this._.IdField];
                            if (id == null)
                                continue;
                            let item = source.find(x => x[this._.IdField] === id);
                            if (item !== undefined) {
                                let row = rowdata.find(x => x[this._.IdField] === id);
                                if (!row) {
                                    row = item;
                                }
                                for (let x = 0; x < dtype.length; x++) {
                                    let field = dtype[x]["COLUMN_NAME"];
                                    let DataType = dtype[x]["DATA_TYPE"];
                                    if (DataType == "date") {
                                        if (row[field] == null)
                                            item[field] == row[field];
                                        else
                                            item[field] = new Date(row[field]);
                                    }
                                    else {
                                        item[field] = row[field];
                                    }
                                }
                                item.STATUS_ROWS = item.STATUS_ROWS;
                                if (item && item.__proto__) {
                                    if (item.id)
                                        item.id = null;
                                    if (item._defaultId)
                                        item._defaultId = null;
                                    if (item.__proto__._defaultId)
                                        item.__proto__._defaultId = null;
                                }
                                item.accept();
                            }
                        }
                        for (let i = 0; i < this._.setModified.length; i++) {
                            const id = this._.setModified[i][this._.IdField];
                            if (id == null)
                                continue;
                            let item = source.find(x => x[this._.IdField] === id);
                            if (item !== undefined) {
                                let row = rowdata.find(x => x[this._.IdField] === id);
                                if (!row) {
                                    row = item;
                                }
                                for (let x = 0; x < dtype.length; x++) {
                                    let field = dtype[x]["COLUMN_NAME"];
                                    let DataType = dtype[x]["DATA_TYPE"];
                                    if (DataType == "date") {
                                        if (row[field] == null)
                                            item[field] = row[field];
                                        else
                                            item[field] = new Date(row[field]);
                                    }
                                    else {
                                        item[field] = row[field];
                                    }
                                }
                                item.STATUS_ROWS = item.STATUS_ROWS;
                                item.accept();
                            }
                        }
                        if (this._.setAdded.length == 0 && this._.setModified.length == 0) {
                            if (rs && rs.DATA && rs.DATA.length > 0) {
                                let source = this._.ui.grid.dataSource.data();
                                let dtype = this._.Source.Data();
                                let rows = rs.DATA;
                                for (let i = 0; i < rows.length; i++) {
                                    const id = rows[i][this._.IdField];
                                    if (id == null)
                                        continue;
                                    let item = source.find(x => x[this._.IdField] === id);
                                    if (item !== undefined) {
                                        for (let x = 0; x < dtype.length; x++) {
                                            let field = dtype[x]["COLUMN_NAME"];
                                            let DataType = dtype[x]["DATA_TYPE"];
                                            if (DataType == "date") {
                                                if (rows[i][field] == null)
                                                    item[field] = rows[i][field];
                                                else
                                                    item[field] = new Date(rows[i][field]);
                                            }
                                            else {
                                                item[field] = rows[i][field];
                                            }
                                        }
                                        item.STATUS_ROWS = item.STATUS_ROWS;
                                        if (item && item.__proto__) {
                                            if (item.id)
                                                item.id = null;
                                            if (item._defaultId)
                                                item._defaultId = null;
                                            if (item.__proto__._defaultId)
                                                item.__proto__._defaultId = null;
                                        }
                                        item.accept();
                                    }
                                }
                            }
                        }
                        this._.ui.grid.saveChanges();
                    }
                    if (this._.TaskBoard.active) {
                        let sr = this._.ui.grid.dataSource.data();
                        sr = [...sr];
                        this._.TaskBoard.Set(sr);
                    }
                }
            }
        },
        Progress: function (bool) {/* xử lý khóa màn hình */
            if (ftsvn && ftsvn.client) {
                ftsvn.client.SyncDivProgress("Rules" + this._.index, "Kiêm tra dữ liệu", !bool)
            }
            else {
                kendo.ui.progress($(`#${this._.pageid}`), bool);
            }
        },
    };
    Config = {
        _: this,
        grid: null,
        Source: [],
        dtFrom: "",
        sourceFrom: [],
        numF: 0,
        dl_config: null,
        colFormat: [
            /* { GRID_NAME:"ABC", COLUMN_NAME: "DATE_CREATE", FORMAT: "{0: dd/MM/yyyy HH:mm}", EDITOR_TYPE: "kendoDateTimePicker" } */
        ],
        Dialog: function () {
            let str =
                `<div id='dl_config${this._.index}' class='k-window-config' style='padding: 0;'>
                    <div class='ToolbarList k-toolbar k-widget k-toolbar-resizable'>
                        <a id='btnSaveConfig${this._.index}' class="k-button-config buttonToolbar k-button k-button-icontext k-toolbar-first-visible"><span class="k-icon k-i-save"></span> Save</a>
                        <a id='btnSyncConfig${this._.index}' class="k-button-config buttonToolbar k-button k-button-icontext k-toolbar-first-visible"><span class="k-icon k-i-data"></span> Sync</a>
                        <a id='btnCloseConfig${this._.index}' class="k-button-config buttonToolbar k-button k-button-icontext k-toolbar-first-visible pull-right"><span class="k-icon k-i-close"></span> Close</a>
                    </div>
                    <div id='gridConfig${this._.index}'></div>
                </div>`;
            if (this._.bindid != document.body)
                this._.bindid.append(str);
            else
                $("#" + this._.pageid).append(str);
            if (!this.dl_config) {
                this.dl_config =
                    $("#dl_config" + this._.index)
                        .kendoWindow({
                            visible: false,
                            title: "Grid column",
                            actions: ["close"],
                            width: 1000,
                            height: "auto",
                            modal: true,
                            resizable: false,
                        }).data("kendoWindow");
            }
            $("#btnSaveConfig" + this._.index).click(this.Save(this._));
            $("#btnCloseConfig" + this._.index)
                .click({ _this: this }, function (e) {
                    e.data._this.Close();
                });
            $("#btnSyncConfig" + this._.index)
                .click({ _this: this }, function (e) {
                    let _this = e.data._this;
                    kendo.ui.progress($("#dl_config" + _this._.index), true);
                    $.post(`/${_this._.Controller}/SyncModel`,
                        {
                            isSync: true,
                            Name: _this._.TableName,
                            MenuId: _this._.MenuId
                        },
                        function (ds) {
                            kendo.ui.progress($("#dl_config" + _this._.index), false);
                            if (ds.MODEL_SOURCE) {
                                _this._.sys.MODEL_SOURCE = ds.MODEL_SOURCE;
                                _this._.Config.InitGrid(_this._);
                            }
                        }, "json");
                });
        },
        Open: async function () {
            //Chỉ nhóm ADMIN mới có quyền cấu hình
            if (sessionStorage.USER_GROUP_ID.indexOf("ADMIN") == -1) {
                if (window.ftsvnSetting) {
                    const isgante = await ftsvnSetting.IsGrante();
                    if (!isgante) {
                        return this._.ui.Notification.warning($("#MSG_PERMISSION_ADMIN").text());
                    }
                }
                else {
                    this._.ui.Notification.warning($("#MSG_PERMISSION_ADMIN").text());
                    return;
                }
            }
            /*Bắt đầu cấu hình*/
            this.InitGrid(this._);
            if (this.dl_config) {
                this.dl_config.open().maximize().center();
                try {
                    if (this.colFormat.length > 0)
                    {
                        let data = this.grid.dataSource.data();
                        if (data.length > 0) {
                            this.colFormat.map(function (x, y) {
                                let find = data.find(u => u.GRID_NAME === x.GRID_NAME && u.COLUMN_NAME === x.COLUMN_NAME);
                                if (find !== undefined) {
                                    if (find.FORMAT === undefined || find.FORMAT === null || find.FORMAT.trim() === "") {
                                        if (x.FORMAT !== undefined) {
                                            find.set("FORMAT", x.FORMAT);
                                        }
                                    }
                                    if (find.EDITOR_TYPE === undefined || find.EDITOR_TYPE === null || find.EDITOR_TYPE.trim() === "") {
                                        if (x.EDITOR_TYPE !== undefined) {
                                            find.set("EDITOR_TYPE", x.EDITOR_TYPE);
                                        }
                                    }
                                    if (find.IS_READONLY !== undefined && find.IS_READONLY !== null) {
                                        if (x.IS_READONLY !== undefined && x.IS_READONLY !== null && x.IS_READONLY !== find.IS_READONLY) {
                                            find.set("IS_READONLY", x.IS_READONLY);
                                        }
                                    }
                                }
                            });
                        }
                    }
                } catch (e) {}
            }
        },
        Close: function () {
            this.dl_config.close()
        },
        InitGrid: function () {
            let _this = this;
            let data = this._.Source.Data();
            this.Source = new kendo.data.DataSource({
                data: data,
                batch: true,
                schema: {
                    model: {
                        id: 'PR_KEY',
                        fields: {
                            PR_KEY: { type: "number" },
                            MENU_ID: { type: "string", editable: false },
                            GRID_NAME: { type: "string", editable: false },
                            DATA_TYPE: { type: "string" },
                            COLUMN_NAME: { type: "string", editable: false },
                            TITLE: { type: "string" },
                            WIDTH: { type: "number" },
                            VISIBLE: { type: "boolean" },
                            VISIBLEINDEX: { type: "number" },
                            REQUIRE: { type: "boolean" },
                            FIXCOLUMN: { type: "boolean" },
                            IS_SUM: { type: "boolean" },
                            AGGREGATE: { type: "string" },
                            SORT: { type: "string" },
                            IS_READONLY: { type: "boolean" },
                            IS_GROUP: { type: "boolean" },
                            EDITOR_TYPE: { type: "string" },
                            EDITOR: { type: "string" },
                            IS_SHOW_NAME: { type: "number", defaultValue: 0 },
                            IS_PRIMARY_KEY: { type: "boolean" },
                            EXPRESSION: { type: "string" },
                            DEFAULT_VALUE: { type: "string" },
                            MIN_L: { type: "string" },
                            MAX_L: { type: "string" },
                        }
                    }
                },
                pageSize: 200
            });
            this.Source.read();

            if (this.grid) {
                this.grid.setDataSource(this.Source);
            }
            else {
                this.grid =
                    $("#gridConfig" + this._.index).kendoGrid({
                        dataSource: this.Source,
                        scrollable: true,
                        editable: true,
                        resizable: true,
                        pageable: {
                            refresh: false,
                            pageSizes: [200, 400, 500, "All"],
                        },
                        sortable: true,
                        filterable: true,
                        selectable: "cell",
                        refresh: true,
                        height: function () { return $(window).height() - 90 },
                        columns: [
                            { title: "STT", template: "#= ++record #", width: 50 },
                            { field: "COLUMN_NAME", title: "Column Name", width: 180, /*editor: readonlyTextboxEditor*/ },
                            { field: "TITLE", title: "Column Title", width: 180 },
                            {
                                field: "VISIBLE", title: "Visible", width: 85, attributes: { class: "TextAlignCenter" },
                                template: '<input type="checkbox" #= VISIBLE ? "checked=checked" : "" # disabled="disabled" ></input>'
                            },
                            {
                                field: "FIXCOLUMN", title: "Fix", width: 70, attributes: { class: "TextAlignCenter" },
                                template: '<input type="checkbox" #= FIXCOLUMN ? "checked=checked" : "" # disabled="disabled" ></input>'
                            },
                            { field: "VISIBLEINDEX", title: "Index", width: 80, format: "{0:n0}", attributes: { class: "fts-format-numbers" } },
                            { field: "WIDTH", title: "Width", width: 120, format: "{0:n0}", attributes: { class: "fts-format-numbers" } },
                            {
                                field: "AGGREGATE", title: "Aggregate", width: 110,
                                editor: function (container, options) {
                                    let source = [];
                                    if (options.model.DATA_TYPE === "number")
                                        source = _this._.sysdefault.gridAggregate;
                                    else 
                                        source = ["count"];

                                    $('<input name="' + options.field + '"/>')
                                        .appendTo(container)
                                        .kendoComboBox({
                                            dataSource: source,
                                            filter: "contains",
                                            placeholder: "...",
                                        });
                                }
                            },
                            {
                                field: "SORT", title: "Sort", width: 100,
                                editor: function (container, options) {
                                    let source = ["asc","desc"];

                                    $('<input name="' + options.field + '"/>')
                                        .appendTo(container)
                                        .kendoComboBox({
                                            dataSource: source,
                                            filter: "contains",
                                            placeholder: "...",
                                        });
                                }
                            },
                            {
                                field: "FORMAT", title: "Format", width: 120,
                                editor: function (container, options) {
                                    let source = [];
                                    if (options.model.DATA_TYPE === "number")
                                        source = _this._.sysdefault.gridNumber;
                                    else if (options.model.DATA_TYPE === "date")
                                        source = _this._.sysdefault.gridDate;

                                    $('<input name="' + options.field + '"/>').appendTo(container).kendoComboBox({
                                        valuePrimitive: true,
                                        dataSource: source,
                                        filter: "contains",
                                        placeholder: "...",
                                        //change: function (e) {
                                        //    setTimeout(function () {
                                        //        if (options.model.FORMAT_input) {
                                        //            delete options.model["FORMAT_input"];
                                        //        }
                                        //        if (options.model.dirtyFields && options.model.dirtyFields.FORMAT_input) {
                                        //            delete options.model.dirtyFields["FORMAT_input"];
                                        //        }
                                        //    }, 200);
                                        //},
                                    });
                                }
                            },
                            {
                                field: "IS_READONLY", title: "Readonly", width: 100, attributes: { class: "TextAlignCenter" },
                                template: '<input type="checkbox" #= IS_READONLY ? "checked=checked" : "" # disabled="disabled" ></input>'
                            },
                            {
                                field: "IS_GROUP", title: "Group", width: 85, attributes: { class: "TextAlignCenter" },
                                template: '<input type="checkbox" #= IS_GROUP ? "checked=checked" : "" # disabled="disabled" ></input>'
                            },
                            {
                                command: {
                                    text: "Sửa (Edit)",
                                    name: "Editor",
                                    click: function (e) {
                                        e.preventDefault();
                                        _this.numF = 0;
                                        _this.dtFrom = "";
                                        let dtTo = _this._.TableName;
                                        let source = [];
                                        _this.sourceFrom = [];
                                        let sourceTo = [];
                                        let sourceDetail = [];
                                        var grid = this, tr = $(e.currentTarget).closest("tr");
                                        var item = grid.dataItem(tr);

                                        Object.keys(_this._.DataSet).map(key => source.push({ ID: key, NAME: key }));

                                        if ($("#ConfigWinEditor_" + _this._._uid).length === 0 || !_this._.ui.ConfigWinEditor) {

                                            $(`<div id="ConfigWinEditor_${_this._._uid}" style="display:none;">
                                               <div class="col">
                                                   <div class="row">
                                                        <div class="col-lg-6">
                                                            <div class="form-group col-bn col-bb">
                                                                <input id="EDITOR_TYPE${_this._._uid}" class="col-md-12" />
                                                            </div>
                                                        </div>
                                                        <div class="col-lg-6">
                                                            <div class="form-group col-bn col-bb">
                                                                <input id="EDITOR_TABLE${_this._._uid}" class="col-md-12" />
                                                            </div>
                                                        </div>
                                                        <div class="col-lg-12">
                                                            <div class="col-header col-md-12" tkey="lbl_property">Thuộc tính (Property...)</div>
                                                        </div>
                                                        <div class="col-lg-12">
                                                            <input type="radio" name="display${_this._._uid}" value=0 />&nbsp;&nbsp;<label tkey="Show_ID">Chỉ hiện mã</label>&nbsp;&nbsp;
                                                            <input type="radio" name="display${_this._._uid}" value=1 />&nbsp;&nbsp;<label tkey="Show_NAME">Chỉ hiện tên</label>&nbsp;&nbsp;
                                                            <input type="radio" name="display${_this._._uid}" value=2 checked />&nbsp;&nbsp;<label tkey="Show_ID_NAME">Hiện cả mã và tên</label>
                                                        </div>
                                                        <div class="col-lg-12">
                                                            <div class="col-header" tkey="lbl_bind">Gán dữ liệu (From...To)</div>
                                                        </div>
                                                        <div class="col-lg-12">
                                                            <div id="bind${_this._._uid}" class="row"></div>
                                                        </div>
                                                        <div class="col-lg-12" style="padding:10px 10px;">
                                                            <a id="plus${_this._._uid}" style="color:blue;">+ Thêm (Plus)</a>
                                                            <a id="edit${_this._._uid}" style="color:blue; float:right;">+ Sửa (Edit)</a>
                                                        </div>
                                                    </div>
                                                </div>
                                           </div>`)
                                                .insertAfter($("#gridConfig" + _this._.index));

                                            _this._.ui.EDITOR_TYPE =
                                                $(`#EDITOR_TYPE${_this._._uid}`).kendoDropDownList({
                                                    value: "",
                                                    filter: "contains",
                                                    dataSource: _this._.SYS_KENDOUI,
                                                    dataValueField: "ID",
                                                    dataTextField: "NAME",
                                                    change: function (a) {
                                                        if (a.sender.value() === "") {
                                                            $(`#bind${_this._._uid}`).empty();
                                                            _this.numF = 0;
                                                        }
                                                    }
                                                }).data("kendoDropDownList");

                                            _this._.ui.EDITOR_TABLE =
                                                $(`#EDITOR_TABLE${_this._._uid}`).kendoDropDownList({
                                                    value: "",
                                                    filter: "contains",
                                                    dataSource: source,
                                                    dataValueField: "ID",
                                                    dataTextField: "NAME",
                                                    optionLabel: { ID: "", NAME: "Choose (chọn)..." },
                                                    change: function (a) {
                                                        _this.dtFrom = a.sender.value();
                                                        $(`#bind${_this._._uid}`).empty();
                                                        _this.numF = 0;
                                                        if (_this.dtFrom !== "") {
                                                            _this.sourceFrom = [];
                                                            Object.keys(_this._.DataSet[_this.dtFrom][0]).map(key => _this.sourceFrom.push({ ID: key, NAME: key }));
                                                        }
                                                    }
                                                }).data("kendoDropDownList");

                                            _this._.ui.ConfigWinEditor =
                                                $("#ConfigWinEditor_" + _this._._uid).kendoWindow({
                                                    visible: false,
                                                    title: "Config",
                                                    actions: ["close"],
                                                    width: 600,
                                                    height: "auto",
                                                    modal: true,
                                                    resizable: false,
                                                }).data("kendoWindow");

                                            $(`#plus${_this._._uid}`)
                                                .unbind()
                                                .click(function () {
                                                    _this.numF++;
                                                    /* tạo control khai báo editor */
                                                    _this.CreadEditor(_this._, _this.numF, _this.sourceFrom);
                                                });
                                        }
                                        $(`#edit${_this._._uid}`)
                                            .unbind()
                                            .click({ grid: grid, tr: tr }, function (event) {
                                                //lấy dữ liệu dòng đang chọn
                                                var items = event.data.grid.dataItem(event.data.tr);
                                                /* Sửa cột EDITOR_TYPE */
                                                items.set("EDITOR_TYPE", _this._.ui.EDITOR_TYPE.value());
                                                if (_this.dtFrom !== "") {
                                                    let ar = [];
                                                    for (var i = 1; i <= _this.numF; i++) {
                                                        let from = $(`#from${_this._.index}${i}`).data("kendoComboBox");
                                                        let to = $(`#to${_this._.index}${i}`).data("kendoComboBox");
                                                        if (from && to) {
                                                            ar.push({ from: from.value(), to: to.value() });
                                                        }
                                                    }

                                                    /* Sửa cột EDITOR */
                                                    items.set("EDITOR", `{ "${_this.dtFrom}": ${JSON.stringify(ar)}, "TABLE": "${_this.dtFrom}" ,"DISPLAY" : ${$(`input[name="display${_this._._uid}"]:checked`).val()} }`);

                                                    /* Sửa cột IS_SHOW_NAME */
                                                    items.set("IS_SHOW_NAME", $(`input[name="display${_this._._uid}"]:checked`).val());
                                                }
                                                else {
                                                    items.set("EDITOR", "");
                                                }
                                                _this._.ui.ConfigWinEditor.close();
                                            });

                                        if (item.EDITOR_TYPE !== "") {
                                            /* Xóa giao diện */
                                            $(`#bind${_this._._uid}`).empty();
                                            /* cho hiện tên */
                                            $(`input[name="display${_this._._uid}"]`).val([item.IS_SHOW_NAME]);

                                            /* set kendo ui */
                                            _this._.ui.EDITOR_TYPE.value(item.EDITOR_TYPE);
                                            /* set table name */
                                            try {
                                                let Arr = JSON.parse(item.EDITOR);

                                                _this.dtFrom = Object.keys(Arr)[0];
                                                if (Arr.TABLE !== undefined && Arr.TABLE !== "" && Arr.TABLE !== null)
                                                    _this.dtFrom = Arr.TABLE;

                                                _this._.ui.EDITOR_TABLE.value(_this.dtFrom);
                                                /* tạo  sourceFrom */
                                                Object.keys(_this._.DataSet[_this.dtFrom][0]).map(key => _this.sourceFrom.push({ ID: key, NAME: key }));
                                                /* tạo control khai báo editor */
                                                if (_this.dtFrom.length > 0) {
                                                    if (Arr[_this.dtFrom].length > 0) {
                                                        _this.numF = Arr[_this.dtFrom].length;
                                                        Arr[_this.dtFrom].map(function (x, i) {
                                                            _this.CreadEditor(_this._, i + 1, _this.sourceFrom);
                                                            $(`#from${_this._.index}${i + 1}`).data("kendoComboBox").value(x.from);
                                                            $(`#to${_this._.index}${i + 1}`).data("kendoComboBox").value(x.to);
                                                        });
                                                    }
                                                    else {
                                                        _this.numF = 0;
                                                    }
                                                }
                                            }
                                            catch (error) {
                                                _this._.ui.EDITOR_TABLE.value("");
                                            }
                                        }
                                        else {
                                            /* Xóa giao diện */
                                            $(`#bind${_this._._uid}`).empty();
                                            /* cho hiện tên */
                                            $(`input[name="display${_this._._uid}"]`).val([0]);
                                            _this._.ui.EDITOR_TYPE.value("");
                                            _this._.ui.EDITOR_TABLE.value("");
                                        }
                                        /* mở popup */
                                        _this._.ui.ConfigWinEditor.center().open();
                                    }
                                },
                                title: "Editor",
                                width: "100px"
                            },
                            { field: "EDITOR_TYPE", title: "Editor UI", width: 200, hidden: true },
                            { field: "EDITOR", title: "Editor", width: 150, hidden: true },
                            {
                                field: "IS_SHOW_NAME", title: "Show id name", width: 85, hidden: true, format: "{0:n0}", attributes: { class: "fts-format-numbers" }
                            },
                            {
                                command: {
                                    text: "Sửa (Edit)",
                                    name: "Expression",
                                    click: function (e) {
                                        e.preventDefault();
                                        var source = [];
                                        var grid = this, tr = $(e.currentTarget).closest("tr");
                                        var item = grid.dataItem(tr);
                                        _this.Source.data().map(k => source.push({ ID: k.COLUMN_NAME, NAME: k.TITLE }));

                                        if ($("#ConfigWinExpression_" + _this._._uid).length === 0 || !_this._.ui.ConfigWinExpression) {

                                            $(`<div id="ConfigWinExpression_${_this._._uid}" style="display:none;">
                                               <div class="col">
                                                   <div class="row">
                                                        <div class="col-md-12">
                                                            <div class="form-group col-bn col-bb">
                                                                <label class="col-md-12 col-xs-12">Công thức</label>
                                                                <textarea id="EXPRESSION${_this._._uid}" class="k-textbox col-md-12" rows="10"></textarea>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-12">
                                                            <div class="form-group col-bn col-bb">
                                                                <label class="col-md-12 col-xs-12" >Đầu vào</label>
                                                                <input id="EXPRESSION_INPUT${_this._._uid}" class="col-md-12 col-xs-12" />
                                                            </div>
                                                        </div>
                                                        <div class="col-md-12" style="padding:10px 10px;">
                                                            <a id="btnEditExp${_this._._uid}" style="color:blue; float:right;">+ Sửa (Edit)</a>
                                                        </div>
                                                    </div>
                                                </div>
                                           </div>`)
                                                .insertAfter($("#gridConfig" + _this._.index));

                                            _this._.ui.EXPRESSION = $(`#EXPRESSION${_this._._uid}`)

                                            _this._.ui.EXPRESSION_INPUT =
                                                $(`#EXPRESSION_INPUT${_this._._uid}`).kendoMultiSelect({
                                                    autoClose: false,
                                                    filter: "contains",
                                                    valuePrimitive: true,
                                                    dataSource: source,
                                                    dataValueField: "ID",
                                                    dataTextField: "NAME",
                                                    itemTemplate: "#= ID  # - #= NAME #",
                                                    tagTemplate: "#= ID  # - #= NAME #"
                                                }).data("kendoMultiSelect");

                                            _this._.ui.ConfigWinExpression =
                                                $("#ConfigWinExpression_" + _this._._uid).kendoWindow({
                                                    visible: false,
                                                    title: "Config",
                                                    actions: ["close"],
                                                    width: 800,
                                                    height: "auto",
                                                    modal: true,
                                                    resizable: false,
                                                }).data("kendoWindow");
                                        }
                                        $(`#btnEditExp${_this._._uid}`)
                                            .unbind()
                                            .click({ grid: grid, tr: tr }, function (e) {
                                                /* lấy lại dòng dữ liệu đang chọn */
                                                var items = e.data.grid.dataItem(e.data.tr);
                                                let jAr = { INPUT: null, EXPRESSION: null };
                                                jAr.EXPRESSION = _this._.ui.EXPRESSION.val();
                                                jAr.INPUT = SetDataMuiti(_this._.ui.EXPRESSION_INPUT.value());
                                                /* Sửa cột EXPRESSION */
                                                if ((jAr.INPUT === "" || jAr.INPUT === null || jAr.INPUT === undefined) && (jAr.EXPRESSION === "" || jAr.EXPRESSION === null || jAr.EXPRESSION === undefined))
                                                    items.set("EXPRESSION", "");
                                                else
                                                    items.set("EXPRESSION", JSON.stringify(jAr));

                                                _this._.ui.ConfigWinExpression.close();
                                            });

                                        /* set table name */
                                        if (item.EXPRESSION != "") {
                                            try {
                                                let jAr = JSON.parse(item.EXPRESSION);
                                                _this._.ui.EXPRESSION_INPUT.value(GetDataMuiti(jAr.INPUT));
                                                _this._.ui.EXPRESSION.val(jAr.EXPRESSION);
                                                /* tạo  sourceFrom */
                                            }
                                            catch (error) {
                                                _this._.ui.EXPRESSION_INPUT.value("");
                                                _this._.ui.EXPRESSION.val("");
                                            }
                                        }
                                        else {
                                            _this._.ui.EXPRESSION_INPUT.value("");
                                            _this._.ui.EXPRESSION.val("");
                                        }
                                        /* mở popup */
                                        _this._.ui.ConfigWinExpression.title("Đặt công thức cho cột: " + item.COLUMN_NAME + " - " + item.TITLE);
                                        _this._.ui.ConfigWinExpression.open().center();
                                    }
                                },
                                title: "Công thức",
                                width: 100
                            },
                            { field: "DEFAULT_VALUE", title: "Default", width: 100 },
                            { field: "MIN_L", title: "Min value", width: 100 },
                            { field: "MAX_L", title: "Max value", width: 100 },
                            {
                                field: "IS_PRIMARY_KEY", title: "Primary key", width: 85, attributes: { class: "TextAlignCenter" },
                                template: '<input type="checkbox" #= IS_PRIMARY_KEY ? "checked=checked" : "" # disabled="disabled" ></input>'
                            },
                            {
                                field: "REQUIRE", title: "Require", width: 85, attributes: { class: "TextAlignCenter" },
                                template: '<input type="checkbox" #= REQUIRE ? "checked=checked" : "" # disabled="disabled" ></input>'
                            },
                        ],
                        dataBinding: function () {
                            record = (this.dataSource.page() - 1) * this.dataSource.pageSize();
                        },
                        edit: function (e) {
                            let field = e.container.find("input").attr("name");
                            if (e.container.find("input").length > 1) {
                                for (var i = 0; i < e.container.find("input").length; i++) {
                                    field = $(e.container.find("input")[i]).attr("name");
                                    if (field != undefined && field != "" && field != null) {
                                        break;
                                    }
                                }
                            }
                            let itPr = e.sender.dataSource.data().find(x => x.IS_PRIMARY_KEY === 1 || x.IS_PRIMARY_KEY === true);
                            if (itPr !== undefined && field === "IS_PRIMARY_KEY") {
                                if (e.model.COLUMN_NAME !== itPr.COLUMN_NAME)
                                    _this.grid.closeCell();
                            }
                            if (field === "FIXCOLUMN") {
                                let it = e.sender.dataSource.data().filter(x => x.VISIBLE === 1 || x.VISIBLE === true);
                                if (it.length == 0)
                                    _this.grid.closeCell();
                            }
                        },
                    }).data("kendoGrid");
                $('#gridConfig' + this._._uid + ' div.k-grid-content').height($(window).height() - 200);
            }
        },
        Save: function (_this) {
            return function () {
                kendo.ui.progress($("#dl_config" + _this.index), true);
                $.ajax({
                    dataType: "json",
                    url: "/" + _this.Controller + "/SaveConfig",
                    data: { MENU_ID: _this.MenuId, ConfigSource: kendo.stringify(_this.Config.grid.dataSource.data()) },
                    type: "POST",
                    success: function (data, textStatus, jqXHR) {
                        if (data.Errors) {
                            var mgs = data.Errors.SERVER.errors[0];
                            kendo.ui.progress($("#dl_config" + _this.index), false);
                            alert(mgs);
                            return;
                        }
                        _this.Config.grid.saveChanges();
                        _this.sys.MODEL_SOURCE =
                            $.fn.mergebyid(data, _this.sys.MODEL_SOURCE, "PR_KEY");
                        _this.Source.Init();
                        if (_this.type === 'scheduler') {
                            _this.ui.scheduler.destroy();
                            $("#" + _this.scheduler.id).empty();
                            _this.ui.scheduler = null;
                            if (_this.DataSet === null) {
                                _this.Source.SetScheduler([]);
                            }
                            else {
                                _this.Source.SetScheduler(_this.DataSet[_this.TableName]);
                            }
                        }
                        else if (_this.type === 'gantt') {
                            _this.ui.gantt.destroy();
                            $("#" + _this.gantt.id).empty();
                            _this.ui.gantt = null;
                            if (_this.DataSet === null) {
                                _this.Source.SetGantt([]);
                            }
                            else {
                                _this.Source.SetGantt(_this.DataSet[_this.TableName]);
                            }
                        }
                        else if (_this.type === 'treelist') {
                            _this.ui.treelist.destroy();
                            $("#" + _this.treelist.id).empty();
                            _this.ui.treelist = null;
                            if (_this.DataSet === null) {
                                _this.Source.SetTreeList([]);
                            }
                            else {
                                _this.Source.SetTreeList(_this.DataSet[_this.TableName]);
                            }
                        }
                        else {
                            if (_this.ui.grid) {
                                _this.ui.grid.destroy();
                            }
                            $("#" + _this.grid.id).empty();
                            _this.ui.grid = null;
                            if (_this.DataSet === null) {
                                _this.Source.Set([]);
                            }
                            else {
                                _this.Source.Set(_this.DataSet[_this.TableName]);
                            }
                        }
                       
                        _this.Config.Close();
                        kendo.ui.progress($("#dl_config" + _this.index), false);
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                        kendo.ui.progress($("#dl_config" + _this.index), false);
                        alert(xhr.status);
                    }
                });
            }
        },
        CreadEditor: function (_this, idx, sourceFrom) {

            $(`#bind${_this._uid}`).append(`
                <div class="col-lg-5"><input id="from${_this.index}${idx}" style="margin: 2px 0;" /></div>
                 <div class="col-lg-5"><input id="to${_this.index}${idx}" style="margin: 2px 0;" /></div>
                <a id="del${_this.index}${idx}" data-idx="${idx}" class="col-lg-2" style="padding:7px 0;">- Xóa (Delete)</a>`
            );

            $(`#del${_this.index}${idx}`)
                .unbind()
                .click(function (a) {
                    let ind = $(a.currentTarget).data("idx");
                    let from = $(`#from${_this.index}${ind}`).data("kendoComboBox");
                    let to = $(`#to${_this.index}${ind}`).data("kendoComboBox");

                    from.destroy();
                    from.wrapper.remove();

                    to.destroy();
                    to.wrapper.remove();

                    $(`#del${_this.index}${ind}`).remove();
                });

            $(`#from${_this.index}${idx}`).kendoComboBox({
                value: "",
                filter: "contains",
                dataSource: sourceFrom,
                dataValueField: "ID",
                dataTextField: "NAME",
            }).data("kendoDropDownList");

            $(`#to${_this.index}${idx}`).kendoComboBox({
                value: "",
                filter: "contains",
                dataSource: _this.Source.Data(),
                dataValueField: "COLUMN_NAME",
                dataTextField: "TITLE",
            }).data("kendoDropDownList");
        },
    }
    Search = {
        _: this,
        Period: true,
        PeriodType: "",
        Add: function () {
            return ``;
        },
        Html: function () {
            let str = `<div id='dl_Search${this._.index}' style='display: none;'>
                            <div class="Condittion col">
                                ${this.Period ? `
                                    <div class="row form-group mb-5px">
                                        <label id="lblYear" class="col-lg-4 col-xs-12" tkey="lblYear">Năm</label>
                                        <div class="col-lg-8 col-xs-12">
                                            <input id="Year${this._.index}" class="w-100 w-100p" data-bind="value: year${this._.index}" />
                                        </div>
                                    </div>
                                    <div class="row form-group col-bn col-bb mb-5px">
                                        <label id="lblDataPeriod" class="col-lg-4 col-xs-12" tkey="lblDataPeriod">Kỳ dữ liệu</label>
                                        <div class="col-lg-8 col-xs-12">
                                            <input id="Period${this._.index}" class="w-100 w-100p" data-bind="value: period${this._.index}" />
                                        </div>
                                    </div>
                                    <div class="row form-group col-bn col-bb mb-5px">
                                        <label id="lblFromDate" class="col-lg-4 col-xs-12" tkey="lblFromDate">Từ ngày</label>
                                        <div class="col-lg-8 col-xs-12">
                                            <input id="From${this._.index}" class="w-100 w-100p" data-bind="value: fromDate${this._.index}" />
                                        </div>
                                    </div>
                                    <div class="row form-group col-bn col-bb mb-5px">
                                        <label id="lblToDate" class="col-lg-4 col-xs-12" tkey="lblToDate">Đến ngày</label>
                                        <div class="col-lg-8 col-xs-12">
                                            <input id="Thru${this._.index}" class="w-100 w-100p" data-bind="value: thruDate${this._.index}" />
                                        </div>
                                    </div>
                                    ` : ``
                }
                                ${this.Add()}
                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="form-group col-bn ov-a">
                                            <button id="btnSearchExe${this._.index}" tkey="btn_Search" data-role="button" class="k-button button-search pull-right m-t-15">Tìm kiếm</button>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    `;
            return str;
        },
        Open: function () {
            window.history.replaceState({}, document.title, window.location.pathname);
            if (this._.ui.dl_Search)
                this._.ui.dl_Search.open().center();
        },
        Close: function () {
            this._.ui.dl_Search.close()
        },
        Dialog: function () {
            let _this = this;
            if ($("#dl_Search" + this._.index).length === 0) {
                $("#" + this._.datalist.id).after(this.Html());
                kendo.bind(this._.bindid, window[this._.model]);
            }
            if (!this._.ui.dl_Search) {
                this._.ui.dl_Search =
                    $(`#dl_Search${this._.index}`).kendoWindow({
                        visible: false,
                        title: TextKey("lbl_Search_title"),
                        actions: ["close"],
                        width: 400,
                        height: "auto",
                        modal: true,
                        resizable: false,
                    }).data("kendoWindow");
            }
            if (this.Period) {
                if (!this._.ui.year) {
                    this._.ui.year =
                        $(`#Year${this._.index}`)
                            .kendoDatePicker({
                                start: "decade",
                                depth: "decade",
                                format: "yyyy",
                                change: function (e) {
                                    let value = this.value();
                                    let PeriodSource = _this.GetPeriod(value.getFullYear());
                                    _this._.ui.period.setDataSource(PeriodSource);
                                    if (e.sender.options.period === "full") {
                                        _this._.ui.period.dataSource.filter({});
                                    }
                                    else {
                                        _this._.ui.period.dataSource.filter({ field: 'GROUP', operator: 'eq', value: e.sender.options.period });
                                    }
                                    _this._.ui.period.listView.setDSFilter(_this._.ui.period.dataSource.filter());
                                    if (e.sender.options.period === "d") {
                                        _this._.ui.period.value(1);
                                        _this._.ui.period.trigger("change");
                                        _this._.ui.fromDate.value(Source[i].FROM_DATE, value);
                                        _this._.ui.thruDate.value(Source[i].THRU_DATE, value);
                                    }
                                    else if (e.sender.options.period === "m") {
                                        _this._.ui.period.value(value.getMonth() + 9);
                                        _this._.ui.period.trigger("change");
                                    }
                                    else if (e.sender.options.period === "q") {
                                        _this._.ui.period.value(3);
                                        _this._.ui.period.trigger("change");
                                    }
                                    else if (e.sender.options.period === "h") {
                                        _this._.ui.period.value(7);
                                        _this._.ui.period.trigger("change");
                                    }
                                    else if (e.sender.options.period === "y") {
                                        _this._.ui.period.value(2);
                                        _this._.ui.period.trigger("change");
                                    }
                                    else if (e.sender.options.period === "full") {
                                        let oldperiod = _this._.ui.period.value();
                                        if (oldperiod !== undefined && oldperiod !== null && oldperiod !== "") {
                                            _this._.ui.period.value(oldperiod);
                                        }
                                        else {
                                            _this._.ui.period.value(1);
                                           
                                        }
                                        _this._.ui.period.trigger("change");
                                    }
                                }
                            })
                            .data("kendoDatePicker");
                    if (this._.ui.year)
                        $(this._.ui.year.wrapper).closest(".form-group").hide();
                }
                if (!this._.ui.period) {
                    this._.ui.period =
                        $(`#Period${this._.index}`)
                            .kendoDropDownList({
                                valuePrimitive: true,
                                dataSource: this.GetPeriod(),
                                dataValueField: "LIST_ORDER",
                                dataTextField: "QNAME",
                                change: function (e) {
                                    let data = e.sender.dataItem(e.sender.select());
                                    if (data && data.LIST_ORDER) {
                                        e.sender.value(data.LIST_ORDER);
                                        e.sender.text(data.QNAME);
                                        let Source = e.sender.dataSource.data();
                                        let LIST_ORDER = Number(data.LIST_ORDER);
                                        for (var i = 0; i < Source.length; i++) {
                                            if (Source[i].LIST_ORDER === LIST_ORDER) {
                                                if (LIST_ORDER === 1 && window[_this._.model]["fromDate" + _this._.index] && window[_this._.model]["thruDate" + _this._.index]) {
                                                    _this._.ui.fromDate.value(window[_this._.model]["fromDate" + _this._.index]);
                                                    _this._.ui.fromDate.trigger("change");
                                                    _this._.ui.thruDate.value(window[_this._.model]["thruDate" + _this._.index]);
                                                    _this._.ui.thruDate.trigger("change");
                                                }
                                                else {
                                                    _this._.ui.fromDate.value(Source[i].FROM_DATE);
                                                    _this._.ui.fromDate.trigger("change");
                                                    _this._.ui.thruDate.value(Source[i].THRU_DATE);
                                                    _this._.ui.thruDate.trigger("change");
                                                }

                                                break;
                                            }
                                        }
                                        if (data["LIST_ORDER"] != 1) {
                                            _this._.ui.fromDate.enable(false);
                                            _this._.ui.thruDate.enable(false);
                                        }
                                        else {
                                            _this._.ui.fromDate.enable();
                                            _this._.ui.thruDate.enable();
                                            return;
                                        }
                                    }

                                }
                            }).data("kendoDropDownList");
                }
                if (!this._.ui.fromDate) {
                    this._.ui.fromDate =
                        $(`#From${this._.index}`).kendoDatePicker({ format: this._.sysdefault.date }).data("kendoDatePicker");
                }
                if (!this._.ui.thruDate) {
                    this._.ui.thruDate =
                        $(`#Thru${this._.index}`).kendoDatePicker({ format: this._.sysdefault.date }).data("kendoDatePicker");
                }
                if (this._.Toolbar.Period) {
                    /*this._.ui.period.trigger("change");*/
                }
                else {
                    if (this._.ui.period)
                        $(this._.ui.period.wrapper).closest(".form-group").hide();
                    if (this._.ui.fromDate)
                        $(this._.ui.fromDate.wrapper).closest(".form-group").hide();
                    if (this._.ui.thruDate)
                        $(this._.ui.thruDate.wrapper).closest(".form-group").hide();
                }
                if (this._.ui.period) {
                    this._.ui.period.trigger("change");
                }
                if (this.PeriodType != "") {
                    this.SetPeriod(this.PeriodType)
                }
            }
            if (!this._.ui.btnSearchExe) {
                this._.ui.btnSearchExe = $("#btnSearchExe" + this._.index);
                this._.ui.btnSearchExe
                    .click({ _this: this }, function () {
                        _this._.Read.Execute();
                        _this.Close();
                    });
            }

        },
        GetPeriod: function (year) {
            let datecheck = PeriodEnd(new Date(), this._.Period.Start);
            year = (typeof year === 'number' && year >= 1900 && year <= 10000) ? year : datecheck.getFullYear();
            let PeriodSource = [];
            let ALL_YEAR = new Date(year + 1, 0, 1);
            ALL_YEAR.setDate(ALL_YEAR.getDate() - 1);
            let QYI = new Date(year, 3, 1);
            QYI.setDate(QYI.getDate() - 1);
            let QYII = new Date(year, 6, 1);
            QYII.setDate(QYII.getDate() - 1);
            let QYIII = new Date(year, 9, 1);
            QYIII.setDate(QYIII.getDate() - 1);
            let QYIV = new Date(year + 1, 0, 1);
            QYIV.setDate(QYIV.getDate() - 1);
            let F_SIX_MONTH = new Date(year, 6, 1);
            F_SIX_MONTH.setDate(F_SIX_MONTH.getDate() - 1);
            let L_SIX_MONTH = new Date(year + 1, 0, 1);
            L_SIX_MONTH.setDate(L_SIX_MONTH.getDate() - 1);
            PeriodSource.push({ LIST_ORDER: 1, QNAME: TextKey("FORM_TO"), FROM_DATE: new Date(), THRU_DATE: new Date(), GROUP: "d" });
            PeriodSource.push({ LIST_ORDER: 2, QNAME: TextKey("ALL_YEAR") + " " + year, FROM_DATE: this.StartPeriod(new Date(year, 0, 1)), THRU_DATE: this.EndPeriod(ALL_YEAR), GROUP: "y" });
            PeriodSource.push({ LIST_ORDER: 3, QNAME: TextKey("QYI") + " " + year, FROM_DATE: this.StartPeriod(new Date(year, 0, 1)), THRU_DATE: this.EndPeriod(QYI), GROUP: "q" });
            PeriodSource.push({ LIST_ORDER: 4, QNAME: TextKey("QYII") + " " + year, FROM_DATE: this.StartPeriod(new Date(year, 3, 1)), THRU_DATE: this.EndPeriod(QYII), GROUP: "q" });
            PeriodSource.push({ LIST_ORDER: 5, QNAME: TextKey("QYIII") + " " + year, FROM_DATE: this.StartPeriod(new Date(year, 6, 1)), THRU_DATE: this.EndPeriod(QYIII), GROUP: "q" });
            PeriodSource.push({ LIST_ORDER: 6, QNAME: TextKey("QYIV") + " " + year, FROM_DATE: this.StartPeriod(new Date(year, 9, 1)), THRU_DATE: this.EndPeriod(QYIV), GROUP: "q" });
            PeriodSource.push({ LIST_ORDER: 7, QNAME: TextKey("F_SIX_MONTH") + " " + year, FROM_DATE: this.StartPeriod(new Date(year, 0, 1)), THRU_DATE: this.EndPeriod(F_SIX_MONTH), GROUP: "h" });
            PeriodSource.push({ LIST_ORDER: 8, QNAME: TextKey("L_SIX_MONTH") + " " + year, FROM_DATE: this.StartPeriod(new Date(year, 6, 1)), THRU_DATE: this.EndPeriod(L_SIX_MONTH), GROUP: "h" });
            for (let i = 1; i <= 12; i++) {
                let StartDate = new Date(year, i - 1, 1);
                let EndDate = new Date(year, i, 1);

                if (i === 12) {
                    EndDate = new Date(year + 1, 0, 1);
                    EndDate.setDate(EndDate.getDate() - 1);
                }
                else {
                    EndDate = new Date(year, i, 1);
                    EndDate.setDate(EndDate.getDate() - 1);
                }

                PeriodSource.push({ LIST_ORDER: i + 8, QNAME: TextKey("MONTH_" + i) + " - " + year, FROM_DATE: this.StartPeriod(StartDate), THRU_DATE: this.EndPeriod(EndDate), GROUP: "m" });
            }
            return PeriodSource;
        },
        SetPeriod: function (group) {
            $(this._.ui.year.wrapper).closest(".form-group").hide();
            $(this._.ui.period.wrapper).closest(".form-group").hide();
            $(this._.ui.fromDate.wrapper).closest(".form-group").hide();
            $(this._.ui.thruDate.wrapper).closest(".form-group").hide();
            let l = localStorage.getItem("lang");
            if (group === "d") {
                $("#lblYear").text((l === "vi" || l === "VN") ? "Ngày " : "Day ");
                $(this._.ui.year.wrapper).closest(".form-group").show();
                this._.ui.year.setOptions({ start: "month", depth: "month", format: (l === "vi") ? "dd/MM/yyyy" : "MM/dd/yyyy", period: group });
                this._.ui.year.value(new Date());
                this._.ui.period.dataSource.filter({ field: 'GROUP', operator: 'eq', value: group });
                this._.ui.period.listView.setDSFilter(this._.ui.period.dataSource.filter());
                this._.ui.period.value(1);
                this._.ui.period.trigger("change");
                this._.ui.year.trigger("change");
            }
            else if (group === "m") {
                /* Năm dữ liệu */
                $("#lblYear").text((l === "vi" || l === "VN") ? "Năm " : "Year ");
                $(this._.ui.year.wrapper).closest(".form-group").show();
                this._.ui.year.setOptions({ start: "decade", depth: "decade", format: "yyyy", period: group });
                this._.ui.year.value(new Date());
                /* Kỳ dữ liệu */
                $(this._.ui.period.wrapper).closest(".form-group").show();
                this._.ui.period.dataSource.filter({ field: 'GROUP', operator: 'eq', value: group });
                this._.ui.period.listView.setDSFilter(this._.ui.period.dataSource.filter());
                this._.ui.period.value(new Date().getMonth() + 9);
                this._.ui.period.trigger("change");
            }
            else if (group === "q") {
                $("#lblYear").text((l === "vi" || l === "VN") ? "Năm " : "Year ");
                $(this._.ui.year.wrapper).closest(".form-group").show();
                $(this._.ui.period.wrapper).closest(".form-group").show();
                this._.ui.year.setOptions({ start: "decade", depth: "decade", format: "yyyy", period: group });
                this._.ui.period.dataSource.filter({ field: 'GROUP', operator: 'eq', value: group });
                this._.ui.period.listView.setDSFilter(this._.ui.period.dataSource.filter());
                this._.ui.period.value(3);
                this._.ui.period.trigger("change");
            }
            else if (group === "h") {
                $("#lblYear").text((l === "vi" || l === "VN") ? "Năm " : "Year ");
                $(this._.ui.year.wrapper).closest(".form-group").show();
                $(this._.ui.period.wrapper).closest(".form-group").show();
                this._.ui.year.setOptions({ start: "decade", depth: "decade", format: "yyyy", period: group });
                this._.ui.period.dataSource.filter({ field: 'GROUP', operator: 'eq', value: group });
                this._.ui.period.listView.setDSFilter(this._.ui.period.dataSource.filter());
                this._.ui.period.value(7);
                this._.ui.period.trigger("change");
            }
            else if (group === "y") {
                $("#lblYear").text((l === "vi" || l === "VN") ? "Năm " : "Year ");
                $(this._.ui.year.wrapper).closest(".form-group").show();
                $(this._.ui.period.wrapper).closest(".form-group").show();
                this._.ui.year.setOptions({ start: "decade", depth: "decade", format: "yyyy", period: group });
                this._.ui.period.dataSource.filter({ field: 'GROUP', operator: 'eq', value: group });
                this._.ui.period.listView.setDSFilter(this._.ui.period.dataSource.filter());
                this._.ui.period.value(2);
                this._.ui.period.trigger("change");
            }
            else if (group === "full") {
                $(this._.ui.year.wrapper).closest(".form-group").show();
                $(this._.ui.period.wrapper).closest(".form-group").show();
                $(this._.ui.fromDate.wrapper).closest(".form-group").show();
                $(this._.ui.thruDate.wrapper).closest(".form-group").show();

                /* Năm dữ liệu */
                $("#lblYear").text((l === "vi" || l === "VN") ? "Năm " : "Year ");
                $(this._.ui.year.wrapper).closest(".form-group").show();
                this._.ui.year.setOptions({ start: "decade", depth: "decade", format: "yyyy", period: group });
                this._.ui.year.value(new Date());
                /* Kỳ dữ liệu */
                $(this._.ui.period.wrapper).closest(".form-group").show();
                this._.ui.period.dataSource.filter({});
                this._.ui.period.listView.setDSFilter(this._.ui.period.dataSource.filter());
                this._.ui.period.value(new Date().getMonth() + 9);
                this._.ui.period.trigger("change");
            }
        },
        StartPeriod: function (date) {
            if (!this._.Period.toggle || this._.Period.Start == 1) {
                return new Date(date.getFullYear(), date.getMonth(), 1);
            }
            else {
                return new Date(date.getFullYear(), date.getMonth() - 1, this._.Period.Start);
            }
        },
        EndPeriod: function (date) {
            let Math = null;
            if (!this._.Period.toggle || this._.Period.Start == 1) {
                Math = (date.getMonth() == 11) ? (new Date(date.getFullYear() + 1, 0, 1)) : (new Date(date.getFullYear(), date.getMonth() + 1, 1));
                Math.setDate(Math.getDate() - 1);
            }
            else {
                Math = new Date(date.getFullYear(), date.getMonth(), this._.Period.Start);
                Math.setDate(Math.getDate() - 1);
            }
            return Math;
        },
    }
    ChatBox = {
        _: this,
        id: () => { return "chatbox" + this.index; },
        idChatBox: () => { return "dl_chatbox" + this.index; },
        idToolbar: () => {
            return "ChatBoxToolbar" + this.index;
        },
        idChatRoom: () => { return "dl_ChatRoom" + this.index; },
        Members: [],
        MemberCols: ["EMPLOYEE_ID"],
        dataRow: [],
        isNew: false,
        visible: false,
        minWidth: 380,
        width: function () {
            if (kendo.support.mobileOS || $(window).width() < 768)
                return $(window).width() - 21;
            else 
                return this.minWidth;
        },
        minHeight: "auto",
        height: function () {
            return this.minHeight;
        },
        modal: false,
        resizable: false,
        title: "",
        actions: ["Minimize", "Close"],
        position: { top: "10%", left: "70%" },
        /*ToolBarItem: function (Item) {
            return Item;
        },*/
        toolbar: {
            _: this,
            buttons: [
                { name: "onNotify", iconClass: "fa fa-bell", attr: { id:() => { return "onNotify" + this.index; }, "style": "color :green;" } },
                { name: "offNotify", iconClass: "fa fa-bell-slash", attr: { id: () => { return "offNotify" + this.index; }, "style": "color :red;" } },
                { name: "roomSetting", iconClass: "k-icon k-i-tell-a-friend", attr: { id: () => { return "roomSetting" + this.index; }, "style": "" } },
            ],
            onNotify: function (e) {
                let that = this._.ChatBox;
                that.Message.ToggleNotify("Allowed");
                $('#onNotify' + this._.index).hide();
                $('#offNotify' + this._.index).show();
            },
            offNotify: function (e) {
                let that = this._.ChatBox;
                that.Message.ToggleNotify("Denied");
                $('#onNotify' + this._.index).show();
                $('#offNotify' + this._.index).hide();
            },
            roomSetting: function (e) {
                let that = this._.ChatBox;
                if (that.dataRow) {
                    that.Room.Set(that.dataRow);
                }
                if (that._.ui.ChatBox && that._.ui.ChatBox.DataSet) {
                    let dataset = that._.ui.ChatBox.DataSet;
                    if (dataset.MESSAGE_CONVERSATION) {
                        const rooms = dataset.MESSAGE_CONVERSATION;
                        if (rooms.length > 0) {
                            const room_name = rooms[0].CONVERSATION_NAME;
                            that._.ui.room_name.value(room_name);
                        }

                    }
                }
                let listmen
                ////Xét control theo quyền
                if (sessionStorage.EMPLOYEE_ID == that._.ui.room_owner_id.value() || that.Members.indexOf(sessionStorage.EMPLOYEE_ID) != -1) {
                    that._.ui.room_owner_id.enable(true);
                    that._.ui.members_id.enable(true);
                    that._.ui.room_name.enable(true);
                    that._.ui.btnSaveRoom.enable(true);
                }
                else {
                    that._.ui.room_owner_id.enable(false);
                    that._.ui.members_id.enable(false);
                    that._.ui.room_name.enable(false);
                    that._.ui.btnSaveRoom.enable(false);
                }
                that._.ui.dl_ChatRoom.open().center();
            },
        },
        Dialog: function () {
            let that = this;
            if (!this._.ui.dl_ChatRoom) {
                if ($("#" + this.idChatRoom()).length === 0) {
                    $(`#${this._.pageid}`).append(`
                        <div id="${this.idChatRoom()}" style="display:none;padding: 15px;">
                            <div class="row">
                                <label tkey="lbl_RoomOwner" class="col-md-12 col-12 col-xs-12">Room Owner</label>
                                <div class="col-12 col-md-12 col-xs-12" style="margin-bottom:15px;">
                                    <input id="room_owner_id${this._.index}" style ="width:100%" />
                                </div>
                                <label tkey="lbl_ListMembers" class="col-md-12 col-12 col-xs-12">Members</label>
                                <div class="col-12 col-md-12 col-xs-12" style="margin-bottom:15px;">
                                    <input id="members_id${this._.index}" style = "width:100%" />
                                </div>
                                <label tkey="lbl_RoomName" class="col-md-12 col-12 col-xs-12">Room Name</label>
                                <div class="col-md-12 col-12 col-xs-12" style="margin-bottom:15px;">
                                    <input id="room_name${this._.index}" class="k-textbox" style ="width:100%" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12">
                                    <button id="btnSaveRoom${this._.index}" class="pull-right" style="margin-bottom:15px;"><i class="k-icon k-i-save">
                                        </i><span tkey="btnSaveRoom">Save</span>
                                    </button>
                                </div>
                            </div>
                        </div>
                    `);
                }
                this._.ui.dl_ChatRoom = $("#" + this.idChatRoom()).kendoWindow({
                    modal: true,
                    width: (kendo.support.mobileOS || $(window).width() < 768) ? ($(window).width() - 21) : 650,
                    height: "auto",
                    actions: ["Close"],
                    visible: false,
                    resizable: false,
                    title: $('#lbl_InitalChatBox').text(),
                }).data("kendoWindow");
            }
            if (!this._.ui.dl_ChatBox) {
                if ($("#" + this.idChatBox()).length === 0) {
                    $(`#${this._.pageid}`).append(`
                        <div id="${this.idChatBox()}" style="display:none;padding: 0 0;border-color: transparent;">
                            <div>
                                <!--<div id="${this.idToolbar()}" class=""></div>-->
								<div id="${this.id()}" class="" style="border-color: transparent"></div>
                            </div>
                        </div>
                    `);
                }
                this._.ui.dl_ChatBox = $("#" + this.idChatBox()).kendoWindow({
                    modal: this.modal,
                    width: this.width(),
                    height: this.height(),
                    actions: this.actions,
                    visible: this.visible,
                    resizable: this.resizable,
                    position: this.position,
                    title: $('#lbl_ChatBox').text(),
                    close: function () {}
                }).data("kendoWindow");
            }
            /*
            if (!this._.ui.ChatBoxToolbar) {
                let Items = [
                    {
                        id: "btnMembersChat" + this._.index, type: "button", text: "Thành viên", attributes: { "class": "buttonToolbar", "style": "width:auto;", "tkey": "btnMembersChat" + this._.index }, icon: "tell-a-friend", overflow: "auto",
                        click: function (e) {
                            if (that.dataRow) {
                                that.Room.Set(that.dataRow);
                            }
                            if (that._.ui.ChatBox && that._.ui.ChatBox.DataSet) {
                                let dataset = that._.ui.ChatBox.DataSet;
                                if (dataset.MESSAGE_CONVERSATION) {
                                    const rooms = dataset.MESSAGE_CONVERSATION;
                                    if (rooms.length > 0) {
                                        const room_name = rooms[0].CONVERSATION_NAME;
                                        that._.ui.room_name.value(room_name);
                                    }
                                    
                                }
                            }
                            ////Xét control theo quyền
                            if (sessionStorage.EMPLOYEE_ID == that._.ui.room_owner_id.value()) {
                                that._.ui.room_owner_id.enable(true);
                                that._.ui.members_id.enable(true);
                                that._.ui.room_name.enable(true);
                                that._.ui.btnSaveRoom.enable(true);
                            }
                            else {
                                that._.ui.room_owner_id.enable(false);
                                that._.ui.members_id.enable(false);
                                that._.ui.room_name.enable(false);
                                that._.ui.btnSaveRoom.enable(false);
                            }
                            that._.ui.dl_ChatRoom.open().center();
                        }
                }];
                this._.ui.ChatBoxToolbar = $("#" + this.idToolbar()).kendoToolBar({ items: this.ToolBarItem(Items) }).data("kendoToolBar");
            }
            */
            if (!this._.ui.ChatBox) {
                this._.ui.ChatBox =
                    $("#" + this.id()).kendoChat({
                        toolbar: {
                            animation: {
                                collapse: {
                                    effects: "expandVertical fadeIn",
                                    duration: 500
                                },
                                expand: {
                                    effects: "expandVertical fadeIn",
                                    duration: 500
                                }
                            },
                            toggleable: true,
                            scrollable: true,
                            buttons: this.toolbar.buttons,
                        },
                        toolClick: function (ev) {
                            Execute(that.toolbar, ev.name, ev);
                        },
                        messages: {
                            toggleButton: "Setting"
                        },
                        width: this.width(),
                        height: 400,
                    }).data("kendoChat");

                this._.ui.ChatBox.bind("sendMessage", function (e) {
                    that.Message.Send(e);
                });
                this._.ui.ChatBox.bind("typingStart", function (e) {
                    if (this.DataSet && this.DataSet.MESSAGE_CONVERSATION.length > 0) {
                        let ArrayMember = [].Only(this.DataSet.MESSAGE_CONVERSATION[0].LIST_PARTICIPANTS);
                        let receiver = ArrayMember.filter(x => x !== sessionStorage.EMPLOYEE_ID);
                        ftsvn.server.userTypingStart(sessionStorage.EMPLOYEE_ID, that._.name, receiver.join());
                    }
                });
                this._.ui.ChatBox.bind("typingEnd", function (e) {
                    if (this.DataSet && this.messageBox.input[0].value == "" && this.DataSet.MESSAGE_CONVERSATION.length > 0) {
                        let ArrayMember = [].Only(this.DataSet.MESSAGE_CONVERSATION[0].LIST_PARTICIPANTS);
                        let receiver = ArrayMember.filter(x => x !== sessionStorage.EMPLOYEE_ID);
                        ftsvn.server.userTypingEnd(sessionStorage.EMPLOYEE_ID, that._.name, receiver.join());
                    }
                });
            }
            if (!this._.ui.ChatBadge) {
                const idChatBadge = "ChatBadge" + this._.index;
                if ($("#" + idChatBadge).length == 0) {
                    $('#' + this._.ToolbarEdit.ChatBox.id).append(`&nbsp;<span id ="${idChatBadge}">0</span>`)
                }
                this._.ui.ChatBadge = $("#" + idChatBadge).kendoBadge({ themeColor: 'info', shape: 'rounded' }).data("kendoBadge");
            }
            if (!this._.ui.room_owner_id) {
                this._.ui.room_owner_id = $("#room_owner_id" + this._.index).kendoDropDownList({
                    filter: "contains",
                    optionLabel: "...",
                    valuePrimitive: true,
                    dataSource: [],
                    dataTextField: "EMPLOYEE_NAME",
                    dataValueField: "EMPLOYEE_ID",
                    template: "#= EMPLOYEE_ID # - #= EMPLOYEE_NAME #",
                    valueTemplate: "#= EMPLOYEE_ID # - #= EMPLOYEE_NAME #",  
                }).data("kendoDropDownList");
            }
            if (!this._.ui.members_id) {
                this._.ui.members_id = $("#members_id" + this._.index).kendoMultiSelect({
                    autoClose: false,
                    filter: "contains",
                    placeholder: "...",
                    filtering: function (e) {
                        if (e.filter) {
                            let value = e.filter.value;
                            let newFilter = {
                                filters: [
                                    { field: "EMPLOYEE_ID", operator: "contains", value: value },
                                    { field: "EMPLOYEE_NAME", operator: "contains", value: value },
                                    { field: "PR_ORGANIZATION_NAME", operator: "contains", value: value },
                                ],
                                logic: "or"
                            }
                            e.sender.dataSource.filter(newFilter)
                            e.preventDefault()
                        }
                        e.preventDefault()
                    },
                    valuePrimitive: true,
                    dataSource: {
                        transport: {
                            read: {
                                dataType: "json",
                                url: `/ChatBox/GetMembers`,
                                data: function () {
                                    return {
                                        employee_ids: sessionStorage.EMPLOYEE_ID,
                                    };
                                }
                            }
                        },
                        schema: {
                            data: "HR_EMPLOYEE_INFO"
                        }
                    },
                    dataValueField: "EMPLOYEE_ID",
                    dataTextField: "EMPLOYEE_NAME",
                    itemTemplate: "#= EMPLOYEE_ID # - #= EMPLOYEE_NAME # - #= PR_ORGANIZATION_NAME #",
                    tagTemplate: "#= EMPLOYEE_ID # - #= EMPLOYEE_NAME #",
                    change: function (e) {
                        that.Members = this.value();
                        that._.ui.members_id.value(that.Members);
                        /* tạo Source cho combobox chủ phòng chat */
                        const sourceOwner = e.sender.dataSource.data().filter(x => that.Members.indexOf(x.EMPLOYEE_ID) != -1);
                        that._.ui.room_owner_id.setDataSource(sourceOwner);
                    }
                }).data("kendoMultiSelect");
            }
            if (!this._.ui.room_name) {
                this._.ui.room_name = $("#room_name" + this._.index).kendoTextBox({
                    placeholder: "Enter the name..."
                }).data("kendoTextBox");
            }
            if (!this._.ui.btnSaveRoom) {
                this._.ui.btnSaveRoom = $("#btnSaveRoom" + this._.index).kendoButton({
                    click: function (e) {
                        if (that._.ui.ChatBox.isNew)
                            that.Room.Add(e);
                        else
                            that.Room.Edit(e);
                    }
                }).data("kendoButton");
            }
            //this.Form();
        },
        Rules: function () {
            let d = $.Deferred();
            let that = this;
            let dataItem = null;
            let tr = this._.Source.GetSelect();
            if (tr.length == 0 || tr.length > 1) {
                if (window[that._.model].get(that._.row) != null) {
                    dataItem = window[that._.model].get(that._.row);
                }
                else {
                    this._.ui.Notification.warning($("#lbl_only_must_select_1_row").text());
                    d.reject(false);
                }
            }
            if (this._.FlagNew) {
                this._.ui.Notification.warning($("#msg_save_data_first").text());
                d.reject(false);
            }
            if (dataItem == null) {
                dataItem = this._.Source.GetDataItem(tr);
            }
            this.dataRow = dataItem;
            if (!this._.ui.ChatBox.isNew && dataItem != null && this._.ui.ChatBox.DataSet && dataItem.PR_KEY == this._.ui.ChatBox.DataSet.MESSAGE_CONVERSATION[0].FR_KEY_JOB_TRANSACTION) {
                if (kendo.support.mobileOS || $(window).width() < 768) {
                    this._.ui.dl_ChatBox.open().center();
                }
                else {
                    this._.ui.dl_ChatBox.open();
                }
                this._.ui.ChatBadge.text(0);
                d.resolve(null);
            }
            else {
                this._.ui.ChatBox.view.list.empty();
            }
            d.resolve(dataItem);

            return d.promise();
        },
        Room: {
            _: this,
            Get: function (dataItem) {
                let that = this._.ChatBox;
                //Check xem đơn này đã có Room chat chưa
                return new Promise(function (resolve, reject) {
                    that.Progress(true);
                    $.ajax({
                        type: "GET",
                        headers: { 'MENU_ID': that.MenuId },
                        url: "/ChatBox/GetRoom",
                        contentType: "application/json; charset=utf-8",
                        dataType: 'json',
                        data: {
                            employee_id: sessionStorage.EMPLOYEE_ID,
                            fr_key_job_transaction: dataItem.PR_KEY
                        }
                    })
                    .done(function (ex) {
                        that.Progress(false);
                        resolve(ex);
                    })
                    .fail(function (ex) {
                        that.Progress(false);
                        reject(ex);
                    });
                });
            },
            Set: function (dataItem) {
                let that = this._.ChatBox;
                let sourceOwner = [];
                that.Members = [];
                if (this._.ui.ChatBox.isNew) {
                    /* Khi Tạo mới phòng chát */
                    that.MemberCols.forEach(function (col, idx) {
                        if (dataItem[col] != undefined && dataItem[col] != null && dataItem[col] != "") {
                            let stringPerson = dataItem[col];
                            let arrayPerson = dataItem[col].split(",");
                            arrayPerson.forEach((v) => {
                                if (v !== undefined && v !== null && that.Members.indexOf(v) == -1) {
                                    that.Members.push(v);
                                }
                            });
                            
                        }
                    })
                    if (that.Members.indexOf(sessionStorage.EMPLOYEE_ID) == -1) {
                        that.Members.push(sessionStorage.EMPLOYEE_ID);
                    }
                    sourceOwner = this._.ui.members_id.dataSource.data().filter(x => that.Members.indexOf(x.EMPLOYEE_ID) != -1);
                    this._.ui.room_owner_id.setDataSource(sourceOwner);
                    this._.ui.room_owner_id.value(sessionStorage.EMPLOYEE_ID);
                    this._.ui.members_id.value(that.Members);
                    this._.ui.room_name.value("");
                }
                else {
                    /* Khi phòng chát đã tồn tại */
                    if (this._.ui.ChatBox && this._.ui.ChatBox.DataSet) {
                        let dataset = this._.ui.ChatBox.DataSet;
                        if (dataset.MESSAGE_CONVERSATION) {
                            let rooms = dataset.MESSAGE_CONVERSATION;
                            if (rooms.length > 0) {
                                that.Members = [].Only(rooms[0].LIST_PARTICIPANTS);
                                sourceOwner = this._.ui.members_id.dataSource.data().filter(x => that.Members.indexOf(x.EMPLOYEE_ID) != -1);
                                this._.ui.room_owner_id.setDataSource(sourceOwner);
                                this._.ui.room_owner_id.value(rooms[0].EMPLOYEE_ID_HOST);
                                this._.ui.members_id.value(that.Members);
                                this._.ui.room_name.value(rooms[0].CONVERSATION_NAME);
                            }
                        }
                    }

                }
            },
            Add: async function (e) {
                let that = this._.ChatBox;
                let dataRow = this._.ChatBox.dataRow;
                that.Progress(true);
                try {
                    let Ex = await $.ajax({
                        type: "POST",
                        headers: { 'MENU_ID': this._.MenuId },
                        url: "/ChatBox/AddRoom",
                        dataType: 'json',
                        data: {
                            //xóa employee_id: sessionStorage.EMPLOYEE_ID,
                            fr_key_job_transaction: dataRow.PR_KEY,
                            job_tran_id: (this._.Job_Tran_Id) ? this._.Job_Tran_Id : "",
                            owner_id: this._.ui.room_owner_id.value(),
                            members: ",".JoinArray(this._.ui.members_id.value()),
                            room_name: this._.ui.room_name.value(),
                        }
                    });
                    that.Progress(false);
                    if (Ex.ID != 0) {
                        return this._.ui.Notification.error(Ex.MSG);
                    }
                    this._.ui.ChatBox.isNew = false;
                    this._.ui.dl_ChatRoom.close();
                    if (Ex.DATA && Ex.DATA.MESSAGE_CONVERSATION) {
                        this._.ui.ChatBox.DataSet = Ex.DATA;
                        let members = Ex.DATA.MESSAGE_PARTICIPANTS.filter(x => x.EMPLOYEE_ID == sessionStorage.EMPLOYEE_ID);
                        if (members.length > 0) {
                            let notice_status = members[0].NOTIFICATION_STATUS;
                            if (notice_status == "Allowed") {
                                $('.onNotify').hide();
                                $('.offNotify').show();
                            }
                            else {
                                $('.onNotify').show();
                                $('.offNotify').hide();
                            }
                        }
                    }
                    if (kendo.support.mobileOS || $(window).width() < 768) {
                        this._.ui.dl_ChatBox.open().center();
                    }
                    else {
                        this._.ui.dl_ChatBox.open();
                    }

                } catch (err) {
                    that.Progress(false);
                    console.log(err);
                }
            },
            Edit: async function (e) {
                let that = this._.ChatBox;
                //let dataRow = this._.ChatBox.dataRow;
                let room_id = "";
                let rooms = this._.ui.ChatBox.DataSet.MESSAGE_CONVERSATION;
                if (rooms.length > 0)
                    room_id = rooms[0].PR_KEY;

                that.Progress(true);
                try {
                    let Ex = await $.ajax({
                        type: "POST",
                        headers: { 'MENU_ID': that.MenuId },
                        url: "/ChatBox/EditRoom",
                        dataType: 'json',
                        data: {
                            room_id: room_id,
                            members_id: ",".JoinArray(this._.ui.members_id.value()),
                            room_owner_id: this._.ui.room_owner_id.value(),
                            room_name: this._.ui.room_name.value()
                        }
                    });
                    that.Progress(false);
                    if (Ex.ID != 0) {
                        return this._.ui.Notification.error(Ex.MSG);
                    }
                    this._.ui.ChatBox.isNew = false;
                    this._.ui.dl_ChatRoom.close();
                    if (Ex.DATA && Ex.DATA.MESSAGE_CONVERSATION) {
                        this._.ui.ChatBox.DataSet.MESSAGE_CONVERSATION = Ex.DATA.MESSAGE_CONVERSATION;
                        this._.ui.ChatBox.DataSet.MESSAGE_PARTICIPANTS = Ex.DATA.MESSAGE_PARTICIPANTS;
                        let members = Ex.DATA.MESSAGE_PARTICIPANTS.filter(x => x.EMPLOYEE_ID == sessionStorage.EMPLOYEE_ID);
                        if (members.length > 0) {
                            let notice_status = members[0].NOTIFICATION_STATUS;
                            if (notice_status == "Allowed") {
                                $('.onNotify').hide();
                                $('.offNotify').show();
                            }
                            else {
                                $('.onNotify').show();
                                $('.offNotify').hide();
                            }
                        }
                    }
                    if (kendo.support.mobileOS || $(window).width() < 768) {
                        this._.ui.dl_ChatBox.open().center();
                    }
                    else {
                        this._.ui.dl_ChatBox.open();
                    }
                    this._.ui.Notification.success(Ex.MSG);

                } catch (err) {
                    that.Progress(false);
                    console.log(err);
                }
            },
        },
        Message: {
            _: this,
            isFCM: false,
            Get: function (message_ids) {
                let that = this._.ChatBox;
                let isRead = false;
                if (that._.ui.dl_ChatBox._closing == undefined || that._.ui.dl_ChatBox._closing) {
                    that._.ui.ChatBadge.text(parseInt(that._.ui.ChatBadge._text) + 1);
                }
                else {
                    isRead = true;
                    that._.ui.ChatBadge.text(0);
                }
                if (that._.ui.ChatBox.DataSet != null && that._.ui.ChatBox.DataSet != undefined && !that._.ui.ChatBox.isNew) {
                    let d = $.Deferred();
                    let room_id = that._.ui.ChatBox.DataSet.MESSAGE_CONVERSATION[0].PR_KEY;
                    //Check xem đơn này đã có Room chat chưa
                    $.ajax({
                        type: "GET",
                        headers: { 'MENU_ID': this._.MenuId },
                        url: "/ChatBox/GetMessages",
                        dataType: 'json',
                        data: {
                            room_id: room_id,
                            message_ids: message_ids,
                            isRead: isRead
                        }
                    })
                    .done(function (Ex) {
                        if (Ex.ID != 0) {
                            return that._.ui.Notification.error(Ex.MSG);
                        }
                        if (Ex.DATA && Ex.DATA.MESSAGE_COLLECTION && Ex.DATA.MESSAGE_COLLECTION.length > 0) {
                            if (that._.ui.ChatBox.DataSet && that._.ui.ChatBox.DataSet.MESSAGE_COLLECTION) {
                                that._.ui.ChatBox.DataSet.MESSAGE_COLLECTION.push(Ex.DATA.MESSAGE_COLLECTION[0]);
                            }
                            that.Message.HideTyping(Ex.DATA.MESSAGE_COLLECTION[0].EMPLOYEE_ID);
                            that.Message.Render(Ex.DATA.MESSAGE_COLLECTION);
                        }

                        d.resolve(Ex);
                    })
                    .fail(function (x) {
                        d.reject(x);
                    });

                    return d.promise();
                }
            },
            Send: async function (e) {
                let d = $.Deferred();

                let that = this._.ChatBox;
                that.Progress(true);
                /* Danh sách phòng chat */
                let rooms = this._.ui.ChatBox.DataSet.MESSAGE_CONVERSATION;
                /* Mã đơn */
                let room_id = "";
                let fr_key_job_transaction = "";
                if (rooms.length > 0) {
                    room_id = rooms[0].PR_KEY;
                    fr_key_job_transaction = rooms[0].FR_KEY_JOB_TRANSACTION;
                }
                let Ex = await $.ajax({
                    type: "POST",
                    headers: { 'MENU_ID': this._.MenuId },
                    url: "/ChatBox/SendMessage",
                    dataType: 'json',
                    data: {
                        room_id: room_id,
                        messages: $.fn.Encode(e.text),
                        message_type: ""
                    }
                });
                that.Progress(false);
                if (Ex.ID != 0) {
                    this._.ui.Notification.error(Ex.MSG);
                    d.reject(Ex);
                }
                if (Ex.DATA && Ex.DATA.MESSAGE_COLLECTION.length > 0) {
                    if (!this._.ui.ChatBox.DataSet.MESSAGE_COLLECTION) {
                        this._.ui.ChatBox.DataSet.MESSAGE_COLLECTION = [];
                    }
                    this._.ui.ChatBox.DataSet.MESSAGE_COLLECTION.push(Ex.DATA.MESSAGE_COLLECTION[0]);
                    /* Mã tin nhắn */
                    const message_id = Ex.DATA.MESSAGE_COLLECTION[0].PR_KEY;
                    /* Lọc thành viên */
                    let findMember = that.Members.filter(x => x !== sessionStorage.EMPLOYEE_ID);
                    /* Người nhận tin */
                    let listReceiver = ",".JoinArray(findMember);
                    ftsvn.server.sendMessage(message_id, fr_key_job_transaction, this._.name, listReceiver);
                    /* Gửi thông báo FCM nếu sử dụng */
                    if (this.isFCM) this.SendFCM(Ex);

                    d.resolve(Ex);
                }
                else {
                    d.resolve(Ex);
                }

                return d.promise();
            },
            SendFCM: function (Ex) {
                let that = this._.ChatBox;
                const dataset = this._.ui.ChatBox.DataSet;
                /* Gửi thông báo FCM nếu sử dụng - Hàm cũ tín viết */
                $.post("/ChatBox/PushMessage_FCM",
                    {
                        message: dataset.MESSAGE_COLLECTION[0].MESSAGES,
                        conversation: kendo.stringify(dataset.MESSAGE_CONVERSATION),
                        participants: kendo.stringify(dataset.MESSAGE_PARTICIPANTS)
                    })
                    .done(function (Ex) {
                        //Send Success
                    })
                    .fail(function (ex) {
                        console.log(ex.status);
                    });
            },
            ToggleNotify: function (notify_status, member_status = "") {
                /* Bật tắt thông báo Allowed vs Denied */
                let that = this._.ChatBox;
                let dataset = this._.ui.ChatBox.DataSet;
                if (dataset.MESSAGE_CONVERSATION && dataset.MESSAGE_CONVERSATION.length > 0) {
                    let d = $.Deferred();
                    that.Progress(true);
                    $.ajax({
                        type: "POST",
                        headers: { 'MENU_ID': this._.MenuId },
                        url: "/ChatBox/ToggleNotify",
                        dataType: 'json',
                        data: {
                            room_id: dataset.MESSAGE_CONVERSATION[0].PR_KEY,
                            member_status: member_status,
                            notify_status: notify_status,
                        }
                    })
                    .done(function (Ex) {
                        that.Progress(false);
                        if (Ex.ID != 0) {
                            that._.ui.Notification.error(Ex.MSG);
                            d.reject(Ex);
                        }
                        that._.ui.Notification.success(Ex.MSG);
                        if (Ex.DATA && Ex.DATA.MESSAGE_CONVERSATION && Ex.DATA.MESSAGE_CONVERSATION.length > 0) {
                            that.Members = [].Only(Ex.DATA.MESSAGE_CONVERSATION[0].LIST_PARTICIPANTS);
                            that._.ui.ChatBox.DataSet.MESSAGE_CONVERSATION = Ex.DATA.MESSAGE_CONVERSATION;
                            that._.ui.ChatBox.DataSet.MESSAGE_PARTICIPANTS = Ex.DATA.MESSAGE_PARTICIPANTS;
                        }
                        d.resolve(Ex);
                    })
                    .fail(function (x) {
                        that.Progress(false);
                        d.reject(x);
                    });

                    return d.promise();
                }
            },
            Render: function (Messages) {
                let that = this._.ChatBox;
                that.Progress(true);
                if (Messages != undefined && Messages != null && Messages.length > 0) {
                    Messages.forEach(function (x, idx) {
                        var user = {
                            id: x.EMPLOYEE_ID,
                            name: x.EMPLOYEE_NAME,
                            iconUrl: ""
                        };
                        if (user.id == sessionStorage.EMPLOYEE_ID) {
                            if (x.MESSAGE_TYPE == "Deleted") {
                                that._.ui.ChatBox.renderMessage({
                                    text: $("#lbl_message_recall").text(),
                                    type: x.MESSAGE_TYPE,
                                    timestamp: new Date(x.CREATED_DATE),
                                }, that._.ui.ChatBox.getUser());
                            }
                            else {
                                that._.ui.ChatBox.renderMessage({
                                    text: $.fn.Decode(x.MESSAGES),
                                    type: x.MESSAGE_TYPE,
                                    timestamp: new Date(x.CREATED_DATE),
                                }, that._.ui.ChatBox.getUser());
                            }
                        }
                        else {
                            //xóa that._.ui.ChatBox.clearUserTypingIndicator(user);
                            that._.ui.ChatBox.renderMessage({
                                type: x.MESSAGE_TYPE,
                                text: $.fn.Decode(x.MESSAGES),
                                timestamp: new Date(x.CREATED_DATE),
                            }, user);
                        }
                    });
                }
                that.Progress(false);
            },
            Unread: function (key_job) {
                let d = $.Deferred();
                let that = this._.ChatBox;
                that.Progress(true);
                $.ajax({
                    type: "GET",
                    headers: { 'MENU_ID': this._.MenuId },
                    url: "/ChatBox/GetUnread",
                    dataType: 'json',
                    data: { key_job: key_job }
                })
                .done(function (data) {
                    that.Progress(false);
                    if (data.UNREAD_COUNT != undefined && data.UNREAD_COUNT != null) {
                        that._.ui.ChatBadge.text(data.UNREAD_COUNT);
                    }
                    d.resolve(data);
                })
                .fail(function (x) {
                    that.Progress(false);
                    d.reject(x);
                });

                return d.promise();
            },
            ShowTyping: function (employee_id) {
                let that = this._.ChatBox;
                if (that._.ui.ChatBox.DataSet && that._.ui.ChatBox.DataSet.MESSAGE_CONVERSATION.length > 0 && employee_id != sessionStorage.EMPLOYEE_ID) {
                    let employee = that._.ui.ChatBox.DataSet.MESSAGE_PARTICIPANTS.filter(x => x.EMPLOYEE_ID == employee_id);
                    if (employee.length > 0) {
                        const user = {
                            id: employee[0].EMPLOYEE_ID,
                            name: employee[0].EMPLOYEE_NAME,
                            iconUrl: ""
                        };
                        that._.ui.ChatBox.renderUserTypingIndicator(user);
                        setTimeout(function () {
                            that._.ui.ChatBox.clearUserTypingIndicator(user);
                        }, 9000);
                    }
                }
            },
            HideTyping: function (employee_id) {
                let that = this._.ChatBox;
                if (that._.ui.ChatBox.DataSet && that._.ui.ChatBox.DataSet.MESSAGE_CONVERSATION.length > 0) {
                    let employee = that._.ui.ChatBox.DataSet.MESSAGE_PARTICIPANTS.filter(x => x.EMPLOYEE_ID == employee_id);
                    if (employee.length > 0) {
                        const user = {
                            id: employee[0].EMPLOYEE_ID,
                            name: employee[0].EMPLOYEE_NAME,
                            iconUrl: ""
                        };
                        that._.ui.ChatBox.clearUserTypingIndicator(user);
                    }
                }
            },
        },
        Execute: async function () {
            let that = this;
            let dataRow = await this.Rules();
            if (!dataRow || dataRow == null) {
                return;
            }
            let Ex = null;
            try {
                Ex = await this.Room.Get(dataRow);
                if (Ex.ID == 0 && Ex.DATA && Ex.DATA.MESSAGE_CONVERSATION && Ex.DATA.MESSAGE_CONVERSATION.length > 0) {
                    that._.ui.ChatBox.DataSet = Ex.DATA;
                    that._.ui.ChatBadge.text(0);
                    let Members = Ex.DATA.MESSAGE_PARTICIPANTS;
                    const notice_status = Members.filter(x => x.EMPLOYEE_ID == sessionStorage.EMPLOYEE_ID)[0].NOTIFICATION_STATUS;
                    if (notice_status == "Allowed") {
                        $('.onNotify').hide();
                        $('.offNotify').show();
                    }
                    else {
                        $('.onNotify').show();
                        $('.offNotify').hide();
                    }
                    that.Members = GetDataMuiti(Ex.DATA.MESSAGE_CONVERSATION[0].LIST_PARTICIPANTS);
                    that._.ui.ChatBox.isNew = false;
                    if (kendo.support.mobileOS || $(window).width() < 768) {
                        that._.ui.dl_ChatBox.open().center();
                    }
                    else {
                        that._.ui.dl_ChatBox.open();
                    }
                    that.Message.Render(Ex.DATA.MESSAGE_COLLECTION);
                }
                else if (Ex.EXCEPTION_ID == 1) {
                    //TH chưa có Room chat - Hỏi tạo mới
                    that._.ui.ChatBox.isNew = true;
                    kendo.confirm($("#msg_chat_do_you_want_create_room").text()).then(function () {
                        that.Room.Set(dataRow);
                        that._.ui.dl_ChatRoom.open().center();
                    }, function () { return false; });
                }
                else if (Ex.EXCEPTION_ID == 2) {
                    //Ko có trong ds trong Room chat
                    that._.ui.Notification.warning(Ex.EXCEPTION_MESSAGE);
                }
                else {
                    that._.ui.Notification.error("Some error occurred!");
                }
            } catch (err) {
                console.log(err);
            }
        },
        Progress: function (bool) {
            kendo.ui.progress($("#" + this._.popup.id), bool);
            kendo.ui.progress($("#" + this.idChatRoom()), bool);
            kendo.ui.progress($("#" + this.idChatBox()), bool);
        }
    };
    Check = {/* Sự kiện đồng ý, chuyển trạng thái đã kiểm tra */
        _: this,
        isNote: true, /* Cho gõ ghi chú */
        isDialog: true,
        sender: {
            action: "Check",
            idtarget: "",
        },
        url() {
            return `/${this._.Controller}/Check`;
        },
        idNote() {
            return `txt_Check${this._.index}`
        },
        Data: function () {  /* Tạo dữ liệu đẩy xuống server */
            let IdField = this._.IdField
            let tr = this._.ui.grid.select();
            let item = new Array();
            for (let i = 0; i < tr.length; i++) {
                item[i] = this._.ui.grid.dataItem(tr[i]);
            }
            let listprkey = item.map(x => x[IdField]);
            listprkey = Array.from(new Set(listprkey));
            return {
                PR_KEY: listprkey.join(","),
                NOTE: $(`#${this.idNote()}`).val()
            }
        },
        Dirty: function () {
            let d = $.Deferred();
            let items = [];
            let dirty = false;
            try {
                if (window[this._.model][this._.row].dirty === true) {
                    dirty = true;
                }
                d.resolve(dirty);
            }
            catch (e) {
                d.reject(e);
            }
            return d.promise();
        },
        Rules: function () { /* Check điều kiện Duyệt */
            let item = this._.grid.ItemSelect();
            if (item.length === 0) {
                this._.ui.Notification.warning($("#lbl_msg_empty").text());
                return false;
            }
            for (let i = 0; i < item.length; i++) {
                if (item[i].JOB_TRAN_STATUS_ID === "APPROVED") {
                    this._.ui.Notification.warning($("#lbl_approval_approved").text());
                    return false;
                }
                else if (item[i].JOB_TRAN_STATUS_ID === "CANCEL") {
                    this._.ui.Notification.warning($("#lbl_cancel_cancel").text());
                    return false;
                }
            }
            return true;
        },
        After: function (rs) { /* Xủ lý sau khi nhận kết quả trả về*/
            this.Progress(false);
            if (rs.EXCEPTION_ID !== 0) {
                this._.fn.ErrorTranslate(rs);
            }
            else {
                if (rs.EXCEPTION_DATA.length > 0) {
                    this._.Update.SaveChanges(rs); /* Set ngược lại dữ liệu trả lại */
                }
                /* Ẩn hiện nút, xóa ghi chú */
                if (typeof this._.ChangeButton === "function") { this._.ChangeButton(this.sender); } $('#' + this.idNote()).val('');
                /* Chọn 1 dòng */
                setTimeout(() => {
                    if (window[this._.model][this._.row] && rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length == 1) this._.Source.SelectByUid(window[this._.model][this._.row]);
                }, 500);
                /* Load lại lịch sử */
                if (rs.EXCEPTION_DATA.length == 1) {
                    if (this._.DataSet.CONFIG_EMPLOYEE_STEP && this._.DataSet.CONFIG_EMPLOYEE_STEP.length > 0)
                        InitProcess($("#process"), this._.DataSet.CONFIG_EMPLOYEE_STEP, window[this._.model][this._.row], this._.IdField, false, this._.Type_Plan);
                    this.AssignTo();
                }
                /* Hiện thông báo */
                this._.ui.Notification.success(rs.EXCEPTION_MESSAGE);
            }
            this.Progress(false);
        },
        Dialog: function () { /* Vẽ Dialog chọn phòng ban */
            let _this = this;
            if (!this._.ui.dl_Check) {
                if ($(`#dl_Check${this._.index}`).length === 0) {
                    $(`#${this._.pageid}`).append(`<div id='dl_Check${this._.index}'></div>`);
                }
                this._.ui.dl_Check =
                    $(`#dl_Check${this._.index}`).kendoDialog({
                        width: this.isNote ? 400 : 300,
                        title: $("#lbl_check_title").text(),
                        modal: true,
                        content: `<textarea id="${this.idNote()}" class="k-textbox" style="width:100%;${(this.isNote) ? '' : 'display:none;'}" rows="4" maxlength="500"></textarea>`,
                        actions: [
                            {
                                text: TextKey("lbl_btn_ok"),
                                primary: true,
                                action: function () {
                                    return _this.Execute();
                                }
                            },
                            {
                                text: TextKey("lbl_btn_cancel"),
                                action: function () {
                                    _this.ClearClick();
                                    return true;
                                }
                            }
                        ]
                    }).data("kendoDialog");
            }
        },
        Execute: function () {/* Thực hiện hủy duyệt */
            let _this = this;

            const require = $("#msg_Check_Require").text();
            if (require.length > 0) {
                const note = $("#" + this.idNote()).val();
                if (note === undefined || note === null || note === "") {
                    this._.ui.Notification.warning(require);
                    return false;
                }
            }
            if (!this.Rules()) {
                return false;
            }

            this.Progress(true);
            $.post(this.url(), this.Data())
                .done(function (rs) {
                    rs = JSON.parse(rs);
                    if (rs.Errors) {
                        _this.Progress(false);
                        return _this._.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                    }
                    _this.After(rs);
                    _this.ClearClick();
                });
        },
        Progress: function (bool) { /* xử lý khóa màn hình */
            kendo.ui.progress($(`#${this._.pageid}`), bool);
            kendo.ui.progress($(`#${this._.popup.id}`), bool);
        },
        ClearClick: function () {
            this._.Toolbar.Check.isclick = false;
            this._.ToolbarEdit.Check.isclick = false;
        },
        AssignTo: function () {
            if (this._.Job_Tran_Id && this._.Job_Tran_Id !== "") {
                try {
                    if (ftsvn) ftsvn.server.sendJob(this._.Job_Tran_Id, this._.Assign.String());
                } catch (ex) {}
            }
        },
    }
    Cancel = {/* Sự kiện hủy duyệt, đóng chứng từ, đóng lịch sử */
        _: this,
        isNote: true, /* Cho gõ ghi chú */
        isDialog: true,
        sender: {
            action: "Cancel",
            idtarget: "",
        },
        url() {
            return `/${this._.Controller}/Cancel`
        },
        idNote() {
            return `txt_Cancel${this._.index}`
        },
        Data: function () {/* Tạo dữ liệu đẩy xuống server */
            let grid = null;
            if (this._.type == "gantt")
                grid = this._.ui.gantt;
            else if (this._.type == "treelist")
                grid = this._.ui.treelist;
            else
                grid = this._.ui.grid;
            let IdField = this._.IdField
            let tr = grid.select();
            let item = new Array();
            for (let i = 0; i < tr.length; i++) {
                item[i] = grid.dataItem(tr[i]);
            }
            let listprkey = item.map(x => x[IdField]);
            listprkey = Array.from(new Set(listprkey));
            return {
                PR_KEY: listprkey.join(","),
                NOTE: $(`#${this.idNote()}`).val()
            }
        },
        Rules: function () {/* Check điều kiện Duyệt */
            let item = this._.grid.ItemSelect();
            if (item.length === 0) {
                this._.ui.Notification.warning($("#lbl_msg_empty").text());
                return false;
            }
            for (let i = 0; i < item.length; i++) {
                if (item[i].JOB_TRAN_STATUS_ID === "CANCEL") {
                    this._.ui.Notification.warning($("#lbl_cancel_cancel").text());
                    return false;
                }
            }
            return true;
        },
        After: function (rs) {/* Xủ lý sau khi nhận kết quả trả về*/
            this.Progress(false);
            if (rs.EXCEPTION_ID !== 0) {
                this._.fn.ErrorTranslate(rs);
            }
            else {
                if (rs.EXCEPTION_DATA.length > 0) {
                    this._.Update.SaveChanges(rs); /* Set ngược lại dữ liệu trả lại */
                }
                /* Ẩn hiện nút, xóa ghi chú */
                if (typeof this._.ChangeButton === "function") { this._.ChangeButton(this.sender); } $('#' + this.idNote()).val('');
                /* Chọn 1 dòng */
                setTimeout(() => {
                    if (window[this._.model][this._.row] && rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length == 1) this._.Source.SelectByUid(window[this._.model][this._.row]);
                }, 500);
                /* Load lại lịch sử */
                if (rs.EXCEPTION_DATA.length == 1) {
                    if (this._.DataSet.CONFIG_EMPLOYEE_STEP && this._.DataSet.CONFIG_EMPLOYEE_STEP.length > 0)
                        InitProcess($("#process"), this._.DataSet.CONFIG_EMPLOYEE_STEP, window[this._.model][this._.row], this._.IdField, false, this._.Type_Plan);
                    this.AssignTo();
                }
                /* Hiện thông báo */
                this._.ui.Notification.success(rs.EXCEPTION_MESSAGE);
            }
            this.Progress(false);
        },
        Content: function () {
            return `<textarea id="${this.idNote()}" class="k-textbox" style="width:100%;${(this.isNote) ? '' : 'display:none;'}" rows="4" maxlength="500"></textarea>`;
        },
        Dialog: function () {/* Vẽ Dialog chọn phòng ban */
            let _this = this;
            if (!this._.ui.dl_Cancel) {
                if ($("#dl_Cancel" + this._.index).length === 0) {
                    $("#" + this._.pageid).append(`<div id='dl_Cancel${this._.index}'></div>`);
                }
                this._.ui.dl_Cancel = $("#dl_Cancel" + this._.index).kendoDialog({
                    width: this.isNote ? 400 : 300,
                    title: $("#lbl_cancel_title").text(),
                    modal: true,
                    content: this.Content(),
                    actions: [
                        {
                            text: TextKey("lbl_btn_ok"),
                            primary: true,
                            action: function () {
                                return _this.Execute();
                            }
                        },
                        {
                            text: TextKey("lbl_btn_cancel"),
                        }
                    ]
                }).data("kendoDialog");
                this.Form();
            }
        },
        Form: function () {

        },
        Execute: function () {/* Thực hiện hủy duyệt */
            let _this = this;

            const require = $("#msg_Cancel_Require").text();
            if (require.length > 0) {
                const note = $("#" + this.idNote()).val();
                if (note === undefined || note === null || note === "") {
                    this._.ui.Notification.warning(require);
                    return false;
                }
            }
            if (!this.Rules()) {
                return false;
            }

            this.Progress(true);
            $.post(this.url(), this.Data())
                .done(function (rs) {
                    rs = JSON.parse(rs);
                    if (rs.Errors) {
                        _this.Progress(false);
                        return _this._.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                    }
                    _this.After(rs);
                }).fail((x) => {
                    this.Progress(false);
                    if (x) {
                        if (!x.responseJSON) {
                            try { x.responseJSON = JSON.parse(x.responseText); } catch (ex) { }
                        }
                        this._.fn.ErrorHandling(x);
                    }
                });
        },
        Progress: function (bool) {/* xử lý khóa màn hình */
            kendo.ui.progress($(`#${this._.pageid}`), bool);
            kendo.ui.progress($(`#${this._.popup.id}`), bool);
        },
        AssignTo: function () {
            if (this._.Job_Tran_Id && this._.Job_Tran_Id !== "") {
                try {
                    if (ftsvn) ftsvn.server.sendJob(this._.Job_Tran_Id, this._.Assign.String());
                } catch (ex) {}
            }
        },
    }
    Accept = {/* Sự kiện chấp thuận */
        _: this,
        isNote: true, /* Cho gõ ghi chú */
        isDialog: true, /* Mở hộp thoại */
        sender: {
            action: "Accept",
            idtarget: "",
        },
        url() {
            return "/" + this._.Controller + "/Accept";
        },
        idNote() {
            return `txt_Accept${this._.index}`
        },
        Data: function () {/* Tạo dữ liệu đẩy xuống server */
            let IdField = this._.IdField
            let tr = this._.ui.grid.select();
            let item = new Array();
            for (let i = 0; i < tr.length; i++) {
                item[i] = this._.ui.grid.dataItem(tr[i]);
            }
            let listprkey = item.map(x => x[IdField]);
            listprkey = Array.from(new Set(listprkey));
            return {
                PR_KEY: listprkey.join(","),
                NOTE: $(`#${this.idNote()}`).val()
            }
        },
        Dirty: function () {
            let d = $.Deferred();
            let items = [];
            let dirty = false;
            try {
                if (window[this._.model][this._.row].dirty === true) {
                    dirty = true;
                }
                d.resolve(dirty);
            }
            catch (e) {
                d.reject(e);
            }
            return d.promise();
        },
        Rules: function () {/* Check điều kiện Duyệt */
            if (window[this._.model][this._.row].JOB_TRAN_STATUS_ID === "ACCEPT") {
                this._.ui.Notification.warning($("#lbl_accept_accept").text());
                return false;
            }
            return true;
        },
        After: function (rs) {/* Xủ lý sau khi nhận kết quả trả về*/
            this.Progress(false);
            if (rs.EXCEPTION_ID !== 0) {
                this._.fn.ErrorTranslate(rs);
            }
            else {
                if (rs.EXCEPTION_DATA.length > 0) {
                    this._.Update.SaveChanges(rs); /* Set ngược lại dữ liệu trả lại */
                }
                /* Ẩn hiện nút, xóa ghi chú */
                if (typeof this._.ChangeButton === "function") { this._.ChangeButton(this.sender); } $('#' + this.idNote()).val('');
                /* Chọn 1 dòng */
                setTimeout(() => {
                    if (window[this._.model][this._.row] && rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length == 1) this._.Source.SelectByUid(window[this._.model][this._.row]);
                }, 500);
                /* Load lại lịch sử */
                if (rs.EXCEPTION_DATA.length == 1) {
                    if (this._.DataSet.CONFIG_EMPLOYEE_STEP && this._.DataSet.CONFIG_EMPLOYEE_STEP.length > 0)
                        InitProcess($("#process"), this._.DataSet.CONFIG_EMPLOYEE_STEP, window[this._.model][this._.row], this._.IdField, false, this._.Type_Plan);
                    this.AssignTo();
                }
                /* Hiện thông báo */
                this._.ui.Notification.success(rs.EXCEPTION_MESSAGE);
            }
            //this.Progress(false);
        },
        Dialog: function () { /* Vẽ Dialog chọn phòng ban */
            let _this = this;
            if (!this._.ui.dl_Accept) {
                if ($("#dl_Accept" + this._.index).length === 0) {
                    $("#" + this._.pageid).append(`<div id='dl_Accept${this._.index}'></div>`);
                }
                this._.ui.dl_Accept =
                    $("#dl_Accept" + this._.index).kendoDialog({
                        width: this.isNote ? 400 : 300,
                        title: $("#lbl_Accept_title").text(),
                        modal: true,
                        content: `<textarea id="${this.idNote()}" class="k-textbox" style="width:100%;${(this.isNote) ? '' : 'display:none;'}" rows="4" maxlength="500"></textarea>`,
                        actions: [
                            {
                                text: TextKey("lbl_btn_ok"),
                                primary: true,
                                action: function () {
                                    return _this.Execute();
                                }
                            },
                            {
                                text: TextKey("lbl_btn_cancel"),
                            }
                        ]
                    }).data("kendoDialog");
            }
        },
        Execute: function () {/* Thực hiện hủy duyệt */
            let _this = this;

            const require = $("#msg_Accept_Require").text();
            if (require.length > 0) {
                const note = $("#" + this.idNote()).val();
                if (note === undefined || note === null || note === "") {
                    this._.ui.Notification.warning(require);
                    return false;
                }
            }
            if (!this.Rules()) {
                return false;
            }

            this.Progress(true);
            $.post(this.url(), this.Data())
                .done(function (rs) {
                    rs = JSON.parse(rs);
                    if (rs.Errors) {
                        _this.Progress(false);
                        return _this._.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                    }
                    _this.After(rs);
                });
        },
        Progress: function (bool) {/* xử lý khóa màn hình */
            kendo.ui.progress($(`#${this._.pageid}`), bool);
            kendo.ui.progress($(`#${this._.popup.id}`), bool);
        },
        AssignTo: function () {
            if (this._.Job_Tran_Id && this._.Job_Tran_Id !== "") {
                try {
                    if (ftsvn) ftsvn.server.sendJob(this._.Job_Tran_Id, this._.Assign.String());
                } catch (ex) { }
            }
        },
    }
    Approval = {/* Sự kiện Phê duyệt */
        _: this,
        isNote: true, /* Cho gõ ghi chú */
        isDialog: true, /* Mở hộp thoại */
        sender: {
            action: "Approval",
            idtarget: "",
        },
        url() {
            return "/" + this._.Controller + "/Approval";
        },
        idNote() {
            return `txt_Approval${this._.index}`
        },
        Data: function () {/* Tạo dữ liệu đẩy xuống server */
            let grid = null;
            if (this._.type == "gantt")
                grid = this._.ui.gantt;
            else if (this._.type == "treelist")
                grid = this._.ui.treelist;
            else
                grid = this._.ui.grid;

            let IdField = this._.IdField
            let tr = grid.select();
            let item = new Array();
            for (let i = 0; i < tr.length; i++) {
                item[i] = grid.dataItem(tr[i]);
            }
            let listprkey = item.map(x => x[IdField]);
            listprkey = Array.from(new Set(listprkey));
            return {
                PR_KEY: listprkey.join(","),
                NOTE: $(`#${this.idNote()}`).val()
            }
        },
        Dirty: function () {
            let d = $.Deferred();
            let items = [];
            let dirty = false;
            try {
                if (window[this._.model][this._.row].dirty === true) {
                    dirty = true;
                }
                d.resolve(dirty);
            }
            catch (e) {
                d.reject(e);
            }
            return d.promise();
        },
        Rules: function () {/* Check điều kiện Duyệt */
            let item = this._.grid.ItemSelect();
            if (item.length === 0) {
                this._.ui.Notification.warning($("#lbl_msg_empty").text());
                return false;
            }
            for (let i = 0; i < item.length; i++) {
                if (item[i].JOB_TRAN_STATUS_ID === "APPROVED") {
                    this._.ui.Notification.warning($("#lbl_approval_approved").text());
                    return false;
                }
            }
            return true;
        },
        After: function (rs) {/* Xủ lý sau khi nhận kết quả trả về*/
            this.Progress(false);
            if (rs.EXCEPTION_ID !== 0) {
                this._.fn.ErrorTranslate(rs);
            }
            else {
                if (rs.EXCEPTION_DATA.length > 0) {
                    this._.Update.SaveChanges(rs); /* Set ngược lại dữ liệu trả lại */
                }
                /* Ẩn hiện nút, xóa ghi chú */
                if (typeof this._.ChangeButton === "function") { this._.ChangeButton(this.sender); } $('#' + this.idNote()).val('');
                /* Chọn 1 dòng */
                setTimeout(() => {
                    if (window[this._.model][this._.row] && rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length == 1) this._.Source.SelectByUid(window[this._.model][this._.row]);
                }, 500);
                /* Load lại lịch sử */
                if (rs.EXCEPTION_DATA.length == 1) {
                    if (this._.DataSet.CONFIG_EMPLOYEE_STEP && this._.DataSet.CONFIG_EMPLOYEE_STEP.length > 0)
                        InitProcess($("#process"), this._.DataSet.CONFIG_EMPLOYEE_STEP, window[this._.model][this._.row], this._.IdField, false, this._.Type_Plan);
                    this.AssignTo();
                }
                /* Hiện thông báo */
                this._.ui.Notification.success(rs.EXCEPTION_MESSAGE);
            }
            this.Progress(false);
        },
        Content: function () {
            return `<textarea id="${this.idNote()}" class="k-textbox" style="width:100%;${(this.isNote) ? '' : 'display:none;'}" rows="4" maxlength="500"></textarea>`;
        },
        Dialog: function () { /* Vẽ Dialog chọn phòng ban */
            let _this = this;
            if (!this._.ui.dl_Approval) {
                if ($("#dl_Approval" + this._.index).length === 0) {
                    $("#" + this._.pageid).append(`<div id='dl_Approval${this._.index}'></div>`);
                }
                this._.ui.dl_Approval = $("#dl_Approval" + this._.index).kendoDialog({
                    width: this.isNote ? 400 : 300,
                    title: $("#lbl_approval_title").text(),
                    modal: true,
                    closable: false,
                    content: this.Content(),
                    actions: [
                        {
                            text: TextKey("lbl_btn_ok"),
                            primary: true,
                            action: function () {
                                return _this.Execute();
                            }
                        },
                        {
                            text: TextKey("lbl_btn_cancel"),
                            action: function () {
                                _this.ClearClick();
                                return true;
                            }
                        }
                    ]
                }).data("kendoDialog");
                this.Form();
            }
        },
        Form: function () {

        },
        Execute: function () {/* Thực hiện hủy duyệt */
            let _this = this;

            const require = $("#msg_Approval_Require").text();
            if (require.length > 0) {
                const note = $("#" + this.idNote()).val();
                if (note === undefined || note === null || note === "") {
                    this._.ui.Notification.warning(require);
                    return false;
                }
            }

            if (!this.Rules()) {
                return false;
            }

            this.Progress(true);
            $.post(this.url(), this.Data())
                .done(function (rs) {
                    rs = JSON.parse(rs);
                    if (rs.Errors) {
                        _this.Progress(false);
                        return _this._.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                    }
                    _this.After(rs);
                    _this.ClearClick();
                }).fail((x) => {
                    this.Progress(false);
                    this.ClearClick();
                    if (x) {
                        if (!x.responseJSON) {
                            try { x.responseJSON = JSON.parse(x.responseText); } catch (ex) { }
                        }
                        this._.fn.ErrorHandling(x);
                    }
                });
        },
        Progress: function (bool) {/* xử lý khóa màn hình */
            kendo.ui.progress($(`#${this._.pageid}`), bool);
            kendo.ui.progress($(`#${this._.popup.id}`), bool);
        },
        ClearClick: function () {
            this._.Toolbar.Approval.isclick = false;
            this._.ToolbarEdit.Approval.isclick = false;
        },
        AssignTo: function () {
            if (this._.Job_Tran_Id && this._.Job_Tran_Id !== "") {
                try {
                    if (ftsvn) ftsvn.server.sendJob(this._.Job_Tran_Id, this._.Assign.String());
                } catch (ex) {}
            }
        },
    }
    InProgress = {/*Sự kiên InProgress, gửi BC...*/
        _: this,
        isNote: true, /* Cho gõ ghi chú */
        isDialog: true, /* Mở hộp thoại */
        sender: {
            action: "InProgress",
            idtarget: "",
        },
        url() {
            return "/" + this._.Controller + "/InProgress";
        },
        idNote() {
            return `txt_InProgress${this._.index}`
        },
        Data: function () {/* Tạo dữ liệu đẩy xuống server */
            let grid = null;
            if (this._.type == "gantt")
                grid = this._.ui.gantt;
            else
                grid = this._.ui.grid;
            let IdField = this._.IdField
            let tr = grid.select();
            let item = new Array();
            for (let i = 0; i < tr.length; i++) {
                item[i] = grid.dataItem(tr[i]);
            }
            let listprkey = item.map(x => x[IdField]);
            listprkey = Array.from(new Set(listprkey));
            return {
                PR_KEY: listprkey.join(","),
                NOTE: $(`#${this.idNote()}`).val()
            }
        },
        Dirty: function () {
            let d = $.Deferred();
            let items = [];
            let dirty = false;
            try {
                if (window[this._.model][this._.row].dirty === true) {
                    dirty = true;
                }
                d.resolve(dirty);
            }
            catch (e) {
                d.reject(e);
            }
            return d.promise();
        },
        Rules: function () {/* Thực hiện gửi kế hoạch */
            return true;
        },
        After: function (rs) {/* Xủ lý sau khi nhận kết quả trả về*/
            this.Progress(false);
            if (rs.EXCEPTION_ID !== 0) {
                this._.fn.ErrorTranslate(rs);
            }
            else {
                if (rs.EXCEPTION_DATA.length > 0) {
                    this._.Update.SaveChanges(rs); /* Set ngược lại dữ liệu trả lại */
                }
                /* Ẩn hiện nút, xóa ghi chú */
                if (typeof this._.ChangeButton === "function") { this._.ChangeButton(this.sender); } $('#' + this.idNote()).val('');
                /* Chọn 1 dòng */
                setTimeout(() => {
                    if (window[this._.model][this._.row] && rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length == 1) this._.Source.SelectByUid(window[this._.model][this._.row]);
                }, 500);
                /* Load lại lịch sử */
                if (rs.EXCEPTION_DATA.length == 1) {
                    if (this._.DataSet.CONFIG_EMPLOYEE_STEP && this._.DataSet.CONFIG_EMPLOYEE_STEP.length > 0)
                        InitProcess($("#process"), this._.DataSet.CONFIG_EMPLOYEE_STEP, window[this._.model][this._.row], this._.IdField, false, this._.Type_Plan);
                    this.AssignTo();
                }
                /* Hiện thông báo */
                this._.ui.Notification.success(rs.EXCEPTION_MESSAGE);
            }
            this.Progress(false);
        },
        Dialog: function () {
            let _this = this;
            if (!this._.ui.dl_InProgress) {
                if ($("#dl_InProgress" + this._.index).length === 0) {
                    $("#" + this._.pageid).append(`<div id='dl_InProgress${this._.index}'></div>`);
                }
                this._.ui.dl_InProgress =
                    $("#dl_InProgress" + this._.index).kendoDialog({
                        //width: this.isNote ? 400 : 300,
                        title: $("#lbl_InProgress_title").text(),
                        modal: true,
                        content: `<textarea id="${this.idNote()}" class="k-textbox" style="width:100%;${(this.isNote) ? '' : 'display:none;'}" rows="4" maxlength="500"></textarea>`,
                        actions: [
                            {
                                text: TextKey("lbl_btn_ok"),
                                primary: true,
                                action: function () {
                                    return _this.Execute();
                                }
                            },
                            {
                                text: TextKey("lbl_btn_cancel"),
                            }
                        ]
                    }).data("kendoDialog");
            }
        },
        Execute: function () {
            let _this = this;
            /* không thỏa mãn điều kiện thì dừng luôn */
            const require = $("#msg_InProgress_Require").text();
            if (require.length > 0) {
                const note = $("#" + this.idNote()).val();
                if (note === undefined || note === null || note === "") {
                    this._.ui.Notification.warning(require);
                    return false;
                }
            }
            if (!this.Rules())
                return false;

            this.Progress(true);
            $.post(this.url(), this.Data())
                .done(function (rs) {
                    rs = JSON.parse(rs);
                    if (rs.Errors) {
                        _this.Progress(false);
                        return _this._.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                    }
                    _this.After(rs);
                    _this.ClearClick();
                }).fail((x) => {
                    this.Progress(false);
                    this.ClearClick();
                    if (x) {
                        if (!x.responseJSON) {
                            try { x.responseJSON = JSON.parse(x.responseText); } catch (ex) { }
                        }
                        this._.fn.ErrorHandling(x);
                    }
                });
        },
        Progress: function (bool) {/* xử lý khóa màn hình */
            kendo.ui.progress($(`#${this._.pageid}`), bool);
            kendo.ui.progress($(`#${this._.popup.id}`), bool);
        },
        ClearClick: function () {
            this._.Toolbar.InProgress.isclick = false;
            this._.ToolbarEdit.InProgress.isclick = false;
        },
        AssignTo: function () {
            if (this._.Job_Tran_Id && this._.Job_Tran_Id !== "") {
                try {
                    if (ftsvn) ftsvn.server.sendJob(this._.Job_Tran_Id, this._.Assign.String());
                } catch (ex) {}
            }
        },
    };
    Finish = {/* Sự kiện Phê duyệt */
        _: this,
        isNote: true, /* Cho gõ ghi chú */
        isDialog: true, /* Mở hộp thoại */
        sender: {
            action: "Finish",
            idtarget: "",
        },
        url() {
            return "/" + this._.Controller + "/Finish";
        },
        idNote() {
            return `txt_Finish${this._.index}`
        },
        Data: function () {/* Tạo dữ liệu đẩy xuống server */
            let grid = null;
            if (this._.type == "gantt")
                grid = this._.ui.gantt;
            else
                grid = this._.ui.grid;
            let IdField = this._.IdField
            let tr = grid.select();
            let item = new Array();
            for (let i = 0; i < tr.length; i++) {
                item[i] = grid.dataItem(tr[i]);
            }
            let listprkey = item.map(x => x[IdField]);
            listprkey = Array.from(new Set(listprkey));
            return {
                PR_KEY: listprkey.join(","),
                NOTE: $(`#${this.idNote()}`).val()
            }
        },
        Dirty: function () {
            let d = $.Deferred();
            let items = [];
            let dirty = false;
            try {
                if (window[this._.model][this._.row].dirty === true) {
                    dirty = true;
                }
                d.resolve(dirty);
            }
            catch (e) {
                d.reject(e);
            }
            return d.promise();
        },
        Rules: function () {/* Check điều kiện Duyệt */
            if (window[this._.model][this._.row].JOB_TRAN_STATUS_ID === "FINISH") {
                this._.ui.Notification.warning($("#lbl_finish_finished").text());
                return false;
            }
            return true;
        },
        After: function (rs) {/* Xủ lý sau khi nhận kết quả trả về*/
            this.Progress(false);
            if (rs.EXCEPTION_ID !== 0) {
                this._.fn.ErrorTranslate(rs);
            }
            else {
                if (rs.EXCEPTION_DATA.length > 0) {
                    this._.Update.SaveChanges(rs); /* Set ngược lại dữ liệu trả lại */
                }
                /* Ẩn hiện nút, xóa ghi chú */
                if (typeof this._.ChangeButton === "function") { this._.ChangeButton(this.sender); } $('#' + this.idNote()).val('');
                /* Chọn 1 dòng */
                setTimeout(() => {
                    if (window[this._.model][this._.row] && rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length == 1) this._.Source.SelectByUid(window[this._.model][this._.row]);
                }, 500);
                /* Load lại lịch sử */
                if (rs.EXCEPTION_DATA.length == 1) {
                    if (this._.DataSet.CONFIG_EMPLOYEE_STEP && this._.DataSet.CONFIG_EMPLOYEE_STEP.length > 0)
                        InitProcess($("#process"), this._.DataSet.CONFIG_EMPLOYEE_STEP, window[this._.model][this._.row], this._.IdField, false, this._.Type_Plan);
                    this.AssignTo();
                }
                /* Hiện thông báo */
                this._.ui.Notification.success(rs.EXCEPTION_MESSAGE);
            }
            this.Progress(false);
        },
        Dialog: function () { /* Vẽ Dialog chọn phòng ban */
            let _this = this;
            if (!this._.ui.dl_Finish) {
                if ($("#dl_Finish" + this._.index).length === 0) {
                    $("#" + this._.pageid).append(`<div id='dl_Finish${this._.index}'></div>`);
                }
                this._.ui.dl_Finish =
                    $("#dl_Finish" + this._.index).kendoDialog({
                        title: $("#lbl_finish_title").text(),
                        modal: true,
                        content: `<textarea id="${this.idNote()}" class="k-textbox" style="width:100%;${(this.isNote) ? '' : 'display:none;'}" rows="4" maxlength="500"></textarea>`,
                        actions: [
                            {
                                text: TextKey("lbl_btn_ok"),
                                primary: true,
                                action: function () {
                                    return _this.Execute();
                                }
                            },
                            {
                                text: TextKey("lbl_btn_cancel"),
                            }
                        ]
                    }).data("kendoDialog");
            }
        },
        Execute: function () {/* Thực hiện hủy duyệt */
            let _this = this;

            const require = $("#msg_Finish_Require").text();
            if (require.length > 0) {
                const note = $("#" + this.idNote()).val();
                if (note === undefined || note === null || note === "") {
                    this._.ui.Notification.warning(require);
                    return false;
                }
            }
            if (!this.Rules()) {
                return false;
            }

            this.Progress(true);
            $.post(this.url(), this.Data())
                .done(function (rs) {
                    rs = JSON.parse(rs);
                    if (rs.Errors) {
                        _this.Progress(false);
                        return _this._.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                    }
                    _this.After(rs);
                    _this.ClearClick();
                }).fail((x) => {
                    this.Progress(false);
                    this.ClearClick();
                    if (x) {
                        if (!x.responseJSON) {
                            try { x.responseJSON = JSON.parse(x.responseText); } catch (ex) { }
                        }
                        this._.fn.ErrorHandling(x);
                    }
                });
        },
        Progress: function (bool) {/* xử lý khóa màn hình */
            kendo.ui.progress($(`#${this._.pageid}`), bool);
            kendo.ui.progress($(`#${this._.popup.id}`), bool);
        },
        ClearClick: function () {
            this._.Toolbar.InProgress.isclick = false;
            this._.ToolbarEdit.InProgress.isclick = false;
        },
        AssignTo: function () {
            if (this._.Job_Tran_Id && this._.Job_Tran_Id !== "") {
                try {
                    if (ftsvn) ftsvn.server.sendJob(this._.Job_Tran_Id, this._.Assign.String());
                } catch (ex) {}
            }
        },
    }
    Submit = {/*Sự kiên submit, gửi BC...*/
        _: this,
        isNote: true, /* Cho gõ ghi chú */
        isDialog: true, /* Mở hộp thoại */
        sender: {
            action: "Submit",
            idtarget: "",
        },
        url() {
            return "/" + this._.Controller + "/Submit";
        },
        idNote() {
            return `txt_Submit${this._.index}`
        },
        Data: function () {/* Tạo dữ liệu đẩy xuống server */
            let grid = null;
            if (this._.type == "gantt")
                grid = this._.ui.gantt;
            else if (this._.type == "treelist")
                grid = this._.ui.treelist;
            else
                grid = this._.ui.grid;

            let IdField = this._.IdField
            let tr = grid.select();
            let item = new Array();
            for (let i = 0; i < tr.length; i++) {
                item[i] = grid.dataItem(tr[i]);
            }
            let listprkey = item.map(x => x[IdField]);
            listprkey = Array.from(new Set(listprkey));
            return {
                PR_KEY: listprkey.join(","),
                NOTE: $(`#${this.idNote()}`).val()
            }
        },
        Dirty: function () {
            let d = $.Deferred();
            let items = [];
            let dirty = false;
            try {
                if (window[this._.model][this._.row].dirty === true) {
                    dirty = true;
                }
                d.resolve(dirty);
            }
            catch (e) {
                d.reject(e);
            }
            return d.promise();
        },
        Rules: function () {/* Thực hiện gửi kế hoạch */
            return true;
        },
        After: function (rs) {/* Xủ lý sau khi nhận kết quả trả về*/
            this.Progress(false);
            if (rs.EXCEPTION_ID !== 0) {
                this._.fn.ErrorTranslate(rs);
            }
            else {
                if (rs.EXCEPTION_DATA.length > 0) {
                    this._.Update.SaveChanges(rs); /* Set ngược lại dữ liệu trả lại */
                }
                /* Ẩn hiện nút, xóa ghi chú */
                if (typeof this._.ChangeButton === "function") { this._.ChangeButton(this.sender); } $('#' + this.idNote()).val('');
                /* Chọn 1 dòng */
                setTimeout(() => {
                    if (window[this._.model][this._.row] && rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length == 1) this._.Source.SelectByUid(window[this._.model][this._.row]);
                }, 500);
                /* Load lại lịch sử */
                if (rs.EXCEPTION_DATA.length == 1) {
                    if (this._.DataSet.CONFIG_EMPLOYEE_STEP && this._.DataSet.CONFIG_EMPLOYEE_STEP.length > 0)
                        InitProcess($("#process"), this._.DataSet.CONFIG_EMPLOYEE_STEP, window[this._.model][this._.row], this._.IdField, false, this._.Type_Plan);
                    this.AssignTo();
                }
                /* Hiện thông báo */
                this._.ui.Notification.success(rs.EXCEPTION_MESSAGE);
            }
            this.Progress(false);
        },
        Dialog: function () {
            let _this = this;
            if (!this._.ui.dl_Submit) {
                if ($("#dl_Submit" + this._.index).length === 0) {
                    $("#" + this._.pageid).append(`<div id='dl_Submit${this._.index}'></div>`);
                }
                this._.ui.dl_Submit =
                    $("#dl_Submit" + this._.index).kendoDialog({
                        width: this.isNote ? 400 : 300,
                        title: $("#lbl_submit_title").text(),
                        modal: true,
                        content: `<textarea id="${this.idNote()}" class="k-textbox" style="width:100%;${(this.isNote) ? '' : 'display:none;'}" rows="4" maxlength="500"></textarea>`,
                        actions: [
                            {
                                text: TextKey("lbl_btn_ok"),
                                primary: true,
                                action: function () {
                                    return _this.Execute();
                                }
                            },
                            {
                                text: TextKey("lbl_btn_cancel"),
                            }
                        ]
                    }).data("kendoDialog");
            }
        },
        Execute: function () {
            let _this = this;
            /* không thỏa mãn điều kiện thì dừng luôn */
            const require = $("#msg_Submit_Require").text();
            if (require.length > 0) {
                const note = $("#" + this.idNote()).val();
                if (note === undefined || note === null || note === "") {
                    this._.ui.Notification.warning(require);
                    return false;
                }
            }
            if (!this.Rules())
                return false;

            this.Progress(true);
            $.post(this.url(), this.Data())
                .done(function (rs) {
                    rs = JSON.parse(rs);
                    if (rs.Errors) {
                        _this.Progress(false);
                        return _this._.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                    }
                    _this.After(rs);
                }).fail((x) => {
                    this.Progress(false);
                    if (x) {
                        if (!x.responseJSON) {
                            try { x.responseJSON = JSON.parse(x.responseText); } catch (ex) {}
                        }
                        this._.fn.ErrorHandling(x);
                    }
                });
        },
        Progress: function (bool) {/* xử lý khóa màn hình */
            kendo.ui.progress($(`#${this._.pageid}`), bool);
            kendo.ui.progress($(`#${this._.popup.id}`), bool);
        },
        AssignTo: function () {
            if (this._.Job_Tran_Id && this._.Job_Tran_Id !== "") {
                try {
                    if (ftsvn) ftsvn.server.sendJob(this._.Job_Tran_Id, this._.Assign.String());
                } catch (ex) {}
            }
        },
    }
    Recheck = {
        _: this,
        isNote: true, /* Cho gõ ghi chú */
        isDialog: true, /* Mở hộp thoại */
        sender: {
            action: "Recheck",
            idtarget: "",
        },
        url() { return "/" + this._.Controller + "/Recheck"; },
        idNote() {
            return `txt_Recheck${this._.index}`
        },
        Data: function () {/* Tạo dữ liệu đẩy xuống server */
            let IdField = this._.IdField
            let tr = this._.ui.grid.select();
            let item = new Array();
            for (let i = 0; i < tr.length; i++) {
                item[i] = this._.ui.grid.dataItem(tr[i]);
            }
            let listprkey = item.map(x => x[IdField]);
            listprkey = Array.from(new Set(listprkey));
            return {
                PR_KEY: listprkey.join(","),
                NOTE: $(`#${this.idNote()}`).val()
            }
        },
        Dirty: function () {
            let d = $.Deferred();
            let items = [];
            let dirty = false;
            try {
                if (window[this._.model][this._.row].dirty === true) {
                    dirty = true;
                }
                d.resolve(dirty);
            }
            catch (e) {
                d.reject(e);
            }
            return d.promise();
        },
        Rules: function () {/* Thực hiện gửi kế hoạch */
            return true;
        },
        After: function (rs) {/* Xủ lý sau khi nhận kết quả trả về*/
            this.Progress(false);
            if (rs.EXCEPTION_ID !== 0) {
                this._.fn.ErrorTranslate(rs);
            }
            else {
                if (rs.EXCEPTION_DATA.length > 0) {
                    this._.Update.SaveChanges(rs); /* Set ngược lại dữ liệu trả lại */
                }
                /* Ẩn hiện nút, xóa ghi chú */
                if (typeof this._.ChangeButton === "function") { this._.ChangeButton(this.sender); } $('#' + this.idNote()).val('');
                /* Chọn 1 dòng */
                setTimeout(() => {
                    if (window[this._.model][this._.row] && rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length == 1) this._.Source.SelectByUid(window[this._.model][this._.row]);
                }, 500);
                /* Load lại lịch sử */
                if (rs.EXCEPTION_DATA.length == 1) {
                    if (this._.DataSet.CONFIG_EMPLOYEE_STEP && this._.DataSet.CONFIG_EMPLOYEE_STEP.length > 0)
                        InitProcess($("#process"), this._.DataSet.CONFIG_EMPLOYEE_STEP, window[this._.model][this._.row], this._.IdField, false, this._.Type_Plan);
                    this.AssignTo();
                }
                /* Hiện thông báo */
                this._.ui.Notification.success(rs.EXCEPTION_MESSAGE);
            }
            this.Progress(false);
        },
        Dialog: function () {/* Vẽ Dialog chọn phòng ban */
            let _this = this;
            if (!this._.ui.dl_Recheck) {
                if ($("#dl_Recheck" + this._.index).length === 0) {
                    $("#" + this._.pageid).append(`<div id='dl_Recheck${this._.index}'></div>`);
                }
                this._.ui.dl_Recheck =
                    $("#dl_Recheck" + this._.index).kendoDialog({
                        width: this.isNote ? 400 : 300,
                        title: $("#lbl_recheck_title").text(),
                        modal: true,
                        content: `<textarea id="${this.idNote()}" class="k-textbox" style="width:100%;${(this.isNote) ? '' : 'display:none;'}" rows="4" maxlength="500"></textarea>`,
                        actions: [
                            {
                                text: TextKey("lbl_btn_ok"),
                                primary: true,
                                action: function () {
                                    return _this.Execute();
                                }
                            },
                            {
                                text: TextKey("lbl_btn_cancel"),
                            }
                        ]
                    }).data("kendoDialog");
            }
        },
        Execute: function () {/* Thực hiện hủy duyệt */
            let _this = this;

            const require = $("#msg_Recheck_Require").text();
            if (require.length > 0) {
                const note = $("#" + this.idNote()).val();
                if (note === undefined || note === null || note === "") {
                    this._.ui.Notification.warning(require);
                    return false;
                }
            }
            if (!this.Rules()) {
                return false;
            }
            this.Progress(true);
            $.post(this.url(), this.Data())
                .done(function (rs) {
                    rs = JSON.parse(rs);
                    if (rs.Errors) {
                        _this.Progress(false);
                        return _this._.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                    }
                    _this.After(rs);
                });
        },
        Progress: function (bool) { /* xử lý khóa màn hình */
            kendo.ui.progress($(`#${this._.pageid}`), bool);
            kendo.ui.progress($(`#${this._.popup.id}`), bool);
        },
        AssignTo: function () {
            if (this._.Job_Tran_Id && this._.Job_Tran_Id !== "") {
                try {
                    if (ftsvn) ftsvn.server.sendJob(this._.Job_Tran_Id, this._.Assign.String());
                } catch (ex) { }
            }
        },
    }
    Reject = {/* Sự kiện từ chối, cho phép đính chính, sửa chữa */
        _: this,
        isNote: true, /* Cho gõ ghi chú */
        isDialog: true, /* Mở hộp thoại */
        sender: {
            action: "Reject",
            idtarget: "",
        },
        url() { return "/" + this._.Controller + "/Reject"; },
        idNote() {
            return `txt_Reject${this._.index}`
        },
        Data: function () {/* Tạo dữ liệu đẩy xuống server */
            let IdField = this._.IdField
            let tr = this._.ui.grid.select();
            let item = new Array();
            for (let i = 0; i < tr.length; i++) {
                item[i] = this._.ui.grid.dataItem(tr[i]);
            }
            let listprkey = item.map(x => x[IdField]);
            listprkey = Array.from(new Set(listprkey));
            return {
                PR_KEY: listprkey.join(","),
                NOTE: $(`#${this.idNote()}`).val()
            }
        },
        Dirty: function () {
            let d = $.Deferred();
            let items = [];
            let dirty = false;
            try {
                if (window[this._.model][this._.row].dirty === true) {
                    dirty = true;
                }
                d.resolve(dirty);
            }
            catch (e) {
                d.reject(e);
            }
            return d.promise();
        },
        Rules: function () { /* Check điều kiện Reject */
            let item = this._.grid.ItemSelect();
            if (item.length === 0) {
                this._.ui.Notification.warning($("#lbl_msg_empty").text());
                return false;
            }
            for (let i = 0; i < item.length; i++) {
                if (item[i].JOB_TRAN_STATUS_ID === "REJECT") {
                    this._.ui.Notification.warning($("#lbl_reject_reject").text());
                    return false;
                }
            }
            return true;
        },
        After: function (rs) { /* Xủ lý sau khi nhận kết quả trả về*/
            this.Progress(false);
            if (rs.EXCEPTION_ID !== 0) {
                this._.fn.ErrorTranslate(rs);
            }
            else {
                if (rs.EXCEPTION_DATA.length > 0) {
                    this._.Update.SaveChanges(rs); /* Set ngược lại dữ liệu trả lại */
                }
                /* Ẩn hiện nút, xóa ghi chú */
                if (typeof this._.ChangeButton === "function") { this._.ChangeButton(this.sender); } $('#' + this.idNote()).val('');
                /* Chọn 1 dòng */
                setTimeout(() => {
                    if (window[this._.model][this._.row] && rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length == 1) this._.Source.SelectByUid(window[this._.model][this._.row]);
                }, 500);
                /* Load lại lịch sử */
                if (rs.EXCEPTION_DATA.length == 1) {
                    if (this._.DataSet.CONFIG_EMPLOYEE_STEP && this._.DataSet.CONFIG_EMPLOYEE_STEP.length > 0)
                        InitProcess($("#process"), this._.DataSet.CONFIG_EMPLOYEE_STEP, window[this._.model][this._.row], this._.IdField, false, this._.Type_Plan);
                    this.AssignTo();
                }
                /* Hiện thông báo */
                this._.ui.Notification.success(rs.EXCEPTION_MESSAGE);
            }
            this.Progress(false);
        },
        Content: function () {
            return `<textarea id="${this.idNote()}" class="k-textbox" style="width:100%;${(this.isNote) ? '' : 'display:none;'}" rows="4" maxlength="500"></textarea>`;
        },
        Dialog: function () { /* Vẽ Dialog chọn phòng ban */
            let _this = this;
            if (!this._.ui.dl_Reject) {
                if ($("#dl_Reject" + this._.index).length === 0) {
                    $("#" + this._.pageid).append(`<div id='dl_Reject${this._.index}'></div>`);
                }
                this._.ui.dl_Reject = $("#dl_Reject" + this._.index).kendoDialog({
                    width: this.isNote ? 400 : 300,
                    title: $("#lbl_reject_title").text(),
                    modal: true,
                    content: this.Content(),
                    actions: [
                        {
                            text: TextKey("lbl_btn_ok"),
                            primary: true,
                            action: function () {
                                return _this.Execute();
                            }
                        },
                        {
                            text: TextKey("lbl_btn_cancel"),
                        }
                    ]
                }).data("kendoDialog");
                this.Form();
            }
        },
        Form: function () {

        },
        Execute: function () {/* Thực hiện hủy duyệt */
            let _this = this;

            const require = $("#msg_Reject_Require").text();
            if (require.length > 0) {
                const note = $("#" + this.idNote()).val();
                if (note === undefined || note === null || note === "") {
                    this._.ui.Notification.warning(require);
                    return false;
                }
            }
            if (!this.Rules()) {
                return false;
            }
            this.Progress(true);
            $.post(this.url(), this.Data())
                .done(function (rs) {
                    rs = JSON.parse(rs);
                    if (rs.Errors) {
                        _this.Progress(false);
                        return _this._.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                    }
                    _this.After(rs);
                }).fail((x) => {
                    this.Progress(false);
                    if (x) {
                        if (!x.responseJSON) {
                            try { x.responseJSON = JSON.parse(x.responseText); } catch (ex) { }
                        }
                        this._.fn.ErrorHandling(x);
                    }
                });
        },
        Progress: function (bool) { /* xử lý khóa màn hình */
            kendo.ui.progress($(`#${this._.pageid}`), bool);
            kendo.ui.progress($(`#${this._.popup.id}`), bool);
        },
        AssignTo: function () {
            if (this._.Job_Tran_Id && this._.Job_Tran_Id !== "") {
                try {
                    if (ftsvn) ftsvn.server.sendJob(this._.Job_Tran_Id, this._.Assign.String());
                } catch (ex) {}
            }
        },
    }
    Withdraw = {
        _: this,
        isNote: true, /* Cho gõ ghi chú */
        isDialog: true, /* Mở hộp thoại */
        sender: {
            action: "Withdraw",
            idtarget: "",
        },
        url() { return "/" + this._.Controller + "/Withdraw"; },
        idNote() {
            return `txt_Withdraw${this._.index}`
        },
        Data: function () {/* Tạo dữ liệu đẩy xuống server */
            let IdField = this._.IdField
            let tr = this._.ui.grid.select();
            let item = new Array();
            for (let i = 0; i < tr.length; i++) {
                item[i] = this._.ui.grid.dataItem(tr[i]);
            }
            let listprkey = item.map(x => x[IdField]);
            listprkey = Array.from(new Set(listprkey));
            return {
                PR_KEY: listprkey.join(","),
                NOTE: $(`#${this.idNote()}`).val()
            }
        },
        Rules: function () { /* Check điều kiện Duyệt */
            //if (window[this._.model][this._.row].JOB_TRAN_STATUS_ID === "REJECT") {
            //    this._.ui.Notification.warning($("#lbl_reject_reject").text());
            //    return false;
            //}
            return true;
        },
        After: function (rs) {/* Xủ lý sau khi nhận kết quả trả về*/
            this.Progress(false);
            if (rs.EXCEPTION_ID !== 0) {
                this._.fn.ErrorTranslate(rs);
            }
            else {
                if (rs.EXCEPTION_DATA.length > 0) {
                    this._.Update.SaveChanges(rs); /* Set ngược lại dữ liệu trả lại */
                }
                /* Ẩn hiện nút, xóa ghi chú */
                if (typeof this._.ChangeButton === "function") { this._.ChangeButton(this.sender); } $('#' + this.idNote()).val('');
                /* Chọn 1 dòng */
                setTimeout(() => {
                    if (window[this._.model][this._.row] && rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length == 1) this._.Source.SelectByUid(window[this._.model][this._.row]);
                }, 500);
                /* Load lại lịch sử */
                if (rs.EXCEPTION_DATA.length == 1) {
                    if (this._.DataSet.CONFIG_EMPLOYEE_STEP && this._.DataSet.CONFIG_EMPLOYEE_STEP.length > 0) {
                        InitProcess(
                            $("#process").onProfresh({
                                base: this._,
                                enable: () => window[this._.model]?.[this._.row]?.["JOB_TRAN_STATUS_ID"] === "WITHDRAW",
                            }), this._.DataSet.CONFIG_EMPLOYEE_STEP, window[this._.model][this._.row], this._.IdField, false, this._.Type_Plan);
                    }
                    this.AssignTo();
                }
                /* Hiện thông báo */
                this._.ui.Notification.success(rs.EXCEPTION_MESSAGE);
            }
            this.Progress(false);
        },
        Dialog: function () {/* Vẽ Dialog chọn */
            let _this = this;
            if (!this._.ui.dl_Withdraw) {
                if ($("#dl_Withdraw" + this._.index).length === 0) {
                    $("#" + this._.pageid).append(`<div id='dl_Withdraw${this._.index}'></div>`);
                }
                this._.ui.dl_Withdraw =
                    $("#dl_Withdraw" + this._.index).kendoDialog({
                        width: this.isNote ? 400 : 300,
                        title: $("#lbl_withdraw_title").text(),
                        modal: true,
                        content: `<textarea id="${this.idNote()}" class="k-textbox" style="width:100%;${(this.isNote) ? '' : 'display:none;'}" rows="4" maxlength="500"></textarea>`,
                        actions: [
                            {
                                text: TextKey("lbl_btn_ok"),
                                primary: true,
                                action: function () {
                                    return _this.Execute();
                                }
                            },
                            {
                                text: TextKey("lbl_btn_cancel"),
                            }
                        ]
                    }).data("kendoDialog");
            }
        },
        Execute: function () {/* Thực hiện hủy duyệt */
            let _this = this;

            const require = $("#msg_Withdraw_Require").text();
            if (require.length > 0) {
                const note = $("#" + this.idNote()).val();
                if (note === undefined || note === null || note === "") {
                    this._.ui.Notification.warning(require);
                    return false;
                }
            }
            if (!this.Rules()) {
                return false;
            }
            this.Progress(true);
            $.post(this.url(), this.Data())
                .done(function (rs) {
                    rs = JSON.parse(rs);
                    if (rs.Errors) {
                        _this.Progress(false);
                        return _this._.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                    }
                    _this.After(rs);
                });
        },
        Progress: function (bool) {/* xử lý khóa màn hình */
            kendo.ui.progress($(`#${this._.pageid}`), bool);
            kendo.ui.progress($(`#${this._.popup.id}`), bool);
        },
        AssignTo: function () {
            if (this._.Job_Tran_Id && this._.Job_Tran_Id !== "") {
                try {
                    if (ftsvn) ftsvn.server.sendJob(this._.Job_Tran_Id, this._.Assign.String());
                } catch (ex) {}
            }
        },
    }
    Forward = {/*Sự kiên Forward, chuyển tiếp...*/
        _: this,
        isNote: true, /* Cho gõ ghi chú */
        isDialog: true, /* Mở hộp thoại */
        sender: {
            action: "Forward",
            idtarget: "",
        },
        url() {
            return "/" + this._.Controller + "/Forward";
        },
        idNote() {
            return `txt_Forward${this._.index}`
        },
        Data: function () {/* Tạo dữ liệu đẩy xuống server */
            let grid = null;
            if (this._.type == "gantt")
                grid = this._.ui.gantt;
            else if (this._.type == "treelist")
                grid = this._.ui.treelist;
            else
                grid = this._.ui.grid;

            let IdField = this._.IdField
            let tr = grid.select();
            let item = new Array();
            for (let i = 0; i < tr.length; i++) {
                item[i] = grid.dataItem(tr[i]);
            }
            let listprkey = item.map(x => x[IdField]);
            listprkey = Array.from(new Set(listprkey));

            let ASSIGN_ID = this._.ui.fw_ASSIGN_ID.item.EMPLOYEE_ID;
            let ASSIGN_NAME = this._.ui.fw_ASSIGN_ID.item.EMPLOYEE_NAME;

            return {
                PR_KEY: listprkey.join(","),
                NOTE: $(`#${this.idNote()}`).val(),
                ASSIGN_ID: ASSIGN_ID,
                ASSIGN_NAME: ASSIGN_NAME,
            }
        },
        Dirty: function () {
            let d = $.Deferred();
            let items = [];
            let dirty = false;
            try {
                if (window[this._.model][this._.row].dirty === true) {
                    dirty = true;
                }
                d.resolve(dirty);
            }
            catch (e) {
                d.reject(e);
            }
            return d.promise();
        },
        Rules: function () {
            let item = this._.grid.ItemSelect();
            if (item.length === 0) {
                this._.ui.Notification.warning($("#lbl_msg_empty").text());
                return false;
            }
            const em_id = this._.ui.fw_ASSIGN_ID.value();
            if (!this._.ui.fw_ASSIGN_ID.item || !em_id) {
                this._.ui.Notification.warning("MSG_EMPLOYEE_ASSIGN_EMPTY");
                return false;
            }
            return true;
        },
        Process: function (row) {
            if (this._.GetManagerStep.isLoadEdit) {
                this._.GetManagerStep.Execute(row).done((rs) => {
                    if (this._.DataSet.CONFIG_EMPLOYEE_STEP && this._.DataSet.CONFIG_EMPLOYEE_STEP.length > 0) {
                        InitProcess($("#process"), this._.DataSet.CONFIG_EMPLOYEE_STEP, window[this._.model][this._.row], this._.IdField, false, this._.Type_Plan);
                        let stepNow = this._.DataSet.CONFIG_EMPLOYEE_STEP.filter(x => x.STEP_ID == (row.STEP_ID + 1));
                        if (this._.ui.NEXT_EMPLOYEE_ID) {
                            this._.ui.NEXT_EMPLOYEE_ID.setDataSource(stepNow);
                            this._.ui.NEXT_EMPLOYEE_ID.value(row.NEXT_EMPLOYEE_ID);
                        }
                    }
                    this.AssignTo();
                });
            }
        },
        After: function (rs) {/* Xủ lý sau khi nhận kết quả trả về*/
            this.Progress(false);
            if (rs.EXCEPTION_ID !== 0) {
                this._.fn.ErrorTranslate(rs);
            }
            else {
                if (rs.EXCEPTION_DATA.length > 0) {
                    this._.Update.SaveChanges(rs); /* Set ngược lại dữ liệu trả lại */
                }
                /* Ẩn hiện nút, xóa ghi chú */
                if (typeof this._.ChangeButton === "function") { this._.ChangeButton(this.sender); } $('#' + this.idNote()).val('');
                /* Chọn 1 dòng */
                setTimeout(() => {
                    if (window[this._.model][this._.row] && rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length == 1) this._.Source.SelectByUid(window[this._.model][this._.row]);
                }, 500);
                /* Load lại lịch sử */
                if (rs.EXCEPTION_DATA.length == 1) {
                    if (this._.DataSet.CONFIG_EMPLOYEE_STEP && this._.DataSet.CONFIG_EMPLOYEE_STEP.length > 0) {
                        this.Process(window[this._.model][this._.row]);
                    }
                    else {
                        this.AssignTo();
                    }
                }
                /* Hiện thông báo */
                this._.ui.Notification.success(rs.EXCEPTION_MESSAGE);
            }
            this.Progress(false);
        },
        Content: function () {
            return `
            <div class="row">
                <label class="col-md-12 col-xs-12 m-b-5px" tkey="lbl_fw_PrOrg">Lọc phòng ban</label>
                <div class="col-md-12 col-xs-12 m-b-5px">
                    <input id="fw_PrOrg${this._.index}" style="width: 100%;" />
                </div>
                <label class="col-md-12 col-xs-12 m-b-5px" tkey="lbl_fw_ASSIGN_TO">Chuyển tiếp cho</label>
                <div class="col-md-12 col-xs-12 m-b-5px">
                    <input id="fw_ASSIGN_ID${this._.index}" style="width: 100%;" />
                </div>
            </div>
            <textarea id="${this.idNote()}" class="k-textbox" style="width:100%;${(this.isNote) ? '' : 'display:none;'}" rows="4" maxlength="500"></textarea>`;
        },
        Dialog: function () { /* Vẽ Dialog chọn phòng ban */
            let that = this;
            if (!this._.ui.dl_Forward) {
                if ($("#dl_Forward" + this._.index).length === 0) {
                    $("#" + this._.pageid).append(`<div id='dl_Forward${this._.index}'></div>`);
                }
                this._.ui.dl_Forward = $("#dl_Forward" + this._.index).kendoDialog({
                    width: this.isNote ? 400 : 300,
                    title: $("#lbl_forward_title").text(),
                    modal: true,
                    closable: false,
                    content: this.Content(),
                    actions: [
                        {
                            text: TextKey("lbl_btn_ok"),
                            primary: true,
                            action: function () {
                                return that.Execute();
                            }
                        },
                        {
                            text: TextKey("lbl_btn_cancel"),
                            action: function () {
                                that.ClearClick();
                                return true;
                            }
                        }
                    ]
                }).data("kendoDialog");
                this.Form();
            }
        },
        Form: function () {
            if (!this._.ui.fw_PrOrg) {
                this._.ui.fw_PrOrg = $("#fw_PrOrg" + this._.index).kendoDropDownTree({
                    placeholder: "...",
                    checkboxes: false,
                    checkAll: false,
                    autoClose: true,
                    autoWidth: true,
                    adaptiveMode: "none",
                    loadOnDemand: false,
                    dataValueField: "Id",
                    dataTextField: "DisplayName",
                    height: 200,
                    dataSource: new kendo.data.HierarchicalDataSource({
                        transport: {
                            read: function (options) {
                                $.getJSON("/TreeDataSource/Hierarchical", { Id: (options.id) ? options.id : "" }, function (data, xhr) {
                                    var result = data;
                                    options.success(result);
                                }).fail(function (jqxhr, textStatus, error) {
                                    alert(jqxhr);
                                });
                            }
                        },
                        schema: {
                            model: {
                                id: "Id",
                                hasChildren: "HasChildren",
                                children: "SubDataItem",
                            }
                        },
                    }),
                    open: function (e) {
                        //let that = this.PrOrg;
                        e.sender.popup.wrapper.css({ "display": "none" });
                        setTimeout(function () {
                            e.sender.list.css({ "min-width": "300px", "min-height": "210px", "max-height":"400px" });
                        }, 50);
                    },
                    close: function (e) {
                        e.sender.popup.wrapper.css({ "display": "none" });
                    },
                }).data("kendoDropDownTree");
                setTimeout(() => {
                    this._.ui.fw_PrOrg.treeview.expand(".k-item");
                }, 500);
            }
            if (!this._.ui.fw_ASSIGN_ID) {
                this._.ui.fw_ASSIGN_ID = $(`#fw_ASSIGN_ID` + this._.index).kendoSelect({
                    loadclick: 10000,
                    autoBind: false,
                    id: "EMPLOYEE_ID",
                    title: "...",
                    filterArr: ["EMPLOYEE_ID", "EMPLOYEE_NAME", "PR_ORGANIZATION_ID", "PR_ORGANIZATION_NAME"],
                    template: "#= EMPLOYEE_ID # - #= EMPLOYEE_NAME #  # if(POSITION_NAME == null) { # <span></span> #} else {# <span>(#= POSITION_NAME #)</span> #}#",
                    isHtml: false,
                    templateText: `#= EMPLOYEE_NAME #`,
                    group: { id: "PR_ORGANIZATION_ID", name: "PR_ORGANIZATION_NAME" },
                    dataSource: {
                        transport: {
                            read: {
                                dataType: "json",
                                url: `/List/EmployeeOR`,
                                data: () => {
                                    let Pr_Org_Child = "";
                                    if (this && this._ && this._.ui && this._.ui.fw_PrOrg) {
                                        let item = this._.ui.fw_PrOrg.dataItem(this._.ui.fw_PrOrg.treeview.select());
                                        if (item && item.ListChildId) {
                                            Pr_Org_Child = item.ListChildId.replaceAll("'", "");
                                        }
                                    }
                                    return {
                                        id: "",
                                        pr_org: Pr_Org_Child,
                                        group_project: "",
                                        type_plan: "",
                                    }
                                }
                            }
                        }
                    },
                }).data("kendoSelect");
            }
            if (this._.ui.dl_Forward) {
                this._.ui.dl_Forward.bind("open", (e) => {
                    if (this._.ui.fw_PrOrg) {
                        this._.ui.fw_PrOrg.value(sessionStorage.PR_ORGANIZATION_ID);
                        this._.ui.fw_PrOrg.trigger("change");
                    }
                    if (this._.ui.fw_ASSIGN_ID) { this._.ui.fw_ASSIGN_ID.value(""); }
                });
            }
        },
        Execute: function () {/* Thực hiện hủy duyệt */
            let that = this;

            const require = $("#msg_Forward_Require").text();
            if (require.length > 0) {
                const note = $("#" + this.idNote()).val();
                if (note === undefined || note === null || note === "") {
                    this._.ui.Notification.warning(require);
                    return false;
                }
            }

            if (!this.Rules()) {
                return false;
            }

            this.Progress(true);
            $.post(this.url(), this.Data())
                .done(function (rs) {
                    rs = JSON.parse(rs);
                    if (rs.Errors) {
                        that.Progress(false);
                        return that._.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                    }
                    that.After(rs);
                    that.ClearClick();
                }).fail((x) => {
                    this.Progress(false);
                    this.ClearClick();
                    if (x) {
                        if (!x.responseJSON) {
                            try { x.responseJSON = JSON.parse(x.responseText); } catch (ex) { }
                        }
                        this._.fn.ErrorHandling(x);
                    }
                });
        },
        Progress: function (bool) {/* xử lý khóa màn hình */
            kendo.ui.progress($(`#${this._.pageid}`), bool);
            kendo.ui.progress($(`#${this._.popup.id}`), bool);
        },
        ClearClick: function () {
            this._.Toolbar.Forward.isclick = false;
            this._.ToolbarEdit.Forward.isclick = false;
        },
        AssignTo: function () {
            if (this._.Job_Tran_Id && this._.Job_Tran_Id !== "") {
                try {
                    if (ftsvn) ftsvn.server.sendJob(this._.Job_Tran_Id, this._.Assign.String());
                } catch (ex) { }
            }
        },
    }
    Transfer = {
        _: this,
        isShowMessage: false,
        width: (kendo.support.mobileOS || $(window).width() <= 768) ? ($(window).width() - 21) : 400,
        height: (kendo.support.mobileOS || $(window).width() <= 768) ? ($(window).height() - 50) : 320,
        url() { return "/" + this._.Controller + "/Transfer"; },
        Add: function () {
            window[this._.model][this._.rowTransfer].set("PR_KEY", "");
            window[this._.model][this._.rowTransfer].set("FR_KEY", "00000000-0000-0000-0000-000000000000");
            if (window[this._.model][this._.row] !== undefined && window[this._.model][this._.row] !== null && window[this._.model][this._.row][this._.IdField])
            {
                window[this._.model][this._.rowTransfer].set("FR_KEY_REFERENCE", window[this._.model][this._.row][this._.IdField]);
            }
            else
            {
                window[this._.model][this._.rowTransfer].set("FR_KEY_REFERENCE", "");
            }
            window[this._.model][this._.rowTransfer].set("JOB_TRAN_ID", this._.Job_Tran_Id);
            window[this._.model][this._.rowTransfer].set("JOB_TRAN_DATE", GetTime(new Date()));
            window[this._.model][this._.rowTransfer].set("JOB_TRAN_STATUS_ID", "MSG");
            if (window[this._.model][this._.row] !== undefined && window[this._.model][this._.row] !== null && window[this._.model][this._.row].EMPLOYEE_ID)
            {
                window[this._.model][this._.rowTransfer].set("EMPLOYEE_ID", window[this._.model][this._.row].EMPLOYEE_ID);
            }
            else
            {
                window[this._.model][this._.rowTransfer].set("EMPLOYEE_ID", "");
            }
            window[this._.model][this._.rowTransfer].set("EMPLOYEE_ID_TRANSF", sessionStorage.EMPLOYEE_ID);
            window[this._.model][this._.rowTransfer].set("EMPLOYEE_ID_APPROVED", "");
            window[this._.model][this._.rowTransfer].set("EMPLOYEE_ID_ASSIGN", "");
            window[this._.model][this._.rowTransfer].set("EMPLOYEE_ID_ASSIGN_LIST", "");
            if (window[this._.model][this._.row] !== undefined && window[this._.model][this._.row] !== null && window[this._.model][this._.row].PR_ORGANIZATION_ID)
            {
                window[this._.model][this._.rowTransfer].set("PR_ORGANIZATION_ID", window[this._.model][this._.row].PR_ORGANIZATION_ID);
            }
            else {
                window[this._.model][this._.rowTransfer].set("PR_ORGANIZATION_ID", "");
            }
            window[this._.model][this._.rowTransfer].set("JOB_COMMENT", "");
            window[this._.model][this._.rowTransfer].set("JOB_ATTACH_FILE_URL", "");
            window[this._.model][this._.rowTransfer].set("CONFIRM_STATUS_ID", "CHECK");
            window[this._.model][this._.rowTransfer].set("TYPE_PLAN", this._.Type_Plan);
            window[this._.model][this._.rowTransfer].set("ORGANIZATION_ID", sessionStorage.ORGANIZATION_ID);
            window[this._.model][this._.rowTransfer].set("USER_ID", sessionStorage.USER_ID);
            window[this._.model][this._.rowTransfer].set("IS_SEND_MANAGER", 1);
            window[this._.model][this._.rowTransfer].set("EMPLOYEE_ID_ASSIGN_LIST_EXCLUDE", "");
            window[this._.model][this._.rowTransfer].set("EMPLOYEE_ID_ASSIGN_ATTENDED", "");
            this.Default();
        },
        Default: function () {

        },
        /* Vẽ Form */
        Form: function () { },
        /* Vẽ Dialog chọn phòng ban */
        Dialog: function () {
            let _this = this;
            if (!this._.ui.dl_Transfer) {
                if ($(`#dl_Transfer${this._.index}`).length === 0) {
                    $(`#${this._.pageid}`).append(`
                                <div id="dl_Transfer${this._.index}" class="col" style="padding:15px; margin:0;">
                                    ${(this.isShowMessage) ? `<div id="JobMessage${this._.index}" style="border-bottom:1px solid #fc0;overflow: auto;margin-bottom: 10px;"></div>` : ""}
                                    <div id="JobTransfer${this._.index}" class="row">
                                        <label tkey="lbl_EMPLOYEE_ID_ASSIGN_TRANSFER" class="cls_Assign_Id col-md-12 col-xs-12 col-12" style="margin-bottom:5px;">Gửi cho</label>
                                        <div class="cls_Assign_Id col-md-12 col-xs-12 col-12" style="margin-bottom:5px;">
                                            <input id="EMPLOYEE_ID_ASSIGN_TRANSFER${this._.index}" class="k-selectbox" data-bind="value:${this._.rowTransfer}.EMPLOYEE_ID_ASSIGN" style="width:100%;"  />
                                        </div>
                                        <label tkey="lbl_EMPLOYEE_ID_APPROVED_TRANSFER" class="cls_Approved_Id col-md-12 col-xs-12 col-12" style="margin-bottom:5px;">Người duyệt</label>
                                        <div class="cls_Approved_Id col-md-12 col-xs-12 col-12" style="margin-bottom:5px;">
                                            <input id="EMPLOYEE_ID_APPROVED_TRANSFER${this._.index}" class="k-selectbox" data-bind="value:${this._.rowTransfer}.EMPLOYEE_ID_APPROVED" style="width:100%;" />
                                        </div>
                                        <label tkey="lbl_JOB_COMMENT_TRANSFER" class="cls_Job_Comment col-md-12 col-xs-12 col-12" style="margin-bottom:5px;">Lời nhắn</label>
                                        <div class="cls_Job_Comment col-md-12 col-xs-12 col-12" style="margin-bottom:5px;">
                                            <textarea id="JOB_COMMENT_TRANSFER${this._.index}" rows="2" cols="50" class="" data-bind="value: ${this._.rowTransfer}.JOB_COMMENT" style="width:100%;"></textarea>
                                        </div>
                                    </div>
                                </div>
                            `);
                    kendo.bind(this._.bindid, window[this._.model]);
                }
                this._.ui.dl_Transfer =
                    $(`#dl_Transfer${this._.index}`).kendoDialog({
                        width: _this.width,
                        height: _this.height,
                        title: $("#lbl_Transfer_title").text(),
                        modal: true,
                        //content: ``,
                        actions: [
                            {
                                text: TextKey("lbl_btn_ok"),
                                primary: true,
                                action: function () {
                                    return _this.Execute();
                                }
                            },
                            {
                                text: TextKey("lbl_btn_cancel"),
                            }
                        ]
                    }).data("kendoDialog");
                if (!this._.ui.Job_Comment) {
                    this._.ui.Job_Comment =
                        $(`#JOB_COMMENT_TRANSFER${this._.index}`).kendoTextArea({ rows: 2 }).data("kendoTextArea");
                }
                if (!this._.ui.Assign_Id) {
                    this._.ui.Assign_Id =
                        $(`#EMPLOYEE_ID_ASSIGN_TRANSFER${this._.index}`)
                            .kendoSelect({
                                dataSource: [],
                                id: "EMPLOYEE_ID",
                                title: "Transfer To",
                                template: `#= EMPLOYEE_NAME #`,
                                filterArr: ["EMPLOYEE_ID", "EMPLOYEE_NAME"],
                                change: function (e) {
                                    if (e.item) {
                                        window[_this._.model][_this._.rowTransfer].set("EMPLOYEE_ID_ASSIGN", e.item.EMPLOYEE_ID);
                                    }
                                    else {
                                        window[_this._.model][_this._.rowTransfer].set("EMPLOYEE_ID_ASSIGN", "");
                                    }
                                }
                            }).data("kendoSelect");
                }
                if (!this._.ui.Approved_Id) {
                    this._.ui.Approved_Id =
                        $(`#EMPLOYEE_ID_APPROVED_TRANSFER${this._.index}`).kendoSelect({
                            dataSource: [],
                            id: "EMPLOYEE_ID",
                            title: "Transfer To",
                            template: `#= EMPLOYEE_NAME #`,
                            filterArr: ["EMPLOYEE_ID", "EMPLOYEE_NAME"],
                            change: function (e) {
                                window[_this._.model][_this._.rowTransfer].set("EMPLOYEE_ID_APPROVED", e.item.EMPLOYEE_ID)
                            }
                        }).data("kendoSelect");
                }
                this.Form();

            }
        },
        /* điều kiện */
        Rules: function () {
            if (window[this._.model][this._.rowTransfer].JOB_TRAN_STATUS_ID === undefined || window[this._.model][this._.rowTransfer].JOB_TRAN_STATUS_ID === null || window[this._.model][this._.rowTransfer].JOB_TRAN_STATUS_ID === "") {
                this._.ui.Notification.warning("JOB_TRAN_STATUS_EMPTY");
                return false;
            }
            if (window[this._.model][this._.rowTransfer].EMPLOYEE_ID_ASSIGN === undefined || window[this._.model][this._.rowTransfer].EMPLOYEE_ID_ASSIGN === null || window[this._.model][this._.rowTransfer].EMPLOYEE_ID_ASSIGN === "") {
                this._.ui.Notification.warning($("#msg_assgin_to").text());
                return false;
            }
            if (window[this._.model][this._.rowTransfer].JOB_COMMENT === undefined || window[this._.model][this._.rowTransfer].JOB_COMMENT === null || window[this._.model][this._.rowTransfer].JOB_COMMENT === "") {
                this._.ui.Notification.warning($("#msg_assgin_msg").text());
                return false;
            }
            return true;
        },
        /* Tạo dữ liệu đẩy xuống server */
        Data: function () {
            return {
                models: "[" + kendo.stringify(window[this._.model][this._.rowTransfer]) + "]"
            }
        },
        /* Xủ lý sau khi nhận kết quả trả về*/
        After: function (rs) {
            if (rs.EXCEPTION_ID !== 0)
                this._.ui.Notification.error(rs.EXCEPTION_MESSAGE);
            if (this.isShowMessage) {
                InitJobChat(this._.Job_Tran_Id, window[this._.model][this._.rowTransfer]["FR_KEY_REFERENCE"], this._.Type_Plan, $("#JobMessage" + this._.index));
            }
            this.Progress(false);
        },
        /* xử lý khóa màn hình */
        Progress: function (bool) {
            kendo.ui.progress($(`#${this._.pageid}`), bool);
            kendo.ui.progress($(`#${this._.popup.id}`), bool);
        },
        Execute: function () {
            let _this = this;
            //không thỏa mãn điều kiện thì dừng luôn
            if (!this.Rules())
                return false;
            this.Progress(true);
            $.post(this.url(), this.Data())
                .done(function (rs) {
                    rs = JSON.parse(rs);
                    if (rs.Errors) {
                        _this.Progress(false);
                        return _this._.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                    }
                    _this.After(rs);
                });
            if (this.isShowMessage) {
                return false;
            }
        },
        HideTranByWin: async function (row, dt, data = null) {
            let that = this;
            /* Ẩn lịch sử đơn trên quả chuông do: đơn được xử lý trên win, vỡ quy trình duyệt */
            return new Promise(async function (resolve, reject) {
                if (dt.length > 0) {
                    if (row.JOB_TRAN_STATUS_ID === "APPROVED" || row.JOB_TRAN_STATUS_ID === "CANCEL" || row.JOB_TRAN_STATUS_ID === "WITHDRAW" ||
                        (row.JOB_TRAN_STATUS_ID === "ACCEPT" && row["JOB_TRAN_ID"] === "EMPLOYEE_LEAVE" ) ) {
                        const found = dt.find(x => x.CONFIRM_STATUS_ID === "CHECK")
                        if (found !== undefined) {
                            if (data === null || data == undefined) {
                                data = {
                                    pr_key: row[that._.IdField],
                                    job_tran_id: row["JOB_TRAN_ID"],
                                    type_plan: that._.Type_Plan,
                                    job_tran_status_id: row["JOB_TRAN_STATUS_ID"]
                                }
                            }
                            try {
                                const response = await $.post(`/${that._.Controller}/HideTranByWin`, data, function (res) {
                                    if (ftsvn) ftsvn.client.Job();
                                    resolve(res);
                                },"json");                                
                            }
                            catch (error) {
                                console.log("Error:", error);
                                reject(error)
                            }
                        }
                    }
                    else {
                        console.log("Error:", "The status is not started");
                        reject("The status is not started");
                    }
                }
                else {
                    console.log("Error:", "Not found row");
                    reject("Not found row");
                }
            });
        },
    }
    Calcular = {
        Format: function (type, format, value) {
            if (type == "date")
                return GetDate(value);
            else
                return value;
        },
        Compute: function (row, field, o) {
            let d = $.Deferred();
            let e = { model: row, field: field }
            let item = o.Source.Data()
                .find(
                    x => x.EXPRESSION.trim() !== "" && x.EXPRESSION !== null && x.EXPRESSION !== undefined &&
                        JSON.parse(x.EXPRESSION) !== undefined &&
                        ("," + JSON.parse(x.EXPRESSION).INPUT + ",").indexOf("," + e.field + ",") !== -1
                );
            if (item !== undefined) {
                this.SetExpression(e, item, o)
                    .done(function (dt) {
                        if (dt.length > 0) {
                            if (Array.isArray(e.model) && e.model.length > 0) {
                                for (let i = 0; i < e.model.length; i++) {
                                    dt.map(function (a, b) {
                                        if (a[o.IdField] === e.model[i][o.IdField]) {
                                            e.model[i].set(item.COLUMN_NAME, a[item.COLUMN_NAME]);
                                        }
                                    });
                                }
                            } else {
                                e.model.set(item.COLUMN_NAME, dt[0][item.COLUMN_NAME]);
                            }
                        }
                        d.resolve(dt);
                    })
                    .fail(function (xhr) {
                        d.reject(xhr);
                    });
            }
            else {
                d.resolve([]);
            }
            return d.promise();
        },
        SetExpression: function (e, item, o) {
            let d = $.Deferred();
            let arr = {}, rows = [];
            let expression = JSON.parse(item.EXPRESSION).EXPRESSION;
            if (Array.isArray(e.model) && e.model.length > 0) {
                for (let i = 0; i < e.model.length; i++) {
                    arr = {};
                    o.DataSet.MODEL_SOURCE
                        .filter(x => x.GRID_NAME == o.TableName)
                        .map(function (a) {
                            arr[a.COLUMN_NAME] = o.Calcular.Format(a.DATA_TYPE, a.FORMAT, e.model[i][a.COLUMN_NAME]);
                        });
                    rows[i] = arr;
                }
            } else {
                o.DataSet.MODEL_SOURCE
                    .filter(x => x.GRID_NAME == o.TableName)
                    .map(function (a) {
                        arr[a.COLUMN_NAME] = o.Calcular.Format(a.DATA_TYPE, a.FORMAT, e.model[a.COLUMN_NAME]);
                    });
                rows = [arr];
            }
            $.post(`/${o.Controller}/SetExpression`,
                {
                    models: JSON.stringify(rows),
                    field: item.COLUMN_NAME,
                    expression: expression
                })
                .done(function (dt) {
                    dt = JSON.parse(dt);
                    d.resolve(dt);
                })
                .fail(function (xhr) {
                    d.reject(xhr);
                });
            return d.promise();
        },
    }
    Export =
        {
        _: this,
        Pdf: function () {
            let that = this;
            let cols = this._.ui.grid.getOptions().columns;
            cols.map(function (x) {
                if (x.field !== undefined && x.field !== null && x.field !== "") {
                    x.title = $(`#${that._.grid.id} th.k-title.k-header[tkey='${x.field}']`).text();
                }
            });
            this._.ui.grid.setOptions({ columns: cols });
            this._.ui.grid.saveAsPDF();
        },
        Excel: function () {
            let that = this;
            let cols = this._.ui.grid.getOptions().columns;
            cols.map(function (x) {
                if (x.field !== undefined && x.field !== null && x.field !== "") {
                    let title = "";
                    if (that._.langheader) {
                        title = $(`#${that._.grid.id} th.k-title.k-header[tkey='lbl_grid_${x.field}${that._.index}']`).text();
                    }
                    else {
                        title = $(`#${that._.grid.id} th.k-title.k-header[tkey='${x.field}']`).text();
                    }
                    x.title = title;
                }
            });
            this._.ui.grid.setOptions({ columns: cols });
            this._.ui.grid.saveAsExcel();
        }
    };
    Import = {
        _: this,
        rows:[],
        columns: [],
        columnSource: [],
        itemArray: [],
        primaryKey:[],
        tran_id:() => {
            return this.MenuId;
        },
        table_name:() => {
            return this.TableName;
        },
        Data: function () {
            return {
                MENU_ID: this._.MenuId,
                tran_id: this.tran_id(),
                table_name: this.table_name()
            };
        },
        getValue: function (value, type) {
            if (value === undefined) {
                if (type === "STRING") {
                    return "";
                }
                else if (type === "DATE" || type === "DATETIME") {
                    return null;
                }
                else if (type === "INT" || type === "DECIMAIL") {
                    return 0;
                }
                else if (type === "BOOLEAN") {
                    return null;
                }
            }
            return value;
        },
        getcolumnSource: function (titlecells) {
            this.columnSource = this.columnSource;
        },
        getArray: async function () {
            let that = this;
            return new Promise(async function (resolve, reject) {            
                let itemArray = [];
                
                let jsontext = that._.ui["import_spreadsheet" + that._.index].toJSON();
                let sheet = jsontext.sheets[0], columns = sheet.columns, rows = sheet.rows;
                if (rows.length > 0) {
                    rows.sort((a, b) => {
                        return a.index - b.index;
                    });
                }
                let titlecells = [];
                try {
                    titlecells = rows[0].cells;
                    that.getcolumnSource(titlecells);
                }
                catch (e) { }

                if (titlecells && titlecells.length > 0) {
                    /* vòng lặp bỏ qua dòng đầu tiên (rows[0]): là tiêu đề  */
                    for (let i = 1; i < rows.length; i++) {
                        let row = rows[i];
                        let cells = row.cells;
                        if (cells) {
                            let findEmpty = cells.find(x => x.value !== undefined);
                            if (findEmpty !== undefined) {
                                let item = {};
                                for (let x = 0; x < titlecells.length; x++) {
                                    let type = "";
                                    if (!that.columnSource[x]) {
                                        type = "STRING";
                                    }
                                    else {
                                        type = that.columnSource[x]["DATA_TYPE"] || "STRING";
                                    }
                                    let valuecell = cells.find(z => z.index === x);
                                    let value = null;
                                    if (valuecell === undefined) {
                                        value = that.getValue(undefined, type);
                                    }
                                    else {
                                        if (valuecell.value === undefined) {
                                            that.getValue(undefined, type);
                                        }
                                        else {
                                            value = valuecell.value
                                        }
                                    }
                                    if (!that.columnSource[x] || !that.columnSource[x]["DATA_TYPE"]) {
                                        continue;
                                    }
                                    if (!that.columnSource[x] || !that.columnSource[x]["DATA_COLUMN_NAME"]) {
                                        continue;
                                    }
                                    const name = that.columnSource[x]["DATA_COLUMN_NAME"];
                                    if (type === "STRING") {
                                        value = String((value || ""));
                                    }
                                    else if (type === "DATE" || type === "DATETIME") {
                                        if (Number(value)) {
                                            value = value.ToDate(value);
                                        }
                                        else {
                                            let valuedate = new Date(value);
                                            if (typeof value === 'string' && value.IsFormat("yyyy-MM-dd")) {
                                                valuedate = new Date(valuedate.getFullYear(), valuedate.getMonth(), valuedate.getDate(), 0, 0, 0, 0);
                                            }
                                            if (!(valuedate instanceof Date && !isNaN(valuedate))) {
                                                that._.ui.Notification.warning(MSG_WRONG_DATE_IMPORT.innerText + " : " + "line: " + (i + 1) + "," + name);
                                                reject(valuedate);
                                                break;
                                            }
                                            value = valuedate;
                                        }
                                    }
                                    else if (type === "INT" || type === "DECIMAIL") {
                                        value = value;
                                    }
                                    else if (type === "BOOLEAN") {
                                        value = value;
                                    }
                                    item[name] = value;
                                }
                                itemArray[i - 1] = item;
                            }
                        }
                    }
                }
                resolve(itemArray);
            });
        },
        isDuplicate: function (item) {
            let that = this;
            if (this.primaryKey.length === 0) {
                this.primaryKey = this.columnSource.filter(x => x.IS_PR_KEY == 1 || x.IS_PR_KEY == true);
            }
            if (this.primaryKey.length === 0) {
                return false;
            }
            let text = "Duplicate: ";
            let code = "";
            for (let k = 0; k < that.primaryKey.length; k++) {
                const n = that.primaryKey[k];
                if (n.DATA_TYPE == "DATE") {
                    code += (code === "") ? ` GetTime(x["${n.DATA_COLUMN_NAME}"]) == '${GetTime(item[n.DATA_COLUMN_NAME])}'` : ` && GetTime(x["${n.DATA_COLUMN_NAME}"]) == '${GetTime(item[n.DATA_COLUMN_NAME])}'`;
                }
                else {
                    code += (code === "") ? ` x["${n.DATA_COLUMN_NAME}"] == '${item[n.DATA_COLUMN_NAME]}'` : ` && x["${n.DATA_COLUMN_NAME}"] == '${item[n.DATA_COLUMN_NAME]}'`;
                }
                text += (n.DATA_TYPE == "DATE") ? (" | " + GetTime(item[n.DATA_COLUMN_NAME])) : (" | " + item[n.DATA_COLUMN_NAME]);
            }
            let checkdata = this._.ui.grid.dataSource.data();
            code = "let finds = checkdata.find(x => " + code + "); return finds ";
            let foundFunction = new Function("checkdata", code);
            let found = foundFunction(checkdata);
            //let found = this._.ui.grid.dataSource.data().find(function (x) {
            //    let isdup = true;
            //    for (let k = 0; k < that.primaryKey.length; k++) {
            //        const n = that.primaryKey[k];
            //        if (n.DATA_TYPE == "DATE") {
            //            if (GetTime(x[n.DATA_COLUMN_NAME]) != GetTime(item[n.DATA_COLUMN_NAME])) {
            //                isdup = false;
            //                break;
            //            }
            //        }
            //        else {
            //            if (x[n.DATA_COLUMN_NAME] != item[n.DATA_COLUMN_NAME]) {
            //                isdup = false;
            //                break;
            //            }
            //        }
            //        text += (n.DATA_TYPE == "DATE") ? (" | " + GetTime(x[n.DATA_COLUMN_NAME])) : (" | " + x[n.DATA_COLUMN_NAME]);
            //    }
            //    if (isdup) {
            //        return x;
            //    }
            //    return undefined;
            //});
            if (found !== undefined) {
                this._.ui.Notification.error(text);
                return true;
            }
            return false;
        },
        addGridPromise: false,
        addGrid: function (itemArray, event) {
            let that = this;
            let isduplicate = false;
            for (let i = 0; i < itemArray.length; i++) {
                let item = itemArray[i];
                let data = {};
                this.columnSource.map(function (m) {
                    data[m.DATA_COLUMN_NAME] = item[m.DATA_COLUMN_NAME]
                });
                   
                let IdField = this._.IdField;
                let schema = this._.grid.source.schema[IdField];

                if (schema != undefined && (schema.DataType === "string" || schema.DataType === "number")) {
                    /* Tạo dữ liệu trên client */
                    isduplicate = this.isDuplicate(item);
                    if (!isduplicate) {
                        let row = new this._.grid.source.define();
                        row.STATUS_ROWS = true;
                        if (Array.isArray(data))
                            $.extend(row, data[0]);
                        else
                            $.extend(row, data);
                        window[this._.model].set(this._.row, row);
                        row = this._.Create.Default(window[this._.model].get(this._.row));
                        this._.ui.grid.dataSource.insert(0, row).set("dirty", true);
                        this._.ui.grid.select("tr:eq(0)");
                    }

                }
                else {
                    /* Tạo dữ liệu từ server */
                    this._.Create.AddNewRow()
                        .done(function (dt) {
                            isduplicate = this.isDuplicate(item);
                            if (!isduplicate) {
                                let row = new that._.grid.source.define();
                                $.extend(row, dt[0]);
                                row.STATUS_ROWS = true;
                                if (Array.isArray(data))
                                    $.extend(row, data[0]);
                                else
                                    $.extend(row, data);
                                window[that._.model].set(that._.row, row);
                                row = that._.Create.Default(window[that._.model].get(that._.row));
                                that._.ui.grid.dataSource.insert(0, row).set("dirty", true);
                                that._.ui.grid.select("tr:eq(0)");
                            }
                        })
                        .fail(function (x) {
                            if (x.responseText) {
                                that._.fn.ErrorHandling(x);
                            }
                            console.log(x);
                        });
                    }
            }
            this._.ui.grid.refresh();
        },
        toolbar: function() {
            let that = this;
            return {
                home: [
                    {
                        type: "button",
                        text: "",
                        showText: "both",
                        icon: "question-circle",
                        click: function () {
                            window.open(`/tutorial#${window.location.pathname.replaceAll("/","")}`);
                        }
                    },
                    {
                        type: "button",
                        text: TextKey("lbl_btnTemplate"),
                        showText: "both",
                        icon: "template-manager",
                        click: function () {
                            if (sessionStorage.USER_GROUP_ID !== "ADMIN") {
                                that._.ui.Notification.warning($("#MSG_PERMISSION_ADMIN").text());
                                return;
                            }
                            window.open(`/import-template?tran_id=${that.tran_id()}&table_name=${that.table_name()}`);
                        }
                    },
                    {
                        id: "btnImportDraft" + this._.index,
                        type: "button",
                        text: TextKey("lbl_btnImportDraft"),
                        showText: "both",
                        icon: "import",
                        click: async function (event) {
                            try {
                                that.itemArray = await that.getArray();
                                if (that.addGridPromise) {
                                    let rs = await that.addGrid(that.itemArray, event);
                                    if (rs) {
                                        if (that._.ui.dl_Import) {
                                            that._.ui.dl_Import.close();
                                        }
                                    }
                                    if (that._.Server.isRules) {
                                        try {
                                            let rs = await that._.Server.Rules(event);
                                            if (rs) {
                                                let errmsg = "";
                                                const grid = that._.Update.Grid();
                                                const column = that._.Server.column;
                                                let data = grid.dataSource.data();
                                                for (let i = 0; i < data.length; i++) {
                                                    let rowRules = data[i];
                                                    let employeeid = (rowRules && rowRules.EMPLOYEE_ID) ? rowRules.EMPLOYEE_ID : "";
                                                    let msgvalue = data[i][column];
                                                    if (msgvalue && msgvalue.trim().length > 0 && msgvalue.trim() != "{}") {
                                                        try {
                                                            const msg_json = JSON.parse(msgvalue);
                                                            const keys = Object.keys(msg_json);
                                                            for (let key in msg_json) {
                                                                if (msg_json.hasOwnProperty(key)) {
                                                                    let idx = keys.indexOf(key);
                                                                    msg_json[key].forEach((item, index) => {
                                                                        let text = TextKey(item);
                                                                        text = (text) ? text : item;
                                                                        errmsg += (idx == 0) ? ((i + 1) + ". " + employeeid + " : " + text + "<br/>") : (text + "<br/>")
                                                                    });
                                                                }
                                                            }
                                                        }
                                                        catch (exj) {
                                                            errmsg += msgvalue + "<br/>"
                                                        }
                                                    }
                                                }
                                                if (errmsg.trim().length > 0) {
                                                    errmsg = `<pre style='border:none;color: inherit;padding:0;margin:13px 0;background-color: transparent;'>${errmsg}</pre>`;
                                                    let conf = await kendoConfirm(TextKey("msg_view_open_error"));
                                                    if (conf) {
                                                        let html = `<pre style='color: red;'>${that._.fn.ErrorMsg(errmsg)}</pre>`;
                                                        that._.fn.OpenConfirmWindow(html);
                                                    }
                                                    else {
                                                        that._.fn.ErrorHandling(errmsg);
                                                    }
                                                }
                                            }

                                        } catch (ex) {
                                            that._.fn.ErrorHandling(ex);
                                        }
                                    }
                                }
                                else {
                                    that.addGrid(that.itemArray, event);
                                    if (that._.ui.dl_Import) {
                                        that._.ui.dl_Import.close();
                                    }
                                    if (that._.Server.isRules) {
                                        try {
                                            let rs = await that._.Server.Rules(event);
                                            if (rs) {
                                                let errmsg = "";
                                                const grid = that._.Update.Grid();
                                                const column = that._.Server.column;
                                                let data = grid.dataSource.data();
                                                for (let i = 0; i < data.length; i++) {
                                                    let rowRules = data[i];
                                                    let employeeid = (rowRules && rowRules.EMPLOYEE_ID) ? rowRules.EMPLOYEE_ID : "";
                                                    let msgvalue = data[i][column];
                                                    if (msgvalue && msgvalue.trim().length > 0 && msgvalue.trim() != "{}") {
                                                        try {
                                                            const msg_json = JSON.parse(msgvalue);
                                                            const keys = Object.keys(msg_json);
                                                            for (let key in msg_json) {
                                                                if (msg_json.hasOwnProperty(key)) {
                                                                    let idx = keys.indexOf(key);
                                                                    msg_json[key].forEach((item, index) => {
                                                                        let text = TextKey(item);
                                                                        text = (text) ? text : item;
                                                                        errmsg += (idx == 0) ? ((i + 1) + ". " + employeeid + " : " + text + "<br/>") : (text + "<br/>")
                                                                    });
                                                                }
                                                            }
                                                        }
                                                        catch (exj) {
                                                            errmsg += msgvalue + "<br/>"
                                                        }
                                                    }
                                                }
                                                if (errmsg.trim().length > 0) {
                                                    errmsg = `<pre style='border:none;color: inherit;padding:0;margin:13px 0;background-color: transparent;'>${errmsg}</pre>`;
                                                    let conf = await kendoConfirm(TextKey("msg_view_open_error"));
                                                    if (conf) {
                                                        let html = `<pre style='color: red;'>${that._.fn.ErrorMsg(errmsg)}</pre>`;
                                                        that._.fn.OpenConfirmWindow(html);
                                                    }
                                                    else {
                                                        that._.fn.ErrorHandling(errmsg);
                                                    }
                                                }
                                            }

                                        } catch (ex) {
                                            that._.fn.ErrorHandling(ex);
                                        }
                                    }
                                }
                            } catch (e) {
                                if (e) {
                                    let conf = await kendoConfirm(TextKey("msg_view_open_error"));
                                    if (conf) {
                                        let html = `<pre style='color: red;'>${that._.fn.ErrorMsg(e)}</pre>`;
                                        that._.fn.OpenConfirmWindow(html);
                                    }
                                    else {
                                        that._.fn.ErrorHandling(e);
                                    }
                                }
                            }
                        }
                    },
                    {
                        id: "btnImportApproved" + this._.index,
                        type: "button",
                        text: TextKey("lbl_btnImportApproved"),
                        showText: "both",
                        icon: "track-changes-accept-all",
                        hidden: true,
                        click: async function (event) {
                            try {
                                that.itemArray = await that.getArray();
                                if (that.addGridPromise) {
                                    let rs = await that.addGrid(that.itemArray, event);
                                    if (rs) {
                                        if (that._.ui.dl_Import) {
                                            that._.ui.dl_Import.close();
                                        }
                                    }
                                } else {
                                    that.addGrid(that.itemArray, event);
                                    if (that._.ui.dl_Import) {
                                        that._.ui.dl_Import.close();
                                    }
                                }
                            } catch (e) {
                                if (e) {
                                    that._.fn.ErrorHandling(e);
                                }
                            }
                        }
                    },
                    "open", "exportAs",
                    ["cut", "copy", "paste"],
                    ["bold", "italic", "underline"],
                    "backgroundColor", "textColor", "borders",
                    "fontFamily", "textWrap", "fontSize",
                    "alignment", ["formatDecreaseDecimal", "formatIncreaseDecimal"], "format", "merge", "filter",
                    "freeze"
                ]
            }
        },
        readColumn: function () {
            let d = $.Deferred();
            let that = this;
            //this.Progress(true);
            $.ajax({
                type: "GET",
                headers: { 'MENU_ID': this._.MenuId },
                url: "/" + this._.Controller + "/LoadImportcolumn",
                contentType: "application/json; charset=utf-8",
                dataType: 'json',
                data: this.Data()
            }).done(function (result) {
                let cells = [];
                that.columnSource = result;
                for (let i = 0; i < result.length; i++) {
                    that.columns[i] = { index: i, width: 150, type: result[i]["DATA_TYPE"] };
                    cells[i] = { index: i, background: "#eceff1", bold: true, color: "#000000", textAlign: "center", value: result[i]["EXCEL_COLUMN_NO"] };
                }
                that.rows[0] = { cells: cells, index: 0 }
                //setTimeout(function () { that.Progress(false); }, 500);
                d.resolve(result);
            })
            .fail(function (x) {
                //that.Progress(false);
                d.reject(x);
            });
            return d.promise();
        },
        spreadsheet: function () {
            if (!this._.ui["import_spreadsheet" + this._.index]) {
                this._.ui["import_spreadsheet" + this._.index] = $("#import_spreadsheet" + this._.index).kendoSpreadsheet({
                    toolbar: this.toolbar(),
                    sheets: [
                        {
                            name: "Sheet",
                            //mergedCells: [
                            //    "A1:G1",
                            //    "A2:F2"
                            //],
                            //filter: {
                            //    ref: "A1:A8",
                            //    columns: []
                            //},
                            columns: this.columns,
                            rows: this.rows,
                        }
                    ],
                    changing: function (e) {
                        if (e.changeType === "edit" || e.changeType === "paste") {
                            if (Array.isArray(e.data) && e.data.length > 0) {
                                for (let x = 0; x < e.data.length; x++) {
                                    for (let y = 0; y < e.data[x].length; y++) {
                                        if (!e.data[x][y].format) {
                                            e.data[x][y].format = "@";
                                        }
                                    }
                                }
                            }
                            if (e.range.format() === undefined || e.range.format() === null || e.range.format() === "") {
                                e.range.format("@");
                            }
                        }
                    }
                }).data("kendoSpreadsheet");
            }
        },
        Excel: function () {
            let that = this;
            this.Dialog();
            this.readColumn().done(function (rs) {
                that.spreadsheet();
                if (that._.ui.dl_Import) {
                    that._.ui.dl_Import.open().center().maximize();
                }
            });
        },
        Dialog: function () {
            let _this = this;
            if (!this._.ui.dl_Import) {
                if ($("#dl_Import" + this._.index).length === 0) {
                    $("#" + this._.pageid).append(`
                        <div id='dl_Import${this._.index}' style="padding:0;">
                            <div id="import_spreadsheet${this._.index}" style="width:100%"></div>
                        </div>
                    `);
                }
                this._.ui.dl_Import =
                    $("#dl_Import" + this._.index).kendoWindow({
                        modal: true,
                        width: (kendo.support.mobileOS || $(window).width() < 768) ? ($(window).width() - 21) : "auto",
                        height: "auto",
                        actions: ["Minimize", "Maximize", "Close"],
                        visible: false,
                        resizable: false,
                        title: $('#lbl_dl_Import' + this._.index).text(),
                    }).data("kendoWindow");
            }
        },
    };
    Email = {
        _: this,
        /* Cho gõ ghi chú */
        isDialog: true,
        url() { return "/" + this._.Controller + "/SendEmail"; },
        Rules: function () {
            return true;
        },
        /* Tạo dữ liệu đẩy xuống server */
        Data: function () {
            let row = window[this._.model][this._.row];
            return {
                PR_KEY: row[this._.IdField],
                PR_ORG: this._.ui.Pr_Org.value(),
            }
        },
        /* Xủ lý sau khi nhận kết quả trả về*/
        After: function (rs) {
            if (rs.EXCEPTION_ID === 0)
                this._.ui.Notification.success(rs.EXCEPTION_MESSAGE);
            else
                this._.ui.Notification.error(rs.EXCEPTION_MESSAGE);
            if (this._.Email.isDialog)
                this._.ui.dl_Email.close();
            this.Progress(false);
        },
        /* Vẽ Dialog chọn phòng ban */
        Dialog: function () {
            let _this = this;
            if (!this._.ui.dl_Email) {
                if ($(`#dl_Email${this._.index}`).length === 0) {
                    $("#" + this._.pageid).append(`<div id='dl_Email${this._.index}' style="display: none; padding: 0 0;"></div>`);
                    this.Form();
                    if (this.isDialog) {
                        $(`#dl_Email${this._.index}`).append(`
                                <div class="" style="width:100%;">
                                    <a id='btn_SendEmail${this._.index}' class='k-button k-info-colored choose' style="float:right;padding:5px;margin-right:15px;"><span class='k-icon k-i-email'></span>&nbsp;Send</a>
                                </div>`);
                    }
                }
                this._.ui.dl_Email =
                    $(`#dl_Email${this._.index}`)
                        .kendoWindow({
                            modal: true,
                            title: $("#lbl_Email_title").text(),
                            width: (kendo.support.mobileOS === true || $(window).width() <= 768) ? ($(window).width() - 21) : 600,
                            height: (kendo.support.mobileOS === true || $(window).width() <= 768) ? ($(window).height() - 50) : 460,
                        }).data("kendoWindow");

                $(`#btn_SendEmail${this._.index}`)
                    .on("click", function () {
                        _this.Execute();
                    });
            }
        },
        /* Vẽ Form chọn phòng ban */
        Form: function () {
            let _this = this;
            this.Pr_Org_Id = `cbo_Pr_Org${this._.index}`;
            if ($("#" + this.Pr_Org_Id).length === 0) {
                $(`#dl_Email${this._.index}`).append(`<input id='${this.Pr_Org_Id}' />`);
            }

            if (!this._.ui.Pr_Org) {
                this._.ui.Pr_Org =
                    $(`#${this.Pr_Org_Id}`)
                        .kendoChoose({
                            height: 360,
                            multiple: true,
                            id: "PR_ORGANIZATION_ID",
                            title: "Choose organization...",
                            filterArr: ["PR_ORGANIZATION_ID", "PR_ORGANIZATION_NAME"],
                            template: "#= PR_ORGANIZATION_ID # - #= PR_ORGANIZATION_NAME #",
                            dataSource: {
                                transport: {
                                    read: {
                                        dataType: "json",
                                        url: `/Share/Get_PrOrg`,
                                        data: {}
                                    }
                                }
                            },
                            change: function (e) {
                                //let dt = this._.DataSet.DM_COMMUNES.filter(x => x.DISTRICT_ID === e.item.DISTRICT_ID);
                                //this._.ui.P_COMMUNES_ID.setData(dt);
                            }
                        }).data("kendoChoose");
            }
        },
        /* Thực hiện gửi kế hoạch */
        Execute: function () {
            let _this = this;
            //không thỏa mãn điều kiện thì dừng luôn
            if (!this.Rules())
                return;
            this.Progress(true);
            $.post(this.url(), this.Data())
                .done(function (rs) {
                    rs = JSON.parse(rs);
                    if (rs.Errors) {
                        return _this.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                    }
                    _this.After(rs);
                });
        },
        Progress: function (bool) { /* xử lý khóa màn hình */
            kendo.ui.progress($(`#${this._.pageid}`), bool);
            kendo.ui.progress($(`#dl_Email${this._.index}`), bool);
        },
    };
    Zalo = {/*Sự kiên zalo, gửi BC...*/
        _: this,
        isNote: true, /* Cho gõ ghi chú */
        isDialog: true, /* Mở hộp thoại */
        url() {
            return "/" + this._.Controller + "/SendZalo";
        },
        idNote() {
            return `txt_Zalo${this._.index}`
        },
        Data: function () {/* Tạo dữ liệu đẩy xuống server */
            let IdField = this._.IdField
            let tr = this._.ui.grid.select();
            let item = new Array();
            for (let i = 0; i < tr.length; i++) {
                item[i] = this._.ui.grid.dataItem(tr[i]);
            }
            let listprkey = item.map(x => x[IdField]);
            listprkey = Array.from(new Set(listprkey));
            return {
                PR_KEY: listprkey.join(","),
                NOTE: $(`#${this.idNote()}`).val()
            }
        },
        Dirty: function () {
            let d = $.Deferred();
            let items = [];
            let dirty = false;
            try {
                if (window[this._.model][this._.row].dirty === true) {
                    dirty = true;
                }
                d.resolve(dirty);
            }
            catch (e) {
                d.reject(e);
            }
            return d.promise();
        },
        Rules: function () {/* Thực hiện gửi kế hoạch */
            return true;
        },
        After: function (rs) {/* Xủ lý sau khi nhận kết quả trả về*/
            if (rs.EXCEPTION_ID === 0)
                this._.ui.Notification.success(rs.EXCEPTION_MESSAGE);
            else
                this._.ui.Notification.error(rs.EXCEPTION_MESSAGE);
            if (this._.Zalo.isDialog)
                this._.ui.dl_Zalo.close();
            this.Progress(false);
        },
        Dialog: function () {
            let _this = this;
            if (!this._.ui.dl_Zalo) {
                if ($("#dl_Zalo" + this._.index).length === 0) {
                    $("#" + this._.pageid).append(`<div id='dl_Zalo${this._.index}'></div>`);
                }
                this._.ui.dl_Zalo =
                    $("#dl_Zalo" + this._.index).kendoDialog({
                        width: this.isNote ? 400 : 300,
                        title: $("#lbl_zalo_title").text(),
                        modal: true,
                        content: `<textarea id="${this.idNote()}" class="k-textbox" style="width:100%;${(this.isNote) ? '' : 'display:none;'}" rows="4" maxlength="500"></textarea>`,
                        actions: [
                            {
                                text: TextKey("lbl_btn_ok"),
                                primary: true,
                                action: function () {
                                    return _this.Execute();
                                }
                            },
                            {
                                text: TextKey("lbl_btn_cancel"),
                            }
                        ]
                    }).data("kendoDialog");
            }
        },
        Execute: function () {
            let _this = this;
            /* không thỏa mãn điều kiện thì dừng luôn */
            const require = $("#msg_Zalo_Require").text();
            if (require.length > 0) {
                const note = $("#" + this.idNote()).val();
                if (note === undefined || note === null || note === "") {
                    this._.ui.Notification.warning(require);
                    return false;
                }
            }
            if (!this.Rules())
                return false;

            this.Progress(true);
            $.post(this.url(), this.Data())
                .done(function (rs) {
                    rs = JSON.parse(rs);
                    if (rs.Errors) {
                        _this.Progress(false);
                        return _this._.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                    }
                    _this.After(rs);
                });
        },
        Progress: function (bool) {/* xử lý khóa màn hình */
            kendo.ui.progress($(`#${this._.pageid}`), bool);
            kendo.ui.progress($(`#${this._.popup.id}`), bool);
        },
        AssignTo: function () {
            if (this._.Job_Tran_Id && this._.Job_Tran_Id !== "") {
                try {
                    if (ftsvn) ftsvn.server.sendJob(this._.Job_Tran_Id, this._.Assign.String());
                } catch (ex) {}
            }
        },
    }
    Preview = {
        _: this,
        idframe: function () {
            return `fr_Preview${this._.index}`;
        },
        Open: function () {
            if (this._.ui.dl_Preview)
                this._.ui.dl_Preview.center().open().maximize();
        },
        Close: function () {
            this._.ui.dl_Preview.close();
        },
        Dialog: function () {
            if (!this._.ui.dl_Preview) {
                if ($("#dl_Preview" + this._.index).length === 0) {
                    $(`#${this._.pageid}`).append(`
                        <div id='dl_Preview${this._.index}' style="display: none; padding: 0 0;">
                            <iframe id='fr_Preview${this._.index}' src="https://docs.google.com/viewer?url=http://infolab.stanford.edu/pub/papers/google.pdf&embedded=true" style="width:100%; height:99.4%" frameborder="0"></iframe>
                        </div>
                    `);
                }
                this._.ui.dl_Preview =
                    $("#dl_Preview" + this._.index).kendoWindow({
                        modal: true,
                        //title: $("#lbl_preview").text(),
                    }).data("kendoWindow");
            }
        },
        Execute: function (url) {/* Thực hiện hủy duyệt */
            let _this = this;
            if (this._.Storage_Config == 2) {
                $.getJSON('/File/OpenFile', { STORAGE_CONFIG: this._.Storage_Config, FtpFile: url }, function (rs) {
                    _this.GetLink(rs.URL);
                });
                return;
            }
            this.GetLink(url);
        },
        GetLink: function (url) {
            url = location.origin + "/" + url.replace(/^\//, '');
            this.Dialog();
            this.Open();
            let src = "https://docs.google.com/viewer?url=" + url + "&embedded=true";
            if ($.fn.isfile(url.toLowerCase(), "pdf")) {
                if (!kendo.support.mobileOS) {
                    src = url;
                }
                else {
                    src = `${window.location.protocol}//${window.location.host}/PDF/preview?id=${encodeURIComponent(url)}`;
                }
            }
            else if ($.fn.isImage(url.toLowerCase())) {
                src = url;
            }
            $("#fr_Preview" + this._.index).attr("src", src);
        }
    };
    Print = {
        _: this,
        filename: "",
        filepath: "",
        isDialog: true,
        isPreviewDialog: true,
        valuefield: "PR_KEY",
        textfield: "OUTPUT_NAME",
        ishtml: false,
        isNetwork: false,
        idPrint: () => {
            return "dl_Print" + this.index;
        },
        idNetwork: () => {
            return "radio_Network" + this.index;
        },
        idIsPreview: () => {
            return "chk_isPreview" + this.index;
        },
        idIndexSign: () => {
            return "btnIndexSign" + this.index;
        },
        value: () => {
            return $(`#TranPrint${this.index} option:selected`).val();
        },
        Url: () => {
            if (this.Print.ishtml) {
                /* mẫu in text/html */
                return "/TranPrint/LoadListTemplates";
            }
            /* load mẫu in file .rpex */
            return "/TranPrint/LoadListPrint";
        },
        Data: () => {
            return { tran_id: this.Job_Tran_Id }
        },
        UrlPreview: () => {
            if (this.Print.ishtml) {
                /* mẫu in text/html */
                return "/TranPrint/PrintTemp";
            }
            /* load mẫu in file .rpex */
            return `/${this.Controller}/Print`;
        },
        DataPreview: (isSignField = false) => {
            return {
                value: this.Print.value(),
                tablename: this.TableName,
                pr_key: window[this.model][this.row][this.IdField],
                tran_id: this.Job_Tran_Id,
                isSignField: isSignField,
            }
        },
        UrlEditHtml: () => {
            window.condition = {
                IsEdit: true,
                TranId: this.Job_Tran_Id,
                Key: this.Print.value(),
                Pr_Key: window[this.model][this.row][this.IdField]
            };
            return location.origin + "/TranPrint/Editor_Templates?" + encodeURIComponent("value=" + this.Print.value() + "&local=" + this.Print.UrlPreview() /* + "&pr_key=" + th.condition.pr_key +*/);
        },
        Open: function () {
            if (this._.ui.dl_Print)
                this._.ui.dl_Print.center().open().maximize();
        },
        Close: function () {
            this._.ui.dl_Print.close();
        },
        Form: function () {
            /* Vẽ Form */
        },
        Dialog: function () {
            let that = this;
            if (this.isDialog) {
                if (!this._.ui.dl_Print) {
                    if ($("#dl_Print" + this._.index).length === 0) {
                        $(`#${this._.pageid}`).append(`
                            <div id="dl_Print${this._.index}" style="display:none;padding: 0 0;">
                                <div id="modal_body${this._.index}" style="padding:15px;">
                                    <div>
                                    ${(!this.ishtml ? '' :
                                        `<div style="overflow: auto;margin-bottom: 10px; border-bottom: 1px solid #dddddd;">
                                            <a id="btnEditHtml${this._.index}" class="btn" style="float: right; padding:0;"><i class="fa fa-pencil-square" style="color: #463ba0;font-size: 17px;"></i>&nbsp;<span tkey='Edit_Form'>Sửa mẫu</span></a>
                                        </div>`
                                    )}
                                        <div style='margin-bottom: 10px;'>
                                        ${((this.ishtml || kendo.version == "2021.3.914") ? '' :
                                            `<div style='display: inline-flex;margin-right: 10px;'>
                                                <input id="${this.idIsPreview()}" type="checkbox" />
                                            </div>`
                                        )}
                                        ${ !this.isNetwork ? `<ul id='${this.idNetwork()}' style='display:none;'></ul>` : `<ul id='${this.idNetwork()}' style='display: inline-flex;'></ul>`}
                                            <a id="${this.idIndexSign()}" class="btn" style="float: right; padding:0;"><i class="fa fa-pencil-square" style="color: #463ba0;font-size: 17px;"></i>&nbsp;<span>${lbl_index_esign.innerText}</span></a>
                                        </div>
                                        <div id="div-space${this._.index}"></div>
                                        <div class="ListPrint" style="height:150px;">
                                            <select id='TranPrint${this._.index}' name='TranPrint' size=50 class="form-control" style="height:100%; font-size:15px; width:100%;box-sizing: border-box;"></select>
                                        </div>
                                    </div>
                                </div>
                                <div class="modal-footer" style="border:0;">
                                    <button id="btnPrintPreview${this._.index}" type="button" class="k-button k-primary pull-left" style="min-width:100px;"><i class="k-icon k-i-hyperlink-open"></i><span>${lbl_view.innerText}</span></button>
                                    <button id="btnPrintClose${this._.index}" type="button" class="k-button" style="min-width:100px;"><i class="k-icon k-i-close"></i><span>${lbl_close.innerText}</span></button>
                                </div>
                            </div>
                        `);
                    }
                    this._.ui.dl_Print = $("#dl_Print" + this._.index).kendoWindow({
                        modal: true,
                        title: $("#lbl_choose_print").text(),
                        width: (kendo.support.mobileOS || $(window).width() < 768) ? ($(window).width() - 21) : 400,
                    }).data("kendoWindow");
                    if (!this._.ui.chk_isPreview) {
                        if (kendo.version == "2021.3.914") {
                            /* Bản cũ không chạy kendoCheckBox */
                        }
                        else {
                            this._.ui.chk_isPreview = $("#" + this.idIsPreview()).kendoCheckBox({
                                checked: false,
                                encoded: false,
                                label: `<lable>${lbl_is_use_popup.innerText}</lable>`,
                            }).data("kendoCheckBox");
                        }
                        
                    }
                    if (!this._.ui.radio_Network) {
                        this._.ui.radio_Network = $("#" + this.idNetwork()).kendoRadioGroup({
                            value: "internet",
                            layout: "horizontal",
                            labelPosition: "after",
                            items: [
                                { encoded: false, value: "internet", label: `<label style='margin: 0;'>${lbl_is_internet.innerText}</label>` },
                                { encoded: false, value: "lan", label: `<label style='margin: 0;'>${lbl_is_lan.innerText}</label>` }
                            ],
                        }).data("kendoRadioGroup");
                    }
                    if (!this._.ui.btnPrintClose) {
                        this._.ui.btnPrintClose = $("#btnPrintClose" + this._.index).kendoButton({
                            click: function () {
                                that.Close();
                            }
                        }).data("kendoButton");
                    }
                    if (!this._.ui.btnPrintPreview) {
                        this._.ui.btnPrintPreview = $("#btnPrintPreview" + this._.index).kendoButton({
                            click: function () {
                                that.Preview();
                            }
                        }).data("kendoButton");
                    }
                    if (!this._.ui.btnEditHtml && this.ishtml) {
                        this._.ui.btnEditHtml = $("#btnEditHtml" + this._.index).kendoButton({
                            click: function () {
                                //if (sessionStorage.USER_GROUP_ID.indexOf("ADMIN") === -1) {
                                //    return that._.ui.Notification.error("MSG_PERMISSION_ADMIN");
                                //}                                
                                window.open(that.UrlEditHtml(), "_blank");
                            }
                        });
                    }
                    if (!this._.ui.dl_signField) {
                        if ($("#dl_signField" + this._.index).length === 0) {
                            $(`#${this._.pageid}`).append(`<div id="dl_signField${this._.index}" style="display:none;padding: 0 0;"></div>`);
                        }
                        this._.ui.dl_signField = $("#dl_signField" + this._.index).kendoWindow({
                            actions: ["Close"],
                            width: "850px",
                            height: GetHeightBody() - 300,
                            modal: true,
                            close: function (e) {}
                        }).data("kendoWindow");
                    }
                    if (!this._.ui.btnIndexSign) {
                        this._.ui.btnIndexSign = $("#" + this.idIndexSign()).kendoButton({
                            click: async function () {
                                try {
                                    if (sessionStorage.USER_GROUP_ID !== "ADMIN" && sessionStorage.LIST_USER_GROUP.indexOf(":ADMIN:") === -1) {
                                        return that._.ui.Notification.warning($("#MSG_PERMISSION_ADMIN").text());
                                    }
                                    let rs = await that.GetUrl(true);
                                    if (!that.ishtml) {
                                        if (rs.Errors) {
                                            return that._.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                                        }
                                        const PrKey_TranNo = that.value();
                                        const tran_id = that._.Job_Tran_Id;
                                        that._.ui.dl_signField.open().center();
                                        that._.ui.dl_signField.refresh({
                                            iframe: true,
                                            url: `/e-sign-field?id=${PrKey_TranNo}&tran_id=${tran_id}`,
                                        });
                                    }
                                }
                                catch (xhr) {
                                    that._.ui.Notification.error(xhr.status);
                                }
                            }
                        }).data("kendoButton");
                    }
                }
            }
            if (this.isPreviewDialog) {
                if (!this._.ui.dl_Preview) {
                    if ($("#dl_Preview" + this._.index).length === 0) {
                        $(`#${this._.pageid}`).append(`
                        <div id="dl_Preview${this._.index}" style="display:none; padding:0; overflow:hidden; position:unset; margin-right:-15px;">
                            <div id="ToolbarPreview${this._.index}" class="ToolbarEditor" style=""></div>
                            <div id="MainPreview${this._.index}" style="background-color: dimgray; height: 100%; display: inline-flex; width:99.5%; padding:0; overflow: hidden; margin: 0; box-sizing: border-box;"></div>
                        </div>`
                        );
                    }
                    this._.ui.dl_Preview = $("#dl_Preview" + this._.index).kendoWindow({
                        modal: true,
                        width: (kendo.support.mobileOS || $(window).width() < 768) ? ($(window).width() - 21) : 520,
                    }).data("kendoWindow");
                    if (!this._.ui.ToolbarPreview) {
                        this._.ui.ToolbarPreview = $("#ToolbarPreview" + this._.index).kendoToolBar({
                            items: [
                                {
                                    type: "splitButton",
                                    id: "mainButton",
                                    text: lbl_btnPreviewExport.innerText,
                                    menuButtons: [
                                        {
                                            text: "Pdf", id: "pdf" + that._.index, url: "", attributes: { "download": "" },
                                            click: function () {
                                                if (!that.ishtml) {
                                                    var link = document.createElement("a");
                                                    link.download = that.filename + ".pdf";
                                                    link.href = that.filepath + ".pdf";
                                                    link.click();
                                                }
                                                else {
                                                    var WordSection = document.getElementById("WordSection1");
                                                    var mar = "margin:2.5cm 2.5cm 2.5cm 2.5cm";
                                                    if (WordSection == null || WordSection == undefined) {
                                                        WordSection = document.getElementById("WordPage");
                                                    } else {
                                                        mar = WordSection.style.margin;
                                                    }
                                                    var printwindow = window.open('', 'PRINT', 'height=400,width=600');
                                                    printwindow.document.write('<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Strict//EN"');
                                                    printwindow.document.write('"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd">');
                                                    printwindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" xml:lang="en"><head><title>' + document.title + '</title>');
                                                    printwindow.document.write('<style> body{-webkit-print-color-adjust: exact;} <!-- @@page { margin:' + mar + '; } --> </style>');
                                                    printwindow.document.write('</head><body >');
                                                    printwindow.document.write(WordSection.innerHTML);
                                                    printwindow.document.write('</body></html>');
                                                    printwindow.document.close();
                                                    setTimeout(function () {
                                                        printwindow.focus();
                                                        printwindow.print();
                                                        printwindow.close();
                                                    }, 250);
                                                    return false;
                                                }
                                            }
                                        },
                                        {
                                            text: "Excel (.xls)", id: "xls" + that._.index, url: "", attributes: { "download": "" },
                                            click: function () {
                                                var link = document.createElement("a");
                                                link.download = that.filename + ".xls";
                                                link.href = that.filepath + ".xls";
                                                link.click();
                                            }
                                        },
                                        {
                                            text: "Excel (.xlsx)", id: "xlsx" + that._.index, url: "", attributes: { "download": "" },
                                            click: function () {
                                                var link = document.createElement("a");
                                                link.download = that.filename + ".xlsx";
                                                link.href = that.filepath + ".xlsx";
                                                link.click();
                                            }
                                        },
                                        {
                                            text: "Word (.doc)", id: "doc" + that._.index, url: "", attributes: { "download": "" },
                                            click: function () {
                                                if (!that.ishtml) {
                                                    var link = document.createElement("a");
                                                    link.download = that.filename + ".doc";
                                                    link.href = that.filepath + ".doc";
                                                    link.click();
                                                }
                                                else {
                                                    /* Xuất html sang file .doc */
                                                    $.when($.fn.Require("../../libs/ckeditor/plugins/htmltoword/FileSaver.js"),
                                                        $.fn.Require("../../libs/ckeditor/plugins/htmltoword/jquery.wordexport.js"))
                                                        .then(function () {
                                                            var WordSection = document.getElementById("WordSection1");
                                                            var mar = "margin:2.5cm 2.5cm 2.5cm 2.5cm";
                                                            if (WordSection == null || WordSection == undefined) {
                                                                WordSection = document.getElementById("WordPage");
                                                            }
                                                            else { mar = WordSection.style.margin; }
                                                            var style = "<!-- \
                                                                /* Style Definitions */" +
                                                                "@@page WordSection1{size:612.0pt 792.0pt; margin:" + mar + "; mso-header-margin:0cm; mso-footer-margin:36.0pt;mso-page-numbers:1;mso-paper-source:0;}" +
                                                                "div.WordSection1{page:WordSection1;}\
                                                                -->";
                                                            $("#WordSection1").wordExport({ styles: style });
                                                        }, function () { });
                                                }
                                            }
                                        }
                                    ]
                                },
                                { type: "separator" },
                                {
                                    type: "button",
                                    id: "btnPreviewPrint" + that._.index,
                                    text: lbl_btnPreviewPrint.innerText,
                                    icon: "print",
                                    click: function () {
                                        if (that.ishtml) {
                                            var WordSection = document.getElementById("WordSection1");
                                            var mar = "margin:2.5cm 2.5cm 2.5cm 2.5cm";
                                            if (WordSection == null || WordSection == undefined) {
                                                WordSection = document.getElementById("WordPage");
                                            } else {
                                                mar = WordSection.style.margin;
                                            }
                                            var mywindow = window.open('', 'PRINT', 'height=400,width=600');
                                            mywindow.document.write('<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Strict//EN"');
                                            mywindow.document.write('"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd">');
                                            mywindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" xml:lang="en"><head><title>' + document.title + '</title>');
                                            mywindow.document.write('<style> body{-webkit-print-color-adjust: exact;} <!-- @@page { margin:' + mar + '; } --> </style>');
                                            mywindow.document.write('</head><body >');
                                            mywindow.document.write(WordSection.innerHTML);
                                            mywindow.document.write('</body></html>');
                                            mywindow.document.close();
                                            setTimeout(function () {
                                                mywindow.focus();
                                                mywindow.print();
                                                mywindow.close();
                                            }, 250);
                                        }
                                        else {
                                            var w = window.open(window.location.protocol + '//' + window.location.host + '/' + that.filepath + '.pdf', 'PRINT', 'height=400,width=600');
                                            w.print();
                                        }
                                        return false;
                                    }
                                },
                                { type: "spacer" /* Đẩy button phía sau sang phải */ },
                                {
                                    type: "button",
                                    id: "btnPreviewClose" + that._.index,
                                    text: lbl_btnPreviewClose.innerText,
                                    icon: "x",
                                    attributes: { "style": "margin-right: 10px;" },
                                    click: function () {
                                        if (that._.ui.dl_Preview)
                                            that._.ui.dl_Preview.close();
                                    },
                                }
                            ],
                        }).data("kendoToolBar");
                    }
                }
            }
            this.Form();
        },
        Execute: function () {/* Thực hiện hủy duyệt */
            let that = this;
            $.post(this.Url(), this.Data())
                .done(function (rs) {
                    rs = JSON.parse(rs);
                    if (rs.Errors) {
                        that.Progress(false);
                        return that._.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                    }
                    that.RenderOption(rs);
                    that.After(rs);
                    that.ClearClick();
                });
        },
        RenderOption: function (resource) {
            let html = '';
            for (let i = 0; i < resource.length; i++) {
                if (i === 0) {
                    html += '<option selected value=' + resource[i][this.valuefield] + '>' + resource[i][this.textfield] + '</option>';
                } else {
                    html += '<option value=' + resource[i][this.valuefield] + '>' + resource[i][this.textfield] + '</option>';
                }
            }
            if ($("#TranPrint" + this._.index).length > 0) {
                $("#TranPrint" + this._.index).html(html);
            }
        },
        After: function (rs) { },
        ClearClick: function () {
            this._.Toolbar.Print.isclick = false;
            this._.ToolbarEdit.Print.isclick = false;
        },
        Progress: function (bool) {/* xử lý khóa màn hình */
            kendo.ui.progress($(`#${this.idPrint()}`), bool);
            kendo.ui.progress($(`#${this._.popup.id}`), bool);
        },
        GetUrl: function (isSignField = false) {
            let that = this;
            that.Progress(true);
            return new Promise(function (resolve, reject) {
                $.ajax({
                    type: 'POST',
                    dataType: (that.ishtml) ? "html" : "json",
                    url: that.UrlPreview(),
                    data: that.DataPreview(isSignField),
                    success: function (rs, textStatus, jqXHR) {
                        that.Progress(false);
                        resolve(rs);
                    },
                    error: function (xhr) {
                        that.Progress(false);
                        reject(xhr);
                    }
                });
            });
        },
        Preview: async function () {
            let that = this;
            this.Progress(true);
            try {
                let rs = await that.GetUrl();
                if (that.ishtml) {
                    return that.OpenPopup(rs);
                }
                /* load mẫu in file .rpex */
                if (rs.Errors) {
                    return that._.ui.Notification.error(rs.Errors.SERVER.errors[0]);
                }
                that.filename = rs.split('/').pop();
                const ext = "." + that.filename.split('.').pop();
                that.filename = that.filename.replace(ext, "");
                let href = `${window.location.protocol}//${window.location.host}/PDF/preview?id=/${encodeURIComponent(rs.replace(/^\//, ''))}`;
                if (that._.ui.radio_Network && that._.ui.radio_Network.value() === "lan") {
                    href = `${window.location.protocol}//${window.location.host}/${(rs)}`;
                }
                that.filepath = rs.replace(ext, "");
                if (that.filepath.indexOf("/Ex/") == -1 && that.filepath.indexOf("Ex/") != -1) {
                    that.filepath = that.filepath.replace("Ex/", "/Ex/");
                }
                if (that._.ui.chk_isPreview && that._.ui.chk_isPreview.value()) {
                    that.OpenNewTab(href);
                }
                else {
                    that.OpenPopup(href);
                }
            }
            catch (xhr) {
                that._.ui.Notification.error(xhr.status);
            }
        },
        OpenPopup: function (result) {
            if (this._.ui.dl_Preview) {
                this._.ui.dl_Preview.center().toFront().maximize();
                this._.ui.dl_Preview.open();
                let height = this._.ui.dl_Preview.element.height() - this._.ui.ToolbarPreview.element.outerHeight(true) - 5;
                $('#MainPreview' + this._.index).height(height);
                if (this.ishtml)
                {
                    /* mẫu in text/html */
                    $('#PreviewMain').html('<div id="WordPage" style="overflow: hidden;box-sizing: border-box;width:21cm;min-height:29.7cm;background:#fff;margin:auto;border:0;box-shadow: 1px 0 0px 0px #ccc, -1px 0 0px 0px #ccc;" name="plugin">' + result + '</div>');
                }
                else
                {
                    /* mẫu in file .rpex */
                    $('#MainPreview' + this._.index).html(`<iframe style="width:100%;height:100%;" name="plugin" src='${result}' type="application/pdf" internalinstanceid="5" />`);
                }
            }
        },
        OpenNewTab: function (href) {
            if (this.GetMobile() === "iOS") {
                window.location.href = href;
            }
            else {
                window.open(href, "_blank");
            }
        },
        GetMobile: function () {
            const userAgent = navigator.userAgent || navigator.vendor || window.opera;
            // Windows Phone must come first because its UA also contains "Android"
            if (/windows phone/i.test(userAgent)) {
                return "Windows Phone";
            }
            if (/android/i.test(userAgent)) {
                return "Android";
            }
            // iOS detection from: http://stackoverflow.com/a/9039885/177710
            if (/iPad|iPhone|iPod/.test(userAgent) && !window.MSStream) {
                return "iOS";
            }
            return "unknown";
        },
    };
    Assign = {
        Array: () => {
            let Arr = [];
            if (window[this.model] && window[this.model][this.row]) {
                let obj = window[this.model][this.row];
                const column = ["EMPLOYEE_ID", "EMPLOYEE_ID_REG", "EMPLOYEE_ID_CHECK", "EMPLOYEE_ID_APPROVED", "APPROVED_EMPLOYEE_ID", "STEP_EMPLOYEE_ID"];
                column.forEach(k => { if (obj[k]) { Arr.push(obj[k]); } });
                Arr = Array.from(new Set(Arr));
            }
            return Arr
        },
        String: () => {
            return this.Assign.Array().join(",");
        },
    };
    Attach = {
        _: this,
        isDialog: true,
        pageable: false,
        pageSize: 10,
        MaxWidth: 1000,
        MaxHeight: 1000,
        row: () => { return this.row },
        IdField: () => { return this.IdField },
        idAttach: () => {
            return "dl_Attach" + this.index;
        },
        idToolbar: () => {
            return "AttachToolbar" + this.index;
        },
        idAttachment: () => {
            return "Attachment" + this.index;
        },
        idUpload: () => {
            return "Upload" + this.index;
        },
        idAttachAdd: () => {
            return "btnAttachAdd" + this.index;
        },
        height: () => {
            if (this.Attach.pageable) {
                return $(window).height() - 225;
            }
            return $(window).height() - 180;
        },
        scrollable: () => {
            if (this.Attach.pageable) {
                return true;
            }
            return "endless"
        },
        Action: {
            read: { name: "load", url: "/Ftp/Ftp" },
            upload: { name: "upload", url: "/Ftp/Ftp" },
            update: { name: "update", url: "/Ftp/SaveText" },
            destroy: { name: "delete", url: "/Ftp/Ftp" },
            download: { name: "download", url: "/Ftp/Ftp" },
            view: { name: "view", url: "/Ftp/Ftp" }
        },
        isgroup: false,
        group: {
            field: 'JOB_RQ_ATTACH_COMMENT',
            //dir: 'desc',
            //compare: function (a, b) {
            //    if (a.items.length === b.items.length) {
            //        return 0;
            //    } else if (a.items.length > b.items.length) {
            //        return 1;
            //    } else {
            //        return -1;
            //    }
            //}
        },
        Open: function () {
            if (this._.ui.dl_Attach)
                this._.ui.dl_Attach.center().open().maximize();
        },
        Close: function () {
            this._.ui.dl_Attach.close();
        },
        Form: function () {
            /* Vẽ Form */
        },
        template: function (response) {
            let temp = "", title = "", items = [];
            
            let src = "../libs/dayone/images/users/1.jpg";
            if (response.field && response.value) {
                items = response.items;
                const title = TextKey(response.value) || response.value;
                temp = `<h5 class="k-group-title" style="padding: 5px 13px 10px 13px; margin:0;width: 100%;display: flex;">${title}</h5>`;
            }
            else {
                items = [response];
            }
            
            for (let i = 0; i < items.length; i++) {
                let item = items[i];
                const is_excute_destroy = this.Destroy.Granted(response, item);
                const is_excute_update = this.Update.Granted(response, item);
                if (item && item.URL != undefined) {
                    let ext = item.URL.split('.').pop();
                    if (ext.toLowerCase() === "png" || ext.toLowerCase() === "jpeg" || ext.toLowerCase() === "jpg" || ext.toLowerCase() === "gif" || ext.toLowerCase() === "bmp") {
                        src = item.URL;
                    }
                    temp += `
                    <div class="k-listview-item" style="float:left;margin:0 12px 12px 12px;width: 280px;" data-uid="${item.uid}">
					    <div class="list-group-item align-items-center">
						    <div class="d-flex">
                                <img src="${src}" data-name='${item.FILE_NAME}' data-url='${item.URL}' data-link='${item.FILE_NAME_PATH}' alt="click image to view" title="click image to view" class="k-list-view avatar bg-transparent me-2" style="width:64px; height:64px;cursor: pointer;">
							    <div class="font-weight-semibold fs-13" style="height: 64px;overflow: auto;">
                                    <a href="javascript:void('')" role="button" class="${is_excute_update ? `k-edit-button` : ``}">${item.DESCRIPTION}</span>
                                    <span class="text-muted ms-2"></span>
                                </div>
							    <div class="ms-auto d-flex mt-4 text-end">
								    <a href="javascript:void('')" class="action-btns1 k-list-download" data-prkey='${item.PR_KEY}'  data-name='${item.FILE_NAME}' data-url='${item.URL}'>
                                        <i class="k-icon k-i-download text-drak"></i>
                                    </a>
                                    ${is_excute_destroy ? `<a href="javascript:void('')" class="action-btns1 me-0 k-delete-button"><i class="k-icon k-i-delete text-danger"></i></a>` : ''}
							    </div>
						    </div>
					    </div>
				    </div>`;
                }
            }
            return temp;
        },
        editTemplate: function (item) {
            let src = "../libs/dayone/images/users/1.jpg";
            let ext = item.URL.split('.').pop();
            if (ext.toLowerCase() === "png" || ext.toLowerCase() === "jpeg" || ext.toLowerCase() === "jpg" || ext.toLowerCase() === "gif" || ext.toLowerCase() === "bmp") {
                src = item.URL;
            }
            return `
                <div class="k-listview-item" style="float:left;margin:0 12px 12px 12px;width: 280px;">
					<div class="list-group-item align-items-center">
						<div class="d-md-flex">
							<img src="${src}" alt="img" class="avatar bg-transparent me-2" style="width:64px; height:64px;">
							<div class="font-weight-semibold fs-13" style="height: 64px;overflow: auto;">
                                <textarea data-role="textarea" name="DESCRIPTION" data-format="c" data-min="0" data-max="100" data-rows="5" data-bind="value: DESCRIPTION"></textarea>
                                <span class="text-muted ms-2"></span>
                            </div>
							<div class="ms-auto d-flex mt-4 text-end">
								<a href="javascript:void('')" role="button" class="k-update-button action-btns1"><i class="k-icon k-i-check text-success"></i></a>
								<a href="javascript:void('')" role="button" class="k-cancel-button action-btns1 me-0"><i class="k-icon k-i-cancel text-danger"></i></a>
							</div>
						</div>
					</div>
				</div>`;
        },
        ListView: function () {
            let that = this;
            if (!this._.ui.listAttachments) {
                const Action = that.Action;
                const group = (this.isgroup) ? that.group : undefined;
                this._.ui.listAttachments = $("#" + this.idAttachment()).kendoListView({
                    autoBind: false,
                    selectable: true,
                    pageable: this.pageable,
                    scrollable: this.scrollable(),
                    height: this.height(),
                    dataSource: new kendo.data.DataSource({
                        batch: true,
                        pageSize: this.pageSize,
                        group: group,
                        transport: {
                            read: {
                                url: Action.read.url,
                                dataType: "json",
                                data: function (options) {
                                    return that.Read.Data(options);
                                }
                            },
                            update: {
                                url: Action.update.url,
                                dataType: "json",
                                data: function (options) {
                                    return that.Update.Data(options);
                                }
                            },
                            destroy: {
                                url: Action.destroy.url,
                                dataType: "json",
                                data: function (options) {
                                    return that.Destroy.Data(options);
                                }
                            },
                            //create: {
                            //    url: Action.create.url,
                            //    dataType: "json"
                            //},
                            //parameterMap: function (options, operation) {
                            //    if (operation !== "read" && options.models) {
                            //        return { models: kendo.stringify(options.models) };
                            //    }
                            //}
                        },
                        schema: {
                            model: {
                                id: "PR_KEY",
                                fields: {
                                    PR_KEY: { type: "string", editable: false, nullable: true },
                                    FILE_NAME: { type: "string" },
                                    URL: { type: "string" },
                                    //UnitsInStock: { type: "number" }
                                }
                            },
                            data: function (rs) {
                                /* EXCEPTION_ID != 0 là lỗi  */
                                if (rs.EXCEPTION_ID && rs.EXCEPTION_ID !== 0) {
                                    let content = rs.EXCEPTION_MESSAGE;
                                    try {
                                        if ($("#" + content).length === 1) {
                                            content = $("#" + content).text();
                                        }
                                        if (rs.EXCEPTION_DATA)
                                            content = content + ": " + rs.EXCEPTION_DATA;
                                    }
                                    catch (ex) { }
                                    that._.ui.Notification.error(content);
                                    return [];
                                }
                                /* EXCEPTION_ID == 0 là success */
                                if (rs.EXCEPTION_ID == 0) {
                                    if (rs.EXCEPTION_DATA && rs.EXCEPTION_DATA.length > 0) {
                                        return rs.EXCEPTION_DATA;
                                    }
                                }
                                else {
                                    return rs;
                                }
                            },
                        },
                        requestEnd: function (e) {
                            that.requestEnd(e);
                        }
                    }),
                    template: function (e) {
                        return that.template(e);
                    },
                    editTemplate: function (item) {
                        return that.editTemplate(item);
                    },
                }).data("kendoListView");

                $(document).on("click", `#${this.idAttachment()} .k-list-download`, function (e) {
                    const is_excute = that.Download.is_excute;
                    if (!is_excute) {
                        return that._.ui.Notification.warning("MSG_NO_PERMISSION");
                    }
                    that.Download.Execute(e);
                });
                $(document).on("click", `#${this.idAttachment()} .k-list-view`, function (e) {
                    const is_excute = that.View.is_excute;
                    if (!is_excute) {
                        return that._.ui.Notification.warning("MSG_NO_PERMISSION");
                    }
                    
                    let ext = $(e.currentTarget).data("url").split('.').pop();
                    if (ext.toLowerCase() === "png" || ext.toLowerCase() === "jpeg" || ext.toLowerCase() === "jpg" || ext.toLowerCase() === "gif" || ext.toLowerCase() === "bmp" || ext.toLowerCase() === "pdf") {
                        that.View.Execute(e);
                    }
                });
                $("#" + that.idAttachAdd()).on("click", function (e) {
                    const is_excute = that.Upload.Granted(e);
                    if (!is_excute) {
                        return that._.ui.Notification.warning("MSG_NO_PERMISSION");
                    }
                    $("#" + that.idUpload()).click();
                    $("#" + that.idUpload()).data("idtagclick", that.idAttachAdd());
                    
                });
                $("#" + that.idUpload()).on("change", function (e) {
                    const is_excute = that.Upload.Granted(e);
                    if (!is_excute) {
                        return that._.ui.Notification.warning("MSG_NO_PERMISSION");
                    }
                    that.Upload.Execute(e);
                });
            }          
        },
        Dialog: function () {
            let that = this;
            if (this.isDialog) {
                if (!this._.ui.dl_Attach) {
                    if ($("#" + this.idAttach()).length === 0) {
                        $(`#${this._.pageid}`).append(`
                            <div id="${this.idAttach()}" style="display:none;padding: 0 0;">
                                <div style="padding:15px;">
                                    <div id="${this.idToolbar()}" class="">
                                        <div class="" style="width:280px;">
										    <a id="${this.idAttachAdd()}" class="list-group-item align-items-center text-center" style="padding:15px;cursor: pointer;">
											    <span class="text-center text-success" style="display: inline-block;width: 35px;height: 35px;border-radius: 50%;border: 3px solid;">
												    <i class="k-icon k-i-upload" style="font-size:18px; margin-top:5px;"></i>
											    </span>
										    </a>
                                            <input id='${this.idUpload()}' type='file' style="display:none;"  multiple />
									    </div>
                                    </div>
									<div id="${this.idAttachment()}" class="base-listview" style="margin-top:15px;"></div>
                                </div>
                            </div>
                        `);
                    }
                    this._.ui.dl_Attach = $("#dl_Attach" + this._.index).kendoWindow({
                        modal: true,
                        title: $("#lbl_attach_title").text(),
                        width: ($(window).width() - 21),
                        height: ($(window).height() - 21)
                    }).data("kendoWindow");
                }
            }
            this.Form();
        },
        UrlToFile: function (dataURL, type) {
            let blobBin = atob(dataURL.split(',')[1]);
            let array = [];
            for (let i = 0; i < blobBin.length; i++) {
                array.push(blobBin.charCodeAt(i));
            }
            let file = new Blob([new Uint8Array(array)], { type: type });
            return file;
        },
        ResizeImage: function (file) {
            let d = $.Deferred();
            let that = this;
            const filterType = /^(?:image\/bmp|image\/cis\-cod|image\/gif|image\/ief|image\/jpeg|image\/jpeg|image\/jpeg|image\/pipeg|image\/png|image\/svg\+xml|image\/tiff|image\/x\-cmu\-raster|image\/x\-cmx|image\/x\-icon|image\/x\-portable\-anymap|image\/x\-portable\-bitmap|image\/x\-portable\-graymap|image\/x\-portable\-pixmap|image\/x\-rgb|image\/x\-xbitmap|image\/x\-xpixmap|image\/x\-xwindowdump)$/i;
            if (!filterType.test(file.type)) {
                d.resolve(file);
            }
            //var fileReader = new FileReader();
            if (window.File && window.FileReader && window.FileList && window.Blob) {
                if (file) {
                    let reader = new FileReader();
                    // Set the image once loaded into file reader
                    reader.onload = function (e) {

                        var img = new Image();
                        img.onload = function () {
                            var canvas = document.createElement("canvas");
                            var ctx = canvas.getContext("2d");

                            var MAX_WIDTH = that.MaxWidth;
                            var MAX_HEIGHT = that.MaxHeight;
                            var width = img.width;
                            var height = img.height;

                            if (width > height) {
                                if (width > MAX_WIDTH) {
                                    height *= MAX_WIDTH / width;
                                    width = MAX_WIDTH;
                                }
                            } else {
                                if (height > MAX_HEIGHT) {
                                    width *= MAX_HEIGHT / height;
                                    height = MAX_HEIGHT;
                                }
                            }
                            canvas.width = width;
                            canvas.height = height;
                            ctx.drawImage(img, 0, 0, img.width, img.height, 0, 0, canvas.width, canvas.height);

                            let f = that.UrlToFile(canvas.toDataURL(file.type), file.type);
                            d.resolve(f);
                        }
                        img.src = e.target.result;
                    }
                    reader.readAsDataURL(file);
                }

            } else {
                //alert('The File APIs are not fully supported in this browser.');
                d.resolve(file);
            }

            return d.promise();
        },
        requestEnd: function (e) {
            
        },
        View: {
            _: this,
            is_excute: true,
            Data: function (e) {
                let d = $.Deferred();
                let that = this._.Attach;
                let formData = new FormData();
                formData.append("action", that.Action.view.name);
                formData.append("tranid", that._.Job_Tran_Id);
                if (that._.Storage_Config !== null && that._.Storage_Config !== "" && that._.Storage_Config !== undefined) {
                    formData.append("STORAGE_CONFIG", that._.Storage_Config);
                }
                formData.append("filename", $(e.currentTarget).data("name"));
                formData.append("filelink", $(e.currentTarget).data("link"));
                formData.append("url", $(e.currentTarget).data("url"));
                d.resolve(formData);

                return d.promise();
            },
            Execute: function (e) {
                let d = $.Deferred();
                let that = this._.Attach;
                let formData = null;
                this.Data(e).done(function (formdata) {
                    formData = formdata;
                    that.Progress(true);
                    $.ajax({
                        url: that.Action.view.url,
                        type: 'POST',
                        data: formData,
                        dataType: 'json',
                        async: false,
                        processData: false,
                        contentType: false,
                        success: function (data) {
                            that.Progress(false);
                            if (data.EXCEPTION_ID && data.EXCEPTION_ID !== 0) {
                                let content = data.EXCEPTION_MESSAGE;
                                try {
                                    if ($("#" + content).length === 1) {
                                        content = $("#" + content).text();
                                    }
                                    if (data.EXCEPTION_DATA)
                                        content = content + ": " + data.EXCEPTION_DATA;
                                }
                                catch (ex) { }
                                that._.ui.Notification.error(content);
                                return d.reject(content);
                            }
                            if (data.URL) {
                                if (e && e.using && e.using === "PdfViewer") {
                                    if (that._.PdfViewer) {
                                        that._.PdfViewer.Open(data.URL);
                                    }
                                }
                                else
                                {
                                    let href = window.location.protocol + "//" + window.location.host + data.URL;
                                    let link = document.createElement("a");
                                    link.setAttribute("target", "_blank");
                                    link.setAttribute("style", "display:none;");
                                    link.href = href;
                                    document.getElementById(that._.pageid).appendChild(link).click();
                                }                                
                            }
                            that.requestEnd({ type: that.Action.view.name, response: data });
                            d.resolve(data);
                        },
                        error: function (error) {
                            that.Progress(false);
                            that._.ui.Notification.error("error");
                            d.reject(error);
                        }
                    });

                }).fail(function (rs) {
                    that.Progress(false);
                    that._.ui.Notification.error(rs);
                    d.reject(rs);
                });
                return d.promise();
            }
        },
        Read: {
            _: this,
            Data: function (options) {
                let that = this._.Attach;
                return {
                    action: that.Action.read.name,
                    tranid: that._.Job_Tran_Id,
                    STORAGE_CONFIG: that._.Storage_Config,
                    frkey: window[that._.model][that.row()][that.IdField()]
                };
            },
            Execute: async function (e) {
                let that = this._.Attach;
                return new Promise(async function (resolve, reject) {
                    if (that._.ui.listAttachments) {
                        that._.ui.listAttachments.dataSource.read().then(async function () {
                            try {
                                let result = await that.Read.End();
                                resolve(result);
                            }
                            catch (ex) {
                                console.error(ex);
                                reject(ex);
                            }
                        }, function (err) { console.error(ex); reject(err); });
                    }
                    else {
                        reject("ui is undefined");
                    }
                });
            },
            End: function () {
                let that = this._.Attach;
                return new Promise(function (resolve, reject) {
                    resolve(true);
                });
            },
        },
        Update: {
            _: this,
            is_excute: true,
            Granted: function (response, item) {
                return this.is_excute;
            },
            Data: function (options) {
                let that = this._.Attach;
                return {
                    action: that.Action.update.name,
                    tranid: that._.Job_Tran_Id,
                    STORAGE_CONFIG: that._.Storage_Config,
                    prkey: options.models[0]["PR_KEY"],
                    description: options.models[0]["DESCRIPTION"],
                };
            },
        },
        Destroy: {
            _: this,
            is_excute: true,
            Granted: function (item) {
                return this.is_excute;
            },
            Data: function (options) {
                let that = this._.Attach;
                return {
                    action: that.Action.destroy.name,
                    tranid: that._.Job_Tran_Id,
                    STORAGE_CONFIG: that._.Storage_Config,
                    prkey: options.models[0]["PR_KEY"],
                    frkey: options.models[0]["FR_KEY_REFERENCE"],
                };
            },
        },
        Upload: {
            _: this,
            is_excute: true,
            group_id: "",
            Granted: function (e) {
                return this.is_excute;
            },
            Rules: function (e) {/* Check điều kiện Duyệt */
                let d = $.Deferred();
                //if (fail) {
                //    this._.ui.Notification.warning($("#lbl_fail").text());
                //    d.reject();
                //}
                d.resolve();
                return d.promise();
            },
            Data: function (e) {
                let d = $.Deferred();
                let that = this._.Attach;
                let formData = new FormData();
                formData.append("action", that.Action.upload.name);
                formData.append("tranid", that._.Job_Tran_Id);
                formData.append("group_id", this.group_id);
                if (that._.Storage_Config !== null && that._.Storage_Config !== "" && that._.Storage_Config !== undefined) {
                    formData.append("STORAGE_CONFIG", that._.Storage_Config);
                }
                formData.append("frkey", window[that._.model][that.row()][that.IdField()]);
                let files = e.currentTarget.files;
                let count = 0;
                if (files.length === 0)
                    d.reject($("#MSG_DATA_NOT_FOUND").text());
                for (var i = 0; i < files.length; i++) {
                    let file = files[i];
                    that.ResizeImage(file).done(function (rsfile) {
                        if ((rsfile.size / 1024 / 1024) > 20) {
                            d.reject($("#msg_file_size_exceed").text());
                        }
                        formData.append("files", rsfile, file.name);
                        count++;
                        if (count === files.length) {
                            d.resolve(formData);
                        }
                    });
                }
                return d.promise();
            },
            Execute: async function (event) {
                let d = $.Deferred();
                let that = this._.Attach;
                let FormData = null;
                this.Rules(event).done(function () {
                    that.Upload.Data(event).done(function (formdata) {
                        FormData = formdata;
                        that.Progress(true);
                        $.ajax({
                            url: that.Action.upload.url,
                            type: 'POST',
                            data: FormData,
                            dataType: 'json',
                            async: false,
                            processData: false,
                            contentType: false,
                            success: function (data) {
                                that.Progress(false);
                                if (data.EXCEPTION_ID && data.EXCEPTION_ID !== 0) {
                                    let content = data.EXCEPTION_MESSAGE;
                                    try {
                                        if ($("#" + content).length === 1) {
                                            content = $("#" + content).text();
                                        }
                                        if (data.EXCEPTION_DATA)
                                            content = content + ": " + data.EXCEPTION_DATA;
                                    }
                                    catch (ex) { }
                                    that._.ui.Notification.error(content);
                                    return d.reject(content);
                                }
                                $("#" + that.idUpload()).val(null);

                                that.Read.Execute().then(function () {
                                    that.requestEnd({ type: that.Action.upload.name, response: data, event: event });
                                    that.ClearClick();
                                }, function () {
                                    that.requestEnd({ type: that.Action.upload.name, response: data, event: event });
                                    that.ClearClick();
                                });
                                d.resolve(data);
                            },
                            error: function (error) {
                                that.Progress(false);
                                $("#" + that.idUpload()).val(null);
                                that._.ui.Notification.error("error");
                                that.ClearClick();
                                d.reject(error);
                            }
                        });

                    }).fail(function (rs) {
                        that.Progress(false);
                        $("#" + that.idUpload()).val(null);
                        that._.ui.Notification.error(rs);
                        that.ClearClick();
                        d.reject(rs);
                    });
                }).fail(function () {
                    $("#" + that.idUpload()).val(null);
                });
                
                return d.promise();
            },
        },
        Download: {
            _: this,
            is_excute: true,
            Execute: function (e) {
                let link = document.createElement("a");
                link.download = $(e.currentTarget).data("name");
                link.href = window.location.protocol + "//" + window.location.host + "/" + $(e.currentTarget).data("url");
                link.click();
            }
        },
        Progress: function (bool) {/* xử lý khóa màn hình */
            kendo.ui.progress($("#" + this.idAttach()), bool);
        },
        ClearClick: function () {
            this._.ToolbarEdit.Attach.isclick = false;
        },
    };
    Media = {
        _: this,
        isDialog: true,
        idMedia: function () {
            return "dl_Media" + this._.index;
        },
        idVideo: function () {
            return "video" + this._.index;
        },
        idToolbarVideo: function () {
            return "toolbar_video" + this._.index;
        },
        Dialog: function () {
            let that = this;
            if (this.isDialog) {
                if (!this._.ui.dl_Media) {
                    if ($("#" + this.idMedia()).length === 0) {
                        $(`#${this._.pageid}`).append(`
                            <div id="${this.idMedia()}" class="k-window-camera" style="display:none;padding: 0 0;">
                                <div style="">
                                    <div class="video-screenshot">
                                        <video autoplay playsinline id="video${this._.index}" style="width:auto;height:100%;display: flex;margin:auto;justify-content: center;align-items: center;"></video>
                                        <div id="${this.idToolbarVideo()}" style="padding:20px 0;width: 100%;text-align: center;background-color: rgb(0 0 0 /.3);height: 150px;display: flex; margin:-150px auto auto; justify-content: center;align-items: center;position: absolute;left: 0;right: 0;">
                                            <a id="btnSnapshows${this._.index}" class="btn-snapshows">
                                                <i class="k-snapshows fa fa-th-large" style="font-size: 20px;border-radius: 50%;width: 40px;height: 40px;vertical-align: text-bottom;padding: 10px;margin: 10px 30px 10px 0; "></i>
                                            </a>
                                            <a id="btnSnapshots${this._.index}" class="btn-snapshots">
                                                <i class="k-snapshots fa fa-circle" style="font-size: 60px;vertical-align: text-bottom;"></i>
                                            <a/>
                                            <a id="btnSnapfront${this._.index}" class="btn-snapfront">
                                                <i class="k-snapfront fa fa-refresh" style="font-size: 20px;border-radius: 50%;width: 40px;height: 40px;vertical-align: text-bottom;padding: 10px;margin: 10px 0 10px 30px; "></i>
                                            </a>
                                        </div>
                                        <div id="screenshotsContainer${this._.index}" style="display:none;">
                                            <canvas id="canvas${this._.index}" class="is-hidden"></canvas>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        `);
                    }
                    this._.ui.dl_Media = $("#dl_Media" + this._.index).kendoWindow({
                        modal: true,
                        title: $("#lbl_media_title").text(),
                        width: $(window).width(),
                        height: $(window).height(),
                        resizable: false,
                        close: function (e) {
                            let video = document.getElementById(that._.Media.idVideo());
                            if (video.srcObject) {
                                video.srcObject.getTracks().forEach((track) => {
                                    track.stop();
                                });
                            }
                        },
                        open: function (e) {
                            that.Camera.files = [];
                        }
                    }).data("kendoWindow");
                    
                }
            }
            if (!this._.ui.btnSnapshows) {
                this._.ui.btnSnapshows = document.getElementById("btnSnapshows" + this._.index);
                this._.ui.btnSnapshows.addEventListener("click", function (e) {
                    Execute(that.Camera.events, "snapshows", e);
                });
            }
            if (!this._.ui.btnSnapshots) {
                this._.ui.btnSnapshots = document.getElementById("btnSnapshots" + this._.index);
                this._.ui.btnSnapshots.addEventListener("click", function (e) {
                    Execute(that.Camera.events, "snapshots", e);
                });
            }
            if (!this._.ui.btnSnapfront) {
                this._.ui.btnSnapfront = document.getElementById("btnSnapfront" + this._.index);
                this._.ui.btnSnapfront.addEventListener("click", function (e) {
                    Execute(that.Camera.events, "snapfront", e);
                });
            }
        },
        Camera: {
            _: this,
            files: [],
            isMultiple: false,
            frontCamera: true,
            options: {
                video: {
                    width: {
                        min: 360,
                        ideal: 360,
                        max: 360,
                    },
                    height: {
                        min: 640,
                        ideal: 640,
                        max: 640 ,
                    },
                    facingMode: {
                        exact: "user"
                    },
                }
            },
            constraints: function () {
                /* user: mặt trước camera
                 * environment: mặt sau camera
                 * */
                const frontCamera = this.frontCamera;
                const isMobile = kendo.support.mobileOS ? true : false;
                this.options = {
                    video: {
                        width: {
                            ideal: isMobile ? (window.innerHeight - 40) : (window.innerWidth - 2),
                            max: isMobile ? (window.innerHeight - 40) : (window.innerWidth - 2),
                        },
                        height: {
                            ideal: isMobile ? (window.innerWidth - 2) : (window.innerHeight - 40),
                            max: isMobile ? (window.innerWidth - 2) : (window.innerHeight - 40),
                        },
                        facingMode: { exact: frontCamera ? "user" : "environment" },
                    }
                };
                return this.options;
            },
            transform: function () {
                return this.frontCamera ? "scaleX(-1)" : "scaleX(1)";
            },
            toolbarWidth: function (video) {
                /* nếu mobile thì đảo ngược width vs height */
                if (kendo.support.mobileOS) {
                    return window.innerWidth - 2;
                }
                return video.videoWidth;
            },
            isSupport: function () {
                if ("mediaDevices" in navigator && "getUserMedia" in navigator.mediaDevices) {
                    /* Hỗ trợ phiên bản mới nhất
                     * https://developer.mozilla.org/en-US/docs/Web/API/MediaDevices/getUserMedia 
                     */
                    return 1;
                }
                else {
                    if ("getUserMedia" in navigator) {
                        /* Hỗ trợ phiên bản cũ đã xóa
                         * https://developer.mozilla.org/en-US/docs/Web/API/Navigator/getUserMedia
                         */
                        return 2;
                    }
                }
                return 0;
            },
            events: {
                _: this,
                snapshows: async function (e) {
                    this._.ui.Notification.error("MSG_NO_PERMISSION");
                },
                snapshots: async function (e) {
                    let that = this;
                    return new Promise(async function (resolve, reject) {
                        try {
                            let canvas = await that._.Media.Camera.snapshot();
                            resolve(canvas);
                        }
                        catch (ex) {
                            reject(ex)
                        }
                    });                    
                },
                snapfront: async function (e) {
                    let that = this;
                    let video = document.getElementById(this._.Media.idVideo());
                    if (video) {
                        if (video.srcObject) {
                            video.srcObject.getTracks().forEach((track) => {
                                track.stop();
                            });
                        }
                        try {
                            this._.Media.Camera.frontCamera = !this._.Media.Camera.frontCamera;
                            let stream = await this._.Media.Camera.connect();
                            if (stream.active) {
                                video.style.transform = this._.Media.Camera.transform();
                                video.srcObject = stream;
                                video.play();
                                if (this._.Media.isDialog) {
                                    if (this._.ui.dl_Media) {
                                        this._.ui.dl_Media.wrapper[0].firstChild.style.backgroundColor = "black";
                                        this._.ui.dl_Media.element[0].style.backgroundColor = "black";
                                        this._.ui.dl_Media.element[0].style.visibility = "hidden";
                                        this._.ui.dl_Media.open().center().maximize();
                                    }                                    
                                    let toolbarVideo = document.getElementById(this._.Media.idToolbarVideo());
                                    setTimeout(function () {
                                        toolbarVideo.style.width = that._.Media.Camera.toolbarWidth(video) + "px";
                                        that._.ui.dl_Media.element[0].style.visibility = "visible";
                                        
                                    }, 500);


                                }
                            }
                            else {
                                that._.ui.Notification.error("msg_camera_denined");
                            }
                        }
                        catch (ex) {
                            if (ex == 0) {
                                that._.ui.Notification.error("msg_media_not_support");
                            }
                            else {
                                if (ex.message.trim() === "Permission denied")
                                    that._.ui.Notification.error("msg_camera_denined");
                                else
                                    that._.ui.Notification.error(ex.message);
                            }
                        }
                    }
                },
            },
            connect: async function () {
                /* kết nối camera */
                let that = this;
                return new Promise(async function (resolve, reject) {
                    try {
                        let result = null;
                        /* Kiểm tra hỗ trợ */
                        const isSupport = that.isSupport();
                        if (isSupport == 1) {
                            /* Bản mới nhất */
                            result = await navigator.mediaDevices.getUserMedia(that.constraints());
                        }
                        else if (isSupport == 2) {
                            /* Bản đã cũ không còn hỗ trợ */
                            result = await navigator.getUserMedia(that.constraints());
                        }
                        else { reject(0); }

                        resolve(result);
                    }
                    catch (ex) {
                        reject(ex)
                    }

                });
            },
            open: async function () {
                let that = this;
                try {
                    this._.Media.Dialog();
                    let stream = await this.connect();
                    /* kiểm tra kết quả cấp quyền người dùng */
                    if (stream.active) {
                        let video = document.getElementById(this._.Media.idVideo());
                        video.style.transform = this._.Media.Camera.transform();
                        video.srcObject = stream;
                        video.play();
                        if (this._.Media.isDialog) {
                            if (this._.ui.dl_Media) {
                                this._.ui.dl_Media.wrapper[0].firstChild.style.backgroundColor = "black";
                                this._.ui.dl_Media.element[0].style.backgroundColor = "black";
                                this._.ui.dl_Media.element[0].style.visibility = "hidden";
                                this._.ui.dl_Media.open().center().maximize();
                            }
                            let toolbarVideo = document.getElementById(this._.Media.idToolbarVideo());
                            setTimeout(function () {
                                toolbarVideo.style.width = that._.Media.Camera.toolbarWidth(video) + "px";
                                that._.ui.dl_Media.element[0].style.visibility = "visible";
                            }, 500);
                            

                        }
                    }
                    else {
                        that._.ui.Notification.error("msg_camera_denined");
                    }
                    
                }
                catch (ex) {
                    if (ex == 0) {
                        that._.ui.Notification.error("msg_media_not_support");
                    }
                    else {
                        if (ex.message.trim() === "Permission denied")
                            that._.ui.Notification.error("msg_camera_denined");
                        else
                            that._.ui.Notification.error(ex.message);
                    }
                }
            },
            base64ToFile: function (dataURL, type) {
                let ext = "." + type.split("/")[1];
                let blobBin = atob(dataURL.split(',')[1]);
                let array = [];
                for (let i = 0; i < blobBin.length; i++) {
                    array.push(blobBin.charCodeAt(i));
                }
                const date = new Date();
                const name = date.getTime() + ext;
                let file = new File([new Uint8Array(array)], name, {
                    type: type,
                    name: name,
                    lastModified: date,
                });
                return file;
            },
            snapshot: function () {
                /* kết nối camera */
                let that = this;
                return new Promise(async function (resolve, reject) {
                    try {
                        //let img = document.getElementById('screenshot');
                        //if (!img) {
                        //    img = document.createElement("img");
                        //    img.id = 'screenshot';
                        //    img.style.width = '100%';
                        //}
                        let video = document.getElementById(that._.Media.idVideo());
                        const canvas = document.querySelector("#canvas" + that._.index);
                        if (canvas) {
                            canvas.width = video.videoWidth;
                            canvas.height = video.videoHeight;
                            let ctx = canvas.getContext("2d");
                            if (ctx) {
                                ctx.translate(canvas.width, 0);
                                ctx.scale(-1, 1);
                                ctx.drawImage(video, 0, 0);
                            }
                            let base64 = canvas.toDataURL("image/png");
                            /*img.src = base64;*/

                            const btnSnapshows = document.querySelector("#btnSnapshows" + that._.index);
                            if (btnSnapshows) {
                                let snapImg = document.getElementById('screenshot');
                                if (!snapImg) {
                                    snapImg = document.createElement("img");
                                    snapImg.classList = "k-snapshows";
                                    snapImg.style.width = "40px";
                                    snapImg.style.height = "40px";
                                    snapImg.style.borderRadius = "50%";
                                    snapImg.style.margin = "10px 30px 10px 0";
                                    snapImg.style.verticalAlign = "text-bottom";
                                }
                                snapImg.src = base64;
                                btnSnapshows.innerHTML = snapImg.outerHTML;
                            }
                            /*screenshotsContainer.prepend(img);*/
                            const file = that.base64ToFile(base64, "image/png");
                            if (!that.isMultiple) {
                                
                                that.files = [file];
                            }
                            else {
                                that.files.push(file);
                            }
                            resolve(base64);
                        }
                    }
                    catch (ex) {
                        that._.ui.Notification.error(ex.message);
                        reject(ex);
                    }

                });
            },
        },
        
        Init: function () {
            this.Dialog();
            if (this.isDialog) {
                if (this._.ui.dl_Media)
                    this._.ui.dl_Media.open().center().maximize();
            }
            else {
            }
        },
    };
    WorkFlow = {
        _: this,
        idWorkFlow: () => {
            return "dl_WorkFlow" + this.index;
        },
        idPanel: () => {
            return "panel_WorkFlow" + this.index;
        },
        Action: {
            read: { name: "load", url: "/Ftp/Ftp" },
            view: { name: "view", url: "/Ftp/Ftp" }
        },
        Dialog: function () {
            let that = this;
            if (!this._.ui.dl_WorkFlow) {
                if ($("#" + this.idWorkFlow()).length === 0) {
                    $(`#${this._.pageid}`).append(`
                        <div id="${this.idWorkFlow()}" style="display:none;padding: 0 0;">
                            <div style="padding:15px;">
                                <div id="${this.idPanel()}" class='row'></div>
                            </div>
                        </div>
                    `);
                }
                this._.ui.dl_WorkFlow = $("#dl_WorkFlow" + this._.index).kendoWindow({
                    modal: true,
                    width: (kendo.support.mobileOS || $(window).width() < 768) ? ($(window).width() - 21) : 400,
                    height: "auto"
                }).data("kendoWindow");
            }
        },
        Rules: async function (e) {/* Check điều kiện Duyệt */
            let that = this;
            return new Promise(async function (resolve, reject) {
                if (that._.Job_Tran_Id == undefined || that._.Job_Tran_Id == null || that._.Job_Tran_Id.trim() == "") {
                    that._.ui.Notification.warning(Msg_must_job_tran_id.innerText);
                    reject();
                }
                resolve();
            });
        },
        Data: async function (e) {
            let that = this;
            return new Promise(async function (resolve, reject) {
                let formData = new FormData();
                formData.append("action", that.Action.read.name);
                formData.append("tranid", "JOB_TRAN");
                if (that._.Storage_Config !== null && that._.Storage_Config !== "" && that._.Storage_Config !== undefined) {
                    formData.append("STORAGE_CONFIG", that._.Storage_Config);
                }
                formData.append("frkey", that._.Job_Tran_Id);

                resolve(formData);
            });
        },
        Execute: async function (e) {
            let that = this;
            let FormData = null;            
            return new Promise(async function (resolve, reject) {
                try {
                    await that.Rules();
                    try {
                        FormData = await that.Data();
                        $.ajax({
                            url: that.Action.read.url,
                            type: 'POST',
                            data: FormData,
                            dataType: 'json',
                            async: false,
                            processData: false,
                            contentType: false,
                            success: function (rs) {
                                if (rs.ID && rs.ID !== 0) {
                                    let content = rs.MSG;
                                    try {
                                        if ($("#" + content).length === 1) {
                                            content = $("#" + content).text();
                                        }
                                        if (rs.DATA)
                                            content = content + ": " + rs.DATA;
                                    }
                                    catch (ex) { }
                                    that._.ui.Notification.error(content);
                                    reject(content);
                                }
                                resolve(rs);
                            },
                            error: function (error) {
                                reject(error.responseText);
                            }
                        });

                    } catch (fex) { reject(fex); }
                    
                } catch (rex) { reject(rex); }
            });

        },
        Render: function (rs) {
            let html = "";
            for (let i = 0; i < rs.length; i++) {
                const item = rs[i];                
                const icon = $.fn.isfile(item.URL.toLowerCase(), "pdf") ? "k-i-file-pdf" : "k-i-file-image";
                html += `
                    <div class="col-md-12 col-12 col-xs-12" style="margin-bottom:5px;">
					    <div class="list-group-item align-items-center">
						    <div class="d-flex">
							    <div class="font-weight-semibold fs-13" style="overflow: auto;"> 
                                    <a href="${item.URL}" data-url='${item.URL}' data-link='${item.FILE_NAME_PATH}' target="_blank" role="button"><i class="k-icon ${icon}"></i> ${item.DESCRIPTION}</a>
                                    <span class="text-muted ms-2"></span>
                                </div>
						    </div>
					    </div>
				    </div>`;
            }
            $("#" + this.idPanel()).html(html);
        },
    };
    Sign = {

    };
    PrOrg = {
        _: this,
        idPrOrg: function () {
            return "dl_PrOrg" + this._.index;
        },
        checkboxes: false,
        checkAll: false,
        autoClose: true,
        autoWidth: true,
        adaptiveMode: "none",
        loadOnDemand: false,
        dataValueField: "Id",
        dataTextField: "DisplayName",
        appendTo: () => `#${this.datalist.id}`,
        action: {
            read: { url: "/TreeDataSource/Hierarchical" },
        },
        height: () => {
            return this.grid.height;
        },
        dataBound: function (e) {
            this.treeview.expand('.k-item:first');
            this.treeview.expand('.k-item:first .k-item:first');
        },
        open: function (e) {
            let that = this.PrOrg;
            e.sender.popup.wrapper.css({ "display": "none" });
            setTimeout(function () {
                //e.sender.popup.wrapper.css({ left: 0, top: "40px" });
                e.sender.list.css({ "min-width": "300px", "min-height": "210px", "max-height": that._.grid.height + "px" });
            }, 50);
        },
        close: function (e) {
            e.sender.popup.wrapper.css({ "display": "none" });
        },
        change: function (e) {
            let that = this.PrOrg;
            let value = this.value();
            let item = e.sender.dataItem(e.sender.treeview.select());
            that._.ui.grid.dataSource.filter({
                "logic": "and",
                "filters": [
                    { field: "HR_PARENT_ORGANIZATION_ID", operator: "contains", value: "," + value + "," },
                ]
            });
        },
        Dialog: function () {/* Vẽ Dialog chọn */
            let that = this;
            if (!this._.ui.dl_PrOrg) {
                if ($("#" + this.idPrOrg()).length === 0) {
                    $("#" + this._.pageid).append(`<div style='display:none;'><div id='${this.idPrOrg()}'></div></div>`);
                }
                this._.ui.dl_PrOrg = $("#" + this.idPrOrg()).kendoDropDownTree({
                    //lala: this,
                    placeholder: "...",
                    checkboxes: this.checkboxes,
                    checkAll: this.checkAll,
                    autoClose: this.autoClose,
                    autoWidth: this.autoWidth,
                    adaptiveMode: this.adaptiveMode,
                    loadOnDemand: this.loadOnDemand,
                    dataValueField: this.dataValueField,
                    dataTextField: this.dataTextField,
                    height: this.height,
                    dataSource: new kendo.data.HierarchicalDataSource({
                        transport: {
                            read: function (options) {
                                $.getJSON(that.action.read.url, { Id: (options.id) ? options.id : "" }, function (data, xhr) {
                                    var result = data;
                                    options.success(result);
                                }).fail(function (jqxhr, textStatus, error) {
                                    alert(jqxhr);
                                });
                            }
                        },
                        schema: {
                            model: {
                                id: "Id",
                                hasChildren: "HasChildren",
                                children: "SubDataItem",
                            }
                        },
                    }),
                    //animation: {
                    //    close: {
                    //        effects: "fadeOut zoom:out",
                    //        duration: 300
                    //    },
                    //    open: {
                    //        effects: "fadeIn zoom:in",
                    //        duration: 300
                    //    }
                    //},
                    popup: {
                        appendTo: this.appendTo(),
                        //origin: "top left",
                        //position: "top left",
                    },
                    open: that.open,
                    close: that.close,
                    dataBound: that.dataBound,
                    change: that.change,
                }).data("kendoDropDownTree");
                this._.ui.dl_PrOrg.PrOrg = this;
            }
        },
    };
    TaskBoard = {
        _: this,
        active: false,
        id: () => "taskboard" + this.index,
        iddata: () => "datataskboard" + this.index,
        idDrawer: () => "drawertaskboard" + this.index,
        idFilterPopup: () => "filtertaskboard" + this.index,
        idToolbar: () => "taskboardToolbar" + this.index,
        pagezise: 20,
        toolbar: false,
        itemToolbar: {
            set hidden(p) {
                const key = p.key;
                const name = this[key].id();
                this.ishidden = p.bool;
                let elements = document.getElementsByName(name);
                elements.forEach((node) => {
                    if (p.bool)
                        node.hidden = true;
                    else
                        node.hidden = false;
                });
            },
            Drawer: {
                _: this,
                key: "Drawer",
                ishidden: false,
                id: () => "btn_DrawerBoard" + this.index,
                text: "Nút ba gạch",
                set hidden(bool) {
                    this._.TaskBoard.itemToolbar.hidden = { key: this.key, bool: bool };
                },
                get hidden() {
                    return this.ishidden;
                }
            },
            Filter: {
                _: this,
                key: "Filter",
                ishidden: false,
                id: () => "btn_FilterBoard" + this.index,
                text: "Nút lọc",
                set hidden(bool) {
                    this._.TaskBoard.itemToolbar.hidden = { key: this.key, bool: bool };
                },
                get hidden() {
                    return this.ishidden;
                }
            },
            Search: {
                _: this,
                key: "Search",
                id: () => "txt_SearchBoard" + this.index,
                text: "Ô tìm kiếm",
                active: true,
                ishidden: false,
                filtercolumn:[],
                set hidden(bool) {
                    this._.TaskBoard.itemToolbar.hidden = { key: this.key, bool: bool };
                },
                get hidden() {
                    return this.ishidden;
                }
            }
        },
        dataTitleField: "PROJECT_ID",
        dataCategoryField: undefined,
        dataDescriptionField: "PROJECT_NAME",
        dataStatusField: "JOB_TRAN_STATUS_ID",
        dataOrderField: undefined,
        columns: {
            data: [],
        },
        template: undefined,
        columnSettings: undefined,
        dataSource: [],
        height: (kendo.support.mobileOS || $(window).width() < 768) ? "auto" : (GetHeightBody() - 200),
        moveStart: function (ev) {
            ev.preventDefault();
        },
        Drawer: {
            mini: () => {
                return false;
            },
            mode: () => {
                return "push";
                /*return (kendo.support.mobileOS || $(window).width() < 768) ? "overlay" : "push";*/
                /* push: là cài đặt ẩn hiện kiểu đẩy ngang
                 * overlay: là cài đặt ẩn hiện kiểu lớp phủ phía trên
                 * */
            },
            swipeToOpen: () => {
                return false;
            },
            autoCollapse: () => {
                return false;
            },
            width: () => {
                return (kendo.support.mobileOS || $(window).width() < 768) ? "100%" : "280px";
            },
            minHeight: () => {
                return 330;
            },
            template: () => {
                return `<div class='k-taskboard-column-header'>
                            <div class='column-template-container' style='width:100%'> \
                                <div class='bg-info-transparent' style='border-radius: 6px;padding: 0;'> \
                                    <span class="k-input k-textbox k-input-solid k-input-md k-rounded-md btn-light" style='width: 100%;border: 0;' name="">
                                        <span class="k-icon k-i-search k-input-icon" style="margin-left:3px;"></span>
                                        <input id="txt_SearchBoardDrawer${this.index}" type="text" style="width: 100%;background-color: transparent;border: 0;height: 32px;" />
                                    </span>
                                </div> \
                            </div> \
                        </div>`;
            },
            itemClick: (e) => {
                //if (!e.item.hasClass("k-drawer-separator")) {
                //    e.sender.drawerContainer.find("#drawer-content > div").addClass("hidden");
                //    e.sender.drawerContainer.find("#drawer-content").find("#" + e.item.find(".k-item-text").attr("data-id")).removeClass("hidden");
                //}
            },
            bgBoard: () => {
                let height = this.TaskBoard.height;
                if ($("#" + this.TaskBoard.idDrawer()).length != 0) {
                    if (kendo.support.mobileOS || $(window).width() < 768) {
                        height = ($(window).height() - 50) + "px";
                        $("#" + this.TaskBoard.idDrawer()).css({ "background-color": "transparent", "height": height });
                    }
                    else {
                        $("#" + this.TaskBoard.idDrawer()).css({ "background-color": "transparent", "height": height });
                    }
                }
            },
        },
        init: function () {
            let that = this;
            if ($("#" + this.iddata()).length === 0) {
                $("#" + this._.pageid).append(`<div id="${this.iddata()}"></div>`);
            }
            if ($("#" + this.idFilterPopup()).length === 0) {
                $("#" + this.iddata()).append(`<div id="${this.idFilterPopup()}" style="display:none;"></div>`);
            }
            if ($("#" + this.idToolbar()).length === 0) {
                $("#" + this.iddata()).append(`<div id="${this.idToolbar()}" style="padding: 0 22px 0 11px;">
                    <div class="row">
                        <div class="col-md-9 col-12 col-xs-12" style="margin-bottom:5px;">
                            <div class="k-ltr">
                                <button id="${this.itemToolbar.Drawer.id()}" name="${this.itemToolbar.Drawer.id()}" ${this.itemToolbar.Drawer.ishidden ? "hidden" : "" } type="button" class="btn-light"></button>
                                <button id="${this.itemToolbar.Filter.id()}" name="${this.itemToolbar.Filter.id()}" ${this.itemToolbar.Filter.ishidden ? "hidden" : ""} type="button" class="btn-light" tkey="${this.itemToolbar.Filter.id()}">Lọc</button>
                            </div>
                        </div>
                        <div class="col-md-3 col-12 col-xs-12">
                            <span class="k-input k-textbox k-input-solid k-input-md k-rounded-md btn-light" style="width: 100%;" name="${this.itemToolbar.Filter.id()}" ${this.itemToolbar.Search.ishidden ? "hidden" : "" }>
                                <span class="k-icon k-i-search k-input-icon"></span>
                                <input id="${this.itemToolbar.Search.id()}" type="text" style="width: 100%;" />
                            </span>
                        </div>
                    </div>
                </div>`);
            }
            if ($("#" + this.idDrawer()).length === 0) {
                $("#" + this.iddata()).append(`<div id="${this.idDrawer()}" style="border-radius: 6px; margin: 0; background-color: transparent;border-color: transparent;border-width: 0px;"></div>`);
            }
            this.Drawer.bgBoard();
            if ($("#" + this.id()).length === 0) {
                $("#" + this.idDrawer()).append(`<div id="${this.id()}" style="width:100%;"></div>`);
            }
            
            let item = this.itemToolbar
            if (!this._.ui.dl_FilterBoard) {
                this._.ui.dl_FilterBoard = $("#" + this.idFilterPopup()).kendoPopup({
                    anchor: $("#" + item.Filter.id()),
                    click: function () {
                        that._.Search.Open();
                    }
                }).data("kendoPopup");
            }
            if (!this._.ui.btn_DrawerBoard) {
                this._.ui.btn_DrawerBoard = $("#" + item.Drawer.id()).kendoButton({
                    icon: "menu",
                    click: function () {
                        if (that._.ui.dl_DrawerBoard) {
                            if (that._.ui.dl_DrawerBoard.drawerContainer.hasClass("k-drawer-expanded")) {
                                that._.ui.dl_DrawerBoard.hide();
                                if (kendo.support.mobileOS || $(window).width() < 768) {
                                    if (that._.TaskBoard.itemToolbar.Search.active) {
                                        that._.TaskBoard.itemToolbar.Search.hidden = false;
                                    }
                                }
                            } else {
                                that._.ui.dl_DrawerBoard.show();
                                if (kendo.support.mobileOS || $(window).width() < 768) {
                                    if (that._.TaskBoard.itemToolbar.Search.active) {
                                        that._.TaskBoard.itemToolbar.Search.hidden = true;
                                    }
                                }
                            }
                        }
                    }
                }).data("kendoButton");
            }
            if (!this._.ui.btn_FilterBoard) {
                this._.ui.btn_FilterBoard = $("#" + item.Filter.id()).kendoButton({
                    icon: "filter",
                    click: function () {
                        that._.ui.dl_FilterBoard.setOptions({ anchor: $("#" + item.Filter.id()) });
                        that._.ui.dl_FilterBoard.open();
                        //that._.Search.Open();
                    }
                }).data("kendoButton");
            }
            if (!this._.ui.txt_SearchBoard) {
                this._.ui.txt_SearchBoard = $("#" + item.Search.id()).kendoTextBox({
                    placeholder: pla_searchboard.innerText,
                    fillMode: "none",
                    change: function (e) {
                        let value = this.value();
                        let sr = that._.DataSet[that._.TableName];
                        if (value) {
                            let filtercolumn = that.itemToolbar.Search.filtercolumn;
                            if (filtercolumn.length === 0) {
                                filtercolumn = [that.dataDescriptionField];
                            }
                            sr = sr.filterOr(filtercolumn, value);
                            that._.TaskBoard.Set(sr);
                        }
                        else {
                            that._.TaskBoard.Set(sr);
                        }
                    }
                }).data("kendoTextBox");
            }
            if (!this._.ui.dl_DrawerBoard) {
                this._.ui.dl_DrawerBoard = $("#" + this.idDrawer()).kendoDrawer({
                    template: this.Drawer.template(),
                    mode: this.Drawer.mode(),
                    mini: this.Drawer.mini(),
                    itemClick: (e) => this.Drawer.itemClick(e),
                    autoCollapse: this.Drawer.autoCollapse(),
                    position: 'left',
                    minHeight: this.Drawer.minHeight(),
                    width: this.Drawer.width(),
                    swipeToOpen: this.Drawer.swipeToOpen()
                }).data("kendoDrawer");
            }
            if (!this._.ui.txt_SearchBoardDrawer) {
                this._.ui.txt_SearchBoardDrawer = $("#txt_SearchBoardDrawer" + this._.index).kendoTextBox({
                    placeholder: pla_SearchBoardDrawer.innerText,
                    fillMode: "none",
                }).data("kendoTextBox");
            }
        },
        Where: function (d) {
            return d;
        },
        Set: function (d) {
            d = this.Where(d);
            this.SetColumns();
            if (!this._.ui.taskboard) {
                this._.ui.taskboard = $("#" + this.id()).kendoTaskBoard({
                    toolbar: this.toolbar,
                    dataTitleField: this.dataTitleField,
                    dataCategoryField: this.dataCategoryField,
                    dataDescriptionField: this.dataDescriptionField,
                    dataStatusField: this.dataStatusField,
                    dataOrderField: this.dataOrderField,
                    template: this.template,
                    columnSettings: this.columnSettings,
                    dataSource: [],
                    columns: this.columns,
                    height: this.height,
                    moveStart: this.moveStart,
                }).data("kendoTaskBoard");

                this.SetData(this.columns.data, d);

            }
            else {
                this.SetData(this.columns.data, d);
            }
        },
        SetColumns: function () {
            if (!this.columns.schema) {
                this.columns.schema = {}
            }
            if (!this.columns.schema.model) {
                this.columns.schema.model = {};
            }
            if (!this.columns.schema.model.id) {
                this.columns.schema.model.id = this._.IdField;
            }
        },
        SetData: function (columns, data) {
            let that = this;
            let DataSource = this.GetData(columns, data);
            if (this._.ui.taskboard) {
                let taskBoard = this._.ui.taskboard;
                taskBoard.setColumnsDataSource(DataSource.columns);
                taskBoard.setDataSource(DataSource.Source);

                $(document).off("click", `.btnTaskBoardPrev${this._.index}`).on("click", `.btnTaskBoardPrev${this._.index}`, function (e) {
                    const value = $(this).data("value");
                    if (value) {
                        if (taskBoard) {
                            if (taskBoard.pageNumbers && taskBoard.pageNumbers[value] && taskBoard.pageNumbers[value].page) {
                                taskBoard.pageNumbers[value].page--;
                            }
                            that.SetData(columns, data);
                        }
                    }
                });
                $(document).off("click", `.btnTaskBoardNext${this._.index}`).on("click", `.btnTaskBoardNext${this._.index}`, function (e) {
                    const value = $(this).data("value");
                    if (value) {
                        if (taskBoard) {
                            if (taskBoard.pageNumbers && taskBoard.pageNumbers[value] && taskBoard.pageNumbers[value].page) {
                                taskBoard.pageNumbers[value].page++;
                            }
                            that.SetData(columns, data);
                        }
                    }
                });
            }
        },
        CountPager: function (page, pagezise, length) {
            let first = 0;
            let last = 0;
            let text = "0/0";
            if (length > 0) {
                let feature = page * pagezise;

                if (feature <= length) {
                    last = feature;
                    first = (page - 1) * pagezise + 1;
                    if (first === last) {
                        text = last + "/" + length;
                    }
                    else {
                        text = first + "-" + last + "/" + length;
                    }
                }
                else {
                    last = length;
                    first = (page - 1) * pagezise + 1;
                    if (first === last) {
                        text = last + "/" + length;
                    }
                    else {
                        text = first + "-" + last + "/" + length;
                    }
                }
            }
            return { first: first, last: last, text: text }
        },
        GetData: function (columns, data) {
            const pagezise = this.pagezise;
            let dataStatusField = "";
            let dataSource = [];
            if (columns == undefined || columns == null) {
                columns = [
                    { text: "PENDING", status: "PENDING", iconcolor: "text-danger", bgcolor: "bg-danger-transparent", pagertext: "0/0", pagericon: '' },
                    { text: "RECEIVED", status: "RECEIVED", iconcolor: "text-success", bgcolor: "bg-success-transparent", pagertext: "0/0", pagericon: '' },
                    { text: "REJECTED", status: "REJECTED", iconcolor: "text-indigo", bgcolor: "bg-light-color", pagertext: "0/0", pagericon: '' }
                ];
            }
            let taskBoard = undefined;
            if (this._.ui.taskboard) {
                taskBoard = this._.ui.taskboard;
            }
            for (let i = 0; i < columns.length; i++) {
                let col = columns[i];
                const status = columns[i].status;
                let findData = [], page = 1;
                if (taskBoard) {
                    if (taskBoard.options.dataStatusField) {
                        dataStatusField = taskBoard.options.dataStatusField;
                    }
                    if (taskBoard.pageNumbers && taskBoard.pageNumbers[status] && taskBoard.pageNumbers[status].page) {
                        page = taskBoard.pageNumbers[status].page;
                    }
                    if (!taskBoard.pageNumbers) {
                        taskBoard.pageNumbers = {};
                    }
                    if (!taskBoard.pageNumbers[status]) {
                        taskBoard.pageNumbers[status] = {};
                    }
                    taskBoard.pageNumbers[status].page = page;
                }
                if (data != undefined && data != null && data.length > 0) {
                    findData = data.filter(x => x[dataStatusField] === status);
                }
                const pager = this.CountPager(page, pagezise, findData.length);
                let viewData = findData.slice(pager.first - 1, pager.last);
                col.pagertext = pager.text;
                if (pager.last == findData.length) {
                    col.pagericon = `
                        <a class="btnTaskBoardPrev${this._.index}" style="cursor: pointer;" data-value="${status}"><i class="k-icon k-i-caret-alt-to-left" style="font-size: 18px;padding-bottom: 2px;"></i></a>
                        <a class="btnTaskBoardNext${this._.index}" style="cursor: pointer;" data-value="${status}"><i style="display:none;font-size: 18px;padding-bottom: 2px;" class="k-icon k-i-caret-alt-to-right"></i></a>`;
                    if (pager.last <= pagezise) {
                        col.pagericon = '';
                    }
                }
                else {
                    col.pagericon = `
                        <a class="btnTaskBoardPrev${this._.index}" style="cursor: pointer;" data-value="${status}"><i class="k-icon k-i-caret-alt-to-left" style="font-size: 18px;padding-bottom: 2px;"></i></a>
                        <a class="btnTaskBoardNext${this._.index}" style="cursor: pointer;" data-value="${status}"><i class="k-icon k-i-caret-alt-to-right" style="font-size: 18px;padding-bottom: 2px;"></i></a>`;
                    if (pager.last <= pagezise) {
                        col.pagericon = `
                            <a class="btnTaskBoardPrev${this._.index}" style="cursor: pointer;" data-value="${status}"><i style="display:none;font-size: 18px;padding-bottom: 2px;" class="k-icon k-i-caret-alt-to-left"></i></a>
                            <a class="btnTaskBoardNext${this._.index}" style="cursor: pointer;" data-value="${status}"><i class="k-icon k-i-caret-alt-to-right" style="font-size: 18px;padding-bottom: 2px;"></i></a>`;
                    }

                }
                dataSource = [...dataSource, ...viewData];
            }
            return {
                columns: columns,
                Source: dataSource
            };
        },
    };
    PdfViewer = {
        _: this,
        id: () => "pdfViewer" + this.index,
        idpopup: () => "dl_pdfViewer" + this.index,
        toolbar: {
            set hidden(p) {
                const key = p.key;
                const name = this[key].id();
                this.ishidden = p.bool;
                let elements = document.getElementsByName(name);
                elements.forEach((node) => {
                    if (p.bool)
                        node.hidden = true;
                    else
                        node.hidden = false;
                });
            },
            items: {
                pager: {
                    _: this,
                    key: "pager",
                    get hidden() {
                        return this.ishidden;
                    },
                    set hidden(bool) {
                        this._.PdfViewer.toolbar.hidden = { key: this.key, bool: bool };
                    },
                },
                zoomInOut: {
                    _: this,
                    key: "zoomInOut",
                    get hidden() {
                        return this.ishidden;
                    },
                    set hidden(bool) {
                        this._.PdfViewer.toolbar.hidden = { key: this.key, bool: bool };
                    },
                },
                zoom: {
                    _: this,
                    key: "zoom",
                    get hidden() {
                        return this.ishidden;
                    },
                    set hidden(bool) {
                        this._.PdfViewer.toolbar.hidden = { key: this.key, bool: bool };
                    },
                },
                toggleSelection: {
                    _: this,
                    key: "toggleSelection",
                    get hidden() {
                        return this.ishidden;
                    },
                    set hidden(bool) {
                        this._.PdfViewer.toolbar.hidden = { key: this.key, bool: bool };
                    },
                },
                search: {
                    _: this,
                    key: "search",
                    get hidden() {
                        return this.ishidden;
                    },
                    set hidden(bool) {
                        this._.PdfViewer.toolbar.hidden = { key: this.key, bool: bool };
                    },
                },
                open: {
                    _: this,
                    key: "open",
                    get hidden() {
                        return this.ishidden;
                    },
                    set hidden(bool) {
                        this._.PdfViewer.toolbar.hidden = { key: this.key, bool: bool };
                    },
                },
                download: {
                    _: this,
                    key: "download",
                    get hidden() {
                        return this.ishidden;
                    },
                    set hidden(bool) {
                        this._.PdfViewer.toolbar.hidden = { key: this.key, bool: bool };
                    },
                },
                print: {
                    _: this,
                    key: "print",
                    get hidden() {
                        return this.ishidden;
                    },
                    set hidden(bool) {
                        this._.PdfViewer.toolbar.hidden = { key: this.key, bool: bool };
                    },
                },
                signatureDigital: {
                    _: this,
                    key: "signatureDigital",
                    get hidden() {
                        return this.ishidden;
                    },
                    set hidden(bool) {
                        this._.PdfViewer.toolbar.hidden = { key: this.key, bool: bool };
                    },
                    menuButtons: {

                    }
                },
                get item() {
                    let it = [];
                    for (let i in this) {
                        if (i != "item") {
                            it.push(i);
                        }
                    }
                    return it;
                },
            },

        },
        init: async function () {
            let that = this;
            //if ($("#" + this.idpopup()).length === 0) {
            //    $("#" + this._.pageid).append(`<div id="${this.idpopup()}" style="padding:0;"></div>`);
            //}
            if ($("#" + this.id()).length === 0) {
                $("#" + this._.pageid).append(`<div id="${this.id()}"></div>`);
            }
            //if (!this._.ui.dl_pdfViewer) {
            //    this._.ui.dl_pdfViewer = $("#dl_pdfViewer" + this._.index).kendoWindow({
            //        visible: false,
            //        title: " ",
            //        actions: ["close"],
            //        //width: 1000,
            //        //height: "auto",
            //        modal: true,
            //        resizable: false,
            //    }).data("kendoWindow");
            //}
            let its = this.toolbar.items.item;
            //console.log(its);
            if (!this._.ui.pdfviewer) {
                //this._.ui.pdfviewer = await $("#" + this.id()).kendoEPDF({
                //    isWindow: true,
                //    pdfjsProcessing: {
                //        file: "/Document/20240429162105.pdf"
                //    },
                //    width: "100%",
                //    height: ($(window).height() - 40)
                //}).data("kendoEPDF");
            }
            

            //$.when(
            //    $.getScript("../libs/pdfjs/2.2.2/pdf.js"),
            //    $.getScript("../libs/pdfjs/2.2.2/pdf.worker.js")
            //).done(() => {
            //    window.pdfjsLib.GlobalWorkerOptions.workerSrc = '../libs/pdfjs/2.2.2/pdf.worker.js';
            //}).then(() => {
            //    $("#" + this.id()).kendoPDFViewer({
            //        toolbar: {
            //            items: [
            //                "pager", "zoomInOut", "zoom", "toggleSelection", { type: "spacer" }, "search",  "open", "download", "print",
            //                {
            //                    //id: "dropDownSignture",
            //                    name: "signatureDigital",
            //                    type: "dropDownButton",
            //                    icon: "signature",
            //                    //text: "dropDownButton",
            //                    menuButtons: [
            //                        {
            //                            id: "btnCreateSignature" + this._.index,
            //                            icon: "button",
            //                            //text: "Foo",
            //                            click: function () {
            //                                $btnUILabel.draggable({
            //                                    cursor: "move",
            //                                    helper: function (event) {
            //                                        return $("<label class='sys-ui'>label</label>");
            //                                    },
            //                                    revert: true,
            //                                    revertDuration: 0,
            //                                    stop: function (e, ui) {
            //                                        $(ui.helper).position(ui.position);
            //                                        $(ui.helper).offset(ui.offset);
            //                                        $ContentUI.append(ui.helper[0].outerHTML);
            //                                        _this.DragResize();
            //                                        $ContentUI.selectable({ filter: ".sys-ui" });
            //                                    }
            //                                });
            //                                alert("cho");
            //                            },
            //                        },
            //                    ]
            //                },
            //            ]
            //        },
            //        pdfjsProcessing: {
            //            file: "/Document/20240429162105.pdf"
            //        },
            //        width: "100%",
            //        height: ($(window).height() - 40)
            //    });
            //});
        },
        Open: async function (url) {
            this._.Preview.Dialog();
            this._.Preview.Open();
            if ($("#" + this._.Preview.idframe()).length > 0) {
                let href = `${window.location.protocol}//${window.location.host}/pdfviewer?id=/${encodeURIComponent(url.replace(/^\//, ''))}`;
                $("#" + this._.Preview.idframe()).attr("src", href);
            }

            //if (this._.ui.dl_Preview) {
            //    let height = this._.ui.dl_Preview.element.height();// - this._.ui.ToolbarPreview.element.outerHeight(true) - 5;
            //    $("#" + this._.Preview.idframe()).height(height);
                
            //}
        },
    };
    fn = {
        _: this,
        set: function (dataItem, field, value) {
            if (value !== dataItem.get(field)) {
                dataItem.dirty = true;
                dataItem.dirtyFields[field] = true;
                kendo.data.ObservableObject.fn.set.call(dataItem, field, value);
            }
        },
        format: function (data) {
            let dt = this._.Source.Data();
            for (var i = 0; i < dt.length; i++) {
                const field = dt[i]["COLUMN_NAME"];
                const DataType = dt[i]["DATA_TYPE"];
                const format = dt[i]["FORMAT"];
                if (DataType == "date") {
                    if (format.trim() === "{0:HH:mm}" ||
                        format.trim() === "{0:dd/MM/yyyy HH:mm}" || format.trim() === "{0:dd/MM/yyyy HH:mm:ss}" ||
                        format.trim() === "{0:MM/dd/yyyy HH:mm}" || format.trim() === "{0:MM/dd/yyyy HH:mm:ss}") {
                        data.map(function (a) { a[field] = GetDateTime(a[field]); });
                    }
                    else {
                        data.map(function (a) { a[field] = GetDate(a[field]); });
                    }
                }
            }
            return data;
        },
        rowString: function (row) {
            let defaults = {};
            let dataTable = [];
            if (row === undefined || row === null || row === "") {
                row = window[this._.model].get(this._.row);
            }
            if (row.defaults !== undefined) {
                const def = row.defaults;
                for (let key in def) { defaults[key] = row[key]; }
            }
            dataTable.push(defaults);
            dataTable = this.format(dataTable);
            return JSON.stringify(dataTable);
        },
        ErrorMsg: function (xhr) {
            if (xhr.responseJSON) {
                let rs = xhr.responseJSON;
                if (rs && rs.ID != 0) {
                    let content = rs.MSG;
                    try {
                        if ($("#" + content).length === 1) {
                            content = $("#" + content).text();
                        }
                    } catch (ex) { }
                    if (rs.DATA) {
                        content = content + ": " + rs.DATA;
                    }
                    return content;
                }
            }
            if (xhr.responseText) {
                let msg = xhr.statusText;
                const s = xhr.responseText.indexOf("<title>");
                const e = xhr.responseText.indexOf("</title>");
                if (s !== -1) {
                    msg = xhr.responseText.substring(s + 7, e);
                }
                return msg;
            }
            return xhr;
        },
        ErrorHandling: function (xhr) {
            let msg = this.ErrorMsg(xhr);
            if (msg === "403") {
                msg = "MSG_SESSION_TIMEOUT";
                this._.ui.Notification.error(msg);
                setTimeout(() => {
                    location.reload();
                }, 1000);
            }
            else {
                this._.ui.Notification.error(msg);
            }
        },
        ErrorTranslate: function (rs) {
            if (rs.ID !== 0) {
                let content = rs.MSG;
                if (content.indexOf("Violation of PRIMARY KEY constraint") !== -1) {
                    const pattern = /The duplicate key value is \((.*?)\)\./;
                    const match = content.match(pattern);
                    if (match) {
                        const result = "(" + match[1] + ")"; // Lấy phần trong dấu ngoặc
                        content = TextKey("DUPLICATE_PRIMARY_KEY") + " " + result;
                    }
                    else {
                        content = TextKey("DUPLICATE_PRIMARY_KEY");
                    }
                }
                try {
                    if ($("#" + content).length === 1) {
                        content = $("#" + content).text();
                    }
                }
                catch (ex) { }
                if (rs.DATA && (typeof rs.DATA === 'string' || rs.DATA instanceof String))
                {
                    content = content + ": " + rs.DATA;
                }
                this._.ui.Notification.error(content);
            }
        },
        Upload: function (event, fndata = (fdata) => { return fdata;}) {
            let d = $.Deferred();
            let FormData = null;
            this._.Attach.Upload.Data(event).done((formdata) => {
                formdata.append("IsNotSaveAttach", true);
                formdata = fndata(formdata);
                FormData = formdata;
                this._.Attach.Progress(true);
                kendo.ui.progress($("#" + this._.popup.id), true);
                $.ajax({
                    url: this._.Attach.Action.upload.url,
                    type: 'POST',
                    data: FormData,
                    dataType: 'json',
                    async: false,
                    processData: false,
                    contentType: false,
                    success: (rs) => {
                        kendo.ui.progress($("#" + this._.popup.id), false);
                        if (rs.ID && rs.ID !== 0) {
                            let content = rs.EXCEPTION_MESSAGE;
                            try {
                                if ($("#" + content).length === 1) {
                                    content = $("#" + content).text();
                                }
                                if (rs.DATA)
                                    content = content + ": " + rs.DATA;
                            }
                            catch (ex) { }
                            event.target.value = null;
                            this._.ui.Notification.error(content);
                            return d.reject(content);
                        }
                        event.target.value = null;
                        d.resolve(rs);
                    },
                    error: (error) => {
                        kendo.ui.progress($("#" + this._.popup.id), false);
                        event.target.value = null;
                        this._.ui.Notification.error("error");
                        d.reject(error);
                    }
                });
            }).fail((rs) => {
                kendo.ui.progress($("#" + this._.popup.id), false);
                event.target.value = null;
                this._.ui.Notification.error(rs);
                d.reject(rs);
            });

            return d.promise();
        },
        SetFormatItem: function (item) {
            let dt = this._.Source.Data();
            for (var i = 0; i < dt.length; i++) {
                const field = dt[i]["COLUMN_NAME"];
                const DataType = dt[i]["DATA_TYPE"];
                if (DataType == "date") {
                    if (item[field] !== null) {
                        item[field] = new Date(item[field]);
                    }
                }
            }
            return item;
        },
        OpenConfirmWindow: function (html) {
            const newTab = window.open('', '_blank');
            // Ghi nội dung HTML vào tab mới
            if (newTab) {
                newTab.document.write(html);
                newTab.document.close(); // Đóng luồng ghi để đảm bảo nội dung được hiển thị
            } else {
                alert('Không thể mở tab mới. Vui lòng kiểm tra cài đặt chặn popup của trình duyệt.');
            }
        },
        GroupsToRows: function (groups, groupPath = [], targetPath = null) {
            let rows = []; // Mảng để lưu trữ các dòng

            groups.forEach(function (group) {
                // Thêm giá trị nhóm hiện tại vào groupPath
                const currentPath = [...groupPath, group.value];

                if (group.items && group.items.length > 0) {
                    if (group.items[0].hasOwnProperty("field")) {
                        // Nếu items là nhóm con, tiếp tục đệ quy và gộp kết quả
                        const subRows = extractRowsFromGroups(group.items, currentPath, targetPath);
                        rows = rows.concat(subRows);
                    } else {
                        // Nếu items là dữ liệu, kiểm tra targetPath
                        if (targetPath === null || currentPath.join(" -> ").startsWith(targetPath.join(" -> "))) {
                            // Thêm các dòng vào mảng rows
                            rows = rows.concat(group.items);
                        }
                    }
                }
            });
            return rows; // Trả về mảng các dòng
        },
        DataItemToGroup: function (dataItems, fieldsModel, group = {}, targetPath = null) {
            if (dataItems) {
                if (dataItems.items[0].hasOwnProperty("field") && dataItems.items[0].hasOwnProperty("value")) {
                    // Nếu items là nhóm con, tiếp tục đệ quy và gộp kết quả
                    return this.DataItemToGroup(dataItems.items[0], group, targetPath);
                }
                else {
                    for (let col of targetPath) group[col] = dataItems.items[0][col];
                }
            }
            return group; // Trả về mảng các dòng
        },
        GroupItemToText: function (dataItems, fieldsModel, group = [], targetPath = null) {
            let grouptext = "";
            if (dataItems) {
                if (dataItems.items[0].hasOwnProperty("field") && dataItems.items[0].hasOwnProperty("value")) {
                    // Nếu items là nhóm con, tiếp tục đệ quy và gộp kết quả
                    return this.GroupItemToText(dataItems.items[0], fieldsModel, group, targetPath);
                }
                else {
                    for (let col of targetPath) {
                        const value = (fieldsModel[col].type === "date") ? kendo.toString(dataItems.items[0][col], fieldsModel[col].format) : dataItems.items[0][col];
                        group.push(value);
                    }
                    grouptext = group.join("][");
                }
            }
            return "[" + grouptext + "]"; // Trả về mảng các dòng
        },
        StepReset:() => { },
    };
    //Language = {
    //    _: this,
    //    Init: function () {
    //        let _this = this;
    //        let d = $.Deferred();
    //        if (this._.Lang.Hash == undefined || this._.Lang.Hash == "" || this._.Lang.Hash == null) {
    //            if (sessionStorage.DEFAULT && sessionStorage.DEFAULT === "PORTAL")
    //                this._.Lang.Hash = this._.MenuId;
    //            else
    //                this._.Lang.Hash = InitHash();
    //        }
    //        this._.Lang.LangCode = localStorage.getItem("lang");
    //        window.hash = this._.Lang.Hash;
    //        window.langCode = this._.Lang.LangCode;
    //        InitTranslate($("[tkey]").not("[tkey^='mnu_']"), window.langResource, this._.Lang.Hash);
    //        d.resolve(true);
    //        return d.promise();
    //    }
    //};
    SyncUI = {
        _: this,
        isGetPageUI: true,
        isDisableResize: false,
        display: "desktop",
        PageUI: {
            BaseUI: {
                desktop: "",
                mobile: ""
            },
            ContentUI: {
                desktop: "",
                mobile: "",
                width: 0
            },
            Toolbar: [],
            ToolbarEdit: [],
            ToolbarTaskboard:[],
            chkUIisJson: false,
            isCheckboxAllApprove: false,
            isIgnoreOverStep: false,
            isPageSizeAll: false,
        },
        Init: function () {
            let _this = this;
            if (sessionStorage.USER_GROUP_ID.indexOf("ADMIN") == -1) {
                this._.ui.Notification.warning("Permission Admin");
                return;
            }

            const md = this.display === "mobile" ? "xs" : "lg";
            const PageUI = "PageUI" + this._.index;
            const ContentUI = "ContentUI" + this._.index;
            const btndiv = "btndiv" + this._.index;
            const btnUILabel = "btnUILabel" + this._.index;
            const btnUIInput = "btnUIInput" + this._.index;
            const btnUITextArea = "btnUITextArea" + this._.index;
            const btnUICheckbox = "btnUICheckbox" + this._.index;
            const btnUISelect = "btnUISelect" + this._.index;
            const btnUIImage = "btnUIImage" + this._.index;
            const btnUILayout = "btnUILayout" + this._.index;
            const btnUIUpload = "btnUIUpload" + this._.index;
            const btnUIGrid = "btnUIGrid" + this._.index;
            const btnUIaddRow = "btnUIaddRow" + this._.index;
            const btnUIremoveRow = "btnUIremoveRow" + this._.index;
            const btnUIaddCol = "btnUIaddCol" + this._.index;
            const btnUIremoveCol = "btnUIremoveCol" + this._.index;

            const txtUIwidth = "txtUIwidth" + this._.index;
            const chkUIisJson = "chkUIisJson" + this._.index;
            const chkUIResize = "chkUIResize" + this._.index;
            const btnUIClose = "btnUIClose" + this._.index;
            const btnUIDesktop = "btnUIDesktop" + this._.index;
            const btnUIMobile = "btnUIMobile" + this._.index;
            const btnUIDestroy = "btnUIDestroy" + this._.index;

            const $ui = $("#SyncUI" + this._.index);
            if ($ui.length > 0) {
                $ui.html(`
                    <div>
                        <a id="${btnUILabel}" class="fs-12 us-none" style="padding:5px;"><i class="k-icon k-i-edit-tools"></i></a>
                        <a id="${btnUIInput}" class="fs-12 us-none" style="padding:5px;"><i class="k-icon k-i-textbox fs-20"></i></a>
                        <a id="${btnUITextArea}" class="fs-12 us-none" style="padding:5px;"><i class="k-icon k-i-textarea fs-20"></i></a>
                        <a id="${btnUICheckbox}" class="fs-12 us-none" style="padding:5px;"><i class="k-icon k-i-checkbox-checked"></i></a>
                        <a id="${btnUISelect}" class="fs-12 us-none" style="padding:5px;"><i class="k-icon k-i-toc-section"></i></a>
                        <a id="${btnUIImage}" class="fs-12 us-none" style="padding:5px;"><i class="k-icon k-i-image"></i></a>
                        <a id="${btnUIUpload}" class="fs-12 us-none" style="padding:5px;"><i class="k-icon k-i-clip"></i></a>
                        <a id="${btnUIGrid}" class="fs-12 us-none" style="padding:5px;"><i class="k-icon k-i-border-no"></i></a>
                        <button id="${btnUIaddRow}" class="x-small">addRow</button>
                        <button id="${btnUIaddCol}" class="x-small">addCol</button>&nbsp;
                        <button id="${btnUIremoveRow}" class="x-small">delRow</button>
                        <button id="${btnUIremoveCol}" class="x-small">delCol</button>
                        <!--<a id="${btnUILayout}" class="fs-12 us-none" style="padding:5px;"><i class="k-icon k-i-group"></i> Layout</a>-->
                    </div>
                    <div style="margin-left: auto;">
                        <input id='${txtUIwidth}' class="fs-10" style="width:40px;height:20px" placeholder="width" />
                        <a class="fs-14" style="padding:5px 10px;"><label>kéo thả</label>&nbsp;<input id="${chkUIisJson}" type="checkbox" class="fs-14" style="vertical-align: middle;" /></a>
                        <a class="fs-14" style="padding:5px 10px;"><label>Resizable</label>&nbsp;<input id="${chkUIResize}" type="checkbox" checked="true" class="fs-14" style="vertical-align: middle;" /></a>
                        <a id="${btnUIDestroy}" class="fs-14" style="padding:5px 10px;"><i class="fa fa-trash-o"></i></a>
                        <a id="${btnUIDesktop}" class="fs-14" style="padding:5px 10px;"><i class="fa fa-desktop"></i></a>
                        <a id="${btnUIMobile}" class="fs-18 lh-20" style="padding:5px 10px;"><i class="fa fa-mobile"></i></a>
                        <a id="${btnUIClose}" class="fs-14 lh-20" style="padding:5px 10px;"><i class="fa fa-window-close-o"></i></a>
                    </div>
                `)
            }

            let $btnUILabel = $("#" + btnUILabel);
            let $btnUIInput = $("#" + btnUIInput);
            let $btnUITextArea = $("#" + btnUITextArea);
            let $btnUICheckbox = $("#" + btnUICheckbox);
            let $btnUISelect = $("#" + btnUISelect);
            let $btnUIImage = $("#" + btnUIImage);
            let $btnUILayout = $("#" + btnUILayout);
            let $btnUIUpload = $("#" + btnUIUpload);
            let $btnUIGrid = $("#" + btnUIGrid);
            let $btnUIaddRow = $("#" + btnUIaddRow);
            let $btnUIremoveRow = $("#" + btnUIremoveRow);
            let $btnUIaddCol = $("#" + btnUIaddCol);
            let $btnUIremoveCol = $("#" + btnUIremoveCol);

            let $txtUIwidth = $("#" + txtUIwidth);
            let $chkUIisJson = $("#" + chkUIisJson);
            let $chkUIResize = $("#" + chkUIResize);
            let $ContentUI = $("#" + ContentUI);
            let $btnUIClose = $("#" + btnUIClose);
            let $btnUIDesktop = $("#" + btnUIDesktop);
            let $btnUIMobile = $("#" + btnUIMobile);
            let $btnUIDestroy = $("#" + btnUIDestroy);
            const $ToolbarEdit = $("#ToolbarEdit" + this._.index);


            $ToolbarEdit.hide();
            $ui.show();
            //kendo.unbind($ContentUI);
            kendo.destroy($ContentUI);

            if (_this.PageUI.ContentUI.width > 0) {
                $txtUIwidth.val(_this.PageUI.ContentUI.width);
            }
            else {
                if ($txtUIwidth.val() == 0)
                    _this.PageUI.ContentUI.width = _this._.popup.width;
                $txtUIwidth.val(_this._.popup.width);
            }
            
            $chkUIResize.unbind()
                .on("click", function () {
                    if ($(this).is(":checked")) {
                        _this.isDisableResize = false;
                    }
                    else {
                        _this.isDisableResize = true;
                    }
                    _this.DragResize();
                })
            $txtUIwidth.unbind()
                .on("change", function () {
                    _this.PageUI.ContentUI.width = $(this).val();
                });
            $chkUIisJson.unbind()
                .on('change', function () {
                    _this._.isJson = this.checked;
                    _this.Execute(PageUI);
                    _this.GetPageUI(PageUI).done(function (rs) {
                        if (rs && rs[PageUI] && rs[PageUI].ContentUI) {
                            _this.PageUI.ContentUI = rs[PageUI].ContentUI;
                            let strhtml = _this.PageUI.ContentUI[_this.display];
                            $ContentUI.html($.fn.Decode(strhtml));
                        }
                        else {
                            if (_this._.isJson)
                                $ContentUI.html("");
                            else
                                _this._.ui.Notification.warning("Press Ctrl F5 to reload");
                        }
                        $(`#${ContentUI} .sys-ui > input, 
                           #${ContentUI} .sys-ui > textarea, 
                           #${ContentUI} .sys-ui > select`).addClass("pe-none");
                        _this.DragResize();
                    });
                });
            $btnUIClose.unbind()
                .click(function () {
                    $ui.hide();
                    $ToolbarEdit.show();
                    $(".sys-ui").resizable("destroy");
                    $(".sys-ui").draggable("destroy").removeClass("ui-draggable-dragging");
                    $ContentUI.selectable("destroy");
                    $(".sys-ui").removeClass("ui-selectee");
                    $(`#${ContentUI} .sys-ui > input, 
                       #${ContentUI} .sys-ui > textarea,
                       #${ContentUI} .sys-ui > select`).removeClass("pe-none");
                    $(".grid-ui").remove();
                    _this.Execute(PageUI);
                });
            $btnUIDesktop.unbind()
                .click(function () {
                    $(".sys-ui").resizable("destroy");
                    $(".sys-ui").draggable("destroy").removeClass("ui-draggable-dragging");
                    $ContentUI.selectable("destroy");
                    $(".sys-ui").removeClass("ui-selectee");
                    _this.Execute(PageUI)
                        .done(function (rs) {
                            _this.GetPageUI(PageUI)
                                .done(function (rs) {
                                    _this.display = "desktop";
                                    _this.PageUI = rs[PageUI];
                                    let strhtml = _this.PageUI.ContentUI[_this.display];
                                    $ContentUI.html($.fn.Decode(strhtml));
                                    $(`#${ContentUI} .sys-ui > input, 
                                       #${ContentUI} .sys-ui > textarea,
                                       #${ContentUI} .sys-ui > select`).addClass("pe-none");
                                    $ContentUI.selectable({ filter: ".sys-ui" });
                                    _this.DragResize();
                                });
                        });
                });
            $btnUIMobile.unbind()
                .click(function () {
                    $(".sys-ui").resizable("destroy");
                    $(".sys-ui").draggable("destroy").removeClass("ui-draggable-dragging");
                    $ContentUI.selectable("destroy");
                    $(".sys-ui").removeClass("ui-selectee");
                    _this.Execute(PageUI)
                        .done(function (rs) {
                            _this.GetPageUI(PageUI)
                                .done(function (rs) {
                                    _this.display = "mobile";
                                    _this.PageUI = rs[PageUI];
                                    let strhtml = _this.PageUI.ContentUI[_this.display];
                                    $ContentUI.html($.fn.Decode(strhtml));
                                    $(`#${ContentUI} .sys-ui > input, 
                                       #${ContentUI} .sys-ui > textarea, 
                                       #${ContentUI} .sys-ui > select`).addClass("pe-none");
                                    $ContentUI.selectable({ filter: ".sys-ui" });
                                    _this.DragResize();
                                });
                        });
                });
            $btnUIDestroy.unbind()
                .click(function () {
                    $(".ui-selectable .ui-selected").remove();
                });

            $btnUIaddRow.unbind()
                .click(function () {
                    if ($(".grid-ui").length > 0) {
                        var ncol = ($(".grid-ui").find("td").length) / ($(".grid-ui").find("tr").length);
                        var html = "<tr>";
                        for (var i = 1; i <= ncol; i++) {
                            html += `<td></td>`;
                        }
                        html += "</tr>";
                        $(".grid-ui").append(html);
                        _this.FixGridUI(false);
                    }
                });
            $btnUIremoveRow.unbind()
                .click(function () {
                    if ($(".grid-ui").length > 0) {
                        $(".grid-ui").find("tr:first-child").remove();
                        _this.FixGridUI(false);
                    }
                });
            $btnUIaddCol.unbind()
                .click(function () {
                    if ($(".grid-ui").length > 0) {
                        var rows = $(".grid-ui").find("tr");
                        for (var i = 0; i < rows.length; i++) {
                            var x = rows[i].insertCell(0);
                            x.innerHTML = `<td></td>`;
                        }
                        _this.FixGridUI(false);
                    }
                });
            $btnUIremoveCol.unbind()
                .click(function () {
                    if ($(".grid-ui").length > 0) {
                        var rows = $(".grid-ui").find("tr");
                        rows.each(function () {
                            $(this).children("td:eq(0)").remove();
                        });
                        _this.FixGridUI(false);
                    }
                });
            $btnUILabel.draggable({
                cursor: "move",
                helper: function (event) {
                    return $("<label class='sys-ui'>label</label>");
                },
                revert: true,
                revertDuration: 0,
                stop: function (e, ui) {
                    $(ui.helper).position(ui.position);
                    $(ui.helper).offset(ui.offset);
                    $ContentUI.append(ui.helper[0].outerHTML);
                    _this.DragResize();
                    $ContentUI.selectable({ filter: ".sys-ui" });
                }
            });
            $btnUIInput.draggable({
                cursor: "move",
                helper: function (e) {
                    return $("<div class='sys-ui'><input type='text' /></div>");
                },
                revert: true,
                revertDuration: 0,
                stop: function (e, ui) {
                    $(ui.helper).position(ui.position);
                    $(ui.helper).offset(ui.offset)
                    $ContentUI.append(ui.helper[0].outerHTML);
                    $(`#${ContentUI} .sys-ui > input, 
                       #${ContentUI} .sys-ui > textarea, 
                       #${ContentUI} .sys-ui > select`).addClass("pe-none");
                    _this.DragResize();
                    $ContentUI.selectable({ filter: ".sys-ui" });
                }
            });
            $btnUITextArea.draggable({
                cursor: "move",
                helper: function (e) {
                    return $("<div class='sys-ui'><textarea></textarea></div>");
                },
                revert: true,
                revertDuration: 0,
                stop: function (e, ui) {
                    $(ui.helper).position(ui.position);
                    $(ui.helper).offset(ui.offset)
                    $ContentUI.append(ui.helper[0].outerHTML);
                    $(`#${ContentUI} .sys-ui > input, 
                       #${ContentUI} .sys-ui > textarea,
                       #${ContentUI} .sys-ui > select`).addClass("pe-none");
                    _this.DragResize();
                    $ContentUI.selectable({ filter: ".sys-ui" });
                }
            });
            $btnUICheckbox.draggable({
                cursor: "move",
                helper: function (e) {
                    return $("<div class='sys-ui'><input type='checkbox' /></div>");
                },
                revert: true,
                revertDuration: 0,
                stop: function (e, ui) {
                    $(ui.helper).position(ui.position);
                    $(ui.helper).offset(ui.offset)
                    $ContentUI.append(ui.helper[0].outerHTML);
                    $(`#${ContentUI} .sys-ui > input, 
                       #${ContentUI} .sys-ui > textarea, 
                       #${ContentUI} .sys-ui > select`).addClass("pe-none");
                    _this.DragResize();
                    $ContentUI.selectable({ filter: ".sys-ui" });
                }
            });
            $btnUISelect.draggable({
                cursor: "move",
                helper: function (e) {
                    return $("<div class='sys-ui'><select></select></div>");
                },
                revert: true,
                revertDuration: 0,
                stop: function (e, ui) {
                    $(ui.helper).position(ui.position);
                    $(ui.helper).offset(ui.offset)
                    $ContentUI.append(ui.helper[0].outerHTML);
                    $(`#${ContentUI} .sys-ui > input, 
                       #${ContentUI} .sys-ui > textarea,
                       #${ContentUI} .sys-ui > select`).addClass("pe-none");
                    _this.DragResize();
                    $ContentUI.selectable({ filter: ".sys-ui" });
                }
            });
            $btnUIImage.draggable({
                cursor: "move",
                helper: function (e) {
                    const time = new Date().getTime();
                    return $(`<div class='sys-ui' style="background-color: #00000021;">
                                <img id='img_${time}' src='../../Graphics/background/img5.jpg' style='width:200px; width:225px;' />
                                <a class="btn btn-sm btn-inline-primary br-0 fs-11" onclick="document.getElementById('file_${time}').click()" style="padding:4px 8px; display: flex; position: absolute; top: 20px;">
                                    Choose
                                    <input id='file_${time}' type='file' style='display:none;' />
                                </a>
                             </div>`);
                },
                revert: true,
                revertDuration: 0,
                stop: function (e, ui) {
                    $(ui.helper).position(ui.position);
                    $(ui.helper).offset(ui.offset)
                    $ContentUI.append(ui.helper[0].outerHTML);
                    $(`#${ContentUI} .sys-ui > input, 
                       #${ContentUI} .sys-ui > textarea,
                       #${ContentUI} .sys-ui > select`).addClass("pe-none");
                    _this.DragResize();
                    $ContentUI.selectable({ filter: ".sys-ui" });
                }
            });
            $btnUIUpload.draggable({
                cursor: "move",
                helper: function (e) {
                    const time = new Date().getTime();
                    return $(`<div class='sys-ui'><input type='file' /></div>`);
                },
                revert: true,
                revertDuration: 0,
                stop: function (e, ui) {
                    $(ui.helper).position(ui.position);
                    $(ui.helper).offset(ui.offset)
                    $ContentUI.append(ui.helper[0].outerHTML);
                    $(`#${ContentUI} .sys-ui > input, 
                       #${ContentUI} .sys-ui > textarea,
                       #${ContentUI} .sys-ui > select`).addClass("pe-none");
                    _this.DragResize();
                    $ContentUI.selectable({ filter: ".sys-ui" });
                }
            });
            $btnUIGrid.draggable({
                cursor: "move",
                helper: function (e) {
                    return $(`<table class='grid-ui'>
                                 <tr>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                </tr>
                              </table>`);
                },
                revert: true,
                revertDuration: 0,
                stop: function (e, ui) {
                    _this.FixGridUI(true);
                    $ContentUI.append(ui.helper[0].outerHTML);
                    $ContentUI.selectable({ filter: ".sys-ui" });
                    $btnUIGrid.draggable("disable");
                }
            });
            //$btnUILayout.draggable({
            //    cursor: "move",
            //    helper: function (event) {
            //        return $("<div class='card sys-ui sys-card'>card</div>");
            //    },
            //    revert: true,
            //    revertDuration: 0,
            //    stop: function (e, ui) {
            //        $(ui.helper).position(ui.position);
            //        $(ui.helper).offset(ui.offset)
            //        $ContentUI.append(ui.helper[0].outerHTML);
            //        _this.DragResize();
            //        $ContentUI.selectable({ filter: ".sys-ui" });
            //    }
            //});

            $ContentUI.selectable({ filter: ".sys-ui" });
            this.GetPageUI(PageUI, true).done(function (rs) {
                if (rs && rs[PageUI]) {
                    _this.PageUI = rs[PageUI];
                    let strhtml = _this.PageUI.ContentUI[_this.display];
                    $ContentUI.html($.fn.Decode(strhtml));
                    if (_this._.isJson)
                        $chkUIisJson.attr('checked', 'checked');
                    else
                        $chkUIisJson.removeAttr('checked');
                }
                else {
                    $ContentUI.html("");
                }
                $(`#${ContentUI} .sys-ui > input, 
                   #${ContentUI} .sys-ui > textarea, 
                   #${ContentUI} .sys-ui > select`).addClass("pe-none");
                _this.DragResize();
            });
            $ContentUI.css("min-height", $("#" + this._.popup.id).height() - 45);

        },
        FixGridUI: function (isLoad) {
            let grid = $("table.grid-ui");
            const mHeight = $("#ContentUI").height();
            const mWidth = $("#ContentUI").width();
            var tr = grid.find("tr");
            var td = grid.find("td");
            var nrow = tr.length;
            var ncol = (td.length) / nrow;
            if (isLoad) {
                grid.css("max-height", mHeight);
                grid.css("min-height", mHeight);
                grid.css("max-width", mWidth);
                grid.css("min-width", mWidth);
                grid.css("left", "10px");
                grid.css("top", "10px");
                grid.css("right", "0px");
                grid.css("z-index", -99999);
            }
            td.css("width", mWidth / ncol);
            tr.css("height", mHeight / nrow);
        },
        DragResize: function () {
            let _this = this;
            $(".sys-ui")
                .resizable({
                    //handles: "se",
                    disabled: _this.isDisableResize,
                    snap: ".grid-ui td",
                    snapMode: "inner",
                    snapTolerance: 5,
                    resize: function (e, ui) {
                        const el = $(ui.originalElement).clone();
                        console.log(ui);
                        if (el[0].tagName === "DIV") {
                            let selector = $(ui.originalElement).children("input, textarea, select, img");
                            if (selector.length > 0) {
                                $(selector).css({ width: (ui.size.width) + "px", height: (ui.size.height) + "px", "min-height": (ui.size.height) + "px" });
                            }
                        }
                    }
                })
                .draggable({
                    snap: ".grid-ui td",
                    snapMode: "inner",
                    snapTolerance: 5
                })
                .dblclick(function () {
                    let element = this;
                    if (this.tagName === "DIV") {
                        element = $(this).children("input, textarea, select, img")[0];
                    }
                    _this.BindingUI(element);
                });
            $(".sys-card").droppable({
                tolerance: 'pointer',
                drop: function (e, ui) {
                    $(this).append(ui.draggable);
                    $(ui.draggable).position(ui.position);
                    $(ui.draggable).offset(ui.offset);
                },
            });
        },
        //GetPageUI: function (name, isCreateFolder = false) {
        //    let d = $.Deferred();
        //    let that = this;
        //    if (!this.isGetPageUI)
        //        return d.resolve({});

        //    if (window.JsonPage) {
        //        let PageUi = {};
        //        if (window.JsonPage[name])
        //            PageUi[name] = window.JsonPage[name];
        //        return d.resolve(window.JsonPage);
        //    }
        //    if (isCreateFolder) { 
        //        $.getJSON('/JsonFile/getJson', { hash: name, langUrl: `../Widget/page/${this._.MenuId}.json` }, function (rs) { });
        //    }
        //    $.getJSON("/Widget/page/" +  this._.MenuId + ".json",
        //        {
        //            t: new Date().getTime()
        //        }
        //    )
        //    .done(function (rs) {
        //        let PageUi = {};
        //        if (rs && rs[name])
        //            PageUi[name] = rs[name];
        //        d.resolve(rs);
        //    })
        //    .fail(function (x, textStatus, error) {
        //        $.getJSON('/JsonFile/getJson', { hash: name, langUrl: `../Widget/page/${that._.MenuId}.json` }, function (rs) { });
        //        d.resolve({});
        //    });
        //    return d.promise();
        //},
        SetBaseUI: function () {
            const PageUI = "PageUI" + this._.index;
            const display = this.display;
            const key = this._.ui.cbo_UIcolumn.value() + this._.index
            if (!this.PageUI.BaseUI[display]) {
                this.PageUI.BaseUI[display] = {};
            }
            this.PageUI.BaseUI[display][key] = {
                id: key,
                type: this._.ui.cbo_UItype.value(),
                dataSource: this._.ui.cbo_UIsource.value(),
                dataValueField: this._.ui.cbo_UIvalue.value(),
                dataTextField: this._.ui.cbo_UItext.value(),
                template: undefined,
                valueTemplate: undefined,
                tkey: this._.ui.txt_UItkey.value(),
                placeholder: this._.ui.txt_UItext.value(),
                format: this._.ui.cbo_UIformat.value(),
                readonly: this._.ui.chk_UIreadonly.is(":checked")
            };
            this.Execute(PageUI);
        },
        BindingUI: function (element) {
            let _this = this;
            const md = this.display === "mobile" ? "xs" : "lg";
            const PageUI = "PageUI" + this._.index;
            const BaseUI = "BaseUI" + this._.index;
            const cbo_UIdiv = "cbo_UIdiv" + this._.index;
            const txt_UItext = "txt_UItext" + this._.index;
            const txt_UItkey = "txt_UItkey" + this._.index;
            const cbo_UItable = "cbo_UItable" + this._.index;
            const cbo_UIcolumn = "cbo_UIcolumn" + this._.index;
            const cbo_UItype = "cbo_UItype" + this._.index;
            const cbo_UIsource = "cbo_UIsource" + this._.index;
            const cbo_UIvalue = "cbo_UIvalue" + this._.index;
            const cbo_UItext = "cbo_UItext" + this._.index;
            const cbo_UIformat = "cbo_UIformat" + this._.index;
            const chk_UIreadonly = "chk_UIreadonly" + this._.index;
            const numTabIndex = "numTabIndex" + this._.index;

            const dl_BindingUI = "dl_BindingUI" + this._.index;

            /* Tạo html */
            if ($("#" + dl_BindingUI).length === 0) {
                $("#" + this._.pageid).append(`<div id='${dl_BindingUI}' style='display:none;'></div>`);
            }
            $("#" + dl_BindingUI).html(
                `<div class='row'>
                    <div class='col-lg-12 mb-15 p-0'>
                        <div class='col-lg-6'>
                            <input id='${cbo_UItable}' type='text' style="width:100%;" />
                        </div>
                        <div class='col-lg-6'>
                            <input id='${cbo_UIcolumn}' type='text' style="width:100%;" />
                        </div>
                    </div>
                    <div class='col-lg-12 mb-15 p-0'>
                        <div class='col-lg-6'>
                            <input id='${cbo_UItype}' type='text' style="width:100%;" />
                        </div>
                        <div class='col-lg-6'>
                            <input id='${cbo_UIsource}' type='text' style="width:100%;" />
                        </div>
                    </div>
                    <div class='col-lg-12 mb-15 p-0'>
                        <div class='col-lg-6'>
                            <input id='${cbo_UIvalue}' type='text' style="width:100%;" />
                        </div>
                        <div class='col-lg-6'>
                            <input id='${cbo_UItext}' type='text' style="width:100%;" />
                        </div>
                    </div>
                    <div class='col-lg-12 mb-15 p-0'>
                        <div class='col-lg-6'>
                            <input id='${txt_UItext}' type='text' style="width:100%;" />
                        </div>
                        <div class='col-lg-6'>
                            <input id='${txt_UItkey}' type='text' style="width:100%;" />
                        </div>
                    </div>
                    <div class='col-lg-12 mb-15 p-0'>
                        <div class='col-lg-6'>
                            <input id='${cbo_UIformat}' type='text' style="width:100%;" />
                        </div>
                        <div class='col-lg-6'>
                            <label>readonly</label><input id='${chk_UIreadonly}' type='checkbox' style="width:100%;" />
                        </div>
                    </div>
                    <div class='col-lg-12 mb-15 p-0'>
                        <div class='col-lg-6'>
                            <input id='${numTabIndex}' type='text' style="width:100%;" />
                        </div>
                    </div>
                </div>`);


            /* Xóa control */
            //if (this._.ui.cbo_UIdiv) {
            //    this._.ui.cbo_UIdiv.destroy();
            //    this._.ui.cbo_UIdiv = null;
            //}
            if (this._.ui.txt_UItext) {
                this._.ui.txt_UItext.destroy();
                this._.ui.txt_UItext = null;
            }
            if (this._.ui.txt_UItkey) {
                this._.ui.txt_UItkey.destroy();
                this._.ui.txt_UItkey = null;
            }
            if (this._.ui.cbo_UItable) {
                this._.ui.cbo_UItable.destroy();
                this._.ui.cbo_UItable = null;
            }
            if (this._.ui.cbo_UIcolumn) {
                this._.ui.cbo_UIcolumn.destroy();
                this._.ui.cbo_UIcolumn = null;
            }
            if (this._.ui.cbo_UItype) {
                this._.ui.cbo_UItype.destroy();
                this._.ui.cbo_UItype = null;
            }
            if (this._.ui.cbo_UIsource) {
                this._.ui.cbo_UIsource.destroy();
                this._.ui.cbo_UIsource = null;
            }
            if (this._.ui.cbo_UIvalue) {
                this._.ui.cbo_UIvalue.destroy();
                this._.ui.cbo_UIvalue = null;
            }
            if (this._.ui.cbo_UItext) {
                this._.ui.cbo_UItext.destroy();
                this._.ui.cbo_UItext = null;
            }
            if (this._.ui.cbo_UIformat) {
                this._.ui.cbo_UIformat.destroy();
                this._.ui.cbo_UIformat = null;
            }
            if (this._.ui.chk_UIreadonly) {
                this._.ui.chk_UIreadonly = null;
            }
            if (this._.ui.numTabIndex) {
                this._.ui.numTabIndex.destroy();
                this._.ui.numTabIndex = null;
            }
            /* Vẽ lại control */
            //if (!this._.ui.cbo_UIdiv) {
            //    this._.ui.cbo_UIdiv = $("#" + cbo_UIdiv).kendoDropDownList({
            //        valuePrimitive: true,
            //        dataSource: [
            //            { ID: "div2", NAME: "Khung 20%", BASE: `col-${md}-2 select-card` },
            //            { ID: "div4", NAME: "Khung 30%", BASE: `col-${md}-2 select-card` },
            //            { ID: "div8", NAME: "Khung 60%", BASE: `col-${md}-2 select-card` },
            //            { ID: "div12", NAME: "Khung 100%", BASE: `col-${md}-2 select-card` },
            //        ],
            //        dataValueField: "ID",
            //        dataTextField: "NAME",
            //        optionLabel: "Chọn loại khung...",
            //        filter: "contains",
            //        change: function (e) {
            //            if (e.sender.value() !== "") {
            //                const item = e.sender.dataItem(e.sender.select());
            //                $(element).parent().removeClass();
            //                $(element).parent().addClass(item.BASE);
            //                element.dataset.div = item.ID;
            //            }
            //        },
            //    }).data("kendoDropDownList");
            //}
            if (!this._.ui.txt_UItext) {
                this._.ui.txt_UItext = $("#" + txt_UItext).kendoTextBox({
                    placeholder: "Placehoder",
                    change: function () {
                        if (element.tagName === "LABEL") {
                            element.childNodes[0].nodeValue = this.value();
                        }
                        else {
                            $(`#${element.id}`).attr("placeholder", this.value());
                            _this.SetBaseUI();
                        }
                    }
                }).data("kendoTextBox");
            }
            if (!this._.ui.txt_UItkey) {
                this._.ui.txt_UItkey = $("#" + txt_UItkey).kendoTextBox({
                    placeholder: "Mã dịch thuật",
                    change: function () {
                        element.setAttribute("tkey", this.value());
                    }
                }).data("kendoTextBox");
            }
            if (!this._.ui.cbo_UItable) {
                const keys = Object.keys(window);
                let arr = keys.filter(
                    x => window[x] !== null &&
                        typeof window[x] == "object" &&
                        window[x].constructor.name === "Base"
                );
                const table = arr.map(x => ({ ID: window[x].row, NAME: window[x].TableName, BASE: x }));
                this._.ui.cbo_UItable = $("#" + cbo_UItable).kendoDropDownList({
                    valuePrimitive: true,
                    dataSource: table,
                    dataValueField: "ID",
                    dataTextField: "NAME",
                    optionLabel: "Choose table...",
                    filter: "contains",
                    //template: `#:${ID}# - #:${NAME}#`,
                    //valueTemplate: `#:${ID}# - #:${NAME}#`,
                    change: function (e) {
                        if (e.sender.value() !== "") {
                            const item = e.sender.dataItem(e.sender.select());
                            const column = window[item.BASE].Source.Data().map(x => ({ ID: x.COLUMN_NAME, NAME: x.TITLE }));
                            _this._.ui.cbo_UIcolumn.setDataSource(column);
                        }
                        else {
                            _this._.ui.cbo_UIcolumn.setDataSource([]);
                        }
                        _this._.ui.cbo_UIcolumn.value("");
                    },
                }).data("kendoDropDownList");
            }
            if (!this._.ui.cbo_UIcolumn) {
                const column = this._.Source.Data().map(x => ({ ID: x.COLUMN_NAME, NAME: x.TITLE }));
                this._.ui.cbo_UIcolumn = $("#" + cbo_UIcolumn).kendoDropDownList({
                    valuePrimitive: true,
                    dataSource: column,
                    dataValueField: "ID",
                    dataTextField: "NAME",
                    optionLabel: "Choose column...",
                    filter: "contains",
                    change: function () {
                        if (this.value() !== "") {
                            let row = _this._.ui.cbo_UItable.value();
                            element.id = this.value() + _this._.index;

                            if (element.tagName === "TEXTAREA" || element.tagName === "INPUT" || element.tagName === "SELECT") {

                                if (element.type === "checkbox")
                                    element.dataset.bind = `checked:${row}.${this.value()}`;
                                else if (element.type === "file") { }
                                else {
                                    element.dataset.bind = `value:${row}.${this.value()}`;
                                }
                            }
                            else if (element.tagName === "IMG") {
                                element.id = "img_" + this.value() + _this._.index;
                                element.dataset.bind = `attr: { src:${row}.${this.value()} }`;
                                _this._.ui.cbo_UItype.value("Image");

                                let a = $(element).next("a");
                                if (a.length == 1) {
                                    let input = $(a).children("input");
                                    if (input.length == 1) {
                                        input[0].id = "file_" + this.value() + _this._.index;
                                        //a[0].onclick = `document.getElementById('${input[0].id}').click()`;
                                        a[0].setAttribute('onclick', `document.getElementById('${input[0].id}').click()`);
                                    }
                                }
                            }
                            $(`#${element.id}`).attr("placeholder", this.value());
                            element.dataset.tablekey = row;
                            element.dataset.columnkey = this.value();
                            _this._.ui.txt_UItext.value(this.value());
                            _this._.ui.txt_UItkey.value('pla_' + this.value());
                            /* lưu vào json */
                            _this.SetBaseUI();
                        }
                    }
                }).data("kendoDropDownList");
            }
            if (!this._.ui.cbo_UItype) {
                this._.ui.cbo_UItype = $("#" + cbo_UItype).kendoDropDownList({
                    valuePrimitive: true,
                    dataSource: this._.SYS_KENDOUI,
                    dataValueField: "ID",
                    dataTextField: "NAME",
                    filter: "contains",
                    change: function () {
                        if (this.value() !== "") {
                            if (this.value() === "kendoSelect")
                                element.classList.add("k-selectbox");
                            if (element.tagName === "TEXTAREA" || element.tagName === "INPUT" || element.tagName === "SELECT") {
                                if (this.value() === "kendoNumericTextBox") {
                                    _this._.ui.cbo_UIformat.setDataSource(_this._.sysdefault.listNumber);
                                }
                                else if (this.value() === "kendoDateInput" || this.value() === "kendoDatePicker" || this.value() === "kendoTimePicker" || this.value() === "kendoDateTimePicker") {
                                    _this._.ui.cbo_UIformat.setDataSource(_this._.sysdefault.listDate);
                                }
                                if (_this._.ui.cbo_UIcolumn.value() !== "") {
                                    /* lưu vào json */
                                    _this.SetBaseUI();
                                }
                            }
                        }
                    }
                }).data("kendoDropDownList");
            }
            if (!this._.ui.cbo_UIsource) {
                let source = [];
                let syskey = Object.keys(this._.sys);
                syskey.map(function (x) {
                    if (typeof _this._.sys[x] === "object")
                        source.push({ ID: "sys." + x, NAME: x });
                });
                //syskey = Object.keys(this._.DataSet);
                //syskey.map(function (x) {
                //    if (typeof _this._.DataSet[x] === "object")
                //        source.push({ ID: "DataSet." + x, NAME: x });
                //});

                this._.ui.cbo_UIsource = $("#" + cbo_UIsource).kendoDropDownList({
                    valuePrimitive: true,
                    dataSource: source,
                    dataValueField: "ID",
                    dataTextField: "NAME",
                    optionLabel: "Choose source...",
                    filter: "contains",
                    change: function () {
                        if (element.tagName === "TEXTAREA" || element.tagName === "INPUT" || element.tagName === "SELECT") {
                            if (_this._.ui.cbo_UIcolumn.value() !== "") {
                                /* Tạo dữ liệu value, text */
                                const arr = _this._.ui.cbo_UIsource.value().split(".");
                                if (arr.length == 2) {
                                    const defi = _this._[arr[0]][arr[1]];
                                    if (defi.length > 0) {
                                        const keys = Object.keys(defi[0]);
                                        const datacolumn = keys.map(x => ({ ID: x, NAME: x }));
                                        _this._.ui.cbo_UIvalue.setDataSource(datacolumn);
                                        _this._.ui.cbo_UItext.setDataSource(datacolumn);
                                    }
                                }

                                /* lưu vào json */
                                _this.SetBaseUI();
                            }
                        }
                    }
                }).data("kendoDropDownList");
            }
            if (!this._.ui.cbo_UIvalue) {
                this._.ui.cbo_UIvalue = $("#" + cbo_UIvalue).kendoDropDownList({
                    valuePrimitive: true,
                    dataSource: [],
                    dataValueField: "ID",
                    dataTextField: "NAME",
                    optionLabel: "Choose value...",
                    filter: "contains",
                    change: function () {
                        if (element.tagName === "INPUT" || element.tagName === "SELECT") {
                            if (_this._.ui.cbo_UIcolumn.value() !== "") {
                                /* lưu vào json */
                                _this.SetBaseUI();
                            }
                        }
                    }
                }).data("kendoDropDownList");
            }
            if (!this._.ui.cbo_UItext) {
                this._.ui.cbo_UItext = $("#" + cbo_UItext).kendoDropDownList({
                    valuePrimitive: true,
                    dataSource: [],
                    dataValueField: "ID",
                    dataTextField: "NAME",
                    optionLabel: "Choose text...",
                    filter: "contains",
                    change: function () {
                        if (element.tagName === "INPUT" || element.tagName === "SELECT") {
                            if (_this._.ui.cbo_UIcolumn.value() !== "") {
                                /* lưu vào json */
                                _this.SetBaseUI();
                            }
                        }
                    }
                }).data("kendoDropDownList");
            }
            if (!this._.ui.cbo_UIformat) {
                this._.ui.cbo_UIformat = $("#" + cbo_UIformat).kendoComboBox({
                    valuePrimitive: true,
                    dataSource: [],
                    //dataValueField: "ID",
                    //dataTextField: "NAME",
                    filter: "contains",
                    placeholder: "Kiểu dữ liệu",
                    change: function () {
                        if (this.value() !== "") {
                            if (_this._.ui.cbo_UItype.value() !== "") {
                                element.dataset.format = this.value();
                                if (_this._.ui.cbo_UIcolumn.value() !== "") {
                                    /* lưu vào json */
                                    _this.SetBaseUI();
                                }
                            }
                        }
                    }
                }).data("kendoComboBox");
            }
            if (!this._.ui.chk_UIreadonly) {
                this._.ui.chk_UIreadonly = $("#chk_UIreadonly");
                this._.ui.chk_UIreadonly.bind("change", function (e) {
                    if (this.checked)
                        element.setAttribute("readonly", "readonly");
                    else
                        element.removeAttribute("readonly");

                    if (_this._.ui.cbo_UItype.value() !== "" && _this._.ui.cbo_UIcolumn.value() !== "") {
                        /* lưu vào json */
                        _this.SetBaseUI();
                    }
                });
            }
            if (!this._.ui.dl_BindingUI) {
                this._.ui.dl_BindingUI =
                    $("#" + dl_BindingUI).kendoWindow({
                        modal: true,
                        width: 500,
                        height: 400,
                        position: {
                            top: "30%",
                            left: "30%"
                        }
                        //actions: this._.popup.actions,
                        //visible: true,
                        //resizable: true,
                        //title: $('#lbl_' + this._.popup.id).text(),
                        //close: function (e) {
                        //    //this._.close = true;
                        //    //if (_this.popup.closeLoad)
                        //    //    _this.Read.Execute();
                        //    //e.preventDefault();
                        //}
                    }).data("kendoWindow");
            }
            if (!this._.ui.numTabIndex) {
                this._.ui.numTabIndex = $("#" + numTabIndex).kendoNumericTextBox({
                    min: 1,
                    format:"n0",
                    placeholder: "Số thứ tự Tab",
                    change: function () {
                        let val = this.value();
                        var $UIHigherTab = $("#" + _this._.popup.id).find("div.sys-ui").find("[tabIndex]").filter(function () {
                            return $(this).attr("tabIndex") >= val;
                        });
                        element.setAttribute("tabIndex", val);
                        if ($UIHigherTab.length > 0) {
                            $UIHigherTab.sort(function (a, b) { return $(a).attr("tabIndex") - $(b).attr("tabIndex") });
                            var k = val;
                            $UIHigherTab.each(function () {
                                if (this != element) {
                                    k++;
                                    $(this).attr("tabIndex", k);
                                }
                            })
                        }
                    }
                }).data("kendoNumericTextBox");
            }
            if (element.tagName === "LABEL") {
                this._.ui.cbo_UItable.wrapper.hide();
                this._.ui.cbo_UIcolumn.wrapper.hide();
                this._.ui.txt_UItext.wrapper.show();
                this._.ui.txt_UItkey.wrapper.show();
                this._.ui.cbo_UItype.wrapper.hide();
                this._.ui.cbo_UIsource.wrapper.hide();
                this._.ui.cbo_UIvalue.wrapper.hide();
                this._.ui.cbo_UItext.wrapper.hide();
                this._.ui.txt_UItkey.enable(true);
                this._.ui.txt_UItext.value(element.innerText);
                this._.ui.cbo_UIformat.wrapper.hide();
                this._.ui.numTabIndex.wrapper.hide();

                const tkey = element.getAttribute("tkey");
                if (tkey !== "" && tkey !== null && tkey != undefined)
                    this._.ui.txt_UItkey.value(tkey);
                else
                    this._.ui.txt_UItkey.value('lbl_' + new Date().getTime());
            }
            else {
                const tabindex = element.getAttribute("tabIndex");
                if (tabindex !== "" && tabindex !== null && tabindex != undefined && tabindex > 0) {
                    this._.ui.numTabIndex.value(tabindex);
                }
                else {
                    //Get max value of TabIndex
                    var $TargetTab = $("#" + _this._.popup.id).find("div.sys-ui").find("[tabIndex]");
                    var maxTabIndex = 0;
                    if ($TargetTab.length > 0) {
                        var arrIndex = [];
                        $TargetTab.each(function () {
                            arrIndex.push($(this).attr("tabIndex"));
                        })
                        maxTabIndex = Math.max.apply(Math, arrIndex);
                    }
                    element.setAttribute("tabIndex", maxTabIndex + 1);
                    this._.ui.numTabIndex.value(maxTabIndex + 1);
                    this._.ui.numTabIndex.wrapper.show();
                } 
                if (element.tagName === "TEXTAREA") {
                    this._.ui.cbo_UItable.wrapper.show();
                    this._.ui.cbo_UIcolumn.wrapper.show();
                    this._.ui.txt_UItext.wrapper.show();
                    this._.ui.txt_UItkey.wrapper.show();
                    this._.ui.cbo_UItype.wrapper.show();
                    this._.ui.cbo_UItype.setDataSource(this._.SYS_KENDOUI.filter(x => x.TAG === "TEXTAREA" || x.TAG === ""));
                    this._.ui.cbo_UItype.value("kendoTextArea");
                    this._.ui.cbo_UIsource.wrapper.hide();
                    this._.ui.cbo_UIvalue.wrapper.hide();
                    this._.ui.cbo_UItext.wrapper.hide();
                    this._.ui.txt_UItkey.enable(false);
                    this._.ui.cbo_UIformat.wrapper.hide();

                }
                else if (element.tagName === "SELECT") {
                    this._.ui.cbo_UItable.wrapper.show();
                    this._.ui.cbo_UIcolumn.wrapper.show();
                    this._.ui.txt_UItext.wrapper.show();
                    this._.ui.txt_UItkey.wrapper.show();
                    this._.ui.cbo_UItype.wrapper.show();
                    this._.ui.cbo_UItype.setDataSource(this._.SYS_KENDOUI.filter(x => x.TAG === "SELECT" || x.TAG === ""));
                    this._.ui.cbo_UItype.value("kendoMultiSelect");
                    this._.ui.cbo_UIsource.wrapper.show();
                    this._.ui.cbo_UIvalue.wrapper.show();
                    this._.ui.cbo_UItext.wrapper.show();
                    this._.ui.txt_UItkey.enable(false);
                    this._.ui.cbo_UIformat.wrapper.hide();

                }
                else if (element.tagName === "INPUT") {
                    this._.ui.cbo_UItable.wrapper.show();
                    this._.ui.cbo_UIcolumn.wrapper.show();
                    this._.ui.txt_UItext.wrapper.show();
                    this._.ui.txt_UItkey.wrapper.show();
                    this._.ui.cbo_UItype.wrapper.show();
                    this._.ui.cbo_UIsource.wrapper.show();
                    this._.ui.cbo_UIvalue.wrapper.show();
                    this._.ui.cbo_UItext.wrapper.show();
                    this._.ui.txt_UItkey.enable(false);
                    this._.ui.cbo_UIformat.wrapper.show();

                    if (element.type === "checkbox") {
                        this._.ui.cbo_UIsource.wrapper.hide();
                        this._.ui.txt_UItext.wrapper.hide();
                        this._.ui.txt_UItkey.wrapper.hide();
                        this._.ui.cbo_UItype.wrapper.hide();
                        this._.ui.cbo_UIvalue.wrapper.hide();
                        this._.ui.cbo_UItext.wrapper.hide();
                        this._.ui.cbo_UItype.value("checkbox");
                        this._.ui.cbo_UIformat.wrapper.hide();
                    }
                    else if (element.type === "file") {
                        this._.ui.cbo_UIsource.wrapper.hide();
                        this._.ui.txt_UItext.wrapper.hide();
                        this._.ui.txt_UItkey.wrapper.hide();
                        this._.ui.cbo_UItype.wrapper.hide();
                        this._.ui.cbo_UIvalue.wrapper.hide();
                        this._.ui.cbo_UItext.wrapper.hide();
                        this._.ui.cbo_UItype.value("Upload");
                        this._.ui.cbo_UIformat.wrapper.hide();
                    }
                    else {
                        this._.ui.cbo_UItype.setDataSource(this._.SYS_KENDOUI.filter(x => x.TAG === "INPUT" || x.TAG === ""));
                    }
                }
                else if (element.tagName === "IMG") {
                    this._.ui.cbo_UItable.wrapper.show(), this._.ui.cbo_UIcolumn.wrapper.show(), this._.ui.txt_UItext.wrapper.hide(), this._.ui.txt_UItkey.wrapper.hide(), this._.ui.cbo_UItype.wrapper.hide(), this._.ui.cbo_UIsource.wrapper.hide(), this._.ui.cbo_UIvalue.wrapper.hide(), this._.ui.cbo_UItext.wrapper.hide();
                }

                if (element.dataset.tablekey !== "" &&
                    element.dataset.tablekey !== null &&
                    element.dataset.tablekey != undefined) {
                    this._.ui.cbo_UItable.value(element.dataset.tablekey);
                    this._.ui.cbo_UItable.trigger("change");
                }
                else {
                    this._.ui.cbo_UItable.value(this._.row);
                }
                if (element.dataset.columnkey !== "" &&
                    element.dataset.columnkey !== null &&
                    element.dataset.columnkey != undefined) {
                    this._.ui.cbo_UIcolumn.value(element.dataset.columnkey);
                }
                else {
                    this._.ui.cbo_UIcolumn.value("");
                }
            }

            let display = kendo.support.mobileOS ? "mobile" : "desktop";
            this.GetPageUI(PageUI)
                .done(function (rs) {
                    if (rs && rs[PageUI]) {
                        _this.PageUI = rs[PageUI];
                        if (element.tagName !== "LABEL") {
                            const gui = _this.PageUI.BaseUI[display][element.id];
                            if (gui !== undefined && gui !== null) {
                                if (gui.type && gui.type !== "")
                                    _this._.ui.cbo_UItype.value(gui.type);
                                if (gui.type === "kendoNumericTextBox") {
                                    _this._.ui.cbo_UIformat.setDataSource(_this._.sysdefault.listNumber);
                                    _this._.ui.cbo_UIformat.value(gui.format);
                                }
                                else if (gui.type === "kendoDateInput" || gui.type === "kendoDatePicker" || gui.type === "kendoTimePicker" || gui.type === "kendoDateTimePicker") {
                                    _this._.ui.cbo_UIformat.setDataSource(_this._.sysdefault.listDate);
                                    _this._.ui.cbo_UIformat.value(gui.format);
                                }
                                if (gui.readonly !== undefined) {
                                    if (gui.readonly)
                                        _this._.ui.chk_UIreadonly.attr("checked", true)
                                    else
                                        _this._.ui.chk_UIreadonly.removeAttr("checked");
                                }

                                if (gui.dataSource) {
                                    _this._.ui.cbo_UIsource.value(gui.dataSource);
                                    const arr = gui.dataSource.split(".");
                                    if (arr.length == 2) {
                                        const defi = _this._[arr[0]][arr[1]];
                                        if (defi.length > 0) {
                                            const keys = Object.keys(defi[0]);
                                            const datacolumn = keys.map(x => ({ ID: x, NAME: x }));
                                            _this._.ui.cbo_UIvalue.setDataSource(datacolumn);
                                            _this._.ui.cbo_UItext.setDataSource(datacolumn);
                                        }
                                    }
                                }
                                else {
                                    _this._.ui.cbo_UIsource.value("");
                                }

                                if (gui.placeholder)
                                    _this._.ui.txt_UItext.value(gui.placeholder);
                                else
                                    _this._.ui.txt_UItext.value("");

                                if (gui.tkey)
                                    _this._.ui.txt_UItkey.value(gui.tkey);
                                else
                                    _this._.ui.txt_UItkey.value("");

                                if (gui.dataValueField)
                                    _this._.ui.cbo_UIvalue.value(gui.dataValueField);
                                else
                                    _this._.ui.cbo_UIvalue.value("");
                                if (gui.dataTextField)
                                    _this._.ui.cbo_UItext.value(gui.dataTextField);
                                else
                                    _this._.ui.cbo_UItext.value("");
                            }
                        }
                    }
                });
            this._.ui.dl_BindingUI.open();
        },
        Execute: function (name, iscontent = true) {
            let d = $.Deferred();
            const _this = this;
            const PageUI = "PageUI" + this._.index;
            const ContentUI = "ContentUI" + this._.index;
            let json = {};
            if (name === PageUI) {
                this.PageUI["chkUIisJson"] = this._.isJson;
                if (iscontent)
                    this.PageUI.ContentUI[this.display] = $.fn.Encode($("#" + ContentUI).html());
                json[name] = this.PageUI;
            }

            $.post('/JsonFile/SyncJson',
                {
                    key: name,
                    path: `../Widget/page/${_this._.MenuId}.json`,
                    newjson: JSON.stringify(json)
                },
                function (rs) {
                    console.log(rs);
                    d.resolve(rs);
                })
                .fail(function (x) {
                    d.reject(x);
                });
            return d.promise();
        },
        SyncToolbar: async function () {
            if (sessionStorage.USER_GROUP_ID.indexOf("ADMIN") == -1) {
                if (window.ftsvnSetting) {
                    const isgante = await ftsvnSetting.IsGrante();
                    if (!isgante) {
                        return this._.ui.Notification.warning("Permission Admin");
                    }
                }
                else {
                    this._.ui.Notification.warning("Permission Admin");
                    return;
                }
            }
            let _this = this;
            const PageUI = "PageUI" + this._.index;
            const btnHide = "btnHide" + this._.index;
            const dl_Toolbar = "dl_Toolbar" + this._.index;
            if (!this.PageUI.Toolbar || this.PageUI.Toolbar.length === 0) {
                this.PageUI.Toolbar = this._.ui.toolbar.options.items.map(x => ({ id: x.id, hidden: x.hidden, text: x.text }));
            }
            else {
                let toolbarOption = [...this._.ui.toolbar.options.items];
                const arrdiff = toolbarOption.diff(this.PageUI.Toolbar, "id", "id")
                for (let x in arrdiff) {
                    this.PageUI.Toolbar.push({
                        hidden: arrdiff[x].hidden,
                        id: arrdiff[x].id,
                        text: arrdiff[x].text,
                    });
                }
            }
            if ($("#" + dl_Toolbar).length === 0) {
                $("#" + this._.pageid).append(`<div id='${dl_Toolbar}' style='display:none;'></div>`);
            }
            $("#" + dl_Toolbar).html("");
            if (!this._.ui.dl_Toolbar) {
                this._.ui.dl_Toolbar =
                    $("#" + dl_Toolbar).kendoWindow({
                        modal: true,
                        width: 400,
                        height: 300,
                        position: {
                            top: "30%",
                            left: "30%"
                        },
                        visible: true,
                        resizable: true
                    }).data("kendoWindow");
            }
            this.PageUI.Toolbar.map(function (x) {
                if (x.id !== btnHide)
                    $("#" + dl_Toolbar).append(`
                        <div class="d-inline-block p-5-15">
                            <label for='chk_${x.id}'>${x.text}</label>
                            <input id='chk_${x.id}' data-id='${x.id}' class='chk_Toolbar' ${!x.hidden ? 'checked' : ''} type='checkbox' />
                        </div>`);
            });
            $(".chk_Toolbar")
                .unbind("change")
                .bind("change", function (e) {
                    let found = _this.PageUI.Toolbar.find(x => x.id === this.dataset.id || x.id === this.dataset.id + "_overflow");
                    if (found !== undefined) {
                        found.hidden = !this.checked;
                        if (this.checked)
                            _this._.ui.toolbar.show($("#" + this.dataset.id));
                        else
                            _this._.ui.toolbar.hide($("#" + this.dataset.id));
                        _this.Execute(PageUI, false);
                    }
                });
            this._.ui.dl_Toolbar.open().center();
        },
        SyncToolbarEdit: async function () {
            if (sessionStorage.USER_GROUP_ID.indexOf("ADMIN") == -1) {
                if (window.ftsvnSetting) {
                    const isgante = await ftsvnSetting.IsGrante();
                    if (!isgante) {
                        return this._.ui.Notification.warning("Permission Admin");
                    }
                }
                else {
                    this._.ui.Notification.warning("Permission Admin");
                    return;
                }
            }
            let _this = this;
            const PageUI = "PageUI" + this._.index;
            const btnHide = "btnHideEdit" + this._.index;
            const dl_ToolbarEdit = "dl_ToolbarEdit" + this._.index;
            if (!this.PageUI.ToolbarEdit || this.PageUI.ToolbarEdit.length === 0) {
                this.PageUI.ToolbarEdit = this._.ui.ToolbarEdit.options.items.map(x => ({ id: x.id, hidden: x.hidden, text: x.text }));
            }
            else {
                let toolbarOption = [...this._.ui.ToolbarEdit.options.items];
                const arrdiff = toolbarOption.diff(this.PageUI.ToolbarEdit, "id", "id")
                for (let x in arrdiff) {
                    this.PageUI.ToolbarEdit.push({
                        hidden: arrdiff[x].hidden,
                        id: arrdiff[x].id,
                        text: arrdiff[x].text,
                    });
                }
            }
            if ($("#" + dl_ToolbarEdit).length === 0) {
                $("#" + this._.pageid).append(`<div id='${dl_ToolbarEdit}' style='display:none;'></div>`);
            }
            $("#" + dl_ToolbarEdit).html("");
            if (!this._.ui.dl_ToolbarEdit) {
                this._.ui.dl_ToolbarEdit =
                    $("#" + dl_ToolbarEdit).kendoWindow({
                        modal: true,
                        width: 400,
                        height: 300,
                        position: {
                            top: "30%",
                            left: "30%"
                        },
                        visible: true,
                        resizable: true
                    }).data("kendoWindow");
            }
            this.PageUI.ToolbarEdit.map(function (x) {
                if (x.id !== btnHide)
                    $("#" + dl_ToolbarEdit).append(`
                        <div class="d-inline-block p-5-15">
                            <label for='chk_${x.id}'>${x.text}</label>
                            <input id='chk_${x.id}' data-id='${x.id}' class='chk_ToolbarEdit' ${!x.hidden ? 'checked' : ''} type='checkbox' />
                        </div>`);
            });
            $(".chk_ToolbarEdit")
                .unbind("change")
                .bind("change", function (e) {
                    let found = _this.PageUI.ToolbarEdit.find(x => x.id === this.dataset.id);
                    if (found !== undefined) {
                        found.hidden = !this.checked;
                        if (this.checked)
                            _this._.ui.ToolbarEdit.show($("#" + this.dataset.id));
                        else
                            _this._.ui.ToolbarEdit.hide($("#" + this.dataset.id));
                        _this.Execute(PageUI, false);
                    }

                });
            this._.ui.dl_ToolbarEdit.open().center();
        },
        SyncToolbarTaskboard: async function () {
            if (sessionStorage.USER_GROUP_ID.indexOf("ADMIN") == -1) {
                if (window.ftsvnSetting) {
                    const isgante = await ftsvnSetting.IsGrante();
                    if (!isgante) {
                        return this._.ui.Notification.warning("Permission Admin");
                    }
                }
                else {
                    this._.ui.Notification.warning("Permission Admin");
                    return;
                }
            }
            let _this = this;
            const PageUI = "PageUI" + this._.index;
            const dl_ToolbarTaskboard = "dl_ToolbarTaskboard" + this._.index;
            let ArrayItem = [];
            for (const k in this._.TaskBoard.itemToolbar) {
                if (k !== "ishidden") {
                    if (this._.TaskBoard.itemToolbar[k]) {
                        let item = this._.TaskBoard.itemToolbar[k];
                        ArrayItem.push({ id: item.id(), hidden: item.ishidden, key: item.key, text: item.text || TextKey(item.id()) });
                    }
                }
            }
            if (!this.PageUI.ToolbarTaskboard || this.PageUI.ToolbarTaskboard.length === 0) {
                this.PageUI.ToolbarTaskboard = ArrayItem;
            }
            else {
                let toolbarOption = [...ArrayItem];
                const arrdiff = toolbarOption.diff(this.PageUI.ToolbarTaskboard, "id", "id")
                for (let x in arrdiff) {
                    this.PageUI.ToolbarTaskboard.push({
                        hidden: arrdiff[x].hidden,
                        id: arrdiff[x].id,
                        key: arrdiff[x].key,
                        text: arrdiff[x].text,
                    });
                }
            }
            if ($("#" + dl_ToolbarTaskboard).length === 0) {
                $("#" + this._.pageid).append(`<div id='${dl_ToolbarTaskboard}' style='display:none;'></div>`);
            }
            $("#" + dl_ToolbarTaskboard).html("");
            if (!this._.ui.dl_ToolbarTaskboard) {
                this._.ui.dl_ToolbarTaskboard = $("#" + dl_ToolbarTaskboard).kendoWindow({
                    modal: true,
                    width: 400,
                    height: 300,
                    position: {
                        top: "30%",
                        left: "30%"
                    },
                    visible: true,
                    resizable: true
                }).data("kendoWindow");
            }
            this.PageUI.ToolbarTaskboard.map(function (x) {
                $("#" + dl_ToolbarTaskboard).append(`
                    <div class="d-inline-block border1gray p-5-15">
                        <label class="p-0 m-0" for='chk_${x.id}'>${x.text}</label>
                        <input id='chk_${x.id}' data-id='${x.id}' data-key='${x.key}' class='chk_ToolbarTaskboard' ${!x.hidden ? 'checked' : ''} type='checkbox' />
                    </div>`);
            });
            $(".chk_ToolbarTaskboard")
                .unbind("change")
                .bind("change", (e) => {
                    let found = this.PageUI.ToolbarTaskboard.find(x => x.id === e.target.dataset.id);
                    if (found !== undefined) {
                        found.hidden = !e.target.checked;                        
                        this._.TaskBoard.itemToolbar[e.target.dataset.key].hidden = found.hidden;
                        this.Execute(PageUI, false);
                    }
                });
            this._.ui.dl_ToolbarTaskboard.open().center();
        },
        SetHeight: function () {
            return this._.popup.height - 95;
        },
        AddContent: function () {
            if (this._.isJson) {
                let $ContentUI = $("#ContentUI" + this._.index);
                let display = kendo.support.mobileOS ? "mobile" : "desktop";
                if (this.PageUI.ContentUI && this.PageUI.ContentUI[display] != undefined) {
                    $ContentUI
                        .html($.fn.Decode(this.PageUI.ContentUI[display]))
                        .height(this.SetHeight());
                    if (display === "desktop") {
                        this._.popup.width = this.PageUI.ContentUI.width;
                        this._.ui.popup.setOptions({ width: this.PageUI.ContentUI.width });
                    }
                }
                if (this.PageUI.BaseUI && this.PageUI.BaseUI[display]) {
                    this._.Read.Plugin(this.PageUI.BaseUI[display]);
                }
            }
        },
        EventKeyTab: function () {
            /*let _this = this;*/
            //var $TargetTab = $("#" + this._.popup.id).find("div.sys-ui").find("[tabIndex]");
            //var maxTabIndex = 0;
            //if ($TargetTab.length > 0) {
            //    var arrIndex = [];
            //    $TargetTab.each(function () {
            //        arrIndex.push($(this).attr("tabIndex"));
            //    })
            //    maxTabIndex = Math.max.apply(Math, arrIndex);
            //}
            //$('*').keydown(function (e) {
            //    Ấn nút Tab
            //    if (e.keyCode === 9) {
            //        Nếu ko focus vào ô trong popup thì tự động focus vào
            //        var cTabIndex = $(e.target).attr("tabIndex");
            //        if (cTabIndex == "" || cTabIndex == null || cTabIndex == undefined || cTabIndex == "0") {
            //            var nTarget = $("#" + _this._.popup.id).find("div.sys-ui").find("[tabIndex = 1]");
            //            if (nTarget) {
            //                $(nTarget).focus();
            //                e.preventDefault();
            //            }
            //        }
            //        else {
            //            e.preventDefault();
            //        }
            //        if (cTabIndex !== "" && cTabIndex !== null && cTabIndex != undefined && parseInt(cTabIndex) > 0) {
            //            var nextTarget = $("#" + _this._.popup.id).find("div.sys-ui").find("[tabIndex]").filter(function () {
            //                return $(this).attr("tabIndex") == parseInt(cTabIndex) + 1;
            //            });
            //            if (nextTarget.length > 0) {
            //                $(nextTarget[0]).focus();
            //            }
            //        }
            //    }
            //})
        },
        SyncCheckboxAll: function () {
            if (sessionStorage.USER_GROUP_ID.indexOf("ADMIN") == -1) {
                this._.ui.Notification.warning("Permission Admin");
                return;
            }
            let that = this;
            let buttons = [
                { id: "chk_isCheckboxAllApprove" + this._.index, field: "isCheckboxAllApprove", checked: this.PageUI.isCheckboxAllApprove, text: "Khi ấn checkbox all thì chọn những đơn có quyền duyệt" },
                { id: "chk_isIgnoreOverStep" + this._.index, field: "isIgnoreOverStep", checked: this.PageUI.isIgnoreOverStep, text: "Bỏ qua đơn vượt cấp" },
                { id: "chk_isPageSizeAll" + this._.index, field: "isPageSizeAll", checked: this.PageUI.isPageSizeAll, text: "Bỏ phân trang. Hiển thị tất cả đơn" },
            ];
            const PageUI = "PageUI" + this._.index;
            const btnHide = "btnHide" + this._.index;
            const dl_CheckboxAll = "dl_CheckboxAll" + this._.index;
            if ($("#" + dl_CheckboxAll).length === 0) {
                $("#" + this._.pageid).append(`<div id='${dl_CheckboxAll}' style='display:none;'></div>`);
            }
            $("#" + dl_CheckboxAll).html("");
            if (!this._.ui.dl_CheckboxAll) {
                this._.ui.dl_CheckboxAll =
                    $("#" + dl_CheckboxAll).kendoWindow({
                        modal: true,
                        width: 400,
                        height: 300,
                        position: {
                            top: "30%",
                            left: "30%"
                        },
                        visible: true,
                        resizable: true
                    }).data("kendoWindow");
            }
            buttons.map(function (x) {
                if ($("#" + dl_CheckboxAll).length > 0) {
                    $("#" + dl_CheckboxAll).append(`
                    <div class="d-inline-block p-5-15">
                        <input id='chk_${x.id}' data-id='${x.id}' data-field='${x.field}' class='chk_isCheckboxAll' ${x.checked ? 'checked' : ''} type='checkbox' style="vertical-align: middle;" />
                        <label for='chk_${x.id}'>${x.text}</label>
                    </div><br/>`);
                }
            });
            $(".chk_isCheckboxAll")
                .unbind("change")
                .bind("change", function (e) {
                    const field = $(this).data("field");
                    that.PageUI[field] = this.checked;
                    that.Execute(PageUI, false);
                });
            this._.ui.dl_CheckboxAll.open().center();
        },
    }
    LoadSys = {
        _: this,
        Data: function () {  /* Tạo dữ liệu đẩy xuống server */
            return {
                isJson: this._.isJson,
                isSys: this._.isSys,
                isSync: this._.isSync,
                MENU_ID: this._.MenuId
            }
        },
        Execute: function () {
            let d = $.Deferred();
            let _this = this;
            $.post(`/${this._.Controller}/LoadSys`, this.Data())
                .done(function (rs) {
                    d.resolve(rs);
                })
                .fail(function (x) { d.reject(x); });
            return d.promise();
        }
    }
    /*=========== Khởi tạo Base ============ */
    InitBase()
    {
        //let that = this;
        return new Promise(async (resolve, reject) => {
            if (!this.MenuId) {
                this.MenuId = sessionStorage.getItem("MENU_ID");
            }
            this._uid = new Date().getTime();
            $.ajaxSetup({
                headers: {
                    'MENU_ID': this.MenuId
                }
            });
            const PageUI = "PageUI" + this.index;
            // Lấy cấu hình json PageUI mặc định
            let page = global[this.MenuId][PageUI] || {};
            this.isJson = page.chkUIisJson || this.isJson;
            if (page && page.Toolbar && page.ToolbarEdit) {
                $.extend(this.SyncUI.PageUI.Toolbar, page.Toolbar);
                $.extend(this.SyncUI.PageUI.ToolbarEdit, page.ToolbarEdit);
            }
            if (page && page.ToolbarTaskboard) {
                $.extend(this.SyncUI.PageUI.ToolbarTaskboard, page.ToolbarTaskboard);
            }
            if (page && page.isIgnoreOverStep) {
                this.SyncUI.PageUI.isIgnoreOverStep = page.isIgnoreOverStep;
            }
            if (page && page.isPageSizeAll) {
                this.SyncUI.PageUI.isPageSizeAll = page.isPageSizeAll;
            }
            if (page && page.isCheckboxAllApprove) {
                this.SyncUI.PageUI.isCheckboxAllApprove = page.isCheckboxAllApprove;
                if (this.SyncUI.PageUI.isCheckboxAllApprove) {
                    this.grid.selectable = false;
                }
            }
            
            //Lấy biến hệ thống mặc định
            const systemVar = global[this.MenuId].systemVar;
            if (systemVar && systemVar.TYPE_PLAN)
                this.Type_Plan = systemVar.TYPE_PLAN;
            if (systemVar && systemVar.JOB_TRAN_ID)
                this.Job_Tran_Id = systemVar.JOB_TRAN_ID;

            
            //Lấy danh mục trong hệ thống
            this.sys = global[this.MenuId].sys || {};
            if (!this.sys.MODEL_SOURCE) {
                this.sys.MODEL_SOURCE = global[this.MenuId].gridInfo || [];
            }

            //Khởi tạo màn hình
            const rs_init = await this.Page.Init();
            //Khởi tạo giao diện nhập liệu popup (*sẽ bỏ đi)
            if (page && this.isJson) {
                $.extend(this.SyncUI.PageUI, page);
                this.SyncUI.AddContent();
                this.SyncUI.EventKeyTab();
            }
            const rs = await Promise.all([this.Read.Init()/*, this.Language.Init()*/]).catch((err) => { });
            this.isready = true;

            resolve(true);
        });
        

        //const dotNetHelper = dotNetBridge.JsBridge
        //if (dotNetHelper) {
        //    try {
        //       let rs = dotNetHelper.invokeMethodAsync('GetObjectAsync', token, employee_id);
        //    }
        //    catch (er)
        //    {
        //        console.error('Lỗi khi gọi C#:', error);
        //    }
        //} else {
        //    console.error("Tham chiếu DotNetHelper chưa sẵn sàng.");
        //}


        //$.when(this.SyncUI.GetPageUI(PageUI, this.isCreateJson), this.LoadSys.Execute())
        //    .then(async function (rs1, rs2) {
        //        let page = rs1[PageUI] || {};
        //        that.isJson = page.chkUIisJson || that.isJson;
                
        //        if (rs2 !== "" && rs2 !== null && rs2 !== undefined) {
        //            that.sys = JSON.parse(rs2);
        //            if (that.sys.TYPE_PLAN)
        //                that.Type_Plan = that.sys.TYPE_PLAN;
        //            if (that.sys.JOB_TRAN_ID)
        //                that.Job_Tran_Id = that.sys.JOB_TRAN_ID;

        //            if (rs1[PageUI] && rs1[PageUI].Toolbar && rs1[PageUI].ToolbarEdit) {
        //                $.extend(that.SyncUI.PageUI.Toolbar, rs1[PageUI].Toolbar);
        //                $.extend(that.SyncUI.PageUI.ToolbarEdit, rs1[PageUI].ToolbarEdit);
        //            }
        //            if (rs1[PageUI] && rs1[PageUI].ToolbarTaskboard) {
        //                $.extend(that.SyncUI.PageUI.ToolbarTaskboard, rs1[PageUI].ToolbarTaskboard);
        //            }
        //            if (rs1[PageUI] && rs1[PageUI].isIgnoreOverStep) {
        //                that.SyncUI.PageUI.isIgnoreOverStep = rs1[PageUI].isIgnoreOverStep;
        //            }
        //            if (rs1[PageUI] && rs1[PageUI].isPageSizeAll) {
        //                that.SyncUI.PageUI.isPageSizeAll = rs1[PageUI].isPageSizeAll;
        //            }
        //            if (rs1[PageUI] && rs1[PageUI].isCheckboxAllApprove) {
        //                that.SyncUI.PageUI.isCheckboxAllApprove = rs1[PageUI].isCheckboxAllApprove;
        //                if (that.SyncUI.PageUI.isCheckboxAllApprove) {
        //                    that.grid.selectable = false;
        //                    //that.grid.persistSelection = true;
        //                }
        //            }
        //           const rs_init = await that.Page.Init();
        //        }
        //        if (rs1[PageUI] && that.isJson) {
        //            $.extend(that.SyncUI.PageUI, rs1[PageUI]);
        //            that.SyncUI.AddContent();
        //            that.SyncUI.EventKeyTab();
        //        }
        //        const rs = await Promise.all([that.Read.Init(), that.Language.Init()]).catch((err) => {});
        //        that.isready = true;
        //    }, async () => {
        //        const rs = await that.Language.Init();
        //        that.isready = true;
        //    });
        //if (this.IsMath) { $.fn.Require("../../libs/math/math.js"); }
    }
    
}