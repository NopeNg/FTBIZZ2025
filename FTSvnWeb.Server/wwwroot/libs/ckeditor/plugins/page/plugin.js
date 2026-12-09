CKEDITOR.plugins.add('page', {
    icons: 'page',
    init: function (editor) {
        //var b = new CKEDITOR.dom.document(CKEDITOR.document);
        editor.addCommand('page', new CKEDITOR.dialogCommand('pageDialog'));
        editor.addCommand('pageHide', {
            exec: function (ed) {
                var text = ed.getSelection().getSelectedText();
                var parentHtml = ed.getSelection().getStartElement().$.innerHTML;
                var ranges = ed.getSelection().getRanges();
                var el = new CKEDITOR.dom.element("div");
                for (var i = 0, len = ranges.length; i < len; ++i) {
                    el.append(ranges[i].cloneContents());
                }
                ed.insertHtml("<span class='data_hide'>" + el.getHtml() + "</span>");
            }
        });
        editor.addCommand('pagevisible', {
            exec: function (ed) {
                var parentHtml = ed.getSelection().getStartElement().$.innerHTML;
                $(ed.getSelection().getStartElement().$).removeClass("data_hide");
            }
        });
        if (editor.contextMenu) {
            editor.addMenuGroup('pageGroup');
            editor.addMenuItem('pageItem', {
                label: 'Thuộc tính page & paragraph',
                icon: CKEDITOR.plugins.getPath('page') + 'page.png',
                command: 'page',
                group: 'pageGroup'
            });
            editor.addMenuItem('pageHide', {
                label: 'Ẩn đoạn văn bản',
                command: 'pageHide',
                group: 'pageGroup'
            });
            editor.addMenuItem('pagevisible', {
                label: 'Hiện đoạn văn bản',
                command: 'pagevisible',
                group: 'pageGroup'
            });

            editor.contextMenu.addListener(function (element) {
                if (element.getAscendant({ div: 1, p: 1 }, true)) {
                    return { pageItem: CKEDITOR.TRISTATE_OFF, pageHide: CKEDITOR.TRISTATE_OFF, pagevisible: CKEDITOR.TRISTATE_OFF };
                }
            });
        }
        CKEDITOR.dialog.add('pageDialog', CKEDITOR.plugins.getPath('page') + 'page.js');

        editor.on("key", function (a) {
            a = a.data;
            switch (a.domEvent.getKeystroke()) {
                case 9:
                    a.domEvent.preventDefault();
                    var selection = editor.getSelection();
                    var element = selection.getStartElement();
                    if (element) {
                        element = element.getAscendant({ div: 1, p: 1 }, true);
                        var ind = Number(element.getStyle('text-indent').replace(/[^\d.]/g, ""));
                        ind = (ind == '' || ind == null || ind == undefined) ? (0 + 1.27) : (ind + 1.27);
                        element.setStyle('text-indent', ind + "cm");
                    }
                    break;
                case CKEDITOR.SHIFT + 9:
                    a.domEvent.preventDefault();
                    var selection = editor.getSelection();
                    var range = selection.getRanges()[0];
                    var cursor_position = range.startOffset;
                    var element = selection.getStartElement();
                    if (element)
                        element = element.getAscendant({ span: 1 }, true);
                    editor.insertHtml("<span class='mso-tab-count' style='margin-left:1cm; mso-tab-count:1'>&nbsp;</span>");
                    //var ind = Number(element.getStyle('text-indent').replace(/[^\d.]/g, ""));
                    //if (ind > 1.27)
                    //    ind = ind - 1.27;
                    //else
                    //    ind = 0;
                    //element.setStyle('text-indent', ind + "cm");
                    break;
            }

        }, this);
    }
});