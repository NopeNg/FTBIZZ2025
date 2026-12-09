/// <version>2017.01.10</version>
/// <summary>Works with the Kendo UI 2013 Q1 and jQuery 1.9.1</summary>
(function ($) {
    $.fn.extend({
        leanModal: function (options) {
            var defaults = {
                uid: new Date().getTime(),
                modal_id: "#",
                title: "",
                top: 100,
                overlay: 0.5,
                closeButton: null,
                zindex: 11000,
                width: "95%",
                height: "auto",
                Obefore: null,
                Oafter: null,
            };
            defaults.closeButton = "modal_close" + defaults.uid;
            var overlay = $("<div class='lean_overlay' id='lean_overlay" + defaults.uid + "'></div>");
            $("body").append(overlay);
            options = $.extend(defaults, options);
            createheader(options);
            //this.data("o", options);
            //return this.each(function (options) {
            var op = options; //event.data.options;
            $(this).click({ o: op }, function (e) {
                var modal_id = $(this).attr("href");
                var o = e.data.o;

                $("#" + o.closeButton).click({ o: o, modal_id: modal_id }, function (e) {
                    modal_id = e.data.o.modal_id;
                    uid = e.data.o.uid;
                    close_modal(modal_id, uid);
                });
                var modal_height = $(modal_id).outerHeight();
                var modal_width = $(modal_id).outerWidth();
                open_modal(o);
                e.preventDefault()
            })
            $(window).resize({ o: op }, function (e) {
                var o = e.data.o;
                if ($(o.modal_id + " .info_popup .list-ul").length > 0) {
                    if ($(window).width() < 768) { $(o.modal_id).css({ "top": 0, "width": "100%", "height": "100%" }); }
                    $(o.modal_id + " .info_popup").outerHeight($(o.modal_id).outerHeight() - $(" .popup-header").outerHeight());
                    $(o.modal_id + " .info_popup .list-ul").outerHeight($(o.modal_id + " .info_popup").outerHeight() - $(o.modal_id + " .filter").outerHeight() - $(o.modal_id + " .load-button").outerHeight());
                }
            });
            //});

            function createheader(options) {
                str = '<div class="popup-header"><span class="popup-title">' + options.title + '</span><a id ="' + options.closeButton + '" class="modal_close" href="javascript:void(0)"><span class="k-icon k-i-close"></span></a></div>';
                $(options.modal_id).prepend(str);
            };
            function open_modal(o) {
                if (typeof o.Obefore === "function")
                    o.Obefore().done(function () {
                        $("#lean_overlay" + o.uid).css({
                            "display": "block",
                            "opacity": 0,
                            "z-index": o.zindex - 1,
                        });
                        $("#lean_overlay" + o.uid).fadeTo(200, o.overlay);
                        if ($(window).width() < 768) {
                            $(o.modal_id).css({ "display": "block", "position": "absolute", "opacity": 0, "z-index": o.zindex, "left": 0, "right": 0, "margin": "auto", "top": 0, "width": "100%", "height": "100%" });
                        } else {
                            $(o.modal_id).css({ "display": "block", "position": "absolute", "opacity": 0, "z-index": o.zindex, "left": 0, "right": 0, "margin": "auto", "top": o.top + "px", "width": o.width, "height": o.height });
                        }
                        $(o.modal_id).fadeTo(200, 1);
                        if (typeof o.Oafter === "function") { o.Oafter(); }
                        $(o.modal_id + " .info_popup").outerHeight($(o.modal_id).outerHeight() - $(" .popup-header").outerHeight());
                        $(o.modal_id + " .info_popup").outerHeight($(o.modal_id).outerHeight() - $(" .popup-header").outerHeight());
                        if ($(o.modal_id + " .info_popup .list-ul").length > 0) {
                            $(o.modal_id + " .info_popup .list-ul").outerHeight($(o.modal_id + " .info_popup").outerHeight() - $(o.modal_id + " .filter").outerHeight() - $(o.modal_id + " .load-button").outerHeight());
                        }
                    });
            }
            function close_modal(modal_id, uid) {
                $("#lean_overlay" + uid).fadeOut(200);
                $(modal_id).css({
                    "display": "none"
                })
            }
        }
    });
    jQuery.fn.center = function (parent) {
        if (parent) {
            parent = this.parent();
        } else { parent = window; }
        this.css({
            "position": "absolute",
            "top": ((($(parent).height() - this.outerHeight()) / 2) + $(parent).scrollTop() + "px"),
            "left": ((($(parent).width() - this.outerWidth()) / 2) + $(parent).scrollLeft() + "px")
        });
        return this;
    };
})(jQuery);

