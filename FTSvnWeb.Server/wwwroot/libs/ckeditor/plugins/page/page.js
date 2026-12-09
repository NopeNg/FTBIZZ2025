CKEDITOR.dialog.add('pageDialog', function (editor) {
    return {
        title: 'page & paragraph',
        minWidth: 400,
        minHeight: 200,

        contents: [
            {
                id: 'tab-paragraph',
                label: 'Paragraph',
                elements: [
					{
					    type: 'text',
					    id: 'text-indent',
					    label: 'Thụt đầu dòng (cm)',
					    validate: CKEDITOR.dialog.validate.notEmpty("Culture field cannot be empty."),
					    setup: function (element) {
					        var v = element.getStyle("text-indent").replace(/[^-*\d.]/g, "");
					        v = (v == "") ? 1.27 : v;
					        this.setValue(v);
					    },
					    commit: function (element) {
					        element.setStyle("text-indent", this.getValue() + "cm");
					    }
					},
				]
            },
            {
                id: 'tab-page',
                label: 'Page',
                elements: [
                    {
                        type: "vbox",
                        id: "txtCols",
                        widths: [null, null],
                        styles: ["vertical-align:top"],
                        commit: function () {
                            var WS = editor.document.getById("WordSection1");
                            c = this.getDialog();
                            t = c.getContentElement("tab-page", "txtTop").getValue();
                            r = c.getContentElement("tab-page", "txtRight").getValue();
                            b = c.getContentElement("tab-page", "txtBottom").getValue();
                            l = c.getContentElement("tab-page", "txtLeft").getValue();
                            if (WS != null && WS != undefined) { WS.setStyle("margin", t + " " + r + " " + b + " " + l); }
                            else {
                                var al = editor.getData();
                                $(al).wrap("<div id='WordSection1' class=WordSection1></div>");
                                editor.document.getBody().setHtml("<div id='WordSection1' class=WordSection1>" + al + "</div>");
                                WS = editor.document.getById("WordSection1");
                                WS.setStyle("margin", t + " " + r + " " + b + " " + l);
                            }
                        },
                        children: [
							{
							    type: "vbox",
							    padding: "0 0 0 70px",
							    children: [
									{
									    type: "text",
									    id: "txtTop",
									    "default": 1,
									    label: 'Lề trên',
									    required: !0,
									    controlStyle: "width:5em",
									    //validate: r(a.lang.table.invalidCols),
									    setup: function (e) {
									        var el = editor.document.getById("WordSection1");
									        if (el == null || el == undefined) { this.setValue("2.54cm"); }
									        else { this.setValue(el.getStyle("margin-top")); }
									    }
									}
								]
							},
							{
							    type: "hbox",
							    padding: 0,
							    children: [
									{
									    type: "text",
									    style: "width: 50%;",
									    id: "txtLeft",
									    "default": 4,
									    label: "Lề trái",
									    required: !0,
									    controlStyle: "width:5em",
									    //validate: r(a.lang.table.invalidRows),
									    setup: function (e) {
									        var el = editor.document.getById("WordSection1");
									        if (el == null || el == undefined) { this.setValue("2.54cm"); }
									        else { this.setValue(el.getStyle("margin-left")); }
									    }
									},
									{
									    type: "text",
									    style: "width: 50%; margin-left: -60px;",
									    id: "txtRight",
									    "default": 2,
									    label: 'Lề phải',
									    required: !0,
									    controlStyle: "width:5em",
									    //validate: r(a.lang.table.invalidCols),
									    setup: function (e) {
									        var el = editor.document.getById("WordSection1");
									        if (el == null || el == undefined) { this.setValue("2.54cm"); }
									        else { this.setValue(el.getStyle("margin-right")); }
									    }
									}
								]
							},
							{
							    type: "vbox",
							    padding: "0 0 0 70px",
							    children: [
									{
									    type: "text",
									    id: "txtBottom",
									    "default": 3,
									    label: 'Lề dưới',
									    required: !0,
									    controlStyle: "width:5em",
									    //validate: r(a.lang.table.invalidCols),
									    setup: function (e) {
									        var el = editor.document.getById("WordSection1");
									        if (el == null || el == undefined) { this.setValue("2.54cm"); }
									        else { this.setValue(el.getStyle("margin-bottom")); }
									    }
									}
								]
							}
						]
                    }
                ]
            },
		],

        onShow: function () {
            var selection = editor.getSelection();
            var element = selection.getStartElement();

            if (element)
                element = element.getAscendant({ div: 1, p: 1 }, true);

            if (!element || (element.getName() != 'p' && element.getName() != 'div')) {
                element = editor.document.createElement(element.getName());
                this.insertMode = true;
            }
            else
                this.insertMode = false;

            this.element = element;
            if (!this.insertMode)
                this.setupContent(this.element);
        },

        onOk: function () {
            var dialog = this;
            var page = this.element;
            this.commitContent(page);

            if (this.insertMode)
                editor.insertElement(page);
        }
    };
});