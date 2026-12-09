CKEDITOR.plugins.add( 'strformat', {
    icons: 'strformat',
    init: function( editor ) {

         editor.addCommand( 'strformat', new CKEDITOR.dialogCommand( 'strformatDialog' ) );

        // editor.ui.addButton( 'Strformat', {
            // label: 'Thêm kiểu dữ liệu',
            // command: 'strformat',
            // toolbar: 'insert'
        // });

        if ( editor.contextMenu ) {
            editor.addMenuGroup( 'strformatGroup' );
            editor.addMenuItem( 'strformatItem', {
                label: 'Thay đổi kiểu dữ liệu',
                icon: CKEDITOR.plugins.getPath('strformat') + 'strformat.png',
                command: 'strformat',
                group: 'strformatGroup'
            });

            editor.contextMenu.addListener( function( element ) {
                if ( element.getAscendant({code:1, tr : 1}, true ) ) {
                    return { strformatItem: CKEDITOR.TRISTATE_OFF };
                }
            });
        }

        CKEDITOR.dialog.add( 'strformatDialog', CKEDITOR.plugins.getPath('strformat') + 'strformat.js' );
    }
});