(function (kendo, $) {
    /*
    *
    * ExtDropDownGrid
    *
    */
    var ExtDropDownGrid = kendo.ui.Widget.extend({
        _uid: null,
        _grid: null,
        _dropdown: null,

        init: function (element, options) {
            var that = this;

            kendo.ui.Widget.fn.init.call(that, element, options);

            that._uid = new Date().getTime();

            $(element).append(kendo.format("<div id='extGrid{0}' class='k-ext-grid' style='{1};z-index:1;'/>",
                that._uid, options.gridWidth
                ? kendo.format("width:{0}", options.gridWidth)
                : ""));
            $(element).append(kendo.format("<input id='extDropDown{0}' class='k-ext-dropdown'/>", that._uid));

            that._grid = $(kendo.format("#extGrid{0}", that._uid)).kendoGrid(options.grid).data("kendoGrid");
            that._grid.bind("change", function (e) {
                setTimeout(function () {
                    var tr = $(that._grid.element).find("tr.k-state-selected");

                    if (tr.length > 0 && tr.hasClass("k-grid-edit-row") === false) {
                        // Get the selected row.
                        var item = that._grid.dataItem(tr);
                        // Display the text for the selected row in the dropdownlist.
                        $dropdownRootElem.find("span.k-input").text(item[that.options.dataTextField]);

                        $(that._grid.element).slideToggle('fast', function () {
                            $(that._grid.element).removeClass("k-custom-visible");
                        });

                        that.trigger("change", e);
                    }
                });
            });

            that._dropdown = $(kendo.format("#extDropDown{0}", that._uid)).kendoDropDownList({
                dataSource: [{ text: "", value: "" }],
                dataTextField: "text",
                dataValueField: "value",
                open: function (e) {
                    //to prevent the dropdown from opening or closing.
                    e.preventDefault();
                    // If the grid is not visible, then make it visible.
                    if (!$(that._grid.element).hasClass("k-custom-visible")) {
                        // Position the grid so that it is below the dropdown.
                        $(that._grid.element).css({
                            "top": $dropdownRootElem.position().top + $dropdownRootElem.height(),
                            "left": $dropdownRootElem.position().left
                        });
                        // Display the grid.
                        $(that._grid.element).slideToggle('fast', function () {
                            that._dropdown.close();
                            $(that._grid.element).addClass("k-custom-visible");
                        });
                    }
                }
            }).data("kendoDropDownList");

            if (options.dropDownWidth) {
                that._dropdown._focused.width(options.dropDownWidth);
            }

            var $dropdownRootElem = $(that._dropdown.element).closest("span.k-dropdown");

            $(that._grid.element).hide().css({
                "border": "1px solid grey",
                "position": "absolute"
            });

            $(document).click(function (e) {
                // Ignore clicks on the grid.
                if ($(e.target).closest(kendo.format("#extGrid{0}", that._uid)).length == 0 &&
                    ($(e.target).closest("form.k-filter-menu").length == 0) &&  /* Filter form */
                    ($(e.target).hasClass("k-link") && $(e.target).data("page") > 0) == false /* Pager */) {
                    // If visible, then close the grid.
                    if ($(that._grid.element).hasClass("k-custom-visible")) {
                        $(that._grid.element).slideToggle('fast', function () {
                            $(that._grid.element).removeClass("k-custom-visible");
                        });
                    }
                }
            });
        },

        dropDownList: function () {
            return this._dropdown;
        },

        grid: function () {
            return this._grid;
        },

        options: {
            name: "ExtDropDownGrid"
        }
    });
    kendo.ui.plugin(ExtDropDownGrid);



    /*
    *
    * ExtDropDownTreeView
    *
    */

    var ExtDropDownTreeView = kendo.ui.Widget.extend({
        _uid: null,
        _treeview: null,
        _dropdown: null,

        init: function (element, options) {
            var that = this;

            kendo.ui.Widget.fn.init.call(that, element, options);

            that._uid = new Date().getTime();

            $(element).append(kendo.format("<input id='extDropDown{0}' class='k-ext-dropdown'/>", that._uid));
            $(element).append(kendo.format("<div id='extTreeView{0}' class='k-ext-treeview' style='z-index:1;'/>", that._uid));

            // Create the dropdown.
            that._dropdown = $(kendo.format("#extDropDown{0}", that._uid)).kendoDropDownList({
                dataSource: options.optionLabel,
                dataTextField: options.dataTextField,
                dataValueField: options.dataValueField,
                open: function (e) {
                    //to prevent the dropdown from opening or closing. A bug was found when clicking on the dropdown to 
                    //"close" it. The default dropdown was visible after the treeview had closed.
                    e.preventDefault();
                    // If the treeview is not visible, then make it visible.
                    if (!$treeviewRootElem.hasClass("k-custom-visible")) {
                        // Position the treeview so that it is below the dropdown.
                        $treeviewRootElem.css({
                            "top": $dropdownRootElem.position().top + $dropdownRootElem.height(),
                            "left": $dropdownRootElem.position().left
                        });
                        // Display the treeview.
                        $treeviewRootElem.slideToggle('fast', function () {
                            that._dropdown.close();
                            $treeviewRootElem.addClass("k-custom-visible");
                        });
                    }
                }
            }).data("kendoDropDownList");

            if (options.dropDownWidth) {
                if (that._dropdown._inputWrapper) {
                    that._dropdown._inputWrapper.width(options.dropDownWidth);
                }
                else {
                    if (that._dropdown.listView && that._dropdown.listView.content) {
                        that._dropdown.listView.content.width(options.dropDownWidth);
                    }
                }
            }

            var $dropdownRootElem = $(that._dropdown.element).closest("span.k-dropdown");
            if ($dropdownRootElem.length == 0) {
                $dropdownRootElem = $(that._dropdown.element).closest("span.k-dropdownlist");
            }

            // Create the treeview.
            that._treeview = $(kendo.format("#extTreeView{0}", that._uid)).kendoTreeView({
                dataSource: options.treeview.dataSource,
                dataTextField: options.dataTextField,
                dataBound: options.dataBound,
            }).data("kendoTreeView");
            that._treeview.bind("select", function (e) {
                // When a node is selected, display the text for the node in the dropdown and hide the treeview.
                $dropdownRootElem.find("span.k-input").text($(e.node).children("div").text());
                $treeviewRootElem.slideToggle('fast', function () {
                    $treeviewRootElem.removeClass("k-custom-visible");
                    that.trigger("select", e);
                });
                if (typeof options.select == 'function') {
                    options.select(e);
                }
            });

            var $treeviewRootElem = $(that._treeview.element).closest("div.k-treeview");

            //            // Hide the treeview.
            $treeviewRootElem
                .width($dropdownRootElem.width())
                .css({
                    "border": "1px solid grey",
                    "display": "none",
                    "position": "absolute",
                    "background-color": that._dropdown.list.css("background-color")
                });
            if (options.treeWidth) {
                $treeviewRootElem
                    .width(options.treeWidth)
            }
            if (options.treeMaxHeight) {
                $treeviewRootElem
                    .css({
                        "max-height": options.treeMaxHeight + "px",
                    });
            }

            $(document).click(function (e) {
                // Ignore clicks on the treetriew.
                if ($(e.target).closest("div.k-treeview").length == 0) {
                    // If visible, then close the treeview.
                    if ($treeviewRootElem.hasClass("k-custom-visible")) {
                        $treeviewRootElem.slideToggle('fast', function () {
                            $treeviewRootElem.removeClass("k-custom-visible");
                        });
                    }
                }
                /*$(".k-animation-container").css("display","none");*/
            });
        },
        valueByUid: function (Uid) {
            var that = this;
            if (Uid !== undefined) {
                //lay dataItem theo Uid
                var dataItem = that._treeview.dataSource.getByUid(Uid);
                return dataItem;
            }
            else {
                return that._v;
            }
        },
        valueById: function (Id) {
            var that = this;
            if (Id !== undefined) {
                //lay dataItem theo Id
                var n = that._treeview.dataSource.get(Id);
                var selectNode = that._treeview.findByUid(n.uid);
                //that._treeview.trigger('select',{node: selectNode});
                //var $treeviewRootElem = $(that._treeview.element).closest("div.k-treeview");
                //$treeviewRootElem.hide();
            }
            else {
                return that._v;
            }
        },
        dropDownList: function () {
            return this._dropdown;
        },
        refresh: function () {
            return this._treeview.dataSource.read();
        },
        treeview: function () {
            return this._treeview;
        },
        options: {
            name: "ExtDropDownTreeView",
        }
    });
    kendo.ui.plugin(ExtDropDownTreeView);

    /*-------------------------------*/
    var kendo = window.kendo,
        caret = kendo.caret,
        keys = kendo.keys,
        ui = kendo.ui,
        Widget = ui.Widget,
        activeElement = kendo._activeElement,
        extractFormat = kendo._extractFormat,
        parse = kendo.parseFloat,
        placeholderSupported = kendo.support.placeholder,
        getCulture = kendo.getCulture,
        round = kendo._round,
        CHANGE = "change",
        DISABLED = "disabled",
        READONLY = "readonly",
        INPUT = "k-input",
        /*SPIN = "spin",*/
        ns = ".kendoTextLookup",
        TOUCHEND = "touchend",
        MOUSELEAVE = "mouseleave" + ns,
        HOVEREVENTS = "mouseenter" + ns + " " + MOUSELEAVE,
        DEFAULT = "k-state-default",
        FOCUSED = "k-state-focused",
        HOVER = "k-state-hover",
        FOCUS = "focus",
        POINT = ".",
        SELECTED = "k-state-selected",
        STATEDISABLED = "k-state-disabled k-disabled",
        ARIA_DISABLED = "aria-disabled",
        ARIA_READONLY = "aria-readonly",
        /*INTEGER_REGEXP = /^(-)?(\d*)$/,*/
        NULL = null,
        proxy = $.proxy;
    /*k-i-page-layout*/

    /*------------ TextLookup -------------*/
    var TextLookup = Widget.extend({
        _uid: null,
        id: "",
        type: "grid",
        windownGrid: null,
        gridList: null,
        gridHeight: "100%",
        dataSource: null,
        columns: [],
        inputWidth: null,
        ns: ".kendoTextLookup",
        title: "Search...",
        modal_id: "#",
        zindex: 11000,
        top: 50,
        width: "70%",
        height: "80%",
        template: "",
        filterArr: [],
        bindControl: [],
        stt: false,
        buttonSelect: false,
        url: "",
        data: {},
        init: function (element, options) {
            var that = this;
            kendo.ui.Widget.fn.init.call(that, element, options);
            that._uid = new Date().getTime();
            that._setoption(options);
            options = that.options;

            element = that.element
                .on("focusout" + that.ns, proxy(that._focusout, that))
                .attr("role", "spinbutton");

            options.placeholder = options.placeholder || element.attr("placeholder") || "";

            that._reset();
            that._createpop();
            that._wrapper();
            that._arrows();
            that._input();
            if (!kendo.support.mobileOS) {
                that._text.on(FOCUS + that.ns, proxy(that._click, that));
            } else {
                that._text.on(TOUCHEND + that.ns + " " + FOCUS + that.ns, function (e) {
                    that._toggleText(false);
                    if (e.type === FOCUS) {
                        element.focus();
                    }
                });
            }
            value = options.value;
            that.value(value !== NULL ? value : element.val());
            disabled = element.is("[disabled]");
            if (disabled) {
                that.enable(false);
            } else {
                that.readonly(element.is("[readonly]"));
            }
            kendo.notify(that);
        },
        options: {
            name: "TextLookup",
            spinners: true,
            value: NULL,
            placeholder: "",
            ArrowText: "",
        },
        events: [
            "dataBinding",
            "dataBound",
            "bindDataItem",
            "filterData",
            CHANGE
        ],
        bindDataItem: function (e) {
            var that = this;
            var Record = that._gridList.dataItem($(e[0].currentTarget).closest("tr"));
            that._change(Record.id);
            that.closeWindow();
        },
        value: function (value) {
            var that = this, adjusted;

            if (value === undefined) {
                return that._value;
            }

            that._update(value);
            that._old = that._value;
        },
        _update: function (value) {
            var that = this,
                options = that.options,
                isNotNull;

            value = value;

            isNotNull = value !== NULL;

            if (isNotNull) {
                value = value;
            }

            that._value = value;
            that._placeholder(value);

            if (isNotNull) {
                value = value.toString();
                if (value.indexOf("e") !== -1) {
                    value = value;
                }
                value = value;
            } else {
                value = "";
            }

            that.element.val(value).attr("aria-valuenow", value);
        },
        _placeholder: function (value) {
            if (this.options.template &&
                this.options.template != "" &&
                this.options.template != null &&
                this.options.template != undefined) {

                let template = kendo.template(this.options.template);
                let Record = null;
                if (this.options.type === "List") {
                    //let source = new kendo.data.DataSource({ data: this.options.dataSource, schema: { model: { id: this.options.id } } });
                    //source.read();
                    //Record = source.get(value);
                    Record = this.dataSource.find(x => x[this.options.id] === value);
                    //if (Record != undefined && Record != null)
                    //Record = [Record];
                }
                else {
                    Record = this._gridList.dataSource.get(value);
                }
                if (Record != undefined && Record != null) {
                    this._text.val(template(Record));
                }
                else {
                    this._text.val(value);
                }
            }
            else {
                this._text.val(value);
            }

            if (!placeholderSupported && !value) {
                this._text.val(this.options.placeholder);
            }
        },
        openWindow: function () {
            var that = this;
            $(that._upArrow).click();
        },
        closeWindow: function () {
            var that = this;
            $("#" + that.options.modal_id + " .modal_close").click();
        },
        _setoption: function (options) {
            var that = this;
            that.options.url = (options.url) ? options.url : that.url;
            that.options.data = (options.data) ? options.data : that.data;
            that.options.type = (options.type) ? options.type : that.type;
            that.options.gridHeight = (options.gridHeight) ? options.gridHeight : that.gridHeight;
            that.options.dataSource = (options.dataSource) ? options.dataSource : that.dataSource;
            that.options.id = (options.id) ? options.id : that.id;
            that.options.parentId = (options.parentId) ? options.parentId : null;
            that.options.stt = (options.stt !== undefined && options.stt !== null && typeof options.stt === "boolean") ? options.stt : that.stt;
            that.options.buttonSelect = (options.buttonSelect) ? options.buttonSelect : that.buttonSelect;
            if (that.options.type == "Tree") {
                that.options.Treefields = {};
                that.options.Treefields[that.options.parentId] = { type: "string", nullable: false },
                    that.dataSource = new kendo.data.TreeListDataSource({
                        data: that.options.dataSource,
                        schema: {
                            model: {
                                id: that.options.id,
                                parentId: that.options.parentId,
                                fields: that.options.Treefields,
                                expanded: false
                            },

                        }
                    });
            }
            else if (that.options.type == "List") {
                that.dataSource = that.options.dataSource;
            }
            else { that.dataSource = new kendo.data.DataSource({ data: that.options.dataSource, schema: { model: { id: that.options.id } }, pageSize: 50 }); }

            that.options.columns = (options.columns) ? options.columns : that.columns;
            if (that.options.buttonSelect) {
                that.options.columns.unshift(
                    {
                        command: {
                            text: "Choose",
                            click: function (e) {
                                e.preventDefault();
                                that.bindDataItem([e]);
                            }
                        },
                        title: "",
                        width: "84px"
                    });
            }
            if (that.options.type === "grid" && that.options.stt) { that.options.columns.unshift({ title: "STT", template: "#= ++record #", width: 50 }); }
            that.options.inputWidth = (options.inputWidth) ? options.inputWidth : that.inputWidth;
            that.options.title = (options.title) ? options.title : that.title;
            that.options.modal_id = (options.modal_id) ? options.modal_id : ("popup" + that._uid);
            that.options.zindex = (options.zindex) ? options.zindex : that.zindex;
            that.options.top = (options.top) ? options.top : that.top;
            that.options.width = (options.width) ? options.width : that.width;
            that.options.height = (options.height) ? options.height : that.height;
            that.options.template = (options.template) ? options.template : that.template;
            that.options.filterArr = (options.filterArr) ? options.filterArr : that.filterArr;
            that.options.bindControl = (options.bindControl) ? options.bindControl : that.bindControl;
        },
        _reset: function () {
            var that = this,
                element = that.element,
                formId = element.attr("form"),
                form = formId ? $("#" + formId) : element.closest("form");

            if (form[0]) {
                that._resetHandler = function () {
                    setTimeout(function () {
                        that.value(element[0].value);
                    });
                };

                that._form = form.on("reset", that._resetHandler);
            }
        },

        _createpop: function () {
            var that = this;
            $("body").append('<div id="' + that.options.modal_id + '" class="popup"></div>');
            if (that.options.type == "List") {
                $("#" + that.options.modal_id).append(kendo.format("<div class='info_popup' style='margin:auto;'>" +
                    "<div class='filter'>" +
                    "<div class='wrap'>" +
                    "<input type='search' placeholder='Type to search...'>" +
                    "<span data-clear-input>&times;</span>" +
                    "<a class='search-button'><span class='k-icon k-i-search'></span></a>" +
                    "</div>" +
                    "</div>" +
                    "<ul id='html{0}' class='list-ul'>" +
                    "<script id='template{1}' type='text/x-kendo-template'>" +
                    //"# for (var i = 0; i < data.length; i++) { #"+
                    //"# let row = data[i]; #" +
                    //"<li data-prkey='#= data[i]."+ that.options.id +" #'>" + that.options.template + "</li>"+
                    //"# } #"+
                    "<li data-prkey='#= " + that.options.id + " #'>" + that.options.template + "</li>" +
                    "</script>" +
                    "</ul>" +
                    "<div class='load-button'>" +
                    "<a class='prev-button'><span class='km-text'>Previous</span></a>" +
                    "<a class='next-button'><span class='km-text'>Next</span></a>" +
                    "</div>" +
                    "</div>", that._uid, that._uid));
                that.html = kendo.template($("#template" + that._uid).html());
            } else {
                $("#" + that.options.modal_id).append(kendo.format("<div class='info_popup' style='margin:auto;'><div id='extGrid{0}'></div></div>", that._uid));
            }
            if (that.options.type === "Tree") {
                that._gridList = $(kendo.format("#extGrid{0}", that._uid)).kendoTreeList({
                    dataSource: that.dataSource,
                    height: that.options.gridHeight,
                    filterable: {
                        mode: "row",
                    },
                    selectable: "row",
                    sortable: true,
                    columns: that.options.columns
                }).data("kendoTreeList");
                that._gridList.expand($("#extGrid" + that._uid + " tbody>tr:eq(0)"));
            }
            if (that.options.type === "grid") {
                that._gridList = $(kendo.format("#extGrid{0}", that._uid)).kendoGrid({
                    dataSource: that.dataSource,
                    pageable: true,
                    columns: that.options.columns,
                    editable: false,
                    filterable: {
                        mode: "row",
                    },
                    selectable: "row",
                    height: that.options.gridHeight,
                    scrollable: true,
                    sortable: true,
                    resizable: true,
                    pageable: {
                        buttonCount: 5,
                    },
                    dataBinding: function () {
                        record = (this.dataSource.page() - 1) * this.dataSource.pageSize();
                    }
                }).data("kendoGrid");
            }
            $("#extWindown" + that._uid).css("padding", "0 0");
            $("#extGrid" + that._uid).css("border-radius", "0");
            $("#extGrid" + that._uid).on("dblclick", "tr.k-state-selected", function (erow) {
                that.bindDataItem([erow]);
            });
        },
        _bindhtml: function () {
            var that = this;
            $("#popup" + that._uid + " .next-button").unbind().click(function () { that._next(null); });
            $("#popup" + that._uid + " .prev-button").unbind().click(function () { that._prev(null); });
            $("#html" + that._uid + " li").unbind().click(function (e) {
                var pr_key = $(e.currentTarget).data("prkey");
                that._change(pr_key);
                that.closeWindow();
            });
            $("#popup" + that._uid + " .search-button").click(function (e) {
                var str = $("#popup" + that._uid + " input[type=search]").val();
                if (str == "") {
                    that._load(null);
                    $("#popup" + that._uid + " .next-button").unbind().click(function () { that._next(null); });
                    $("#popup" + that._uid + " .prev-button").unbind().click(function () { that._prev(null); });
                    return;
                }
                Arr = that.options.filterArr;
                mdata = that.dataSource.filter(function (a) {
                    var Liststr = "";
                    for (i = 0; i < Arr.length; i++) {
                        field = Arr[i];
                        if (i == Arr.length - 1) { Liststr += a[field]; } else { Liststr += a[field] + " - "; }
                    }
                    return ((Liststr.toLowerCase()).includes(str.toLowerCase()));
                });
                $("#popup" + that._uid + " .next-button").unbind().click(function () { that._next(mdata); });
                $("#popup" + that._uid + " .prev-button").unbind().click(function () { that._prev(mdata); });
                that._load(mdata);
            });
            $("#popup" + that._uid + " [data-clear-input]").unbind().click(function (e) {
                that._load(null);
                $("#popup" + that._uid + " .next-button").unbind().click(function () { that._next(null); });
                $("#popup" + that._uid + " .prev-button").unbind().click(function () { that._prev(null); });
                $("#popup" + that._uid + " input[type=search]").val('');
            });
        },
        _load: function (mData) {
            var that = this;
            that.page = 1; that.MaxVi = 20;
            that.count = (mData == null) ? that.dataSource.length : mData.length;
            that.totalpage = (that.count % that.MaxVi == 0) ? (that.count / that.MaxVi) : (Math.floor(that.count / that.MaxVi) + 1);
            to = (that.page * that.MaxVi);
            from = (that.page * that.MaxVi - that.MaxVi - 1);
            data = (mData == null) ? that.dataSource.filter(function (a, i) { return (i > from && i < to); }) : mData.filter(function (a, i) { return (i > from && i < to); });
            //$("#html"+ that._uid).html(that.html(data));
            $("#html" + that._uid).html(kendo.render(that.html, data));
            $("#html" + that._uid).scrollTop(0);
            that._bindhtml();
        },
        _prev: function (mData) {
            var that = this;
            if (that.page == 1) { return; }
            that.page = that.page - 1;
            to = (that.page * that.MaxVi);
            from = (that.page * that.MaxVi - that.MaxVi - 1);
            data = (mData == null) ? that.dataSource.filter(function (a, i) { return (i > from && i < to); }) : mData.filter(function (a, i) { return (i > from && i < to); });
            //$("#html"+ that._uid).html(that.html(data));
            $("#html" + that._uid).html(kendo.render(that.html, data));
            $("#html" + that._uid).scrollTop(0);
            that._bindhtml();
        },
        _next: function (mData) {
            var that = this;
            if (that.page == that.totalpage) { return; }
            that.page = that.page + 1;
            to = (that.page * that.MaxVi);
            from = (that.page * that.MaxVi - that.MaxVi - 1);
            data = (mData == null) ? that.dataSource.filter(function (a, i) { return (i > from && i < to); }) : mData.filter(function (a, i) { return (i > from && i < to); });
            //$("#html"+ that._uid).html(that.html(data));
            $("#html" + that._uid).html(kendo.render(that.html, data));
            $("#html" + that._uid).scrollTop(0);
            that._bindhtml();
        },
        _wrapper: function () {
            var that = this,
                element = that.element,
                DOMElement = element[0],
                wrapper;

            wrapper = element.parents(".k-numerictextbox.k-loopbox");

            if (!wrapper.is("span.k-numerictextbox.k-loopbox")) {
                wrapper = element.hide().wrap('<span class="k-numeric-wrap k-loop-wrap k-state-default" />').parent();
                wrapper = wrapper.wrap("<span/>").parent();
            }

            wrapper[0].style.cssText = DOMElement.style.cssText;
            DOMElement.style.width = "";
            that.wrapper = wrapper.addClass("k-widget k-numerictextbox k-loopbox")
                .addClass(DOMElement.className)
                .css("display", "");

            that._inputWrapper = $(wrapper[0].firstChild);
        },
        _arrows: function () {
            var that = this,
                arrows,
                _release = function () {
                    clearTimeout(that._spinning);
                    arrows.removeClass(SELECTED);
                },
                options = that.options,
                spinners = options.spinners,
                element = that.element;

            arrows = element.siblings(".k-icon");

            if (!arrows[0]) {
                arrows = $(buttonHtml("", options.ArrowText))
                    .insertAfter(element);

                arrows.wrapAll('<span class="k-select"/>');
                $(arrows).leanModal({
                    title: that.options.title, modal_id: "#" + that.options.modal_id, top: that.options.top, zindex: that.options.zindex, width: that.options.width, height: that.options.height,
                    Oafter: function () {
                        if (that.options.type == "List") {
                            that.trigger("filterData");
                            that._load(null);
                            $("#popup" + that._uid + " input[type=search]").val('');
                            //that._bindhtml();
                        }
                    },
                    Obefore: function () {
                        let d = $.Deferred();
                        if (that.options.url === "" || that.options.url === undefined || that.options.url === null) {
                            d.resolve();
                        }
                        else {
                            let dat = (typeof that.options.data === "function") ? that.options.data() : that.options.data;
                            $.getJSON(that.options.url, dat)
                                .done(function (dt) {
                                    if (dt)
                                        that.options.dataSource = that.dataSource = dt;
                                    d.resolve(dt);
                                })
                                .fail(function (x) {
                                    d.rejected(x);
                                });
                        }
                        return d.promise();
                    }
                });
            }

            if (!spinners) {
                arrows.parent().toggle(spinners);
                that._inputWrapper.addClass("k-expand-padding");
            }

            that._upArrow = arrows.eq(0);
            that._upArrowEventHandler = new kendo.UserEvents(that._upArrow, { release: _release });
        },
        _input: function () {
            var that = this,
                CLASSNAME = "k-formatted-value",
                element = that.element.addClass(INPUT).show()[0],
                accessKey = element.accessKey,
                wrapper = that.wrapper,
                text;

            text = wrapper.find(POINT + CLASSNAME);

            if (!text[0]) {
                text = $('<input type="text"/>').insertBefore(element).addClass(CLASSNAME);
            }

            try {
                element.setAttribute("type", "text");
            } catch (e) {
                element.type = "text";
            }

            text[0].tabIndex = element.tabIndex;
            text[0].style.cssText = element.style.cssText;
            text.prop("placeholder", that.options.placeholder);

            if (accessKey) {
                text.attr("accesskey", accessKey);
                element.accessKey = "";
            }

            that._text = text.addClass(element.className);
        },
        readonly: function (readonly) {
            this._editable({
                readonly: readonly === undefined ? true : readonly,
                disable: false
            });
        },
        enable: function (disable) {
            this._editable({
                readonly: false,
                disable: disable === undefined ? true : disable,
            });
        },
        _editable: function (options) {
            var that = this,
                element = that.element,
                disable = options.disable,
                readonly = options.readonly,
                text = that._text.add(element),
                wrapper = that._inputWrapper.off(HOVEREVENTS);

            that._toggleText(true);

            that._upArrowEventHandler.unbind("press");
            element.off("keydown" + ns).off("keypress" + ns);

            if (!readonly && !disable) {
                wrapper
                    .addClass(DEFAULT)
                    .removeClass(STATEDISABLED)
                    .on(HOVEREVENTS, that._toggleHover);

                text.removeAttr(DISABLED)
                    .removeAttr(READONLY)
                    .attr(ARIA_DISABLED, false)
                    .attr(ARIA_READONLY, false);

                that._upArrowEventHandler.bind("press", function (e) {
                    e.preventDefault();
                    that.openWindow();
                    $("#" + that.options.modal_id).center(false);
                    $("#" + that.options.modal_id).css({ "left": "0" });
                    that.trigger("filterData");
                    if (that._gridList) { that._gridList.refresh(); }
                });
                that.element
                    .on("keydown" + that.ns, proxy(that._keydown, that))
                    .on("keypress" + that.ns, proxy(that._keypress, that));
            } else {
                wrapper
                    .addClass(disable ? STATEDISABLED : DEFAULT)
                    .removeClass(disable ? DEFAULT : STATEDISABLED);

                text.attr(DISABLED, disable)
                    .attr(READONLY, readonly)
                    .attr(ARIA_DISABLED, disable)
                    .attr(ARIA_READONLY, readonly);

                that._upArrowEventHandler.bind("press", function (e) {
                    e.preventDefault();
                    that.openWindow();
                    $("#" + that.options.modal_id).center(false);
                    $("#" + that.options.modal_id).css({ "left": "0" });
                    that.trigger("filterData");
                    if (that._gridList) { that._gridList.refresh(); }
                });
            }
            if (that.options.disabled || that.options.readonly) {
                $(that._upArrow).css({
                    "cursor": "not-allowed",
                    "pointer-events": "none"
                });
            }
            else {
                $(that._upArrow).css({
                    "cursor": "pointer",
                    "pointer-events": "auto"
                });
            }
        },
        _toggleText: function (toggle) {
            var that = this;

            that._text.toggle(toggle);
            that.element.toggle(!toggle);
        },
        _toggleHover: function (e) {
            $(e.currentTarget).toggleClass(HOVER, e.type === "mouseenter");
        },
        _click: function (e) {
            var that = this;
            clearTimeout(that._focusing);
            that._focusing = setTimeout(function () {
                var input = e.target;
                that._focusin();
            });
        },
        _focusin: function () {
            var that = this;
            that._inputWrapper.addClass(FOCUSED);
            that._toggleText(false);
            that.element[0].focus();
        },
        _focusout: function () {
            var that = this;

            clearTimeout(that._focusing);
            that._inputWrapper.removeClass(FOCUSED).removeClass(HOVER);
            that._blur();
        },
        _change: function (value) {
            var that = this;
            var _valu = value;
            var Record = (that.options.type == "List") ? (that.dataSource.find(function (a) { return (a[that.options.id] == value) })) : that.dataSource.get(value);
            if (Record != undefined) {
                if (that._old == _valu) { return; }
                if (that.options.bindControl != undefined) {
                    if (that.options.bindControl != null && that.options.bindControl.length != 0) {
                        var v = that.options.bindControl;
                        for (var x in v) {
                            if (isNaN(x)) { continue; }
                            from = v[x]["from"],
                                to = v[x]["to"];
                            if (Record[from] == undefined) {
                                Record[from] = "";
                            }
                            that.options.options.model.set(to, Record[from]);
                        }
                    }
                }
                that._update(value);
                value = that._value;
                if (that._old != value) {
                    that._old = value;
                    if (that.options.bindControl == undefined) {
                        that.trigger(CHANGE);
                    }
                    else {
                        if (that.options.change != undefined && typeof that.options.change === "function") {
                            that.options.change({ sender: that });
                        }
                    }
                    that.element.trigger(CHANGE);
                }
            } else {
                if (that._old == _valu) { return; }
                if (that.options.bindControl != undefined) {
                    if (that.options.bindControl != null && that.options.bindControl.length != 0) {
                        var v = that.options.bindControl;
                        for (var x in v) {
                            if (isNaN(x)) { continue; }
                            from = v[x]["from"],
                                to = v[x]["to"];
                            that.options.options.model.set(to, "");
                        }
                    }
                }
                that._update("");
                value = that._value;
                if (that._old != _valu) {
                    that._old = value;
                    if (that.options.bindControl == undefined) {
                        that.trigger(CHANGE);
                    }
                    else {
                        if (that.options.change != undefined && typeof that.options.change === "function") {
                            that.options.change({ sender: that });
                        }
                    }
                    that.element.trigger(CHANGE);
                    that.openWindow();
                    that.trigger("filterData");
                    if (that._gridList)
                        that._gridList.refresh();
                }
            }
        },
        _blur: function () {
            var that = this;
            that._toggleText(true);
            if ($("#" + that.options.modal_id).css("display") != "none") {
                return;
            }
            that._change(that.element.val());
        },
        _keydown: function (e) {
            var that = this,
                key = e.keyCode;
            that._key = key;
            if (key == keys.ENTER) {
                that._change(that.element.val());
            }
        },
        _keypress: function (e) {
            if (e.which === 0 || e.ctrlKey || e.keyCode === keys.BACKSPACE || e.keyCode === keys.ENTER) {
                return;
            }

            var that = this;
            var min = that.options.min;
            var element = that.element;
            var selection = caret(element);
            var selectionStart = selection[0];
            var selectionEnd = selection[1];
            var character = String.fromCharCode(e.which);
            var value = element.val();
            var isValid;

            value = value;
            that._key = 0;
        },
        get: function () {
            var that = this;
            let d = $.Deferred();
            if (that.options.url === "" || that.options.url === undefined || that.options.url === null) {
                d.resolve(that.dataSource);
            }
            else {
                let dat = (typeof that.options.data === "function") ? that.options.data() : that.options.data;
                $.getJSON(that.options.url, dat)
                    .done(function (dt) {
                        if (dt)
                            that.options.dataSource = that.dataSource = dt;
                        d.resolve(dt);
                    })
                    .fail(function (x) {
                        d.rejected(x);
                    });
            }
            return d.promise();
        }
    });

    function buttonHtml(className, text) {
        return '<span style="line-height:1.3em;" unselectable="on" class="k-link"><span unselectable="on" class="k-icon k-i-more-horizontal' + className + '" title="' + text + '">' + text + '</span></span>';
    }
    ui.plugin(TextLookup);

    /*---------------- Select --------------*/
    var Select = Widget.extend({
        _uid: null,
        _pid: null,
        id: "",
        template: "",
        templateText: "",
        isHtml: false,
        window: null,
        _dropdown: null,
        ns: ".kendoSelect",
        width: 600,
        height: 400,
        title: "",
        visible: false,
        modal: true,
        resizable: false,
        actions: ["close"],
        dataSource: new kendo.data.DataSource({ data: [] }),
        html: null,
        page: { rows: 0, size: 100, count: 0, num: 1 },
        filterArr: [],
        autoBind: true,
        multiple: false,
        editor: false,
        group: { id: null, name: null },
        numberclick: 0,
        text: {
            height: 'auto'
        },
        isSelfClick: false,
        clickTarget: null,
        isSelect: true,
        isOK: false, /* Hiện Nút Chọn OK*/
        ok: function (e) {
            e.window.close();
        },
        isCancel: false, /* Hiện Nút Chọn Cancel*/
        cancel: function (e) { },
        init: function (element, options) {
            let that = this;
            that.MOUSELEAVE = "mouseleave" + that.ns;
            that.HOVEREVENTS = "mouseenter" + that.ns + " " + that.MOUSELEAVE;
            kendo.ui.Widget.fn.init.call(that, element, options);

            that._uid = new Date().getTime();
            that._wid = `window${that._uid}`;
            that._setoption(options);
            options = that.options;

            element = that.element
                .on("focusout" + that.ns, proxy(that._focusout, that))
                .attr("role", "spinbutton");

            options.placeholder = options.placeholder || element.attr("placeholder") || "";
            that._reset();
            that._createpop();
            that._wrapper();
            if (options.editor) {
                that._arrows();
            }
            that._input();
            that._getDataSource(that);

            if (!kendo.support.mobileOS) {
                if (options.editor) {
                    that._upArrow.on("click" + that.ns + ' .k-select', proxy(that._click, that));
                }
                else {
                    that._text.on("click" + that.ns, proxy(that._click, that));
                }
            } else {
                that._text.on(TOUCHEND + that.ns + " " + FOCUS + that.ns, function (e) {
                    that._toggleText(true);
                    //if (e.type === FOCUS) {
                    //    element.focus();
                    //}
                    that._click(that);
                });
            }
            value = options.value;
            that.value(value !== NULL ? value : element.val());
            disabled = element.is("[disabled]");
            if (disabled) {
                that.enable(false);
            } else {
                that.readonly(element.is("[readonly]"));
            }
            kendo.notify(that);

        },
        _reset: function () {
            let that = this,
                element = that.element,
                formId = element.attr("form"),
                form = formId ? $("#" + formId) : element.closest("form");

            if (form[0]) {
                that._resetHandler = function () {
                    setTimeout(function () {
                        that.value(element[0].value);
                    });
                };

                that._form = form.on("reset", that._resetHandler);
            }
        },
        _createpop: function () {
            var that = this;
            $(`<div id="${that._wid}" style="padding: 0; display:none;">
                    <div id="filter${that._uid}" class='filter' style="position:relative;height:40px;box-sizing: border-box;">
                        <div class='wrap'>
                            ${(that.options.multiple) ? `<input class="box_all" type="checkbox" style="padding: 0;margin: 0;display: inline-block;width: 14px;" />` : ``}
                            <input id='search${that._uid}' type='search' placeholder='Type to search...' style="line-height: 20px;">
                            <span id='clear${that._uid}' data-clear-input>&times;</span>
                            <a class='search-button'><span class='k-icon k-i-search'></span></a>
                        </div>
                    </div>
                    <ul id='html${that._uid}' class='list-ul' style="position:relative;">
                        <li data-prkey='' data-uid='' class="li-row">...</li>
                        <script id='template${that._uid}' type='text/x-kendo-template'>
                            <li data-prkey='#= ${that.options.id} #' data-uid='#= uid #' class="li-row">
                                ${(that.options.multiple) ? `<input data-id='#= ${that.options.id}#' #= IS_SELECTED ? "checked=checked" : "" # class="box" type="checkbox" /> ${that.options.template}` : `${that.options.template}`}
                            </li>
                        </script>
                    </ul>
                    <div id='footer${that._uid}' class='load-button' style="position:relative;box-sizing: border-box;height:35px;padding: 5px 15px;bottom: 0;line-height: 23px;">
                        <span id='page${that._uid}' class='km-text pull-left'></span>
                        ${(!that.options.isOK) ? `` : `<button id='btnSelectOK${that._uid}' class='k-button k-button-solid k-button-solid-primary k-rounded-md fs-13 pull-right' style="min-width:70px;">${kendo.ui.Confirm.prototype.options.messages.okText || "OK"}</button>` }
                    </div>
              </div>`).insertBefore(that.element);
            that.html = kendo.template($("#template" + that._uid).html());
            that.window =
                $("#" + that._wid).kendoWindow({
                    visible: that.options.visible,
                    title: that.options.title,
                    width: that.options.width,
                    height: that.options.height,
                    modal: that.options.modal,
                    resizable: that.options.resizable,
                    actions: that.options.actions,
                    close: function (e) {
                        $(that.window.wrapper).removeClass('k-animation-container');
                        /* $(that._text).focus(); */
                        /* Ngày 6/8/2023
                         * Tạm thời đóng dòng code $(that._text).focus();
                         * Nguyên nhân do trình duyệt trên androi bị lỗi ko tắt được: do focus() chạy trigger nhầm vào click chờ bản cập nhật sau
                         * */
                    }
                }).data("kendoWindow");

            $(`#html${that._uid}`).height(that.window.wrapper.height() - $(`#filter${that._uid}`).outerHeight() - $(`#footer${that._uid}`).outerHeight() - 41);

            $(`#html${that._uid}`)
                .unbind()
                .scroll({ t: that }, function (event) {
                    var that = event.data.t;
                    var position = $(`#html${that._uid}`).scrollTop();
                    var bottom = $(`#html${that._uid}`).prop('scrollHeight') - $(`#html${that._uid}`).height();

                    if (that.xeq(bottom, position, 10)) {
                        that.fetchRows(that, "scroll");
                    }
                    $("#html" + that._uid).scrollTop(position);
                });

            if (!that.options.multiple) {
                $(document)
                    .off("click", `#html${that._uid} li.li-row`)
                    .on("click", `#html${that._uid} li.li-row`, function (e) {
                        if (that.isSelect) {
                            var pr_key = $(e.currentTarget).data("prkey");
                            that._change(pr_key);
                            that.window.close();
                        }
                    });
            }
            else {
                $(document)
                    .off("change", `#html${that._uid} li > input.box`)
                    .on("change", `#html${that._uid} li > input.box`,
                        function (ele) {
                            let id = $(ele.currentTarget).data("id");
                            let item = that.dataSource.get(id);
                            if (ele.currentTarget.checked) {
                                item.set("IS_SELECTED", true);

                            } else {
                                item.set("IS_SELECTED", false);
                            }
                            let sr = that.dataSource.data().filter(x => x.IS_SELECTED === true);
                            let ar = sr.map(x => x[that.options.id])
                            that._change(ar.join(","));
                        });
                $(document)
                    .off("change", `#filter${that._uid} > .wrap > input.box_all`)
                    .on("change", `#filter${that._uid} > .wrap > input.box_all`,
                        function (ele) {
                            let $checkbox = $(`#html${that._uid} li > input.box`);
                            if (ele.target.checked) {
                                $checkbox.prop("checked", true);
                            } else {
                                $checkbox.prop("checked", false);
                            }
                            for (let i = 0; i < $checkbox.length; i++) {
                                let id = $($checkbox[i]).data("id");
                                let item = that.dataSource.get(id);
                                if ($checkbox[i].checked) {
                                    item.set("IS_SELECTED", true);

                                } else {
                                    item.set("IS_SELECTED", false);
                                }
                            }
                            let sr = that.dataSource.data().filter(x => x.IS_SELECTED === true);
                            let ar = sr.map(x => x[that.options.id])
                            that._change(ar.join(","));
                            //$(`#html${that._uid} li > input.box`).change();
                        });
                $(document)
                    .off("change", `#html${that._uid} li > .a-group > input.box-group`)
                    .on("change", `#html${that._uid} li > .a-group > input.box-group`,
                        function (ele) {
                            let groupid = $(this).data("groupid");
                            let $checkbox = $(`#html${that._uid} li[data-group='${groupid}'] input.box`);
                            if (ele.target.checked) {
                                $checkbox.prop("checked", true);
                            } else {
                                $checkbox.prop("checked", false);
                            }
                            for (let i = 0; i < $checkbox.length; i++) {
                                let id = $($checkbox[i]).data("id");
                                let item = that.dataSource.get(id);
                                if ($checkbox[i].checked) {
                                    item.set("IS_SELECTED", true);

                                } else {
                                    item.set("IS_SELECTED", false);
                                }
                            }
                            let sr = that.dataSource.data().filter(x => x.IS_SELECTED === true);
                            let ar = sr.map(x => x[that.options.id])
                            that._change(ar.join(","));
                        });
            }
           
            $(`#search${that._uid}`)
                .unbind()
                .on("input", function () {
                    that.fetchRows(that);
                });
            $(`#clear${that._uid}`)
                .unbind()
                .click(function () {
                    $(`#search${that._uid}`).val('');
                    that.fetchRows(that);
                    //$(`#search${that._uid}`).trigger("change");//.change();
                });
            if (that.options.isOK) {
                $(`#btnSelectOK${that._uid}`)
                    .off("click")
                    .on("click", function (e) {
                        that.options.ok(that);
                    });
            }
        },
        _creategroup: function (that, dt) {
            let ar = [];
            if (that.options.group.id !== null && that.options.group.id !== undefined && that.options.group.id !== "") {
                //let dt = that.dataSource.data();
                ar = dt.map(item => {
                    const c = {};
                    c[that.options.group.id] = item[that.options.group.id];
                    c[that.options.group.name] = item[that.options.group.name];
                    return c;
                });
                ar = ar.map(e => e[that.options.group.id])
                    .map((e, i, final) => final.indexOf(e) === i && i)
                    .filter(e => ar[e]).map(e => ar[e]);

                let str = "";
                ar.map(
                    function (u) {
                        let rows = dt.filter(x => x[that.options.group.id] === u[that.options.group.id])
                        let findSelected = rows.filter(x => x.IS_SELECTED == true);
                        let Is_Selected = false;
                        if (rows.length > 0 && rows.length == findSelected.length) {
                            Is_Selected = true;
                        }
                        let li = kendo.render(that.html, rows);
                        str += `<li data-group='${u[that.options.group.id]}' class="li-group">
                                    <a class="a-group">
                                        ${(that.options.multiple) ? `<input style="vertical-align: middle;" data-groupid='${u[that.options.group.id]}' ${Is_Selected ? "checked=checked" : ""} class="box-group" type="checkbox" />` : ""}
                                        ${(that.options.group.name !== null && that.options.group.name !== undefined && that.options.group.name !== "") ? `${u[that.options.group.name]}` : `${u[that.options.group.id]}`}
                                    </a>
                                    <ul class="ul-group">${li}</ul>
                                </li>`;
                    }
                );
                str = `<li data-prkey='' data-uid='' class="li-row">...</li>` + str;
                $(`#html${that._uid}`).html(str);
            }
        },
        _wrapper: function () {
            var that = this,
                element = that.element,
                DOMElement = element[0],
                wrapper;

            wrapper = element.parents(".k-selectbox");

            if (!wrapper.is("span.k-selectbox")) {
                wrapper = element.hide().wrap('<span class="k-selectbox-wrap k-state-default" />').parent();
                wrapper = wrapper.wrap("<span/>").parent();
            }

            wrapper[0].style.cssText = DOMElement.style.cssText;
            //DOMElement.style.width = "";
            that.wrapper = wrapper.addClass("k-widget k-selectbox")
                .addClass(DOMElement.className)
                .css("display", "");

            that._inputWrapper = $(wrapper[0].firstChild);
        },
        _arrows: function () {
            let that = this,
                arrows,
                _release = function () {
                    clearTimeout(that._spinning);
                    arrows.removeClass(SELECTED);
                },
                options = that.options,
                spinners = options.spinners,
                element = that.element;

            arrows = element.siblings(".k-icon");

            if (!arrows[0]) {
                arrows = $('<span style="line-height:1.3em;" class="k-link"><span unselectable="on" class="k-icon k-i-more-horizontal"></span></span>')
                    .insertAfter(element);

                arrows.wrapAll('<span class="k-select"/>');
            }

            //if (!spinners) {
            //    arrows.parent().toggle(spinners);
            //    that._inputWrapper.addClass("k-expand-padding");
            //}

            that._upArrow = arrows.eq(0);
            that._upArrowEventHandler = new kendo.UserEvents(that._upArrow, { release: _release });
        },
        _input: function () {
            var that = this,
                CLASSNAME = "k-formatted-value",
                element = that.element.addClass(INPUT).show()[0],
                accessKey = element.accessKey,
                wrapper = that.wrapper,
                text;
            if (!that.element.hasClass("k-selectbox")) {
                that.element.addClass("k-selectbox");
            }
            text = wrapper.find(POINT + CLASSNAME);

            if (!text[0]) {
                if (!this.options.multiple) {
                    if (this.options.isHtml) {
                        text = $('<div class="k-singleselect-wrap k-floatwrap k-selectbox">').insertBefore(element).addClass(CLASSNAME);
                    }
                    else {
                        text = $('<input type="text"/>').insertBefore(element).addClass(CLASSNAME);
                    }
                }
                else {
                    text = $('<div class="k-multiselect-wrap k-floatwrap k-selectbox">').insertBefore(element).addClass(CLASSNAME);
                }

            }

            try {
                element.setAttribute("type", "text");
            } catch (e) {
                element.type = "text";
            }

            text[0].tabIndex = element.tabIndex;
            text[0].style.cssText = element.style.cssText;
            text.prop("placeholder", that.options.placeholder);

            if (accessKey) {
                text.attr("accesskey", accessKey);
                element.accessKey = "";
            }

            that._text = text.addClass(element.className);
            if (that.options.text &&
                that.options.text.height) {
                that._text[0].style.height = that.options.text.height;
                that._text[0].style.overflow = "auto";
            }
        },
        fetchRows: function (that, action) {
            let data = that.dataSource.data();
            if (data.length === 0)
                that.options.page.rows = 0;
            let value = $(`#search${that._uid}`).val();
            if (that.options.filterArr && value !== "" && value !== null && value !== undefined) {
                let filters = [];
                that.options.filterArr.map(function (a, b) { filters.push({ field: a, operator: "contains", value: value }); });
                that.dataSource.filter({ logic: "or", filters: filters });
                data = that.dataSource.view();
            }
            that.options.page.count = (data.length % that.options.page.size === 0) ? (data.length / that.options.page.size) : (Math.floor(data.length / that.options.page.size) + 1);

            if (action === "scroll") {
                if (that.options.page.rows < data.length) {
                    if (data.length < that.options.page.size) {
                        that.options.page.num = that.options.page.num;
                    }
                    else {
                        that.options.page.num = that.options.page.num + 1;
                    }
                }
                else if (that.options.page.rows === data.length)
                    that.options.page.num = that.options.page.num;
                else
                    that.options.page.num = 1;
            }
            else {
                that.options.page.num = that.options.page.num;
            }

            if (that.options.page.num < that.options.page.count) {
                that.options.page.rows = that.options.page.size * that.options.page.num;
            }
            else if (that.options.page.num === that.options.page.count) {
                that.options.page.rows = data.length;
            }
            let Arr = data.filter(function (a, b) { return (b <= that.options.page.rows - 1); });
            Arr = Arr.map(x => ({ ...x, clickTarget: that.clickTarget }));

            if (that.options.group !== null && that.options.group !== undefined &&
                that.options.group.id !== null && that.options.group.id !== undefined && that.options.group.id !== "") {
                that._creategroup(that, Arr);
            }
            else {
                const renderhtml = `<li data-prkey='' data-uid='' class="li-row">...</li>` + kendo.render(that.html, Arr);
                $("#html" + that._uid).html(renderhtml);
            }
                

            $("#page" + that._uid).html(that.options.page.rows + ' of ' + data.length + " items");
        },
        value: function (value) {
            var that = this, adjusted;

            if (value === undefined) {
                return that._value;
            }

            that._update(value);
            that._old = that._value;
        },
        readonly: function (readonly) {
            this._editable({
                readonly: readonly === undefined ? true : readonly,
                disable: false
            });
        },
        enable: function (enable) {
            this._editable({
                readonly: false,
                disable: enable === undefined ? true : !enable,
            });
        },
        _editable: function (options) {
            let that = this,
                element = that.element,
                disable = options.disable,
                readonly = options.readonly,
                text = that._text.add(element),
                wrapper = that._inputWrapper.off(that.HOVEREVENTS);

            that._toggleText(true);

            if (that._upArrowEventHandler)
                that._upArrowEventHandler.unbind("press");
            element.off("keydown" + that.ns).off("keypress" + that.ns);

            if (!readonly && !disable) {
                wrapper
                    .addClass(DEFAULT)
                    .removeClass(STATEDISABLED)
                    .on(that.HOVEREVENTS, that._toggleHover);

                text.removeAttr(DISABLED)
                    .removeAttr(READONLY)
                    .attr(ARIA_DISABLED, false)
                    .attr(ARIA_READONLY, false);

                if (that._upArrowEventHandler)
                    that._upArrowEventHandler.bind("press", function (e) {
                        e.preventDefault();
                        $(that.window.wrapper).addClass('k-animation-container');
                        that._click(that);
                    });

            } else {
                wrapper
                    .addClass(disable ? STATEDISABLED : DEFAULT)
                    .removeClass(disable ? DEFAULT : STATEDISABLED);

                text.attr(DISABLED, disable)
                    .attr(READONLY, readonly)
                    .attr(ARIA_DISABLED, disable)
                    .attr(ARIA_READONLY, readonly);

                if (that._upArrowEventHandler)
                    that._upArrowEventHandler.bind("press", function (e) {
                        e.preventDefault();
                        $(that.window.wrapper).addClass('k-animation-container');
                        that._click(that);
                    });
            }
        },
        _toggleText: function (toggle) {
            let that = this;

            that._text.toggle(toggle);
            that.element.toggle(!toggle);
        },
        _toggleHover: function (e) {
            $(e.currentTarget).toggleClass(HOVER, e.type === "mouseenter");
        },
        _click: async function (e) {
            let that = this;
            that.isSelfClick = true;
            that.clickTarget = null;
            that.isSelect = true;
            that.numberclick = that.numberclick + 1;
            const bl = that._text[0].hasAttribute("readonly");
            if (bl) {
                return;
            }
            if (!that.options.autoBind) {
                if (that.numberclick <= that.options.loadclick) {
                    that._getDataSource(that);
                }
                await that.dataSource.fetch();
                that.fetchRows(that);
            }
            if (that.options.multiple) {
                let arr = (that.value() == null) ? [] : that.value().split(",");
                let item = that.dataSource.data().map(function (x) {
                    x.IS_SELECTED = false;
                });
                for (let i = 0; i < arr.length; i++) {
                    let item = that.dataSource.get(arr[i]);
                    if (item !== undefined)
                        item.set("IS_SELECTED", true);
                }
                that.fetchRows(that);
            }
            if (!that.options.editor)
                $(that.window.wrapper).addClass('k-animation-container');
            that.window.open().center();
        },
        _getDataSource: function (that) {
            that.options.dataSource = that.options.originDataSource;
            if (Array.isArray(that.options.dataSource)) {
                that.dataSource = new kendo.data.DataSource({
                    data: that.options.dataSource,
                    schema: {
                        model: {
                            id: that.options.id,
                            fields: {
                                IS_SELECTED: { type: "boolean", defaultValue: false },
                            }
                        }
                    },
                });
                if (that.options.autoBind) {
                    that.dataSource.read();
                    that.options.page = that.page;
                    that.fetchRows(that);
                }
            }
            else {
                if (that.options.dataSource.transport) {
                    that.options.dataSource.transport = that.options.dataSource.transport;
                }
                if (that.options.dataSource.schema === undefined)
                    that.options.dataSource.schema = {};
                if (that.options.dataSource.schema.model)
                    that.options.dataSource.schema.model = that.options.dataSource.schema.model;
                else
                    that.options.dataSource.schema.model = {};

                that.options.dataSource.schema.model.id = that.options.id;

                if (that.options.dataSource.schema.model.fields)
                    that.options.dataSource.schema.model.fields = that.options.dataSource.schema.model.fields;
                else
                    that.options.dataSource.schema.model.fields = { IS_SELECTED: { type: "boolean", defaultValue: false } };

                if (that.options.dataSource.schema.data) {
                    that.options.dataSource.schema.data = that.options.dataSource.schema.data;
                }
                that.dataSource = new kendo.data.DataSource(that.options.dataSource);

                if (that.options.autoBind) {
                    that.dataSource.fetch(function () {
                        that.fetchRows(that);
                    });
                }
            }

        },
        _change: function (value, istriggerchange = false) {
            let that = this;
            let _valu = value, Record = null;
            if (that.options.multiple) {
                Record = [];
                value.split(",")
                    .map(function (x, i) {
                        if (x !== null && x !== "" && x !== undefined) {
                            Record[i] = that.dataSource.get(x);
                        }
                    });
            }
            else {
                Record = that.dataSource.get(value);
            }
            that.item = Record;
            if (Record !== undefined) {
                if (!istriggerchange) {
                    if (that._old === _valu) {
                        that._placeholder(_valu);
                        return;
                    }
                }
                if (that.options.bindControl !== undefined) {
                    if (that.options.bindControl !== null && that.options.bindControl.length !== 0) {
                        let v = that.options.bindControl;
                        for (let x in v) {
                            if (isNaN(x)) { continue; }
                            from = v[x]["from"],
                                to = v[x]["to"];
                            if (Record[from] === undefined) {
                                Record[from] = "";
                            }
                            that.options.options.model.set(to, Record[from]);
                        }
                    }
                }
                that._update(value);
                value = that._value;
                if (that._old !== value || istriggerchange) {
                    that._old = value;
                    if (that.options.bindControl === undefined) {
                        that.trigger(CHANGE, { item: Record });
                    }
                    else {
                        if (that.options.change !== undefined && typeof that.options.change === "function") {
                            that.options.change({ sender: that });
                        }
                    }
                    that.element.trigger(CHANGE);
                }
            } else {
                if (!istriggerchange) {
                    if (that._old === _valu) {
                        that._placeholder(_valu);
                        return;
                    }
                }
                if (that.options.bindControl !== undefined) {
                    if (that.options.bindControl !== null && that.options.bindControl.length !== 0) {
                        let ar = that.options.bindControl;
                        for (var n = 0; n < ar.length; n++) {
                            if (isNaN(n)) { continue; }
                            from = ar[n]["from"],
                                to = ar[n]["to"];
                            that.options.options.model.set(to, "");
                        }
                    }
                }
                that._update("");
                value = that._value;
                if (that._old !== _valu || istriggerchange) {
                    that._old = value;
                    if (that.options.bindControl === undefined) {
                        that.trigger(CHANGE);
                    }
                    else {
                        if (that.options.change !== undefined && typeof that.options.change === "function") {
                            that.options.change({ sender: that });
                        }
                    }
                    that.element.trigger(CHANGE);
                }
            }
        },
        _update: function (value) {
            let that = this,
                options = that.options,
                isNotNull;

            value = value;

            isNotNull = value !== NULL;

            if (isNotNull) {
                value = value;
            }

            that._value = value;
            that._placeholder(value);

            if (isNotNull) {
                value = value.toString();
                if (value.indexOf("e") !== -1) {
                    value = value;
                }
                value = value;
            } else {
                value = "";
            }

            that.element.val(value).attr("aria-valuenow", value);
        },
        _placeholder: function (value) {
            if (value !== "" && value !== null && value !== undefined) {
                if (this.options.templateText &&
                    this.options.templateText !== "" &&
                    this.options.templateText !== null &&
                    this.options.templateText !== undefined) {
                    let templateText = kendo.template(this.options.templateText);

                    if (this.options.multiple) {
                        let txt = "";
                        let man = value.split(",");
                        for (let i = 0; i < man.length; i++) {
                            txt += this.renderText(man[i], templateText);
                        }
                        this._text.html(txt);
                    }
                    else {
                        if (this.options.isHtml)
                            this._text.html(this.renderText(value, templateText));
                        else
                            this._text.val(this.renderText(value, templateText));
                    }
                }
                else {
                    if (this.options.multiple) {
                        this._text.html(this.renderText(value));
                    }
                    else {
                        if (this.options.isHtml)
                            this._text.html(value);
                        else
                            this._text.val(value);
                    }
                }
            }
            else {
                if (this.options.multiple) {
                    this._text.html(this.options.placeholder);
                }
                else {
                    if (this.options.isHtml)
                        this._text.html(value);
                    else
                        this._text.val(value);
                }
            }

            if (!placeholderSupported && !value) {
                if (this.options.isHtml)
                    this._text.html(this.options.placeholder);
                else
                    this._text.val(this.options.placeholder);
            }
        },
        renderText: function (v, tem) {
            let txt = ""
            if (this.options.multiple) {
                if (tem !== "" && tem !== null && tem !== undefined) {
                    let r = this.dataSource.get(v);
                    if (r !== undefined && r !== null)
                        txt = `<li class="k-button"><span unselectable="on">${tem(r)}</span></li>`;
                    else
                        txt = `<li class="k-button"><span unselectable="on">${v}</span></li>`;
                }
                else {
                    txt = `<li class="k-button"><span unselectable="on">${v}</span></li>`;
                }
            }
            else {
                if (tem !== "" && tem !== null && tem !== undefined) {
                    let r = this.dataSource.get(v);
                    if (r !== undefined && r !== null)
                        txt = tem(r);
                    else
                        txt = v;
                }
                else {
                    txt = v;
                }
            }
            return txt;
        },
        valueByUid: function (Uid) {
            let that = this;
            if (Uid !== undefined) {
                //lay dataItem theo Uid
                let dataItem = that._treeview.dataSource.getByUid(Uid);
                return dataItem;
            }
            else {
                return that._v;
            }
        },
        valueById: function (Id) {
            let that = this;
            if (Id !== undefined) {
                //lay dataItem theo Id
                let n = that._treeview.dataSource.get(Id);
                let selectNode = that._treeview.findByUid(n.uid);
                //that._treeview.trigger('select',{node: selectNode});
                //let $treeviewRootElem = $(that._treeview.element).closest("div.k-treeview");
                //$treeviewRootElem.hide();
            }
            else {
                return that._v;
            }
        },
        dropDownList: function () {
            return this._dropdown;
        },
        read: function (istriggerchange = false) {
            return new Promise((resolve, reject) => {
                this._getDataSource(this);
                this.dataSource.read().then(() => {
                    this.fetchRows(this);
                    if (istriggerchange)
                        this._change(this._value, istriggerchange);
                    else
                        this._change(this._value, istriggerchange); //this.value(this._value);
                    resolve()
                });
            });
        },
        refresh: function () {
            /*return this._treeview.dataSource.read();*/
            let o = this;
            o.dataSource.read()
                .then(function () {
                    o.fetchRows(o);
                    o.value("");
                    $(`#filter${o._uid} > .wrap > input.box_all`).prop("checked", false);
                    $(`#html${o._uid}  input.box-group`).prop("checked", false);
                });
        },
        treeview: function () {
            return this._treeview;
        },
        options: {
            name: "Select",
            //spinners: true,
            value: NULL,
            placeholder: ""
            //ArrowText: "",
        },
        events: [
            //"dataBinding",
            //"dataBound",
            //"bindDataItem",
            "onOpen",
            "onClose",
            "change",
            "ok"
        ],
        onOpen: function (e) {
            let t = this;
            if (kendo.support.mobileOS === true || $(window).width() <= 768) {
                $("#" + t._tid).css({ "transform": 'translate3d(' + (t.options.tWidth + 10) + 'px, 0, 0)' });
            }
            else {
                $("#" + t._tid).css({ "transform": 'translate3d(' + ((screen.width + t.options.tWidth) / 2) + 'px, 0, 0)' });
                //$("#" + t._tid).css({ "left": -(screen.width + t.options.tLeft) / 2 });
            }
        },
        onClose: function (e) {
            let t = this;
            $("#" + t._tid).css({ "transform": 'translate3d(' + t.options.tWidth + 'px, 0, 0)' });
        },
        _setoption: function (options) {
            let that = this;
            that.options.id = (options.id) ? options.id : that.id;
            that.options.loadclick = (options.loadclick) ? options.loadclick : 0;
            that.options.template = (options.template) ? options.template : that.template;
            that.options.isHtml = (options.isHtml) ? options.isHtml : that.options.isHtml;
            that.options.templateText = (options.templateText) ? options.templateText : that.options.template;
            that.options.width =
                (kendo.support.mobileOS === true || $(window).width() <= 768) ?
                    ($(window).width() - 21) :
                    ((options.width) ? options.width : that.width);
            that.options.height =
                (kendo.support.mobileOS === true || $(window).width() <= 768) ?
                    ($(window).height() - 50) :
                    (options.height) ? options.height : that.height;
            that.options.text = {};
            that.options.text.height = (options.text !== undefined && options.text !== null && options.text.height !== undefined && options.text.height !== null && options.text.height !== "") ? options.text.height : that.text.height;
            that.options.visible = (options.visible) ? options.visible : that.visible;
            that.options.title = (options.title) ? options.title : that.title;
            that.options.modal = (options.modal) ? options.modal : that.modal;
            that.options.resizable = (options.resizable) ? options.resizable : that.resizable;
            that.options.actions = (options.actions) ? options.actions : that.actions;
            that.options.editor = (options.editor) ? options.editor : that.editor;
            that.options.dataSource = (options.dataSource) ? options.dataSource : that.dataSource;
            that.options.originDataSource = (options.dataSource) ? options.dataSource : that.dataSource;
            if (options.filterArr) {
                that.options.filterArr = options.filterArr;
            }
            else {
                that.filterArr.push(that.options.id);
                that.options.filterArr = that.filterArr;
            }

            that.options.page = (options.page) ? options.page : that.page;
            if (options.page) {
                that.options.page.size = (options.page.size) ? options.page.size : that.page.size;
            }
            that.options.autoBind = (options.autoBind !== undefined && options.autoBind !== null) ? options.autoBind : that.autoBind;
            that.options.multiple = (options.multiple !== undefined && options.multiple !== null) ? options.multiple : that.multiple;
            that.options.group = {};
            that.options.group.id = (options.group !== undefined && options.group !== null && options.group.id !== undefined && options.group.id !== null && options.group.id !== "") ? options.group.id : that.group.id;
            that.options.group.name = (options.group !== undefined && options.group !== null && options.group.name !== undefined && options.group.name !== null && options.group.name !== "") ? options.group.name : that.group.name;
            that.options.isOK = (options.isOK) ? options.isOK : that.isOK;
            that.options.ok = (options.ok) ? options.ok : that.ok;
            that.options.isCancel = (options.isCancel) ? options.isCancel : that.isCancel;
        },
        setData: function (data) {
            let that = this;
            if (Array.isArray(data)) {
                that.options.dataSource = data;
                that.dataSource = new kendo.data.DataSource({
                    data: that.options.dataSource,
                    schema: {
                        model: {
                            id: that.options.id,
                            fields: {
                                IS_SELECTED: { type: "boolean", defaultValue: false },
                            }
                        }
                    },
                });
                that.dataSource.read().then(function () {
                    that.fetchRows(that);
                });
            }
        },
        xeq: (v1, v2, epsilon = 0.001) => { return Math.abs(v1 - v2) <= epsilon },

    });
    ui.plugin(Select);

    /*--------------- box ----------------*/
    var Choose = Widget.extend({
        _uid: null,
        _pid: null,
        id: "",
        template: "",
        window: null,
        _dropdown: null,
        ns: ".kendoChoose",
        width: 600,
        height: 400,
        title: "",
        visible: false,
        modal: true,
        resizable: false,
        actions: ["close"],
        dataSource: new kendo.data.DataSource({ data: [] }),
        html: null,
        page: { rows: 0, size: 100, count: 0, num: 1 },
        filterArr: [],
        autoBind: true,
        multiple: false,
        group: { id: null, name: null },

        init: function (element, options) {
            var that = this;

            kendo.ui.Widget.fn.init.call(that, element, options);

            that._uid = new Date().getTime();
            that._wid = `window${that._uid}`;
            that._setoption(options);
            options = that.options;

            element = that.element
                .on("focusout" + that.ns, proxy(that._focusout, that))
                .attr("role", "spinbutton");

            options.placeholder = options.placeholder || element.attr("placeholder") || "";
            that._reset();
            that._createpop();
            that._wrapper();
            that._input();
            that._getDataSource(that);

            if (!kendo.support.mobileOS) {
                that._text.on("click" + that.ns, proxy(that._click, that));
            } else {
                that._text.on(TOUCHEND + that.ns + " " + FOCUS + that.ns, function (e) {
                    that._toggleText(true);
                    //if (e.type === FOCUS) {
                    //    element.focus();
                    //}
                    that._click(that);
                });
            }
            value = options.value;
            that.value(value !== NULL ? value : element.val());
            disabled = element.is("[disabled]");
            if (disabled) {
                that.enable(false);
            } else {
                that.readonly(element.is("[readonly]"));
            }
            kendo.notify(that);

        },
        _reset: function () {
            var that = this,
                element = that.element,
                formId = element.attr("form"),
                form = formId ? $("#" + formId) : element.closest("form");

            if (form[0]) {
                that._resetHandler = function () {
                    setTimeout(function () {
                        that.value(element[0].value);
                    });
                };

                that._form = form.on("reset", that._resetHandler);
            }
        },
        _createpop: function () {
            var that = this;
            $(`<div id="${that._wid}">
                    <div id="filter${that._uid}" class='filter' style="position:relative;height:40px;box-sizing: border-box;">
                        <div class='wrap'>
                            ${(that.options.multiple) ? `<input class="box_all" type="checkbox" style="padding: 0;margin: 0;display: inline-block;width: 14px;" />` : ``}
                            <input id='search${that._uid}' type='search' placeholder='Type to search...' style="line-height: 20px;">
                            <span data-clear-input>&times;</span>
                            <a class='search-button'><span class='k-icon k-i-search'></span></a>
                        </div>
                    </div>
                    <ul id='html${that._uid}' class='list-ul' style="position:relative;">
                        <script id='template${that._uid}' type='text/x-kendo-template'>
                            <li data-prkey='#= ${that.options.id} #' data-uid='#= uid #' class="li-row">
                                ${(that.options.multiple) ? `<input data-id='#= ${that.options.id}#' #= IS_SELECTED ? "checked=checked" : "" # class="box" type="checkbox" /> ${that.options.template}` : `${that.options.template}`}
                            </li>
                        </script>
                    </ul>
                    <div id='footer${that._uid}' class='load-button' style="position:relative;box-sizing: border-box;height:35px;padding: 5px 15px;bottom: 0;line-height: 23px;">
                        <span id='page${that._uid}' class='km-text pull-left'></span>
                    </div>
              </div>`).insertBefore(that.element);
            that.html = kendo.template($("#template" + that._uid).html());

            $(`#html${that._uid}`).height(that.options.height - $(`#filter${that._uid}`).outerHeight() - $(`#footer${that._uid}`).outerHeight());

            $(`#html${that._uid}`)
                .unbind()
                .scroll({ t: that }, function (event) {
                    var that = event.data.t;
                    var position = $(`#html${that._uid}`).scrollTop();
                    var bottom = $(`#html${that._uid}`).prop('scrollHeight') - $(`#html${that._uid}`).height();

                    if (that.xeq(bottom, position, 10)) {
                        that.fetchRows(that, "scroll");
                    }
                    $("#html" + that._uid).scrollTop(position);
                });
            if (!that.options.multiple) {
                $(document)
                    .off("click", `#html${that._uid} li`)
                    .on("click", `#html${that._uid} li`, function (e) {
                        var pr_key = $(e.currentTarget).data("prkey");
                        that._change(pr_key);
                        that.window.close();
                    });
            }
            else {
                $(document)
                    .off("change", `#html${that._uid} li > input.box`)
                    .on("change", `#html${that._uid} li > input.box`,
                        function (ele) {
                            let id = $(ele.currentTarget).data("id");
                            let item = that.dataSource.get(id);
                            if (ele.currentTarget.checked) {
                                item.set("IS_SELECTED", true);

                            } else {
                                item.set("IS_SELECTED", false);
                            }
                            let sr = that.dataSource.data().filter(x => x.IS_SELECTED === true);
                            let ar = sr.map(x => x[that.options.id])
                            that._change(ar.join(","));
                        });
                $(document)
                    .off("change", `#filter${that._uid} > .wrap > input.box_all`)
                    .on("change", `#filter${that._uid} > .wrap > input.box_all`,
                        function (ele) {
                            if (ele.target.checked) {
                                $(`#html${that._uid} li > input.box`).prop("checked", true);
                            } else {
                                $(`#html${that._uid} li > input.box`).prop("checked", false);
                            }
                            $(`#html${that._uid} li > input.box`).change();
                        });

                //$(`#btn_choose${that._uid}`)
                //    .unbind()
                //    .click(function () {
                //        let sr = that.dataSource.data().filter(x => x.IS_SELECTED === true);
                //        let ar = sr.map(x => x[that.options.id])
                //        that._change(ar.join(","));
                //        that.window.close();
                //    });
            }
            $(`#search${that._uid}`)
                .unbind()
                .change(function () {
                    that.fetchRows(that);
                });
        },
        _creategroup: function (that, dt) {
            let ar = [];
            if (that.options.group.id !== null && that.options.group.id !== undefined && that.options.group.id !== "") {
                //let dt = that.dataSource.data();
                ar = dt.map(item => {
                    const c = {};
                    c[that.options.group.id] = item[that.options.group.id];
                    c[that.options.group.name] = item[that.options.group.name];
                    return c;
                });
                ar = ar.map(e => e[that.options.group.id])
                    .map((e, i, final) => final.indexOf(e) === i && i)
                    .filter(e => ar[e]).map(e => ar[e]);

                let str = "";
                ar.map(
                    function (u) {
                        let rows = dt.filter(x => x[that.options.group.id] === u[that.options.group.id])
                        let li = kendo.render(that.html, rows);
                        str += `<li data-group='${u[that.options.group.id]}' class="li-group">
                                    <a class="a-group">${(that.options.group.name !== null && that.options.group.name !== undefined && that.options.group.name !== "") ? `${u[that.options.group.name]}` : `${u[that.options.group.id]}`}</a>
                                    <ul class="ul-group">${li}</ul>
                                </li>`;
                    }
                );
                const renderhtml = `<li data-prkey='' data-uid='' class="li-row">...</li>` + str;
                $(`#html${that._uid}`).html(str);
            }
        },
        _wrapper: function () {
            var that = this,
                element = that.element,
                DOMElement = element[0],
                wrapper;

            wrapper = element.parents(".k-selectbox");

            if (!wrapper.is("span.k-selectbox")) {
                wrapper = element.hide().wrap('<span class="k-selectbox-wrap k-state-default" />').parent();
                wrapper = wrapper.wrap("<span/>").parent();
            }

            wrapper[0].style.cssText = DOMElement.style.cssText;
            DOMElement.style.width = "";
            that.wrapper = wrapper.addClass("k-widget k-selectbox")
                .addClass(DOMElement.className)
                .css("display", "none");

            that._inputWrapper = $(wrapper[0].firstChild);
        },
        _input: function () {
            var that = this,
                CLASSNAME = "k-formatted-value",
                element = that.element.addClass(INPUT).show()[0],
                accessKey = element.accessKey,
                wrapper = that.wrapper,
                text;

            text = wrapper.find(POINT + CLASSNAME);

            if (!text[0]) {
                text = $('<input type="text"/>').insertBefore(element).addClass(CLASSNAME);
            }

            try {
                element.setAttribute("type", "text");
            } catch (e) {
                element.type = "text";
            }

            text[0].tabIndex = element.tabIndex;
            text[0].style.cssText = element.style.cssText;
            text.prop("placeholder", that.options.placeholder);

            if (accessKey) {
                text.attr("accesskey", accessKey);
                element.accessKey = "";
            }

            that._text = text.addClass(element.className);
        },
        fetchRows: function (that, action) {
            let data = that.dataSource.data();
            let value = $(`#search${that._uid}`).val();
            if (that.options.filterArr && value !== "" && value !== null && value !== undefined) {
                let filters = [];
                that.options.filterArr.map(function (a, b) { filters.push({ field: a, operator: "contains", value: value }); });
                that.dataSource.filter({ logic: "or", filters: filters });
                data = that.dataSource.view();
            }
            that.options.page.count = (data.length % that.options.page.size === 0) ? (data.length / that.options.page.size) : (Math.floor(data.length / that.options.page.size) + 1);

            if (action === "scroll") {
                if (that.options.page.rows < data.length) {
                    if (data.length < that.options.page.size) {
                        that.options.page.num = that.options.page.num;
                    }
                    else {
                        that.options.page.num = that.options.page.num + 1;
                    }
                }
                else if (that.options.page.rows === data.length)
                    that.options.page.num = that.options.page.num;
                else
                    that.options.page.num = 1;
            }
            else {
                that.options.page.num = that.options.page.num;
            }

            if (that.options.page.num < that.options.page.count) {
                that.options.page.rows = that.options.page.size * that.options.page.num;
            }
            else if (that.options.page.num === that.options.page.count) {
                that.options.page.rows = data.length;
            }
            var Arr = data.filter(function (a, b) { return (b <= that.options.page.rows - 1); });
            if (that.options.group !== null && that.options.group !== undefined &&
                that.options.group.id !== null && that.options.group.id !== undefined && that.options.group.id !== "")
                that._creategroup(that, Arr);
            else
                $("#html" + that._uid).html(kendo.render(that.html, Arr));
            $("#page" + that._uid).html(that.options.page.rows + ' of ' + data.length + " items");
        },
        value: function (value) {
            var that = this, adjusted;

            if (value === undefined) {
                return that._value;
            }

            that._update(value);
            that._old = that._value;
        },
        readonly: function (readonly) {
            this._editable({
                readonly: readonly === undefined ? true : readonly,
                disable: false
            });
        },
        enable: function (disable) {
            this._editable({
                readonly: false,
                disable: disable === undefined ? true : disable,
            });
        },
        _editable: function (options) {
            var that = this,
                element = that.element,
                disable = options.disable,
                readonly = options.readonly,
                text = that._text.add(element),
                wrapper = that._inputWrapper.off(HOVEREVENTS);

            that._toggleText(true);

            //that._upArrowEventHandler.unbind("press");
            element.off("keydown" + that.ns).off("keypress" + that.ns);

            if (!readonly && !disable) {
                wrapper
                    .addClass(DEFAULT)
                    .removeClass(STATEDISABLED)
                    .on(HOVEREVENTS, that._toggleHover);

                text.removeAttr(DISABLED)
                    .removeAttr(READONLY)
                    .attr(ARIA_DISABLED, false)
                    .attr(ARIA_READONLY, false);

                //that._upArrowEventHandler.bind("press", function (e) {
                //    e.preventDefault();
                //    that.openWindow();
                //    $("#" + that.options.modal_id).center(false);
                //    $("#" + that.options.modal_id).css({ "left": "0" });
                //    that.trigger("filterData");
                //    if (that._gridList) { that._gridList.refresh(); }
                //});
                //that.element
                //    .on("keydown" + that.ns, proxy(that._keydown, that))
                //    .on("keypress" + that.ns, proxy(that._keypress, that));
            } else {
                wrapper
                    .addClass(disable ? STATEDISABLED : DEFAULT)
                    .removeClass(disable ? DEFAULT : STATEDISABLED);

                text.attr(DISABLED, disable)
                    .attr(READONLY, readonly)
                    .attr(ARIA_DISABLED, disable)
                    .attr(ARIA_READONLY, readonly);

                //that._upArrowEventHandler.bind("press", function (e) {
                //    e.preventDefault();
                //    that.openWindow();
                //    $("#" + that.options.modal_id).center(false);
                //    $("#" + that.options.modal_id).css({ "left": "0" });
                //    that.trigger("filterData");
                //    if (that._gridList) { that._gridList.refresh(); }
                //});
            }
            //if (that.options.disabled || that.options.readonly) {
            //    $(that._upArrow).css({
            //        "cursor": "not-allowed",
            //        "pointer-events": "none"
            //    });
            //}
            //else {
            //    $(that._upArrow).css({
            //        "cursor": "pointer",
            //        "pointer-events": "auto"
            //    });
            //}
        },
        _toggleText: function (toggle) {
            var that = this;

            that._text.toggle(toggle);
            that.element.toggle(!toggle);
        },
        _toggleHover: function (e) {
            $(e.currentTarget).toggleClass(HOVER, e.type === "mouseenter");
        },
        _click: function (e) {
            var that = this;

            if (!that.options.autoBind) {
                that.dataSource.fetch(function () {
                    that.fetchRows(that);
                });
            }
            that.window.open().center();
        },
        _getDataSource: function (that) {
            if (Array.isArray(that.options.dataSource)) {
                that.dataSource = new kendo.data.DataSource({
                    data: that.options.dataSource,
                    schema: {
                        model: {
                            id: that.options.id,
                            fields: {
                                IS_SELECTED: { type: "boolean", defaultValue: false },
                            }
                        }
                    },
                });
                if (that.options.autoBind) {
                    that.dataSource.read();
                    that.options.page = that.page;
                    that.fetchRows(that);
                }
            }
            else {
                if (that.options.dataSource.transport) {
                    that.options.dataSource.transport = that.options.dataSource.transport;
                }
                if (that.options.dataSource.schema === undefined)
                    that.options.dataSource.schema = {};
                if (that.options.dataSource.schema.model)
                    that.options.dataSource.schema.model = that.options.dataSource.schema.model;
                else
                    that.options.dataSource.schema.model = {};

                that.options.dataSource.schema.model.id = that.options.id;

                if (that.options.dataSource.schema.model.fields)
                    that.options.dataSource.schema.model.fields = that.options.dataSource.schema.model.fields;
                else
                    that.options.dataSource.schema.model.fields = { IS_SELECTED: { type: "boolean", defaultValue: false } };

                if (that.options.dataSource.schema.data) {
                    that.options.dataSource.schema.data = that.options.dataSource.schema.data;
                }
                that.dataSource = new kendo.data.DataSource(that.options.dataSource);

                if (that.options.autoBind) {
                    that.dataSource.fetch(function () {
                        that.fetchRows(that);
                    });
                }
            }

        },
        _change: function (value) {
            var that = this;
            var _valu = value, Record = null;
            if (that.options.multiple) {
                Record = [];
                value.split(",")
                    .map(function (x, i) {
                        if (x !== null && x !== "" && x !== undefined) {
                            Record[i] = that.dataSource.get(x);
                        }
                    });
            }
            else {
                Record = that.dataSource.get(value);
            }
            that.item = Record;
            if (Record !== undefined) {
                if (that._old === _valu) { return; }
                if (that.options.bindControl !== undefined) {
                    if (that.options.bindControl !== null && that.options.bindControl.length !== 0) {
                        var v = that.options.bindControl;
                        for (var x in v) {
                            if (isNaN(x)) { continue; }
                            from = v[x]["from"],
                                to = v[x]["to"];
                            if (Record[from] === undefined) {
                                Record[from] = "";
                            }
                            that.options.options.model.set(to, Record[from]);
                        }
                    }
                }
                that._update(value);
                value = that._value;
                if (that._old !== value) {
                    that._old = value;
                    if (that.options.bindControl === undefined) {
                        that.trigger(CHANGE, { item: Record });
                    }
                    else {
                        if (that.options.change !== undefined && typeof that.options.change === "function") {
                            that.options.change({ sender: that });
                        }
                    }
                    that.element.trigger(CHANGE);
                }
            } else {
                if (that._old === _valu) { return; }
                if (that.options.bindControl !== undefined) {
                    if (that.options.bindControl !== null && that.options.bindControl.length !== 0) {
                        var ar = that.options.bindControl;
                        for (var n = 0; n < ar.length; n++) {
                            if (isNaN(n)) { continue; }
                            from = ar[n]["from"],
                                to = ar[n]["to"];
                            that.options.options.model.set(to, "");
                        }
                    }
                }
                that._update("");
                value = that._value;
                if (that._old !== _valu) {
                    that._old = value;
                    if (that.options.bindControl === undefined) {
                        that.trigger(CHANGE);
                    }
                    else {
                        if (that.options.change !== undefined && typeof that.options.change === "function") {
                            that.options.change({ sender: that });
                        }
                    }
                    that.element.trigger(CHANGE);
                }
            }
        },
        _update: function (value) {
            var that = this,
                options = that.options,
                isNotNull;

            value = value;

            isNotNull = value !== NULL;

            if (isNotNull) {
                value = value;
            }

            that._value = value;
            that._placeholder(value);

            if (isNotNull) {
                value = value.toString();
                if (value.indexOf("e") !== -1) {
                    value = value;
                }
                value = value;
            } else {
                value = "";
            }

            that.element.val(value).attr("aria-valuenow", value);
        },
        _placeholder: function (value) {
            if (this.options.template &&
                this.options.template !== "" &&
                this.options.template !== null &&
                this.options.template !== undefined) {

                let template = kendo.template(this.options.template);
                let Record = null;
                //if (this.options.multiple && value !== "") {
                //    Record = [];
                //    let ar = value.split(",");
                //    for (let i = 0; i < ar.length; i++) {
                //        if (ar[i] !== null && ar[i] !== "" && ar[i] !== undefined) {
                //            Record[i] = this.dataSource.get(ar[i]);
                //        }
                //    }
                //}
                //else {
                //    Record = this.dataSource.get(value);
                //}
                Record = this.dataSource.get(value);
                if (Record !== undefined && Record !== null) {
                    //if (this.options.multiple) {
                    //    let txt = Record.map(x => template(x)).join(", ");
                    //    this._text.val(txt);
                    //}
                    //else {
                    //    this._text.val(template(Record));
                    //}
                    this._text.val(template(Record));
                }
                else {
                    this._text.val(value);
                }
            }
            else {
                this._text.val(value);
            }

            if (!placeholderSupported && !value) {
                this._text.val(this.options.placeholder);
            }
        },
        valueByUid: function (Uid) {
            var that = this;
            if (Uid !== undefined) {
                //lay dataItem theo Uid
                var dataItem = that._treeview.dataSource.getByUid(Uid);
                return dataItem;
            }
            else {
                return that._v;
            }
        },
        valueById: function (Id) {
            var that = this;
            if (Id !== undefined) {
                //lay dataItem theo Id
                var n = that._treeview.dataSource.get(Id);
                var selectNode = that._treeview.findByUid(n.uid);
                //that._treeview.trigger('select',{node: selectNode});
                //var $treeviewRootElem = $(that._treeview.element).closest("div.k-treeview");
                //$treeviewRootElem.hide();
            }
            else {
                return that._v;
            }
        },
        dropDownList: function () {
            return this._dropdown;
        },
        refresh: function () {
            //return this._treeview.dataSource.read();
            let o = this;
            o.dataSource.read()
                .then(function () {
                    o.fetchRows(o);
                    o.value("");
                    $(`#filter${o._uid} > .wrap > input.box_all`).prop("checked", false);
                });
        },
        treeview: function () {
            return this._treeview;
        },
        options: {
            name: "Choose",
            //spinners: true,
            value: NULL,
            placeholder: ""
            //ArrowText: "",
        },
        events: [
            //"dataBinding",
            //"dataBound",
            //"bindDataItem",
            "onOpen",
            "onClose",
            "change"
        ],
        onOpen: function (e) {
            var t = this;
            if (kendo.support.mobileOS === true || $(window).width() <= 768) {
                $("#" + t._tid).css({ "transform": 'translate3d(' + (t.options.tWidth + 10) + 'px, 0, 0)' });
            }
            else {
                $("#" + t._tid).css({ "transform": 'translate3d(' + ((screen.width + t.options.tWidth) / 2) + 'px, 0, 0)' });
                //$("#" + t._tid).css({ "left": -(screen.width + t.options.tLeft) / 2 });
            }
        },
        onClose: function (e) {
            var t = this;
            $("#" + t._tid).css({ "transform": 'translate3d(' + t.options.tWidth + 'px, 0, 0)' });
        },
        _setoption: function (options) {
            var that = this;
            that.options.id = (options.id) ? options.id : that.id;
            that.options.template = (options.template) ? options.template : that.template;
            that.options.width =
                (kendo.support.mobileOS === true || $(window).width() <= 768) ?
                    ($(window).width() - 21) :
                    ((options.width) ? options.width : that.width);
            that.options.height =
                (kendo.support.mobileOS === true || $(window).width() <= 768) ?
                    ($(window).height() - 50) :
                    (options.height) ? options.height : that.height;
            that.options.visible = (options.visible) ? options.visible : that.visible;
            that.options.title = (options.title) ? options.title : that.title;
            that.options.modal = (options.modal) ? options.modal : that.modal;
            that.options.resizable = (options.resizable) ? options.resizable : that.resizable;
            that.options.actions = (options.actions) ? options.actions : that.actions;
            that.options.dataSource = (options.dataSource) ? options.dataSource : that.dataSource;
            if (options.filterArr) {
                that.options.filterArr = options.filterArr;
            }
            else {
                that.filterArr.push(that.options.id);
                that.options.filterArr = that.filterArr;
            }

            that.options.page = (options.page) ? options.page : that.page;
            if (options.page) {
                that.options.page.size = (options.page.size) ? options.page.size : that.page.size;
            }
            that.options.autoBind = (options.autoBind !== undefined && options.autoBind !== null) ? options.autoBind : that.autoBind;
            that.options.multiple = (options.multiple !== undefined && options.multiple !== null) ? options.multiple : that.multiple;
        },
        setData: function (data) {
            var that = this;
            if (Array.isArray(data)) {
                that.options.dataSource = data;
                that.dataSource = new kendo.data.DataSource({
                    data: that.options.dataSource,
                    schema: {
                        model: {
                            id: that.options.id,
                            fields: {
                                IS_SELECTED: { type: "boolean", defaultValue: false },
                            }
                        }
                    },
                });
                that.dataSource.read();
                that.fetchRows(that);
            }

        },
        xeq: (v1, v2, epsilon = 0.001) => { return Math.abs(v1 - v2) <= epsilon },

    });
    ui.plugin(Choose);

})(window.kendo, window.kendo.jQuery);

(function ($) {
    "use strict";
    $.fn.extend({
        loading: function (isloading, options) {
            var defaults = {
                msg: "Loading...",
                img: "data:image/gif;base64,R0lGODlhEAAQALMMAKqooJGOhp2bk7e1rZ2bkre1rJCPhqqon8PBudDOxXd1bISCef///wAAAAAAAAAAACH/C05FVFNDQVBFMi4wAwEAAAAh+QQFAAAMACwAAAAAEAAQAAAET5DJyYyhmAZ7sxQEs1nMsmACGJKmSaVEOLXnK1PuBADepCiMg/DQ+/2GRI8RKOxJfpTCIJNIYArS6aRajWYZCASDa41Ow+Fx2YMWOyfpTAQAIfkEBQAADAAsAAAAABAAEAAABE6QyckEoZgKe7MEQMUxhoEd6FFdQWlOqTq15SlT9VQM3rQsjMKO5/n9hANixgjc9SQ/CgKRUSgw0ynFapVmGYkEg3v1gsPibg8tfk7CnggAIfkEBQAADAAsAAAAABAAEAAABE2QycnOoZjaA/IsRWV1goCBoMiUJTW8A0XMBPZmM4Ug3hQEjN2uZygahDyP0RBMEpmTRCKzWGCkUkq1SsFOFQrG1tr9gsPc3jnco4A9EQAh+QQFAAAMACwAAAAAEAAQAAAETpDJyUqhmFqbJ0LMIA7McWDfF5LmAVApOLUvLFMmlSTdJAiM3a73+wl5HYKSEET2lBSFIhMIYKRSimFriGIZiwWD2/WCw+Jt7xxeU9qZCAAh+QQFAAAMACwAAAAAEAAQAAAETZDJyRCimFqbZ0rVxgwF9n3hSJbeSQ2rCWIkpSjddBzMfee7nQ/XCfJ+OQYAQFksMgQBxumkEKLSCfVpMDCugqyW2w18xZmuwZycdDsRACH5BAUAAAwALAAAAAAQABAAAARNkMnJUqKYWpunUtXGIAj2feFIlt5JrWybkdSydNNQMLaND7pC79YBFnY+HENHMRgyhwPGaQhQotGm00oQMLBSLYPQ9QIASrLAq5x0OxEAIfkEBQAADAAsAAAAABAAEAAABE2QycmUopham+da1cYkCfZ94UiW3kmtbJuRlGF0E4Iwto3rut6tA9wFAjiJjkIgZAYDTLNJgUIpgqyAcTgwCuACJssAdL3gpLmbpLAzEQA7",
                isLoading: true,
            };
            var opts = $.extend({}, defaults, { isLoading: isloading }, options);
            return this.each(function (opts) {
                var sel = $(this);
                var op = opts;
                var sid = "#" + sel.attr("id");
                if (sel.length != 0) {
                    if (op.isLoading == true) showLoading(sel, op); else hideLoading(sel);
                    $(window).resize({ o: op }, function (e) {
                        if ($(sid + " > .mask").length != 0) { showLoading(sel, o); }
                    });
                }
            }, [opts]);

            function showLoading(sel, op) {
                var sid = "#" + sel.attr("id"), zIn = (isNaN(sel.css('z-index')) == true) ? 10 : sel.css('z-index') + 10;
                var top = (op.top != undefined) ? op.top : sel.offset().top;
                var left = (op.left != undefined) ? op.left : sel.offset().left;
                if ($(sid + " > .mask").length == 0) {
                    var maskCss = "position: absolute;background: rgba(204, 204, 204, 1); z-index:0; width:0; height:0;";
                    var masksty = "position: absolute!important;overflow: hidden;padding: 2px; border: 1px solid; border-color: #bfbfbf; background: #fdfdfd;";
                    var instyle = "padding: 5px 10px 5px 25px; background-image: url(" + op.img + "); background-repeat: no-repeat; background-position: 5px center; cursor: wait; border: 1px solid #d0d0d0;font: normal 11px Helvetica Neue,Arial,sans-serif;";
                    var ele = "<div class='mask' style='" + maskCss + "'>" +
                        "<div class='loading' style='" + masksty + "'><div style='" + instyle + "' >" + op.msg + "</div></div>" +
                        "</div>";
                    sel.append(ele);
                }
                $(sid + " > .mask").css({
                    "width": sel.width(),
                    "height": sel.height(),
                    "top": top,
                    "left": left,
                    "z-index": zIn
                });
                $(sid + " > .mask > .loading").css({
                    "top": (((sel.height() - $(sid + " > .mask > .loading").outerHeight()) / 2) + sel.scrollTop() + "px"),
                    "left": (((sel.width() - $(sid + " > .mask > .loading").outerWidth()) / 2) + sel.scrollLeft() + "px")
                });
            }

            function hideLoading(sel) {
                var sid = "#" + sel.attr("id"); if ($(sid + " > .mask").length != 0) $(sid + " > .mask").remove();
            }
        },
    });
})(jQuery);
