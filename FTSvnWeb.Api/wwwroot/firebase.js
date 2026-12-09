
const jsonFile = document.getElementById('jsonFile');
const jsonContent = document.getElementById('jsonContent');
if (!jsonFile || !jsonContent) {
    throw new Error('Element not found');
}

jsonFile.addEventListener('change', function (e) {
    const target = e.target;
    const file = target.files?.[0];
    if (!file) return;

    const reader = new FileReader();

    reader.onload = function (event) {

        const result = event.target?.result;
        if (jsonContent) {
            jsonContent['value'] = typeof result === 'string'
                ? result
                : '';
        }
    };
    reader.readAsText(file);
});

window.beforeSubmit = async function beforeSubmit() {
    // đảm bảo input file rỗng
    if (jsonFile) {
        jsonFile.value = '';
    }
    return true;
}
