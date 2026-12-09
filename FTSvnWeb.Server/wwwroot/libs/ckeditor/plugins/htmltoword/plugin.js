CKEDITOR.plugins.add('htmltoword',
{
    init: function (editor) {
        var pluginName = 'htmltoword';
        editor.ui.addButton('htmltoword',
        {
            label: 'Export to word',
            command: 'HtmlToWord',
            icon: CKEDITOR.plugins.getPath('htmltoword') + 'page_white_word.ico'
        });
        CKEDITOR.scriptLoader.load([CKEDITOR.plugins.getPath('htmltoword') + 'FileSaver.js', CKEDITOR.plugins.getPath('htmltoword') + 'jquery.wordexport.js'], function (completed, failed) {
            console.log('Number of scripts loaded: ' + completed.length);
            console.log('Number of failures: ' + failed.length);
        });
        var cmd = editor.addCommand('HtmlToWord', { exec: HtmlToWord });
    }
});
function HtmlToWord(e){
    $(e._.editable.$).wordExport();
}