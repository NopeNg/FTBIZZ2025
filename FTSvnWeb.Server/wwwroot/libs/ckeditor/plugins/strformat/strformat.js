CKEDITOR.dialog.add( 'strformatDialog', function( editor ) {
	return {
        title: 'Kiểu dữ liệu',
        minWidth: 400,
        minHeight: 150,

        contents: [
            {
                id: 'tab-basic',
                label: 'Basic Settings',
                elements: [
                    {
                        type: 'html',
                        id:"codehtml",
						html: '<label id="code">Tên cột dữ liệu</label>',
						setup: function( element ) {
                              var document = this.getDialog().getElement().getDocument();
                              var text = $(element.$).data("text");
                              /*element.getHtml()*/
                              var el = document.getById( 'code' );
								if (el)
								    el.setHtml("["+ text +"]");
                        }
                    },
                    {
                        type: "hbox",
                        id:"field-format",
                        children: [
					        {
                                id: "datetime-format",
                                type: "select",
                                label: "Kiểu dữ liệu thời gian",
                                "default": "",
                                items: [
							        ["Không thiết lập", ""],
							        ["dd", "dd"],
							        ["MM", "MM"],
							        ["yyyy", "yyyy"],
                                    ["dd/MM/yyyy", "dd/MM/yyyy"],
							        ["dd-MM-yyyy", "dd-MM-yyyy"],
							        ["d/M/yyyy", "d/M/yyyy"],
							        ["d-M-yyyy", "d-M-yyyy"],
							        ["M/d/yyyy", "M/d/yyyy"],
							        ["MM/dd/yyyy", "MM/dd/yyyy"],
							        ["yyyy-MM-dd", "yyyy-MM-dd"],
							        ["dd/MM/yyyy h:mm tt", "dd/MM/yyyy h:mm tt"],
							        ["dd-MM-yyyy h:mm tt", "dd-MM-yyyy h:mm tt"],
							        ["dd/MM/yyyy HH:mm:ss", "dd/MM/yyyy HH:mm:ss"],
							        ["dd-MM-yyyy HH:mm:ss", "dd-MM-yyyy HH:mm:ss"],
							        ["yyyy-MM-dd HH:mm:ss","yyyy-MM-dd HH:mm:ss"],
                                ],
                                onChange: function() {
                                    var c = this.getDialog();
							        var b = c.getContentElement("tab-basic", "data-format").setValue(this.getValue());
                                },
                                setup: function(f) {
                                    var cur = f.getAttribute("data-format");
                                    if(cur != null && cur != "" && cur != undefined)
                                        for(var c in this.items){ if(this.items[c][1]== cur){ this.setValue(cur, 1); break;} }
                                    else
                                        this.setValue("", 1);
                                }
                            },
                            {
                                id:"number-format",
                                type: "select",
                                label: "Kiểu dữ liệu số",
                                "default": "",
                                items: [
							        ["Không thiết lập", ""],
                                    ["#,#", "#,#"],
                                    ["#,#.#", "#,#.#"],
                                    ["#,#.##", "#,#.##"],
                                    ["#,#.###", "#,#.###"],
                                    ["#,#.####", "#,#.####"],
                                    ["#,#.#####", "#,#.#####"],
							        ["#,#.######", "#,#.######"]
                                ],
                                setup: function(f) {
                                    var cur = f.getAttribute("data-format");
                                    if(cur != null && cur != "" && cur != undefined)
                                        for(var c in this.items){ if(this.items[c][1]== cur){ this.setValue(cur, 1); break;} }
                                    else
                                        this.setValue("", 1);
                                },
                                onChange: function() {
                                    c = this.getDialog();
							        b = c.getContentElement("tab-basic", "data-format").setValue(this.getValue());
                                },
                            }
                        ],
                    },
					{
                        type: 'text',
                        id: 'data-format',
                        label: 'Culture',
                        setup: function( element ) {
                            this.setValue( element.getAttribute( "data-format" ) );
                        },
                        commit: function(element) {
                            if(this.getValue() != "") 
                                element.setAttribute("data-format", this.getValue());
                            else 
                                element.removeAttribute("data-format");
                        }
                    }
                ]
            },
            {
                id: 'tab-List&Table',
                label: 'List & Table',
                elements: [
					{
                        id: 'List&Table',
					    type: "select",
                        label: "Bảng dữ liệu (Detail table)",
                        "default": "",
					    items: [
						    ["Không thiết lập", ""],
                        ],
					    setup: function (f) {
                            var it = this.items;
                            var d = this.getDialog();
							var El = d.getContentElement("tab-List&Table","List&Table").getInputElement();
                            if(viewModel.ListArrConfig.length > 0){
                                viewModel.ListArrConfig.forEach(function(item){
                                    var ind = it.findIndex((i) => i[1] === item.id);
                                    if(ind == -1)
                                    {
                                        it.push([item.name, item.id]);
                                        $(El.$).append("<option value='"+ item.id +"'>"+ item.name +"</option>");
                                    }
                                });
                            }
                            var eltr = f.getAscendant("tr", true);
                            var cur = (eltr == null) ? null : eltr.getAttribute("data-table");
                            if(cur != null && cur != "" && cur != undefined)
                                for(var c in this.items){ if(this.items[c][1]== cur){ this.setValue(cur, 1); break;} }
                            else
                                this.setValue("", 1);
					    },
					    commit: function (element) {
                            var ltr = element.getAscendant("tr", true);
                            if(this.getValue() != "" && ltr != null){
                                ltr.addClass("fetch_row");
                                ltr.setAttribute("data-table", this.getValue());
                            }
                            else {
                                if(ltr != null){
                                    ltr.removeClass("fetch_row");
                                    ltr.removeAttribute("data-table");
                                }
                            }
					    }
					},
				]
            },
        ],

        onShow: function() {
            var selection = editor.getSelection();
            var element = selection.getStartElement();

            if ( element )
                element = element.getAscendant({code:1, tr : 1}, true );

            if ( !element || (element.getName() != 'code' && element.getName() != 'tr')) {
                element = editor.document.createElement(element.getName());
                this.insertMode = true;
            }
            else
                this.insertMode = false;

            this.element = element;
            if ( !this.insertMode )
                this.setupContent( this.element );
        },

        onOk: function() {
            var dialog = this;
            var strformat = this.element;
            this.commitContent( strformat );

            if ( this.insertMode )
                editor.insertElement( strformat );
        }
    };
});
