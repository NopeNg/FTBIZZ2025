var DM_STORAGE_LOCATION = [
    { STORAGE_LOCATION_ID: "", STORAGE_LOCATION_NAME: "Chọn cách lưu trữ file ảnh, doc.." },
    { STORAGE_LOCATION_ID: 0, STORAGE_LOCATION_NAME: "Hosted on the Server" },
    { STORAGE_LOCATION_ID: 1, STORAGE_LOCATION_NAME: "Hosted via Api" },
    { STORAGE_LOCATION_ID: 2, STORAGE_LOCATION_NAME: "Hosted on FTP" },
    { STORAGE_LOCATION_ID: 5, STORAGE_LOCATION_NAME: "Save as on Database" },
];
var EXPORT = "EXPORT";//xuất
var RECOVERY = "RECOVERY";//hồi
var TRANSFER = "TRANSFER";//CHUYỂN ĐI
var TRANCONT = "TRANCONT";//sang cont
var TRANSHIP = "TRANSHIP";//chuyển tàu
var CONTSHIP = "CONTSHIP";//sang cont/chuyển tàu

var NOTEXPORT = "NOTEXPORT";//chưa xuất
var INEXPORT = "INEXPORT";//đang xuất
var OVEREXPORT = "OVEREXPORT";//xuất hết

var CHECK = "CHECK";//KIỂM TRA
var CANCEL = "CANCEL";//HỦY
var APPROVED = "APPROVED";//DUYỆT
var WAITEDIT = "WAITEDIT";// chờ DUYỆT sửa
var WAITCANCEL = "WAITCANCEL";//chờ DUYỆT hủy

function IsSafari() {
    //dùng cho TH safari không bù múi giờ
    var ua = navigator.userAgent.toLowerCase();
    var isSafari = false;
    try {
        isSafari = /constructor/i.test(window.HTMLElement) || (function (p) { return p.toString() === "[object SafariRemoteNotification]"; })(!window['safari'] || safari.pushNotification);
    }
    catch (err) {
        return false;
    }
    isSafari = (isSafari || ((ua.indexOf('safari') !== -1) && (!(ua.indexOf('chrome') !== -1) && (ua.indexOf('version/') !== -1))));
    if (navigator.userAgent.indexOf("Safari") !== -1 && isSafari) {
        return isSafari;
    }
    else {
        return false;
    }
}
function ToDateTime(date) {
    //dùng cho TH safari không bù múi giờ
    if (UserInfo.IsSafari) {
        var c = new Date(date.replace(/\s+/g, 'T'));
        var timeOffset = new Date().getTimezoneOffset();
        var d = new Date(c.getTime() + (timeOffset * 60 * 1000));
        return d;
    }
    return new Date(date);
}

Date.prototype.toJSON = function () {
    //Convert DateTime to string;
    return kendo.toString(this, "yyyy'-'MM'-'dd", "u");
};
Date.prototype.AddMinutes = function (m) {
    //Cộng thời gian (phút)
    return new Date(this.getTime() + m * 60 * 1000);
};
Date.prototype.AddHours = function (h) {
    //Cộng thời gian (giờ)
    return new Date(this.getTime() + h * 60 * 60 * 1000);
};
Date.prototype.FirstDayMonth = function (m) {
    //Ngày đầu tháng
    return new Date(this.getFullYear(), this.getMonth(), 1);
};
Date.prototype.LastDayMonth = function (m) {
    //Ngày cuối tháng
    let EndDate = this;
    if (this.getMonth() === 11) {
        EndDate = new Date(this.getFullYear() + 1, 0, 1);
        EndDate.setDate(EndDate.getDate() - 1);
    }
    else {
        EndDate = new Date(this.getFullYear(), this.getMonth() + 1, 1);
        EndDate.setDate(EndDate.getDate() - 1);
    }
    return EndDate;
};
Date.prototype.FirstDayLastMonth = function (n) {
    //Ngày đầu của n tháng trước;
    n = (n > 1) ? n : 1;
    let d = new Date(this.getFullYear(), this.getMonth(), 1);
    for (let i = 0; i < n; i++) {
        d.setDate(d.getDate() - 1);
        d = new Date(d.getFullYear(), d.getMonth(), 1)
    }
    return d;
};
Date.prototype.LastDayLastMonth = function (n) {
    //Ngày cuối cùng của n tháng trước
    n = (n > 1) ? n : 1;
    let d = new Date(this.getFullYear(), this.getMonth(), 1);
    for (let i = 0; i < n; i++) {
        d = new Date(d.getFullYear(), d.getMonth(), 1)
        d.setDate(d.getDate() - 1);
    }
    return d;
};
Date.prototype.FirstDayNextMonth = function (n) {
    //Ngày đầu của n tháng tiếp theo;
    n = (n > 1) ? n : 1;
    let d = new Date(this.getFullYear(), this.getMonth(), 1);
    for (let i = 0; i < n; i++) {
        d = d.LastDayMonth();
        d.setDate(d.getDate() + 1);
    }
    return d;
};
Date.prototype.LastDayNextMonth = function (n) {
    //Ngày cuối cùng của n tháng thiếp
    n = (n > 1) ? n : 1;
    let d = new Date(this.getFullYear(), this.getMonth(), 1)
    for (let i = 0; i < n; i++) {
        d = d.LastDayMonth();
        d.setDate(d.getDate() + 1);
        d = d.LastDayMonth();
    }
    return d;
};
Date.prototype.getFirstYear = function () {
    return new Date(this.getFullYear(), 0, 1);
};
Date.prototype.getLastYear = function () {
    let d = new Date(this.getFullYear() + 1, 0, 1);
    d.setDate(d.getDate() - 1);
    return d;
};
Date.prototype.isEmpty = function () {
    // check Empty
    if (this === undefined || this === null || this.trim().length === 0)
        return true
    else
        return false;
};
//Hàm lấy ngày bắt đầu tuần hiển thị trên lịch kendo: dateA.weekstart(n, 1)
Object.defineProperty(Date.prototype, 'weekstart',
    {
        /*Cú pháp: let d = dateA.weekstart(n)
         * n: "n", "-n", rỗng
         * n rỗng là thứ 2 tuần hiện tại
         * dateA là ngày, datetime
         * firstDay = 1 ngày đầu tuần là thứ 2 (vn)
         * firstDay = 0 ngày đầu tuần là chủ nhật (us)
         */
        value: function (n, firstDay = 1) {
            let d = new Date(this);
            let date = d.getDate(),
                day = d.getDay();
            let diff = 0;
            if (firstDay == 0) {
                diff = date - day; //Đầu tuần bắt đầu là chủ nhật
            }
            else {
                diff = date - day + (day == 0 ? -6 : 1); //Đầu tuần bắt đầu là thứ 2
            }
            d.setDate(diff);
            n = n || "";
            if (n == "") {
                return d;
            }
            diff = 7 * n;
            d.setDate(d.getDate() + diff);
            return d;
        },
        configurable: true
    }
);
//Hàm lấy ngày kết thúc tuần hiển thị trên lịch kendo: dateA.weekend(n, 1)
Object.defineProperty(Date.prototype, 'weekend',
    {
        /*Cú pháp: let d = dateA.weekend(n)
         * n: "n", "-n", rỗng
         * n rỗng là chủ nhật tuần hiện tại
         * dateA là ngày, datetime
         * firstDay = 1 ngày bắt đầu tuần là thứ 2, ngày kết thúc tuần là chủ nhật (vn)
         * firstDay = 0 ngày đầu tuần là chủ nhật, ngày kết thúc tuần tuần là thứ 7 (us)
         */
        value: function (n, firstDay = 1) {
            let d = new Date(this);
            let date = d.getDate(),
                day = d.getDay();
            let diff = 0;
            if (firstDay == 0) {
                diff = date - day + 6; //ngày kết thúc tuần tuần là thứ 7
            }
            else {
                diff = diff = date - day + (day == 0 ? 0 : 7); //ngày kết thúc tuần là chủ nhật
            }
            d.setDate(diff);
            n = n || "";
            if (n == "") {
                return d;
            }
            diff = 7 * n;
            d.setDate(d.getDate() + diff);
            return d;
        },
        configurable: true
    }
);
//Hàm lấy ngày bắt đầu hiển thị trên lịch kendo ui (calendar view): dateA.calendarStart(1)
Object.defineProperty(Date.prototype, 'calendarStart',
    {
        /*Cú pháp: let d = dateA.calendarStart(firstDay)
         * dateA là ngày mùng 1 hàng tháng, datetime
         * firstDay = 1 ngày bắt đầu tuần là thứ 2, ngày kết thúc tuần là chủ nhật (vn)
         * firstDay = 0 ngày đầu tuần là chủ nhật, ngày kết thúc tuần tuần là thứ 7 (us)
         */
        value: function (firstDay = 1) {
            let start = null;
            const d = new Date(this);
            const first = new Date(d.getFullYear(), d.getMonth(), 1); //Ngày đầu tháng
            if (first.getDate() == 1 && first.getDay() == firstDay) {
                start = first.weekstart(-1, firstDay); //Nếu ngày đầu tháng trùng ngày đầu tuần thì lấy 1 tuần phí trước, 4 tuần phia sau
            }
            else {
                start = first.weekstart(0, firstDay);
            }
            return start;
        },
        configurable: true
    }
);
//Hàm lấy ngày kết thúc hiển thị trên lịch kendo ui (calendar view): dateA.calendarEnd(1)
Object.defineProperty(Date.prototype, 'calendarEnd',
    {
        /*Cú pháp: let d = dateA.calendarEnd(firstDay)
         * dateA là ngày mùng 1 hàng tháng, datetime
         * firstDay = 1 ngày bắt đầu tuần là thứ 2, ngày kết thúc tuần là chủ nhật (vn)
         * firstDay = 0 ngày đầu tuần là chủ nhật, ngày kết thúc tuần tuần là thứ 7 (us)
         */
        value: function (firstDay = 1) {
            let end = null;
            const d = new Date(this);
            const first = new Date(d.getFullYear(), d.getMonth(), 1); //Ngày đầu tháng
            if (first.getDate() == 1 && first.getDay() == firstDay) {
                end = first.weekend(4, firstDay); //Nếu ngày đầu tháng trùng ngày đầu tuần thì lấy 1 tuần phí trước, 4 tuần phia sau
            }
            else {
                end = first.weekend(5, firstDay);
            }
            return end;
        },
        configurable: true
    }
);
//Hàm trừ 2 ngày lấy số ngày: dateA.datediff(dateAb)
Object.defineProperty(Date.prototype, 'datediff',
    {
        /*Cú pháp: let d = dateA.datediff(dateAb)
         * d: kết quả số ngày
         * dateA, dateAb là ngày, datetime
         */
        value: function (d) {
            let d2 = new Date(this);
            /*d1.setMinutes(d1.getMinutes() - d1.getTimezoneOffset());*/
            let d1 = new Date(d);
            /*d2.setMinutes(d2.getMinutes() - d2.getTimezoneOffset());*/
            let millisecondsPerDay = 24 * 60 * 60 * 1000;
            return (d2 - d1) / millisecondsPerDay;
        },
        configurable: true
    }
);
//Hàm lấy ngày của máy chủ website: dateA.TodayServer()
Object.defineProperty(Date.prototype, 'TodayServer',
    {
        /*Cú pháp: let d = dateA.TodayServer()
         * d: kết quả Ngày hiện tại
         * dateA là ngày bất kỳ, datetime
         */
        value: function (d) {
            return new Promise(async (resolve, reject) => {
                try {
                    let rs = await DotNet.invokeMethodAsync('FTSvnWeb.Server', 'GetToday')
                    let date = new Date(rs);
                    let ndate = new Date(date.getFullYear(), date.getMonth(), date.getDate(), 0, 0, 0, 0);
                    resolve(ndate);
                } catch (error) {
                    console.error(error.message);
                    resolve(null);
                }
            });
        },
        configurable: true
    }
);
//Hàm lấy ngày giờ của máy chủ website: dateA.NowServer()
Object.defineProperty(Date.prototype, 'NowServer',
    {
        /*Cú pháp: let d = dateA.NowServer()
         * d: kết quả ngày giờ hiện tại
         * dateA là ngày bất kỳ, datetime
         */
        value: function (d) {
            return new Promise(async (resolve, reject) => {
                try {
                    let response = await fetch('/Base/NowServer');
                    if (response.status === 200) {
                        let strdate = await response.text();
                        let date = new Date(strdate);
                        let ndate = new Date(date.getFullYear(), date.getMonth(), date.getDate(), date.getHours(), date.getMinutes, date.getSeconds(), 0);
                        resolve(ndate);
                    }
                } catch (error) {
                    console.error(error.message);
                    resolve(null);
                }
            });
        },
        configurable: true
    }
);

String.prototype.JoinArray = function () {
    //Nối các tham số thành chuỗi
    let s = this.toString();
    if (s === undefined || s === null || s === "")
        s = ",";

    let array = [];
    for (i = 0; i < arguments.length; i++) {
        if (arguments[i] !== "" && arguments[i] !== null && arguments[i] !== undefined)
            array.push(arguments[i]);
    }
    array = Array.from(new Set(array.join(s).split(s)));
    return array.join(s);
};
String.prototype.InSQL = function () {
    //cắt chuỗi thành câu lệnh SQL
    let arr = this.split(",");
    arr = Array.from(new Set(arr));
    arr = arr.filter(x => x !== undefined && x !== null && x !== "");
    arr = arr.map(x => "'" + x + "'");
    let str = "(" + arr.join(",") + ")";
    return str;
};
String.prototype.isEmpty = function () {
    // check Empty
    if (this === undefined || this === null || this.trim().length === 0)
        return true
    else
        return false;
};
Number.prototype.isEmpty = function () {
    // check Empty
    if (this === undefined || this === null || this.trim().length === 0)
        return true
    else
        return false;
};

/*----------------Array------------- */
//Lọc mảng Array Object theo điều kiện or: [{}].filterOr(["col_A", value])
Object.defineProperty(Array.prototype, 'filterOr',
    {
        value: function (c, v) {
            let arrs = this;
            let sr = [], ix = 0, cols = [];
            v = v.toLowerCase();
            if (Array.isArray(c)) {
                cols = c;
            }
            else {
                if (typeof c === 'string' || c instanceof String) {
                    cols = [c];
                }
                else {
                    return [];
                }
            }
            for (i = 0; i < arrs.length; i++) {
                let arr = arrs[i];
                for (j = 0; j < cols.length; j++) {
                    const col = cols[j];
                    if (arr[col] !== null) {
                        const value = arr[col].toLowerCase();
                        if (value.indexOf(v) !== -1) {
                            sr[ix] = { ...arr }; ix++;
                            break;
                        }
                    }
                }
            }
            return sr;
        },
        configurable: true
    }
);
//Xóa các phần tử trùng trong mảng: [].Only("a,b,c,d")
Object.defineProperty(Array.prototype, 'Only',
    {
        value: function (m) {
            let Arr = m.split(",").map(x => x.trim()).filter(x => x != "");
            return Array.from(new Set(Arr));
        },
        configurable: true
    }
);
//Lấy dòng có cột khác nhau trong 2 mảng Array object: RA.diff(RB, "IDA", "IDB")
Object.defineProperty(Array.prototype, 'diff',
    {
        /* Cú pháp: RA.diff(RB, "IDA", "IDB")
         * RA, RB là mảng json
         * IDA, IDB là tên 2 cột mã id
         * so sánh mã lấy ra dòng có các cột giá trị khác nhau
         */
        value: function (a, b, c) {

            var his = this;
            if (b === undefined || b === null || b === "") {
                return his.filter(function (e) { return !(a.indexOf(e) > -1); });
            }
            else {
                var d = (c === undefined || c === null || c === "") ? b : c;
                var Ar = his;
                a.map(function (e, f) {
                    Ar = Ar.filter(function (g, h) {
                        return !(e[d] === g[b]);
                    });
                });
                return Ar;
            }
        },
        configurable: true
    }
);
// Lấy 1 mảng có phần tử khác nhau trong Array object: Arr.distinct("colA")
Object.defineProperty(Array.prototype, 'distinct',
    {
        /*Cú pháp: Arr.distinct("colA")
         * Arr là mảng
         * colA là tên cột
         */
        value: function (c) {
            var jArray = this;
            var Arr = [];
            jArray.map(function (e, f) {
                if (Arr.indexOf(e[c]) === -1)
                    Arr.push(e[c]);
            });
            return Arr;
        },
        configurable: true
    }
);
//Lấy ra 1 mảng gồm ngày nhỏ nhất, lớn nhất trong mảng Array object: Arr.MinMaxDate("colA");
Object.defineProperty(Array.prototype, 'MinMaxDate',
    {
        /*Cú pháp: let Brayy = Arr.MinMaxDate("colA");
         * Arr là mảng Array object
         * colA là tên cột
         */
        value: function (c) {
            let rows = this;
            if (rows.length > 0) {
                let min = rows[0][c], max = rows[0][c];
                if (min instanceof String || Object.prototype.toString.call(max) === '[object String]') {
                    min = new Date(rows[0][c]);
                    max = new Date(rows[0][c]);
                }
                for (let i = 1, len = rows.length; i < len; i++) {
                    let v = rows[i][c];
                    if (v === null || v === undefined || v === "") {
                        continue;
                    }
                    if (v instanceof String || Object.prototype.toString.call(v) === '[object String]') {
                        v = new Date(v);
                    }
                    if (v instanceof Date || Object.prototype.toString.call(v) === '[object Date]') {
                        min = (v.getTime() < min.getTime()) ? v : min;
                        max = (v.getTime() > max.getTime()) ? v : max;
                    }
                    else {
                        min = (v < min) ? v : min;
                        max = (v > max) ? v : max;
                    }
                }
                return [min, max];
            }
            return [undefined, undefined];
        },
        configurable: true
    }
);
// Nối 1 mảng Array thành chuỗi string có đánh số thứ tự: Arr.joinIndex(",")
Object.defineProperty(Array.prototype, 'joinIndex',
    {
        /*Cú pháp: Arr.joinIndex(c)
         * Arr là mảng đơn
         * c là ký tự
         */
        value: function (c = ',') {
            const Arr = this;
            let nArray = [];
            Arr.map((x, i) => nArray.push((i + 1) + "." + x));
            return nArray.join(c);
        },
        configurable: true
    }
);
// Chèn ký tự vào 1 chuỗi text: '12345678'.ToInsertText(4)
Object.defineProperty(String.prototype, 'ToInsertText',
    {
        /*Cú pháp: str.ToInsertText(s, k)
         * str là chuỗi text
         * s là số ký tự
         * k là ký tự đặc biệt
         */
        value: function (s = 4, k = '\xa0\xa0\xa0') {
            let array = [];
            let length = this.length;
            let index = Math.floor(this.length / s);
            while (index >= 0) {
                let count = s;
                if (length < s) {
                    count = length;
                    length = 0;
                }
                else {
                    count = s;
                    length = length - s;
                }
                const sub = this.substr(length, count);
                array.unshift(sub);
                index--;
            }
            return array.join(k);
        },
        configurable: true
    }
);
// Loại bỏ 1 số ký tự đặc biệt khỏi chuỗi text
Object.defineProperty(String.prototype, 'ToText',
    {
        /*Cú pháp: str.ToText()
         * str là chuỗi text
         */
        value: function () {
            let str = this;
            const arrays = ["<!", "<?", "</", "<a", "<A", "<b", "<B", "<c", "<C", "<d", "<D", "<e", "<E", "<f", "<F", "<g", "<G", "<h", "<H", "<i", "<I", "<j", "<J", "<k", "<K", "<l", "<L", "<m", "<M", "<n", "<N", "<o", "<O", "<p", "<P", "<q", "<Q", "<r", "<R", "<s", "<S", "<t", "<T", "<u", "<U", "<v", "<V", "<w", "<W", "<x", "<X", "<y", "<Y", "<z", "<Z"];
            arrays.forEach((sym) => {
                if (str.indexOf(sym) != -1) {
                    const rep = sym.split("").join("\xa0");
                    str = str.replaceAll(sym, rep);
                }
            });
            return str;
        },
        configurable: true
    }
);
/* Đổi Decimal, number kiểu excelDate thành new Date */
Object.defineProperty(Number.prototype, 'ToDate',
    {
        value: function (excelDate) {
            const SECONDS_IN_DAY = 24 * 60 * 60;
            const MISSING_LEAP_YEAR_DAY = SECONDS_IN_DAY * 1000;
            /* Trừ số ngày từ ngày 1 tháng 1 năm 1900 đến ngày 1 tháng 1 năm 1970, cộng thêm 1. 
             * Không hiểu vì sao cộng thêm 2. có thể do trên javascript  
             */
            const MAGIC_NUMBER_OF_DAYS = (25567 + 2);
            if (!Number(excelDate)) {
                return undefined;
            }
            const delta = excelDate - MAGIC_NUMBER_OF_DAYS;
            const parsed = delta * MISSING_LEAP_YEAR_DAY;
            const date = new Date(parsed);
            /* Bù múi giờ */
            //const c = new Date(date.replace(/\s+/g, 'T'));
            const timeOffset = date.getTimezoneOffset();
            const d = new Date(date.getTime() + (timeOffset * 60 * 1000));
            return new Date(d);
        },
        configurable: true
    }
);
/* kiểm tra định dang text có phải kiểu yyyy-MM-dd */
Object.defineProperty(String.prototype, 'IsFormat',
    {
        value: function (format) {
            let str = this;
            if (format === "yyyy-MM-dd") {
                const regex = /^\d{4}-\d{2}-\d{2}$/;
                return regex.test(str);
            }
            return false;
        },
        configurable: true
    }
);
//Kiểm tra phần tử trong chuỗi B có tồn tại trong chuỗi A  không strB.IsExistString(strA, splitchar, removechar)
Object.defineProperty(String.prototype, 'IsExistString',
    {
        /*Cú pháp: let isExist = strB.IsExistString(strA, splitchar, removechar)
         * isExist: kết quả true, false
         * strB là chuỗi cần check
         * strA là chuỗi cần so sánh
         * splitchar là ký tự cắt chuỗi
         * removechar là ký tự cần xóa bỏ
         */
        value: function (strA, splitchar = ",", removechar = null) {
            strA = strA.toString();
            const strB = this.toString()
            let arArray = [];
            let brArray = [];
            // Chuyển chuỗi ar thành mảng
            if (removechar !== undefined && removechar !== null && removechar !== "") {
                arArray = strA.split(splitchar).map(item => item.trim().replaceAll(removechar, ""));
                brArray = strB.split(splitchar).map(item => item.trim().replaceAll(removechar, ""));
            }
            else {
                arArray = strA.split(splitchar).map(item => item.trim());
                brArray = strB.split(splitchar).map(item => item.trim());
            }
            return brArray.some(item => arArray.includes(item));
        },
        configurable: true
    }
);
//Xóa bỏ dấu thành tiếng việt không có dâu: str.RemoveVN()
Object.defineProperty(String.prototype, 'RemoveVN',
    {
        /*Cú pháp: let text = str.RemoveVN()
         * text: kết quả chuỗi string
         * str là chuỗi cần bỏ dấu tiếng việt.
         * Không bỏ dấu ","
         */
        value: function () {
            //let str = $($.parseHTML(this.toString())).text();
            let str = new DOMParser().parseFromString(this.toString(), 'text/html').body.textContent;
            str = str.replace(/à|á|ạ|ả|ã|â|ầ|ấ|ậ|ẩ|ẫ|ă|ằ|ắ|ặ|ẳ|ẵ/g, "a");
            str = str.replace(/À|Á|Ạ|Ả|Ã|Â|Ầ|Ấ|Ậ|Ẩ|Ẫ|Ă|Ằ|Ắ|Ặ|Ẳ|Ẵ/g, "A");
            str = str.replace(/è|é|ẹ|ẻ|ẽ|ê|ề|ế|ệ|ể|ễ/g, "e");
            str = str.replace(/È|É|Ẹ|Ẻ|Ẽ|Ê|Ề|Ế|Ệ|Ể|Ễ/g, "E");
            str = str.replace(/ì|í|ị|ỉ|ĩ/g, "i");
            str = str.replace(/Ì|Í|Ị|Ỉ|Ĩ/g, "I");
            str = str.replace(/ò|ó|ọ|ỏ|õ|ô|ồ|ố|ộ|ổ|ỗ|ơ|ờ|ớ|ợ|ở|ỡ/g, "o");
            str = str.replace(/Ò|Ó|Ọ|Ỏ|Õ|Ô|Ồ|Ố|Ộ|Ổ|Ỗ|Ơ|Ờ|Ớ|Ợ|Ở|Ỡ/g, "O");
            str = str.replace(/ù|ú|ụ|ủ|ũ|ư|ừ|ứ|ự|ử|ữ/g, "u");
            str = str.replace(/Ù|Ú|Ụ|Ủ|Ũ|Ư|Ừ|Ứ|Ự|Ử|Ữ/g, "U");
            str = str.replace(/ỳ|ý|ỵ|ỷ|ỹ/g, "y");
            str = str.replace(/Ỳ|Ý|Ỵ|Ỷ|Ỹ/g, "Y");
            str = str.replace(/đ/g, "d");
            str = str.replace(/Đ/g, "d");
            str = str.replace(/!|@|%|\^|\*|\(|\)|\+|\=|\<|\>|\?|\/|\.|\:|\;|\'|\"|\&|\#|\[|\]|~|\$|_|`|-|{|}|\||\\/g, " ");
            str = str.replace(/ + /g, " ");
            str = str.trim();
            return str;
        },
        configurable: true
    }
);

$.fn.Encode = function (value) {
    return $('<div/>').text(value).html();
};
$.fn.Decode = function (value) {
    return $('<div/>').html(value).text();
};
$.fn.Request = function (key, url) {
    let href = decodeURIComponent(url ? url : window.location.search);
    let reg = new RegExp('[?&]' + key + '=([^&#]*)', 'i');
    let string = reg.exec(href);
    if (string === null)
        return null
    else if (string[1].toLowerCase() === "true")
        return true;
    else if (string[1].toLowerCase() === "false")
        return false;
    else
        return string ? string[1] : null;
};
$.fn.Require = function (url) {
    $.ajax({
        url: url,
        dataType: "script",
        async: false,           // <-- This is the key
        success: function (text) {
            //if ("." + ftype === '.css')
            //    $("<style>" + text + "</style>").appendTo("head");
            //let s = document.createElement('script');
            //s.type = 'text/javascript';
            //s.appendChild(document.createTextNode(text));
            //document.head.appendChild(s);
        },
        error: function () {
            console.log("Could not load script " + url);
        }
    });
};
$.fn.distinct = function (a, c) {
    return a.filter((o, p, arr) => {
        return arr.map(mapObj => mapObj[c]).indexOf(o[c]) === p;
    })
};
$.fn.fullscreen = function () {
    var doc = document.documentElement;
    if (doc.requestFullscreen) {
        doc.requestFullscreen();
    } else if (doc.webkitRequestFullscreen) { /* Safari */
        doc.webkitRequestFullscreen();
    } else if (doc.msRequestFullscreen) { /* IE11 */
        doc.msRequestFullscreen();
    }
};
$.fn.mergebyid = function (a, b, k) { /* gộp 2 mảng json, k là column */
    return b.map(x => Object.assign(x, a.find(y => y[k] == x[k])));
};
/* so sánh gần bằng */
$.fn.xeq = (v1, v2, epsilon = 0.001) => { return Math.abs(v1 - v2) <= epsilon };
/* tìm giá trị nhỏ nhất trong 1 mảng theo cột */
$.fn.min = (o, k) => { return o.filter(x => x[k] == Math.min(...o.map(x => x[k])))[0][k]; };
/* tìm giá trị lớn nhất trong 1 mảng theo cột */
$.fn.max = (o, k) => { return o.filter(x => x[k] == Math.max(...o.map(x => x[k])))[0][k]; };
/* tìm những dòng có cột k nhỏ nhất trong mảng  */
$.fn.minArray = (o, k) => {
    const min = o.filter(x => x[k] == Math.min(...o.map(x => x[k])))[0][k];
    return o.filter(x => x[k] === min);
};
/* tìm những dòng có cột k lớn nhất trong mảng  */
$.fn.maxArray = (o, k) => {
    const max = o.filter(x => x[k] == Math.max(...o.map(x => x[k])))[0][k];
    return o.filter(x => x[k] === max);
};

$.fn.isfile = function (url, type) {
    if (url.split('.').pop() === type)
        return true;
    else
        return false;
};
$.fn.isRouter = function (url) {
    let arr = url.split('.');
    if (arr.length > 1)
        return false;
    else
        return true;
};
$.fn.isImage = function (url) {
    const type = url.split('.').pop();
    const exte = ["tif", "tiff", "bmp", "jpg", "jpeg", "gif", "png"];
    if (exte.indexOf(type) !== -1)
        return true;
    else
        return false;
};
$.fn.dataURItoBlob = function (dataURI) {
    /* const dataURI = 'data:image/*;base64,...' */
    const splitDataURI = dataURI.split(',')
    const byteString = splitDataURI[0].indexOf('base64') >= 0 ? atob(splitDataURI[1]) : decodeURI(splitDataURI[1])
    const mimeString = splitDataURI[0].split(':')[1].split(';')[0]

    const ia = new Uint8Array(byteString.length)
    for (let i = 0; i < byteString.length; i++)
        ia[i] = byteString.charCodeAt(i)

    return new Blob([ia], { type: mimeString })
};
$.fn.onProfresh = function (options) {
    // Cài đặt mặc định
    let defaults = {
        idRefresh: 'refresh-process',
        base: null,
        enable: () => true,
        reset: (settings) => {
            if (settings.base && settings.base.fn) {
                settings.base.fn.StepReset();
            }
        },
        onClick: ($ele, settings) => {
            $(`#${settings.idRefresh} .fa.fa-refresh`).addClass("fa-spin");
            if (settings.base) {
                settings.reset(settings);
            }
            setTimeout(() => {
                $(`#${settings.idRefresh} .fa.fa-refresh`).removeClass("fa-spin");
            }, 1000);
        },
        hide: (settings) => {
            $("#" + settings.idRefresh).hide();
        },
        show: (settings) => {
            $("#" + settings.idRefresh).show();
        },
    };
    if (options.base && options.base.index) {
        defaults.idRefresh = defaults.idRefresh + options.base.index;
        defaults.base = options.base;
    }
    // Kết hợp options với defaults
    const settings = $.extend({}, defaults, options);
    // Chỉ lấy phần tử đầu tiên (phù hợp với ID duy nhất)
    const $element = this.first();
    if (settings.enable() && $element.length > 0) {
        let $newSpan = $(`#${settings.idRefresh}`);
        if ($newSpan.length == 0) {
            $newSpan = $(`<span id="${settings.idRefresh}" class="fa-refresh-process"><span class="fa fa-refresh"></span>&nbsp;<span tkey="lbl_refresh_process">${TextKey("lbl_refresh_process")}</span></span>`)
                .insertBefore($element);

            // Xóa sự kiện click cũ (nếu có) trước khi gắn sự kiện mới
            $newSpan.off('click').on('click', function () {
                settings.onClick.call(this, $element, settings);
            });
        }
        this[0].settings = settings;
    }
    return this;
};

async function GenerateDeviceId(length = 32) {
    try {
        // 1. Lấy vân tay phần cứng từ thư viện
        const fp = await FingerprintJS.load();
        const fpResult = await fp.get();
        const rawFingerprint = fpResult.visitorId;

        // 2. Tạo chuỗi UUID ngẫu nhiên bảo mật cao
        const uniqueUuid = crypto.randomUUID();

        // 3. Gộp lại thành chuỗi tổng hợp
        const rawCombinedString = `${rawFingerprint}_${uniqueUuid}`;

        // 4. Băm chuỗi tổng hợp sang SHA-256
        const msgBuffer = new TextEncoder().encode(rawCombinedString);
        const hashBuffer = await crypto.subtle.digest('SHA-256', msgBuffer);
        const hashArray = Array.from(new Uint8Array(hashBuffer));

        // 5. Chuyển thành chuỗi văn bản hoàn chỉnh (Gốc dài 64 ký tự)
        const fullHash = hashArray.map(b => b.toString(16).padStart(2, '0')).join('');

        // 🎯 6. CẮT THEO SỐ KÝ TỰ ĐƯỢC TRUYỀN VÀO
        return fullHash.substring(0, length);

    } catch (error) {
        console.error("Lỗi khi sinh mã thiết bị:", error);
        // Fallback trả về UUID nếu máy lỗi, xóa dấu gạch ngang và cắt theo số ký tự yêu cầu
        const fallbackUuid = crypto.randomUUID().replace(/-/g, '');
        return fallbackUuid.substring(0, length);
    }
}
async function GetBrowserDevice() {
    // 1. DEVICE_ID (Sử dụng hàm băm 32 ký tự kết hợp Fingerprint + UUID)
    const DEVICE_ID = localStorage.getItem('id')

    // Lấy thông tin User Agent gốc để phân tích PLATFORM, OS_VERSION
    const ua = navigator.userAgent;

    // 2. PLATFORM (Trình duyệt nào)
    let PLATFORM = "Unknown Browser";
    if (ua.includes("Chrome") && !ua.includes("Chromium") && !ua.includes("Edg")) PLATFORM = "Google Chrome";
    else if (ua.includes("Safari") && !ua.includes("Chrome")) PLATFORM = "Safari";
    else if (ua.includes("Edg")) PLATFORM = "Microsoft Edge";
    else if (ua.includes("Firefox")) PLATFORM = "Firefox";

    // 3. DEVICE_NAME (Tên máy - Trình duyệt GIẤU, đây là cách tối ưu nhất)
    // Trình duyệt đéo cho lấy tên máy (ví dụ: "Laptop-Cua-Hai"). Chỉ lấy được hệ điều hành + cấu hình thô.
    let DEVICE_NAME = "Unknown Device";
    if (ua.includes("Windows")) DEVICE_NAME = "Windows PC";
    else if (ua.includes("Macintosh")) DEVICE_NAME = "MacBook/iMac";
    else if (ua.includes("iPhone")) DEVICE_NAME = "iPhone";
    else if (ua.includes("Android")) DEVICE_NAME = "Android Device";
    // Cộng thêm thông tin màn hình để dễ phân biệt các máy trong DB
    DEVICE_NAME += ` (${window.screen.width}x${window.screen.height})`;

    // 4. OS_VERSION (Phiên bản hệ điều hành)
    let OS_VERSION = "Unknown OS Version";
    const osRegex = /(Windows NT [0-9.]+)|(Mac OS X [0-9._]+)|(iPhone OS [0-9_]+)|(Android [0-9.]+)/;
    const osMatch = ua.match(osRegex);
    if (osMatch) {
        OS_VERSION = osMatch[0].replace("Windows NT 10.0", "Windows 10/11") // Rút gọn cho đẹp DB
            .replace(/_/g, ".");
    }

    // 5. APP_VERSION (Phiên bản ứng dụng ERP của công ty ông)
    // Cái này ông định nghĩa trong code tĩnh/file config của dự án Web, ví dụ:
    const APP_VERSION = "web.2026.06.08";

    // 6. IP_ADDRESS (Địa chỉ IP của Client)
    //CHÚ Ý: Javascript thuần không lấy được IP của máy. Phải gọi qua 1 service trung gian (Mượn tạm Cloudflare)
    let IP_ADDRESS = "0.0.0.0";
    // try {
    //     const ipResponse = await fetch('https://1.1.1.1/cdn-cgi/trace');
    //     const ipData = await ipResponse.text();
    //     // Cắt chuỗi lấy đoạn ip=...
    //     const ipMatch = ipData.match(/ip=([0-9a-fA-F.:]+)/);
    //     if (ipMatch) IP_ADDRESS = ipMatch[1];
    // } catch (e) {
    //     console.error("Không lấy được IP công cộng, thử dùng WebRTC hoặc để Server tự bắt IP khi nhận Request.");
    // }

    // 7. FCM_TOKEN (Token gửi thông báo Firebase)
    // CHÚ Ý: Ông phải cài SDK Firebase Cloud Messaging và được User bấm "Cho phép (Allow)" nhận thông báo thì mới lấy được.
    let FCM_TOKEN = null;
    // try {
    //     if ('serviceWorker' in navigator && typeof messaging !== 'undefined') {
    //         FCM_TOKEN = await messaging.getToken({ vapidKey: 'MÃ_VAPID_KEY_FIREBASE_CỦA_ÔNG' });
    //     }
    // } catch (e) {
    //     FCM_TOKEN = "NOT_GRANTED_OR_ERROR";
    // }

    // 🎯 ĐÓNG GÓI TRẢ VỀ ĐỐI TƯỢNG ĐẸP ĐẼ
    return {
        DEVICE_ID,
        DEVICE_NAME,
        PLATFORM,
        OS_VERSION,
        APP_VERSION,
        FCM_TOKEN,
        IP_ADDRESS
    };
}

function GetHeightMain() {
    let Height = $(window).height();
    if ($("#info").length > 0) {
        Height = Height - $("#info").outerHeight();
    }
    if ($("#box_header").length > 0) {
        Height = Height - $("#box_header").outerHeight();
    }
    if ($("#footer").length > 0) {
        Height = Height - $("footer").outerHeight();
    }
    return Height;
}
function GetHeightBody() {
    let Height = window.innerHeight;
    if ($("#info").length > 0) {
        Height = Height - $("#info").outerHeight();
    }
    if ($("#box_header").length > 0) {
        Height = Height - $("#box_header").outerHeight();
    }
    if ($("#footer").length > 0) {
        Height = Height - $("#footer").outerHeight();
    }
    if ($("footer").length > 0) {
        Height = Height - $("footer").outerHeight();
    }
    if (Height < 500) {
        Height = 500;
    }
    return Height;
}

function CheckIsValidDate(input) {
    var status = false;
    if (!input || input.length <= 0) {
        status = false;
    } else {
        var result = new Date(input);
        if (result === 'Invalid Date') {
            status = false;
        } else {
            status = true;
        }
    }
    return status;
}
function GetDate(date) {
    return kendo.toString(date, "yyyy'-'MM'-'dd", "u");
}
function GetHour(date) {
    return kendo.toString(date, "yyyy'-'MM'-'dd HH:00:00", "u");
}
function GetMinute(date) {
    return kendo.toString(date, "yyyy'-'MM'-'dd HH:mm:00", "u");
}
function GetTime(date) {
    return kendo.toString(date, "yyyy'-'MM'-'dd HH:mm:ss", "u");
}
function GetFormatDate(date) {
    return kendo.toString(date, "yyyy'-'MM'-'dd", "u");
}
function GetDateTime(date) {
    return kendo.toString(date, "yyyy'-'MM'-'dd HH:mm:ss", "u");
}
function GetStartDate(date) {
    return kendo.toString(date, "yyyy'-'MM'-'dd 00:00:00", "u");
}
function GetEndDate(date) {
    return kendo.toString(date, "yyyy'-'MM'-'dd 23:59:59", "u");
}
function PeriodStart(date, start = 1) {
    if (start == 1) {
        return new Date(date.getFullYear(), date.getMonth(), 1);
    }
    else {
        if (date.getDate() >= start) {
            return new Date(date.getFullYear(), date.getMonth(), start);
        }
        else {
            return new Date(date.getFullYear(), date.getMonth() - 1, start);
        }
    }
}
function PeriodEnd(date, start = 1) {
    let Math = null;
    if (start == 1) {
        Math = (date.getMonth() == 11) ? (new Date(date.getFullYear() + 1, 0, 1)) : (new Date(date.getFullYear(), date.getMonth() + 1, 1));
        Math.setDate(Math.getDate() - 1);
    }
    else {
        if (date.getDate() >= start) {
            const nextdate = date.FirstDayNextMonth();
            Math = new Date(nextdate.getFullYear(), nextdate.getMonth(), start);
        }
        else {
            Math = new Date(date.getFullYear(), date.getMonth(), start);
        }
        Math.setDate(Math.getDate() - 1);
    }
    return Math;
}
function PeriodMonthView(date, start) {
    const end = PeriodEnd(date, start);
    return end.getMonth();
}
function PeriodYearView(date, start) {
    const end = PeriodEnd(date, start);
    return end.getFullYear();
}
function PeriodMonth(date, start) {
    const end = PeriodEnd(date, start);
    let endTime = new Date(end.getFullYear(), end.getMonth(), end.getDate(), 23, 59, 59);
    if (new Date() > endTime) {
        endTime.setMonth(endTime.getMonth() + 1);
        return endTime.getMonth();
    }
    return endTime.getMonth();
}
function IsInt(value) {
    if (isNaN(value)) {
        return false;
    }
    let x = parseFloat(value);
    return (x | 0) === x;
}
function IsTypeBool(value) {
    if (value === 1 || value === 0 || value === true || value === false)
        return true;
    else
        return false;
}
/* Hàm trì hoãn thời gian trước khi biến được khởi tạo */
function Delay(args, callback, milliseconds = 100) {
    /* Trì hoãn thời gian trước khi biến được khởi tạo */
    let variable = window;
    const keys = args.split(".");
    keys.forEach(x => variable = variable[x]);
    typeof variable !== "undefined" ? callback(args) : setTimeout(function () { Delay(args, callback, milliseconds) }, milliseconds);
}
/* Hàm trì hoãn thời gian trước khi function được khởi tạo */
function DelayFunc(args, callback, milliseconds = 100) {
    /* Trì hoãn thời gian trước khi func được khởi tạo */
    let func = window;
    const keys = args.split(".");
    keys.forEach(x => func = func[x]);
    typeof func === "function" ? callback(args) : setTimeout(function () { DelayFunc(args, callback, milliseconds); }, milliseconds);
}
/* Hàm trì hoãn thời gian trước khi biến thay đổi giá trị */
function DelayValue(args, callback, milliseconds = 100, value = undefined) {
    /* Trì hoãn thời gian trước khi biến được khởi tạo */
    let variable = window;
    const keys = args.split(".");
    keys.forEach(x => variable = variable[x]);
    variable !== value ? callback(args) : setTimeout(function () { DelayValue(args, callback, milliseconds, value) }, milliseconds);
}
/* Hàm tính khoảng cách giữa 2 element dom, ví dụ khoảng cách giữa 2 thẻ div */
function distanceBetweenElements(elementOne, elementTwo) {
    let distance = -1;

    const x1 = elementOne.offset().top;
    const y1 = elementOne.offset().left;
    const x2 = elementTwo.offset().top;
    const y2 = elementTwo.offset().left;
    const xDistance = x1 - x2;
    const yDistance = y1 - y2;

    distance = Math.sqrt(
        (xDistance * xDistance) + (yDistance * yDistance)
    );

    return distance;
}
/* Hàm gọi funtion kiểu parameter */
function Execute(scope, fn, args) {
    var isEmptyScope = true;
    for (var a in scope) {
        isEmptyScope = false;
        break;
    }
    if (typeof scope !== "undefined") {
        if (!(fn in scope && typeof scope[fn] === "function")) {
            return false;
        }
        scope[fn].bind(scope)(args);
    } else {
        if (typeof window !== "undefined") {
            var functionToExecute = this[fn];
            if (typeof functionToExecute !== 'function') {
                return false;
            }
            scope = (isEmptyScope) ? window : scope;
            functionToExecute.call(scope, args);
        }
    }
}
/* Hàm bắn popup comfirm hỏi OK / CANCEL */
async function kendoConfirm(msg) {
    return new Promise(function (resolve, reject) {
        kendo.confirm(msg)
            .done(function () {
                resolve(true);
            })
            .fail(function () {
                resolve(false);
            });
    });
}
/* Hàm bắn dialog hỏi quyền cấu hình giao diện */
async function kendoPerSetting(msg) {
    return new Promise(function (resolve, reject) {
        if (!window.ui)
            window.ui = {};
        if (!window.ui.dl_PerSetting) {
            msg = msg || "Permission confirmation?";
            if ($("#dl_PerSetting").length === 0) {
                $("body").append(`<div id='dl_PerSetting'></div>`);
            }
            window.ui.dl_PerSetting = $(`#dl_PerSetting`).kendoDialog({
                title: msg,
                modal: true,
                visible: false,
                content: `<input type="password" id="PassSetting" class="k-textbox" style="width:100%;" />`,
                open: function () {
                    $("#PassSetting").val("");
                },
                actions: [
                    {
                        text: 'OK',
                        primary: true,
                        action: function () {
                            $.post("/Build/CheckPersmisson", { pass: $("#PassSetting").val() })
                                .done(function (rs) {
                                    if (rs === "True") {
                                        resolve(true);
                                    }
                                    else {
                                        resolve(false);
                                    }
                                });
                        }
                    },
                    {
                        text: 'CANCEL',
                        action: function () {
                            resolve(false);
                        }
                    }
                ]
            }).data("kendoDialog");
            $("#PassSetting").val("");
        }
        if (window.ui.dl_PerSetting)
            window.ui.dl_PerSetting.open();
    });
}
/* Hàm reader đọc nội dung file */
async function ReaderFile(file) {
    return new Promise((resolve, reject) => {
        const fr = new FileReader();
        fr.onload = (e) => resolve(e.target.result);
        fr.onerror = (err) => reject(err);
        fr.readAsText(file);
    });
}

function InitLookupWindow(mWindowName, mGridName, mGridColumn, mDataSource) {
    var win = $("#" + mWindowName).data("kendoWindow");
    if (!win) {
        win = $("#" + mWindowName).kendoWindow({
            title: GetResource('SEARCH'),
            visible: false,
            width: 1000,
            actions: ["close"],
            modal: true,
        }).data("kendoWindow");
        $("#" + mGridName).kendoGrid({
            dataSource: mDataSource,
            //pageable: true,
            columns: mGridColumn,
            editable: false,
            filterable: {
                mode: "row",
            },
            selectable: "row",
            height: 400,
            scrollable: true,
            sortable: true,
            pageable: {
                buttonCount: 5,
            },
        });
    }
    win.center();
    win.open();
    $("#" + mGridName).data("kendoGrid").refresh();
}
function CloseKendoWindow(kendoWindowName) {
    if ($("#" + kendoWindowName).data().kendoWindow) {
        $("#" + kendoWindowName).data().kendoWindow.close();
    }
}
function OpenKendoWindow(kendoWindowName) {
    if ($("#" + kendoWindowName).data().kendoWindow) {
        $("#" + kendoWindowName).data().kendoWindow.center();
        $("#" + kendoWindowName).data().kendoWindow.open();
    }
}
function OpenFullKendoWindow(kendoWindowName) {
    if ($("#" + kendoWindowName).data().kendoWindow) {
        $("#" + kendoWindowName).data().kendoWindow.center();
        $("#" + kendoWindowName).data().kendoWindow.open().maximize();
    }
}
function StartProgress(ProgressName) {
    kendo.ui.progress($("#" + ProgressName), true);
}
function EndProgress(ProgressName) {
    kendo.ui.progress($("#" + ProgressName), false);
}


function GetMenu() {
    StartProgress('MainLayout');
    $.ajax({
        dataType: "json",
        url: "/Home/GetMenu",
        success: function (data, textStatus, jqXHR) {
            if (data.Errors) {
                var msg = data.Errors.SERVER.errors[0];
                alert(msg);
                return;
            }
            $('nav').html(data);
            EndProgress('MainLayout');
        },
        error: function (xhr, ajaxOptions, thrownError) {
            EndProgress('MainLayout');
            alert(xhr.status);
            alert(thrownError);
        }
    });
}

function InitPage() {
    $.ajax({
        dataType: "json",
        url: "/Home/InitPage",
        success: function (data, textStatus, jqXHR) {
            if (data.Errors) {
                var msg = data.Errors.SERVER.errors[0];
                alert(msg);
                return;
            }
            $('nav#menu-wrap').html(data[1]);
        },
        error: function (xhr, ajaxOptions, thrownError) {
            alert(xhr.status);
            alert(thrownError);
        }
    });
}

function ShowTooltip(val, pos) {
    var position = (pos !== "right" && pos !== "left" && pos !== "top") ? "right" : pos;
    var tooltip = $("#" + val.id).kendoTooltip({
        filter: "div",
        autoHide: false,
        content: val.message,
        position: position,
    }).data("kendoTooltip");
    tooltip.show($("#" + val.id));
}
function ShowTooltipInline(ele, val) {
    var tooltip = ele.kendoTooltip({
        filter: "div",
        autoHide: false,
        content: val.message,
        position: "right",
    }).data("kendoTooltip");
    tooltip.show(ele);
}
function InitResource() {
    let l = localStorage.getItem("lang");
    SystemVar.LangID = (l && l !== null && l !== "") ? l : navigator.language.substr(0, 2);

    if ($(".ToolbarList a[id*='btnAdd_']").length !== 0) {
        $(".ToolbarList a[id*='btnAdd_']").contents().last()[0].textContent = GetResource('ADD');
    }
    if ($(".ToolbarList a[id*='btnEdit_']").length !== 0) {
        $(".ToolbarList a[id*='btnEdit_']").contents().last()[0].textContent = GetResource('EDIT');
    }
    if ($(".ToolbarList a[id*='btnUpdate_']").length !== 0) {
        $(".ToolbarList a[id*='btnUpdate_']").contents().last()[0].textContent = GetResource('SAVE');
    }
    if ($(".ToolbarList a[id*='btnDelete_']").length !== 0) {
        $(".ToolbarList a[id*='btnDelete_']").contents().last()[0].textContent = GetResource('DELETE');
    }
    if ($(".ToolbarList a[id*='btnPrint_']").length !== 0) {
        $(".ToolbarList a[id*='btnPrint_']").contents().last()[0].textContent = GetResource('PRINT');
    }
    if ($(".ToolbarList a[id*='btnRefresh_']").length !== 0) {
        $(".ToolbarList a[id*='btnRefresh_']").contents().last()[0].textContent = GetResource('REFRESS');
    }
    if ($(".ToolbarList a[id*='btnConfig_']").length !== 0) {
        $(".ToolbarList a[id*='btnConfig_']").last()[0].innerHTML = GetResource('CONFIG');
    }
    if ($(".ToolbarEditor a[id*='btnSave_']").length !== 0) {
        $(".ToolbarEditor a[id*='btnSave_']").last()[0].innerHTML = GetResource('SAVE');
    }
    if ($(".ToolbarEditor a[id*='btnCancel_']").length !== 0) {
        $(".ToolbarEditor a[id*='btnCancel_']").contents().last()[0].textContent = GetResource('CANCEL');
    }

    if ($("#btnAdd").length !== 0) {
        $("#btnAdd").contents().last()[0].textContent = GetResource('ADD');
    }
    if ($("#btnEdit").length !== 0) {
        $("#btnEdit").contents().last()[0].textContent = GetResource('EDIT');
    }
    if ($("#btnDelete").length !== 0) {
        $("#btnDelete").contents().last()[0].textContent = GetResource('DELETE');
    }
    if ($("#btnUpdate").length !== 0) {
        $("#btnUpdate").contents().last()[0].textContent = GetResource('SAVE');
    }
    $("#btnConfig").text(GetResource('CONFIG'));

    if ($("#btnRefresh").length !== 0) {
        $("#btnRefresh").contents().last()[0].textContent = GetResource('REFRESS');
    }
    $("#btnSaveAndClose").html(GetResource('SAVE'));
    if ($("#btncancel").length !== 0) {
        $("#btncancel").contents().last()[0].textContent = GetResource('CANCEL');
    }
    $("#btnClose").text(GetResource('CLOSE'));
    $("#btnSaveConfig").text(GetResource('SAVE'));
    $("#btnSaveI").text(GetResource('SAVE'));
    $("#btnCancelConfig").text(GetResource('CANCEL'));
    $("#btnSearch").text(GetResource('SEARCH'));
    $("#lblDataPeriod").text(GetResource('DATA_PERIOD'));
    $("#lblFromDate").text(GetResource('FROM_DATE'));
    $("#lblToDate").text(GetResource('TO_DATE'));
    $("#lblList").text(GetResource('LIST'));
    $("#btnExportExcel").text(GetResource('Excel'));
    if ($("#btnPrintRecord").length !== 0) {
        $("#btnPrintRecord").contents().last()[0].textContent = GetResource('PRINT');
    }
    if ($("#tbnPrint").length !== 0) {
        $("#tbnPrint").contents().last()[0].textContent = GetResource('PRINT');
    }
    if ($("#btnPrint").length !== 0) {
        $("#btnPrint").contents().last()[0].textContent = GetResource('PRINT');
    }
    $("#btnAddDetail").html('<span class="k-icon k-i-k-icon k-i-ungroup"></span>' + GetResource('ADD'));
    $("#btnDelDetail").html('<span class= "k-icon k-i-k-icon k-i-delete" ></span >' + GetResource('DELETE'));

}

function CheckEmptyField(ArrId) {
    var array = ArrId;
    for (var i = 0; i < array.length; i++) {
        var id = array[i];
        var datarole = $("#" + id)[0].attributes["data-role"];
        if (datarole !== undefined) {
            if (datarole.value === "dropdownlist") {
                let parentid = "PARENT_" + id;
                $("#" + id).parent().attr('id', parentid);
                if (viewModel.CurrentRow[id] === '' || viewModel.CurrentRow[id] === undefined)
                    return { message: GetMessage('DATA_EMPTY_FIELD'), id: parentid, pass: false };
            }
            if (datarole.value === "numerictextbox") {
                let parentid = "PARENT_" + id;
                $("#" + id).parent().attr('id', parentid);
                if (viewModel.CurrentRow[id] === '')
                    return { message: GetMessage('DATA_EMPTY_FIELD'), id: parentid, pass: false };
                continue;
            }
        }
        if (viewModel.CurrentRow[id] === '' || viewModel.CurrentRow[id] === undefined)
            return { message: GetMessage('DATA_EMPTY_FIELD'), id: id, pass: false };
    }
};

function CheckEmpty(ArrId, CurrentRow) {
    var array = ArrId;
    for (var i = 0; i < array.length; i++) {
        var id = array[i];
        if ($("#" + id).length !== 0) {
            var datarole = $("#" + id)[0].attributes["data-role"];
            if (datarole !== undefined) {
                if (datarole.value === "dropdownlist") {
                    let parentid = "PARENT_" + id;
                    $("#" + id).parent().attr('id', parentid);
                    if (CurrentRow[id] === "" || CurrentRow[id] === undefined)
                        return { message: GetMessage('DATA_EMPTY_FIELD'), id: parentid, pass: false };
                }
                if (datarole.value === "combobox") {
                    let parentid = "PARENT_" + id;
                    $("#" + id).parent().attr('id', parentid);
                    if (CurrentRow[id] === "" || CurrentRow[id] === undefined)
                        return { message: GetMessage('DATA_EMPTY_FIELD'), id: parentid, pass: false };
                }
                if (datarole.value === "numerictextbox") {
                    let parentid = "PARENT_" + id;
                    $("#" + id).parent().attr('id', parentid);
                    if (CurrentRow[id] === '')
                        return { message: GetMessage('DATA_EMPTY_FIELD'), id: parentid, pass: false };
                    continue;
                }
            }
        } else {
            if (CurrentRow[id] === '' || CurrentRow[id] === undefined)
                return { message: GetMessage('DATA_EMPTY_FIELD') + " " + id, id: "", pass: false };
        }
        if (CurrentRow[id] === '' || CurrentRow[id] === undefined)
            return { message: GetMessage('DATA_EMPTY_FIELD'), id: id, pass: false };
    }
};

function PreviewTransaction(url, data) {
    StartProgress('popup_editor');
    StartProgress('myModal');
    $.ajax({
        dataType: "json",
        url: url,
        data: data,
        success: function (data, textStatus, jqXHR) {
            if (data.Errors) {
                EndProgress('popup_editor');
                EndProgress('myModal');
                var mgs = data.Errors.SERVER.errors[0];
                alert(mgs);
                return;
            }

            $("#PreviewWindow").kendoWindow({
                visible: false,
                title: $("#lblCurrentTitle").text(),
                actions: ["close"],
                width: 520,
                modal: true
            });

            if ($('#PreviewWindow').data().kendoWindow)
                $('#PreviewWindow').data().kendoWindow.center().toFront().maximize();
            $('#PreviewWindow').data().kendoWindow.open();

            var fileName = data;
            var FileURL = window.location.protocol + "//" + window.location.host + "/" + fileName;
            $('#PreviewMain').html('<embed style="width:100%;height:100%" name="plugin" src="' + FileURL + '" type="application/pdf" internalinstanceid="5" />');
            SystemVar.ExportUrl = fileName.substr(0, fileName.lastIndexOf('.'));

            EndProgress('popup_editor');
            EndProgress('myModal');
        },
        error: function (xhr, ajaxOptions, thrownError) {
            EndProgress('popup_editor');
            EndProgress('myModal');
            alert(xhr.status);
            alert(thrownError);
        }
    });
}

function PreviewTransactionByProgressId(url, data, ProgressId) {
    StartProgress(ProgressId);
    $.ajax({
        dataType: "json",
        url: url,
        data: data,
        success: function (data, textStatus, jqXHR) {
            if (data.Errors) {
                EndProgress(ProgressId);
                var mgs = data.Errors.SERVER.errors[0];
                alert(mgs);
                return;
            }

            $("#PreviewWindow").kendoWindow({
                visible: false,
                title: $("#lblCurrentTitle").text(),
                actions: ["close"],
                width: 520,
                modal: true
            });

            if ($('#PreviewWindow').data().kendoWindow)
                $('#PreviewWindow').data().kendoWindow.center().toFront().maximize();
            $('#PreviewWindow').data().kendoWindow.open();

            var fileName = data;
            var FileURL = window.location.protocol + "//" + window.location.host + "/" + fileName;
            $('#PreviewMain').html('<embed style="width:100%;height:100%" name="plugin" src="' + FileURL + '" type="application/pdf" internalinstanceid="5" />');
            SystemVar.ExportUrl = fileName.substr(0, fileName.lastIndexOf('.'));

            EndProgress(ProgressId);
        },
        error: function (xhr, ajaxOptions, thrownError) {
            EndProgress(ProgressId);
            alert(xhr.status);
            alert(thrownError);
        }
    });
}

function SetDataMuiti(Obj, char) {
    var c = (char !== "" && char !== null && char !== undefined) ? char : ",";
    var StringList = "";
    if (Obj === "" || Obj === undefined || Obj === null || (typeof Obj) === "string") {
        StringList = Obj.replace(/\,/g, c);
        return StringList;
    }
    if (Obj.length === 0) {
        return StringList;
    }
    if ((Obj instanceof Object) === true && (typeof Obj) === "object") {
        for (var i = 0; i < Obj.length; i++) {
            if (i === (Obj.length - 1)) {
                StringList += Obj[i];
            }
            else {
                StringList += Obj[i] + c;
            }
        }
        return StringList;
    }
};

function GetDataMuiti(strObj, char) {
    var c = (char !== "" && char !== null && char !== undefined) ? char : ",";
    var Obj = [];
    if (strObj === "") {
        return strObj;
    }
    if ((strObj instanceof Object) === true && (typeof strObj) === "object") {
        return strObj;
    }
    var reg = new RegExp("\\" + c + "\\s*", "g");
    strObj = strObj.replace(reg, c);
    Obj = strObj.split(c);
    return Obj;
};

function NotificationSaveSuccess() {
    //var popupNotification = $("#popupNotification").kendoNotification({ position: {
    //    pinned: true,
    //    top: 5,
    //    right: 10},
    //    autoHideAfter: 2000
    //    }).data("kendoNotification");
    //popupNotification.show(GetResource('SAVE_SUCCESSFUL'));

    var popupNotification = $("#popupNotification").kendoNotification().data("kendoNotification");
    popupNotification.show(GetResource('SAVE_SUCCESSFUL'));
}

function NotificationDeleteSuccess() {
    var popupNotification = $("#popupNotification").kendoNotification().data("kendoNotification");
    popupNotification.show(GetResource('DELETE_SUCCESSFUL'));
}
function NotificationError() {
    var popupNotification = $("#popupNotification").kendoNotification().data("kendoNotification");
    popupNotification.show(GetResource('DELETE_SUCCESSFUL'));
}
function capitalizeFirstLetter(string) {
    return string.charAt(0).toUpperCase() + string.slice(1);
}
/*--------Get Query String---------*/
function getQueryString(field, url) {
    var href = url ? url : window.location.href;
    var reg = new RegExp('[?&]' + field + '=([^&#]*)', 'i');
    var string = reg.exec(href);
    return string ? string[1] : null;
};

function GetDataAjax(url, data, param) {
    $.ajax({
        type: "GET",
        url: url,
        contentType: "application/json; charset=utf-8",
        dataType: 'json',
        data: data,
        success: function (result) {
            viewModel.set(param, result);
        }
    });
};

/Encode và Decode HTML/
function htmlEncode(value) {
    return $('<div/>').text(value).html();
}

function htmlDecode(value) {
    return $('<div/>').html(value).text();
}
/*lấy danh sách con cây thư mục*/
function getListChildren(dataItem, distance) {
    var List = []; List.push(dataItem.Id);
    if (dataItem.HasChildren) {
        dataItem.SubDataItem.forEach(function (child) {
            List.push(child.Id);
            child.SubDataItem.forEach(function (SubDataItem) {
                List.push(SubDataItem.Id);
                var SubList = getListChildren(SubDataItem, distance + 1);
                List = jQuery.unique(List.concat(SubList));
            });
        });
    }
    return List;
}

/*----------- Vẽ menu -----------------*/
GetSubMenu = function (PARENT_ID, List) {
    var str = "";
    List.map(function (a) {
        if (a.PARENT_ID === PARENT_ID) {
            href = (a.CONTROLLER !== "" && a.ACTION !== 0) ? ('../' + a.CONTROLLER + '/' + a.ACTION) : 'javascript:void(0)'
            if (a.MENU_LEVEL === 3) {
                str += '<li><a tkey="mnu_' + a.MENU_ID + '" href="' + href + '">' + a.MENU_TITLE + '</a></li>';
            }
            if (a.MENU_LEVEL === 2) {
                str += '<li><a tkey="mnu_' + a.MENU_ID + '" class="title" href="' + href + '">' + a.MENU_TITLE + '</a>';
                listmenu = List.filter(function (c) { return (c.PARENT_ID === a.MENU_ID) });
                if (listmenu.length > 0) {
                    str += '<ul>';
                    str += GetSubMenu(a.MENU_ID, List);
                    str += '</ul>';
                }
                str += '</li>\n';
            }
            if (a.MENU_LEVEL === 1) {
                str += '<li class="module"><a href="' + href + '">';
                if (a.MENU_ICON !== "") {
                    str += '<i class="menu-icon fa ' + a.MENU_ICON + '"></i>';
                }
                str += '<span tkey="mnu_' + a.MENU_ID + '" class="menu-text">' + a.MENU_TITLE + '</span></a>';
                listmenu = List.filter(function (c) { return (c.PARENT_ID === a.MENU_ID) });
                if (listmenu.length > 0) {
                    str += '<b class="arrow"></b>'
                    str += '<ul class="subs">'
                    str += GetSubMenu(a.MENU_ID, List);
                    str += '</ul>';
                }
                str += '</li>';
            }
        }
    });
    return str;
}
/*-------------PERSONAL MENU-----------*/
GetPersonalMenu = function (PARENT_ID, List, data_parent) {
    var str = "", coll = 0;
    List.map(function (a) {
        if (a.PARENT_ID === PARENT_ID) {
            let href = (a.CONTROLLER !== "" && a.ACTION !== "") ? ('../' + a.CONTROLLER + '/' + a.ACTION) : 'javascript:void(0)';
            if (a.SEF_URL.trim() !== "")
                href = "/" + a.SEF_URL;
            if (a.MENU_LEVEL === 2) {
                str += '<li><a tkey="mnu_' + a.MENU_ID + '" href="' + href + '">' + a.MENU_TITLE + '</a>';
                str += '</li>\n';
            }
            if (a.MENU_LEVEL === 1) {
                listmenu = List.filter(function (c) { return (c.PARENT_ID === a.MENU_ID) });
                str += (listmenu.length > 0) ? '<li class="list-group-item list-toggle">' : '<li class="list-group-item">';
                if (listmenu.length > 0) {
                    coll = coll + 1; var hr = "#collapse-" + data_parent + "-" + coll;
                    var data_p = (data_parent !== "" || data_parent !== null) ? ("#" + data_parent) : "";
                    str += '<a data-toggle="collapse" data-parent="' + data_p + '" href="' + hr + '">';
                    if (a.MENU_ICON !== "") { str += '<i class="fa ' + a.MENU_ICON + '"></i>'; }
                    str += ' <span tkey="mnu_' + a.MENU_ID + '">' + a.MENU_TITLE + '</span></a>';
                    str += '<ul id="' + "collapse-" + data_parent + "-" + coll + '" class="sub collapse">'
                    str += GetPersonalMenu(a.MENU_ID, List, data_parent);
                    str += '</ul>';
                } else {
                    str += '<a href="' + href + '">';
                    if (a.MENU_ICON !== "") { str += '<i class="fa ' + a.MENU_ICON + '"></i>'; }
                    str += ' <span tkey="mnu_' + a.MENU_ID + '">' + a.MENU_TITLE + '</span></a>';
                }
                str += '</li>';
            }
        }
    });
    return str;
}

/*--- random string -----*/
function randString(x) {
    var s = "";
    while (s.length < x && x > 0) {
        var r = Math.random();
        s += (r < 0.1 ? Math.floor(r * 100) : String.fromCharCode(Math.floor(r * 26) + (r > 0.5 ? 97 : 65)));
    }
    return s;
}
/*------------- upload file -----------*/
handleImages = function (event, url, selector, field, formData) {
    var input = event.target;
    for (var i = 0; i < input.files.length; i++) {
        if (input.files[i].size > 1 * 1024 * 1024) {
            alert("Cỡ ảnh không được quá 1MB!");
            return;
        }
        var TypeArr = ['image/jpg', 'image/jpeg', 'image/jpe', 'image/jfif', 'image/gif', 'image/png', 'image/tif', 'image/tiff', 'image/bmp', 'image/dib'];
        if ($.inArray(input.files[i].type, TypeArr) === -1) {
            alert(input.files[i].name + " không phải là file ảnh.")
            return;
        }
    }
    $.ajax({
        dataType: "json",
        url: url,
        type: 'POST',
        data: formData,
        processData: false,
        contentType: false,
        success: function (data) {
            if (data.Errors) {
                alert(data.Errors.SERVER.errors[0]);
                return;
            }
            if (data.length !== 0 && data[0][field] !== "AAAAAA==" && data[0][field] !== null)
                $(selector).attr("src", 'data:image/*;base64,' + data[0][field]);
            else
                $(selector).attr("src", "../../Images/user.jpg");
        }
    })
};
/*---------------------------------------------------*/
function getSchemaSource(_data, _tableName) {
    var SchemaSource = new kendo.data.DataSource({
        data: _data,
        batch: true,
        schema: {
            errors: "Errors",
            model: {
                id: 'PR_KEY',
                fields: {
                    PR_KEY: { type: "number" },
                    MENU_ID: { type: "string" },
                    GRID_NAME: { type: "string" },
                    DATA_TYPE: { type: "string" },
                    COLUMN_NAME: { type: "string" },
                    TITLE: { type: "string" },
                    WIDTH: { type: "number" },
                    VISIBLE: { type: "boolean" },
                    VISIBLEINDEX: { type: "number" },
                    REQUIRE: { type: "boolean" },
                    FIXCOLUMN: { type: "boolean" },
                    IS_SUM: { type: "boolean" },
                    AGGREGATE: { type: "string" },
                    SORT: { type: "string" },
                }
            }
        },
        pageSize: 100,
        filter: { field: "GRID_NAME", operator: "eq", value: _tableName },
        sort: [{ field: "VISIBLEINDEX", dir: "ASC" }],
    });
    SchemaSource.read();
    return SchemaSource;
}

function getViewSchemaSource(_data, _tableName) {
    var SchemaSource = new kendo.data.DataSource({
        data: _data,
        batch: true,
        schema: {
            errors: "Errors",
            model: {
                fields: {
                    PR_KEY: { type: "number" },
                    MENU_ID: { type: "string" },
                    GRID_NAME: { type: "string" },
                    DATA_TYPE: { type: "string" },
                    COLUMN_NAME: { type: "string" },
                    TITLE: { type: "string" },
                    WIDTH: { type: "number" },
                    VISIBLE: { type: "boolean" },
                    VISIBLEINDEX: { type: "number" },
                    REQUIRE: { type: "boolean" },
                    FIXCOLUMN: { type: "boolean" },
                    IS_SUM: { type: "boolean" },
                    AGGREGATE: { type: "string" },
                    SORT: { type: "string" },
                }
            }
        },
        filter: { field: "GRID_NAME", operator: "eq", value: _tableName },
        sort: [{ field: "VISIBLEINDEX", dir: "ASC" }],
    });
    SchemaSource.read();

    var view = SchemaSource.view();
    return view;
}

function GetNewObject(SchemaField) {
    var NewObject = {};
    for (var i = 0; i < SchemaField.length; i++) {
        var COLUMN_NAME = SchemaField[i]["COLUMN_NAME"];
        var DATA_TYPE = SchemaField[i]["DATA_TYPE"];
        if (DATA_TYPE === "boolean") {
            if (COLUMN_NAME.toUpperCase() === "ACTIVE") {
                NewObject[COLUMN_NAME] = true;
            }
            else {
                NewObject[COLUMN_NAME] = false;
            }
        }
        else if (DATA_TYPE === "number") {
            NewObject[COLUMN_NAME] = 0;
        }
        else if (DATA_TYPE === "Guid") {
            NewObject[COLUMN_NAME] = '00000000-0000-0000-0000-000000000000';
        }
        else if (DATA_TYPE === "date") {
            NewObject[COLUMN_NAME] = new Date();
        }
        else if (DATA_TYPE === "string") {
            if (COLUMN_NAME.toUpperCase() === "TRAN_NO") {
                NewObject[COLUMN_NAME] = 'YYYYYY';
            }
            else if (COLUMN_NAME.toUpperCase() === "USER_ID") {
                NewObject[COLUMN_NAME] = UserInfo.USER_ID;
            }
            else if (COLUMN_NAME.toUpperCase() === "ORGANIZATION_ID") {
                NewObject[COLUMN_NAME] = UserInfo.ORGANIZATION_ID;
            }
            else {
                NewObject[COLUMN_NAME] = "";
            }
        }
    }
    return NewObject;
}
$.getMultiScripts = function (arr, path) {
    var _arr = $.map(arr, function (scr) {
        return $.getScript((path || "") + scr);
    });
    _arr.push($.Deferred(function (deferred) {
        $(deferred.resolve);
    }));
    return $.when.apply($, _arr);
}

function SetCulture() {
    var d = (new Date().getDate()) + "." + (new Date().getMonth()) + "." + (new Date().getFullYear());
    var c = SystemVar.culture;
    scriptLoader(
        [
            '../../../Scripts/Common/kendo.messages.' + c + '.min.js?v=' + d
        ],
        function () {
            //kendo.culture(SystemVar.culture);
        }
    );
}


function scriptLoader(scripts, callback) {
    var count = scripts.length;
    function urlCallback(url) {
        return function () {
            //            console.log(url + ' was loaded (' + --count + ' more scripts remaining).');
            if (count < 1) {
                callback();
            }
        };
    }

    function loadScript(url) {
        var s = document.createElement('script');
        s.setAttribute('src', url);
        s.onload = urlCallback(url);
        document.head.appendChild(s);
    }

    for (var script of scripts) {
        loadScript(script);
    }
};
/* Loại bỏ mọi dấu và ký tự */
function change_alias(alias) {
    var str = $($.parseHTML(alias)).text();
    str = str.toLowerCase();
    str = str.replace(/à|á|ạ|ả|ã|â|ầ|ấ|ậ|ẩ|ẫ|ă|ằ|ắ|ặ|ẳ|ẵ/g, "a");
    str = str.replace(/è|é|ẹ|ẻ|ẽ|ê|ề|ế|ệ|ể|ễ/g, "e");
    str = str.replace(/ì|í|ị|ỉ|ĩ/g, "i");
    str = str.replace(/ò|ó|ọ|ỏ|õ|ô|ồ|ố|ộ|ổ|ỗ|ơ|ờ|ớ|ợ|ở|ỡ/g, "o");
    str = str.replace(/ù|ú|ụ|ủ|ũ|ư|ừ|ứ|ự|ử|ữ/g, "u");
    str = str.replace(/ỳ|ý|ỵ|ỷ|ỹ/g, "y");
    str = str.replace(/đ/g, "d");
    str = str.replace(/!|@|%|\^|\*|\(|\)|\+|\=|\<|\>|\?|\/|,|\.|\:|\;|\'|\"|\&|\#|\[|\]|~|\$|_|`|-|{|}|\||\\/g, " ");
    str = str.replace(/ + /g, " ");
    str = str.trim();
    return titleCase1(str);
}

function titleCase1(str) {
    return str.toLowerCase().replace(/(^|\s)\S/g, function (l) {
        return l.toUpperCase();
    });
}

function titleCase2(str) {
    var convertToArray = str.toLowerCase().split(' ');
    var result = convertToArray.map(function (val) {
        return val.replace(val.charAt(0), val.charAt(0).toUpperCase());
    });

    return result.join(' ');
}
function GetRes(key) {
    let name = key;
    try {
        name = GetResource(key)
    } catch (ex) {
        name = TextKey(key);
    }
    return name;
}
function GetPeriod(year, start = 1) {
    year = (typeof year === 'number' && year >= 1900 && year <= 10000) ? year : new Date().getFullYear();
    PeriodSource = [];
    var ALL_YEAR = new Date(year + 1, 0, 1);
    ALL_YEAR.setDate(ALL_YEAR.getDate() - 1);
    var QYI = new Date(year, 3, 1);
    QYI.setDate(QYI.getDate() - 1);
    var QYII = new Date(year, 6, 1);
    QYII.setDate(QYII.getDate() - 1);
    var QYIII = new Date(year, 9, 1);
    QYIII.setDate(QYIII.getDate() - 1);
    var QYIV = new Date(year + 1, 0, 1);
    QYIV.setDate(QYIV.getDate() - 1);
    var F_SIX_MONTH = new Date(year, 6, 1);
    F_SIX_MONTH.setDate(F_SIX_MONTH.getDate() - 1);
    var L_SIX_MONTH = new Date(year + 1, 0, 1);
    L_SIX_MONTH.setDate(L_SIX_MONTH.getDate() - 1);
    PeriodSource.push({ LIST_ORDER: 1, QNAME: GetRes("FORM_TO"), FROM_DATE: new Date(), THRU_DATE: new Date(), GROUP: "d" });
    PeriodSource.push({ LIST_ORDER: 2, QNAME: GetRes("ALL_YEAR") + " " + year, FROM_DATE: PeriodStart(new Date(year, 0, 1), start), THRU_DATE: PeriodEnd(ALL_YEAR, start), GROUP: "y" });
    PeriodSource.push({ LIST_ORDER: 3, QNAME: GetRes("QYI") + " " + year, FROM_DATE: PeriodStart(new Date(year, 0, 1), start), THRU_DATE: PeriodEnd(QYI, start), GROUP: "q" });
    PeriodSource.push({ LIST_ORDER: 4, QNAME: GetRes("QYII") + " " + year, FROM_DATE: PeriodStart(new Date(year, 3, 1), start), THRU_DATE: PeriodEnd(QYII, start), GROUP: "q" });
    PeriodSource.push({ LIST_ORDER: 5, QNAME: GetRes("QYIII") + " " + year, FROM_DATE: PeriodStart(new Date(year, 6, 1), start), THRU_DATE: PeriodEnd(QYIII, start), GROUP: "q" });
    PeriodSource.push({ LIST_ORDER: 6, QNAME: GetRes("QYIV") + " " + year, FROM_DATE: PeriodStart(new Date(year, 9, 1), start), THRU_DATE: PeriodEnd(QYIV, start), GROUP: "q" });
    PeriodSource.push({ LIST_ORDER: 7, QNAME: GetRes("F_SIX_MONTH") + " " + year, FROM_DATE: PeriodStart(new Date(year, 0, 1), start), THRU_DATE: PeriodEnd(F_SIX_MONTH, start), GROUP: "h" });
    PeriodSource.push({ LIST_ORDER: 8, QNAME: GetRes("L_SIX_MONTH") + " " + year, FROM_DATE: PeriodStart(new Date(year, 6, 1), start), THRU_DATE: PeriodEnd(L_SIX_MONTH, start), GROUP: "h" });
    for (var i = 1; i <= 12; i++) {
        var StartDate = new Date(year, i - 1, 1);
        var EndDate = new Date(year, i, 1);

        if (i === 12) {
            EndDate = new Date(year + 1, 0, 1);
            EndDate.setDate(EndDate.getDate() - 1);
        }
        else {
            EndDate = new Date(year, i, 1);
            EndDate.setDate(EndDate.getDate() - 1);
        }

        PeriodSource.push({ LIST_ORDER: i + 8, QNAME: GetRes("MONTH_" + i) + " - " + year, FROM_DATE: PeriodStart(StartDate, start), THRU_DATE: PeriodEnd(EndDate, start), GROUP: "m" });
    }

    //let Source = new kendo.data.DataSource({
    //    data: PeriodSource,
    //    schema: {
    //        model: {
    //            id: "LIST_ORDER",
    //            fields: {
    //                LIST_ORDER: { type: "number" },
    //                QNAME: { type: "string" },
    //                FROM_DATE: { type: "date" },
    //                THRU_DATE: { type: "date" },
    //                GROUP: { type: "string" },
    //            }
    //        }
    //    },
    //});
    return PeriodSource;
};

String.prototype.replaceAll = function (search, replacement) {
    var target = this;
    return target.split(search).join(replacement);
};

String.prototype.replaceAll1 = function (search, replacement) {
    var target = this;
    return target.replace(new RegExp(search, 'g'), replacement);
};
String.prototype.interpolate = function (params) {
    const names = Object.keys(params);
    const vals = Object.values(params);
    return new Function(...names, `return \`${this}\`;`)(...vals);
};

getJobTranByFrKey = function (JobTranId, frkey) {
    if ($("#popup-JobTran").length === 0) {
        $("body").append(`<div id="popup-JobTran" style="display:none; padding:0"><div id="grid-JobTran"></div></div>`);
    }
    $.getJSON('/Job_Transaction/getJobTranByFrKey', { JobTranId: JobTranId, frkey: frkey })
        .done(function (dt) {
            let pop = null;
            let grid = null;
            let dataSource = new kendo.data.DataSource({
                data: dt,
                batch: true,
                schema: {
                    model: {
                        id: "PR_KEY",
                        fields: {
                            JOB_TRAN_DATE: { type: "date" },
                        }
                    }
                }
            });
            dataSource.read();

            let title = "";
            try {
                title = GetResource("HISTORY");
            } catch (ex) { }

            if (!$("#popup-JobTran").data("kendoWindow")) {
                pop = $("#popup-JobTran").kendoWindow({
                    width: "600px",
                    title: title,
                    visible: false,
                    actions: [
                        "Pin",
                        "Minimize",
                        "Maximize",
                        "Close"
                    ],
                }).data("kendoWindow");
            }
            else {
                pop = $("#popup-JobTran").data("kendoWindow");
            }
            if (!$("#grid-JobTran").data("kendoGrid")) {
                grid = $("#grid-JobTran").kendoGrid({
                    dataSource: dataSource,
                    height: $(window).height() - 36,
                    columns: [
                        { field: "JOB_TRAN_DATE", title: "Thời gian", format: "{0:dd/MM/yyyy HH:mm}", width: 120 },
                        { field: "EMPLOYEE_ID_TRANSF_NAME", title: "Người gửi", width: 150 },
                        { field: "EMPLOYEE_ID_ASSIGN_NAME", title: "Người nhận", width: 150 },
                        { field: "JOB_COMMENT", title: "Thông báo", width: 300 },
                        { field: "JOB_TRAN_STATUS_ID", title: "Trạng thái", width: 110 },

                    ]
                }).data("kendoGrid");
            }
            else {
                grid = $("#grid-JobTran").data("kendoGrid");
                grid.setDataSource(dataSource);
            }
            pop.center().open().maximize();
        })
        .fail(function () { });
};

InitJobTransaction = function (JobTranId, frkey, el) {
    const sender = localStorage.lang === "VN" ? "Gửi" : "Sender";
    const receiver = localStorage.lang === "VN" ? "Nhận" : "Receiver";

    $.getJSON('/Job_Transaction/getJobTranByFrKey', { JobTranId: JobTranId, frkey: frkey })
        .done(function (dt) {
            let htm = "";
            dt.map(function (a, b) {
                htm += `<div class="col-md-12" style="font-size: xx-small;">
                            <b style="color: darkgrey;"><span tkey="lbl_sender">${sender}</span>: ${a.EMPLOYEE_ID_TRANSF_NAME}</b><br>
                            <b style="color: darkgrey;"><span tkey="lbl_receiver">${receiver}</span>: ${a.EMPLOYEE_ID_ASSIGN_NAME}</b><br>
                            <span style="float:right;color: darkgrey;">${kendo.toString(new Date(a.JOB_TRAN_DATE), "dd'/'MM'/'yyyy HH:mm", "u")}</span><span>${a.JOB_TRAN_STATUS_NAME}<span><br>
                            <div clas="col-md-12" style="width: 100%;background-color: beige;padding: 10px;border-radius:4px;box-sizing:border-box;">${(a.JOB_COMMENT.length === 0) ? '&nbsp;' : a.JOB_COMMENT}</div>
                        </div>`;
            });
            el.html(htm);
        })
        .fail(function () { });
};

InitDailyWorking = function (JobTranId, frkey, el) {

    $.getJSON('/Hrm_AssetsDailyWorking/getImageDailyWorking', { JobTranId: JobTranId, frkey: frkey })
        .done(function (dt) {
            let htm = "";
            dt.map(function (a, b) {
                htm += `<div class="col-md-12" style="font-size: xx-small;">
                            <img src="${a.URL}" alt="image" />
                        </div>`;
            });
            el.html(htm);
        })
        .fail(function () { });
};
InitJobChat = function (JobTranId, FrKey, TypePlan, el, status = "", sort = "") {
    let d = $.Deferred();
    const sender = localStorage.lang === "VN" ? "Gửi" : "Sender";
    const receiver = localStorage.lang === "VN" ? "Nhận" : "Receiver";
    $.getJSON('/Job_Transaction/getJobTranByReference', { JobTranId: JobTranId, FrKey: FrKey, TypePlan: TypePlan })
        .done(function (dt) {
            let htm = "";
            resource = dt;
            if (status !== undefined && status !== null && status !== "") {
                resource = resource.filter(x => x.JOB_TRAN_STATUS_ID === status);
            }
            if (sort !== undefined && sort !== null && sort !== "") {
                if (sort.toLocaleLowerCase() === "asc") {
                    resource = resource.sort(function (a, b) { return new Date(a.JOB_TRAN_DATE).getTime() - new Date(b.JOB_TRAN_DATE).getTime() });
                }
                else if (sort.toLocaleLowerCase() === "desc") {
                    resource = resource.sort(function (a, b) { return new Date(b.JOB_TRAN_DATE).getTime() - new Date(a.JOB_TRAN_DATE).getTime() });
                }
            }
            resource.map(function (a, b) {
                htm += `<div class="col-md-12" style="font-size: xx-small;">
                            <b style="color: darkgrey;"><span tkey="lbl_sender">${sender}</span>: ${a.EMPLOYEE_ID_TRANSF_NAME}</b><br>
                            <b style="color: darkgrey;"><span tkey="lbl_receiver">${receiver}</span>: ${a.EMPLOYEE_ID_ASSIGN_NAME}</b><br>
                            <span style="float:right;color: darkgrey;">${kendo.toString(new Date(a.JOB_TRAN_DATE), "dd'/'MM'/'yyyy HH:mm", "u")}</span><span>${a.JOB_TRAN_STATUS_NAME}<span><br>
                            <div clas="col-md-12" style="color:#000;width: 100%;background-color: beige;padding: 10px;border-radius: 4px;box-sizing:border-box;">${(a.JOB_COMMENT.length === 0) ? '&nbsp;' : a.JOB_COMMENT}</div>
                        </div>`;
            });
            el.html(htm);
            d.resolve(resource);
        })
        .fail(function (x) { d.reject(x); });
    return d.promise();
};
InitJob = function (JobTranId, EmpId, el) {
    
    $.getJSON('/Job_Transaction/LoadJob')
        .done(function (ds) {
            if (ds.IS_LOGIN === false) {
                window.location.href = window.location.origin + "/System/Login";
                return;
            }

            let length = 0;
            let fil = ds.JOB_TRANSACTION.filter(x => x.ID === 1);
            if (fil.length > 0)
                length = fil.length;
            if (("" + length).length === 1)
                length = "0" + length;
            $("#btn-tran .tron sup").html(length);

            if ((JobTranId === undefined || JobTranId === null || JobTranId === "") &&
                (el === undefined || el === undefined || el === undefined)) {
                return;
            }
            let htm = "";
            if (ds.JOB_TRANSACTION !== undefined && ds.JOB_TRANSACTION.length > 0) {
                let dt = ds.JOB_TRANSACTION
                    .filter(x => x.JOB_TRAN_ID === JobTranId && x.ID === 1)
                    .sort(function (a, b) { return (new Date(b.JOB_TRAN_DATE).getTime() - new Date(a.JOB_TRAN_DATE).getTime()); });
                dt.map(function (a, b) {
                    let bt = "";
                    let href = "";
                    let str = "";
                    let bg = "#72c02c";
                    if (a.JOB_TRAN_ID === "CHECK_IN_OUT_MAP") {
                        if (a.EMPLOYEE_ID === EmpId && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_ASSIGN && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_APPROVED) {
                            href = window.location.origin + "/Hrm/CheckInOutview?id=" + a.FR_KEY;
                        }
                        else {
                            href = window.location.origin + "/Hrm/CheckInOutManage?id=" + a.FR_KEY;
                        }
                    }
                    else if (a.JOB_TRAN_ID === "EMPLOYEE_LEAVE") {
                        if (a.EMPLOYEE_ID === EmpId && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_ASSIGN && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_APPROVED) {
                            href = window.location.origin + "/Hrm/LeaveHistory?id=" + a.FR_KEY;
                        }
                        else {
                            href = window.location.origin + "/Hrm/EmployeeLeave?id=" + a.FR_KEY;
                        }
                    }
                    else if (a.JOB_TRAN_ID === "HR_VM_REGISTER" || a.JOB_TRAN_ID === "HR_VM_REGISTER_IN") {
                        if (a.EMPLOYEE_ID === EmpId && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_ASSIGN && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_APPROVED) {
                            href = window.location.origin + "/Hrm/Vehicle?id=" + a.FR_KEY;
                        }
                        else {
                            href = window.location.origin + "/Hrm/Vehicle_Approval?id=" + a.FR_KEY;
                        }
                        if ((a.CONFIRM_STATUS_ID === "WAIT" && a.JOB_TRAN_STATUS_ID === "CHECKED") ||
                            (a.CONFIRM_STATUS_ID === "WAIT" && a.JOB_TRAN_STATUS_ID === "APPROVED")) {
                            bt = `<a class="vehile-confirm" data-key='${a.FR_KEY}' tkey="VEHICLE_FINISH" style="cursor:pointer;float:right;color:#fff;padding: 5px 10px;margin-right:10px;background-color:${bg};">Xác nhận</a><br>`;
                        }
                    }
                    else if (a.JOB_TRAN_ID === "HR_PLAN_OVERTIME") {
                        if (a.EMPLOYEE_ID === EmpId && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_ASSIGN && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_APPROVED) {
                            href = window.location.origin + "/Hrm/OverTime?id=" + a.FR_KEY;
                        }
                        else {
                            href = window.location.origin + "/Hrm/OverTimeApproval?id=" + a.FR_KEY;
                        }
                    }
                    //else if (a.JOB_TRAN_ID === "OVERTIME_NEW_V1") {
                    //    if (a.EMPLOYEE_ID === EmpId && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_ASSIGN && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_APPROVED) {
                    //        href = window.location.origin + "/Hrm/OverTime_V1?id=" + a.FR_KEY_REFERENCE;
                    //    }
                    //    else {
                    //        href = window.location.origin + "/Hrm/OverTime_V1_Approval?id=" + a.FR_KEY_REFERENCE;
                    //    }
                    //}
                    else if (a.JOB_TRAN_ID === "HR_ASSET_RQ") {
                        if (a.EMPLOYEE_ID === EmpId && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_ASSIGN && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_APPROVED) {
                            href = window.location.origin + "/Hrm/Asset?id=" + a.FR_KEY;
                        }
                        else {
                            href = window.location.origin + "/Hrm/AssetApproval?id=" + a.FR_KEY;
                        }
                    }
                    else if (a.JOB_TRAN_ID === "JOB_REQUEST") {
                        if (a.EMPLOYEE_ID === EmpId && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_ASSIGN && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_APPROVED) {
                            href = window.location.origin + "/Hrm/JobRequest?id=" + a.FR_KEY;
                        }
                        else {
                            href = window.location.origin + "/Hrm/JobRequestApproval?id=" + a.FR_KEY;
                        }
                    }
                    else if (a.JOB_TRAN_ID === "HRM_JOB") {
                        if (a.EMPLOYEE_ID === EmpId && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_ASSIGN && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_APPROVED) {
                            if (a.TYPE_PLAN === "HRM_JOB_1")
                                href = window.location.origin + "/Hrm/Project_Job?id=" + a.FR_KEY_REFERENCE;
                            else
                                href = window.location.origin + "/Hrm/Hr_Employee_Plan?id=" + a.FR_KEY;
                        }
                        else {
                            if (a.TYPE_PLAN === "HRM_JOB_1")
                                href = window.location.origin + "/Hrm/Project_Job_Approval?id=" + a.FR_KEY_REFERENCE;
                            else
                                href = window.location.origin + "/Hrm_Job/EJob_Approval?id=" + a.FR_KEY;
                        }
                    }
                    else if (a.JOB_TRAN_ID === "REC_CANDIDATE") {
                        if (a.EMPLOYEE_ID === EmpId && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_ASSIGN && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_APPROVED) {
                            if (a.TYPE_PLAN === 'ArisePlan') {
                                href = window.location.origin + "/Hrm/Hr_Recruitment_Recommendation_Arise?id=" + a.FR_KEY;
                            }
                            else if (a.TYPE_PLAN === 'YearPlan') {
                                href = window.location.origin + "/Hrm/Hr_Recruitment_Recommendation_Year?id=" + a.FR_KEY;
                            }
                        }
                        else {
                            href = window.location.origin + "/Hrm/Hr_Recruitment_Recommendation_Approval?id=" + a.FR_KEY;
                        }
                    }
                    else if (a.JOB_TRAN_ID === "EVALUATION") {
                        if (a.EMPLOYEE_ID === EmpId && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_ASSIGN && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_APPROVED) {
                            href = window.location.origin + "/Hrm/Evaluation_Kpi?id=" + a.FR_KEY_REFERENCE;
                        }
                        else {
                            href = window.location.origin + "/Evaluation/Kpi_Summary?id=" + a.FR_KEY_REFERENCE;
                        }
                        bt = `<a class="kpi-confirm" data-key='${a.FR_KEY_REFERENCE}' tkey="KPI_FINISH" style="cursor:pointer;float:right;color:#fff;padding: 5px 10px;margin-right:10px;background-color:${bg};">Đóng</a><br>`;

                    }
                    else if (a.JOB_TRAN_ID === "HR_REQUEST_ERR") {
                        if (a.EMPLOYEE_ID === EmpId && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_ASSIGN && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_APPROVED) {
                            href = window.location.origin + "/Hrm/Hr_Request_Err_Timekeeping?id=" + a.FR_KEY_REFERENCE;
                        }
                        else {
                            href = window.location.origin + "/Hrm/Hr_Request_Err_Timekeeping_Approved?id=" + a.FR_KEY_REFERENCE;
                        }
                    }
                    else if (a.JOB_TRAN_ID === "TRAINING_DOCUMENT") {
                        if (a.EMPLOYEE_ID === EmpId && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_ASSIGN && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_APPROVED) {
                            href = window.location.origin + "/Hrm/Document_Editor?id=" + a.FR_KEY_REFERENCE;
                        }
                        else {
                            href = window.location.origin + "/Hrm/Document_Approval?id=" + a.FR_KEY_REFERENCE;
                        }
                    }
                    else if (a.JOB_TRAN_ID === "TRAINING_DOCUMENT") {
                        if (a.EMPLOYEE_ID === EmpId && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_ASSIGN && a.EMPLOYEE_ID !== a.EMPLOYEE_ID_APPROVED) {
                            href = window.location.origin + "/plan-work-personal?id=" + a.FR_KEY_REFERENCE;
                        }
                        else {
                            href = window.location.origin + "/approval-switch-shift?id=" + a.FR_KEY_REFERENCE;
                        }
                    }
                    let d1 = ds.JOB_TRANSACTION
                        .filter(x => x.JOB_TRAN_ID === JobTranId && x.FR_KEY_REFERENCE.toUpperCase() === a.FR_KEY_REFERENCE.toUpperCase() && x.ID > 1)
                        .sort(function (a, b) { return (a.ID - b.ID); });
                    d1.map(function (a, i, d) {
                        if (i === d.length - 1) {
                            if (a.EMPLOYEE_ID_TRANSF === EmpId) {
                                bg = "#fd9233";
                            }
                            else if (a.EMPLOYEE_ID_ASSIGN === EmpId) {
                                bg = "#e64b3b";
                            }
                        }
                        str += `<span>- ${a.EMPLOYEE_ID_TRANSF_NAME}: ${a.JOB_COMMENT}</span><br>`;
                    });
                    htm += `<div style="font-size:11px;">
                                    <span style="">${kendo.toString(new Date(a.JOB_TRAN_DATE), "dd'/'MM'/'yyyy HH:mm", "u")}</span><br>
                                    <div clas="col-md-12" style="width:100%; background-color:#f0f0f0; padding:5px 10px; overflow:auto;">
                                        <b class="btn-job" data-key="${a.FR_KEY_REFERENCE}" style="line-height:20px;cursor: pointer; margin-left:15px;">${a.EMPLOYEE_NAME} (${a.EMPLOYEE_ID})</b>
                                        <a href='${href}' tkey="VIEW" style="float:right;color:#fff;padding: 5px 10px;background-color:${bg};">${GetResource("OPEN")}</a>
                                        ${bt}
                                        <span>${a.JOB_COMMENT}</span>
                                    </div>
                                    <div id="${a.FR_KEY_REFERENCE}" clas="col-md-12" style="width:100%; background-color:bisque; padding:5px 10px; overflow:auto; display:none;">
                                        ${str}
                                    </div>
                                </div>`;
                });
                $(el).html(htm);

                $(".btn-job").unbind()
                    .on("click", function () {
                        let id = $(this).data("key");
                        $("#" + id).toggle();
                    });

                $("a.vehile-confirm").unbind()
                    .on("click", function () {
                        let id = $(this).data("key");
                        $.post("/Hr_Vehicle_Register/Finish", { id: id }, function (data) {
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
                            InitJob((window.job === null ? null : window.job.id), UserInfo.EMPLOYEE_ID, (window.job === null ? null : window.job.el));
                        }, "json");
                    });
                $("a.kpi-confirm").unbind()
                    .on("click", function () {
                        let start, end, org;
                        let id = $(this).data("key");
                        try { [start, end, org] = id.split("_"); } catch (e) { }
                        $.post("/Hr_Employee_Kpi_Summary/Finish",
                            {
                                id: id,
                                start: start,
                                end: end,
                                org: org
                            },
                            function (r) {
                                if (r.EXCEPTION_ID) {
                                    let n = $("#popupNotification").kendoNotification({ position: { bottom: 80 }, show: function onShow(e) { e.element.parent().css({ zIndex: 9999997 }); } }).data("kendoNotification");
                                    n.show(r.EXCEPTION_MESSAGE);
                                    return;
                                }
                                InitJob((window.job === null ? null : window.job.id), UserInfo.EMPLOYEE_ID, (window.job === null ? null : window.job.el));
                            }, "json");
                    });
            }
        })
        .fail(function () { });
};
InitProcess = function (element, dt_Step, row, IdField, isReqAll = false, TypePlan = "", JobTranId = "", stepid = "", fieldStatus = "JOB_TRAN_STATUS_ID") {
    let d = $.Deferred();
    if (element.length > 0) {
        element.html("");
    }
    if (element[0].settings && element[0].settings.base && element[0].settings.idRefresh && element[0].settings.enable()) {
        if (element[0].settings) {
            element[0].settings.show(element[0].settings);
        }
    }
    else {
        if (element[0].settings) {
            element[0].settings.hide(element[0].settings);
        }
    }
    const step = (stepid === "" || stepid === undefined || stepid === null) ? row["STEP_ID"] : stepid;
    if (TypePlan == "") {
        if (row["TYPE_PLAN"] !== undefined && row["TYPE_PLAN"] !== null && row["TYPE_PLAN"] !== "")
            TypePlan = row["TYPE_PLAN"];
    }
    if (JobTranId == "") {
        if (row["JOB_TRAN_ID"] !== undefined && row["JOB_TRAN_ID"] !== null && row["JOB_TRAN_ID"] !== "")
            JobTranId = row["JOB_TRAN_ID"];
    }
    $.getJSON('/Job_Transaction/getJobTranByReference', { JobTranId: JobTranId, FrKey: row[IdField], TypePlan: TypePlan })
        .done(function (dt) {
            let line = "";
            let dtStep = [...dt_Step];
            const max = (dtStep.length === 0) ? 0 : $.fn.max(dtStep, "STEP_ID");
            if (dtStep.length > 0) {
                dtStep.push(GetStep0(JobTranId, dtStep, row, dt));
            }
            for (let i = 0; i <= max; i++) {
                let strStep = "";
                let ArStep = dtStep.filter(x => x.STEP_ID === i);
                let bgcolorStep = "darkgrey";
                ArStep.map(function (x, y) {
                    let strbtn = "";
                    let strbody = "";
                    let strIcon = `<i class="k-icon k-i-checkbox" style="color: #666;"></i>`;
                    let ArrEmp = dt.filter(v => v.EMPLOYEE_ID_TRANSF === x.STEP_EMPLOYEE_ID);
                    ArrEmp.map(function (a) {
                        strbody += `<div class="k-process-body col-md-12" style="font-size: xx-small;padding:0; display:none;">
                                        <span style="font-size:10px;float:right;color: darkgrey;">${kendo.toString(new Date(a.JOB_TRAN_DATE), "dd'/'MM'/'yyyy HH:mm", "u")}</span>
                                        <span style="font-size:10px;">${a.JOB_TRAN_STATUS_NAME}<span>
                                        <div clas="col-md-12 k-div-show" style="width: 100%;background-color: beige;padding: 10px;border-radius: 4px;box-sizing:border-box;white-space: normal;">${(a.JOB_COMMENT.length === 0) ? '&nbsp;' : a.JOB_COMMENT}</div>
                                    </div>`;
                    });
                    if (ArrEmp.length > 0) {
                        let ArrSoft = ArrEmp.sort(function (a, b) { return new Date(b.JOB_TRAN_DATE).getTime() - new Date(a.JOB_TRAN_DATE).getTime() });
                        ArrSoft = ArrEmp.filter(v => v.JOB_TRAN_STATUS_ID !== "VIEW" && v.JOB_TRAN_STATUS_ID !== "MSG");
                        if (ArrSoft.length > 0) {
                            let status = ArrSoft[0].JOB_TRAN_STATUS_ID;
                            if (status == "REJECT" || status == "CANCEL") {
                                if (x.STEP_ID <= step) {
                                    strIcon = `<i class="k-icon k-i-x" style="color:orangered;"></i>`;
                                }
                                else {
                                    strIcon = `<i class="k-icon k-i-checkbox" style="color: #666;"></i>`;
                                }
                                if (i === 0 && status == "CANCEL") { strIcon = `<i class="k-icon k-i-x" style="color:orangered;"></i>`; }
                            }
                            else if (status == "CHECKED" || status == "ACCEPT" || status == "APPROVED" || status == "FINISH" || status == "RECEIVED" || status == "ACC_ACCEPT") {
                                if (x && x.STEP_ID && (typeof x.STEP_ID === 'number' || x.STEP_ID instanceof Number) && (typeof step === 'number' || step instanceof Number)) {
                                    if (x.STEP_ID <= step) {
                                        strIcon = `<i class="k-icon k-i-check" style="color:#00af00;"></i>`;
                                    }
                                    else {
                                        strIcon = `<i class="k-icon k-i-checkbox" style="color: #666;"></i>`;
                                    }
                                }
                                else {
                                    strIcon = `<i class="k-icon k-i-check" style="color:#00af00;"></i>`;
                                }

                                if (i === 0) { strIcon = ""; }
                                
                            }
                            else if (status == "CHECK" || status == "PENDING") {
                                if (i === 0) { strIcon = ""; }
                            }
                            else if (status == "WITHDRAW") {
                                if (i === 0) { strIcon = `<i class="k-icon k-i-x" style="color:orangered;"></i>`; }
                            }
                        }
                        strbtn = `<span class="k-button k-icon-button" style="border: none;padding: 0;margin: 0;width: 20px;height: 27px;background: none;">
                                        <span class="k-btn-process k-button-icon k-icon k-i-arrow-chevron-right"></span>
                                    </span>`;
                    }

                    if ((i == step + 1) && (x.STEP_ID == step + 1) && x.JOB_TRAN_STATUS_ID !== "VIEW" && x.JOB_TRAN_STATUS_ID !== "MSG") {
                        //let foundrows = dt.filter(v => v.JOB_TRAN_STATUS_ID !== "VIEW" && v.JOB_TRAN_STATUS_ID !== "MSG");
                        //foundrows = foundrows.sort(function (a, b) { return new Date(b.JOB_TRAN_DATE).getTime() - new Date(a.JOB_TRAN_DATE).getTime() });
                        //if (foundrows.length > 0) {
                        //    const maxrow = foundrows[0];
                        //    const statu_max = maxrow.JOB_TRAN_STATUS_ID;
                        //    if (statu_max && statu_max !== "CANCEL" && statu_max !== "REJECT" && statu_max !== "WITHDRAW") {
                        //        bgcolorStep = "#ff467a";
                        //    }
                        //}
                        if (row && row[fieldStatus] !== "CANCEL" && row[fieldStatus] !== "REJECT" && row[fieldStatus] !== "WITHDRAW") {
                            bgcolorStep = "#ff467a";
                        }
                    }
                    
                    /*if (i === 0) { strIcon = ""; }*/
                    let strView = "";
                    if (x.JOB_TRAN_STATUS_ID === "VIEW") {
                        strIcon = "";
                        if ($("#msg_viewonly").length > 0)
                            strView = "&nbsp;<span style='font-weight: normal;'>" + msg_viewonly.innerText + "</span>";
                    }
                    if (x.STEP_ID > step) {
                        strbtn = "";
                        strbody = "";
                    }
                    let is_show_name_other = TextKey("setup_show_name_other");
                    let showname = (is_show_name_other == 1 && x.STEP_EMPLOYEE_NAME_OTHER) ? (x.STEP_EMPLOYEE_NAME + " / " + x.STEP_EMPLOYEE_NAME_OTHER) : x.STEP_EMPLOYEE_NAME;
                    strStep += `<span class="k-event-title">
                                    ${strIcon}
                                    <span style="font-size: 10px;line-height: 18px;font-weight: bold;">${showname}${strView}</span>
                                    ${strbtn}
                                    ${strbody}
                               </span>`;
                });

                line += `<li class="k-timeline-event" style="justify-content: unset; padding:5px 0;">
                            <a class="k-timeline-circle k-step-${i}" style="color:white; text-align: center; line-height: 16px; 
                                z-index:2; background-color:${bgcolorStep}; margin-top:20px;">${i}</a>
                            <div class="k-timeline-card k-collapsed" style="padding:0;flex-basis: 85%;">
                                <div class="k-card" style="min-height:40px">
                                    <span class="k-timeline-card-callout k-card-callout k-callout-w" style="top: 20px;"></span>
                                    <div class="k-card-inner">
                                        <div class="k-card-header" style="padding:5px;">
                                            <div class="k-card-title" style="${(i === 0) ? 'display: inline-grid' : 'display: inline-grid'}">
                                                ${strStep}
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </li>`;
            }

            let htm = `<div class="k-timeline k-widget k-timeline-vertical k-timeline-alternating k-timeline-collapsible k-process" style="padding:0;margin:0;">
                            <input class="k-timeline-range" type="range" min="0" max="100" value="0" style="pointer-events: none;transform: rotate(90deg);transform-origin: top left; left: 11px; position: absolute; z-index: 2; height: 5px; top: 20px;">
                            ${line}
                       </div>`;

            element.html(htm);
            let height = $(element.find(".k-timeline")).height() - 40;
            $(element.find(".k-timeline-range")).width(height);
            let $step = $(element.find(`.k-step-${step}`));
            if ($step.length > 0) {
                let n = 0;
                while (n <= step) {
                    $(element.find(`.k-step-${n}`)).css("background-color", "#0075ff");
                    n++;
                }
                
                setTimeout(function () {
                    let $top0 = $(element.find(".k-step-0")).offset().top;
                    let $topx = $step.offset().top;
                    let distance = ($topx - $top0);
                    distance = (step > 1) ? (distance + 15) : distance;
                    $(element.find(".k-timeline-range")).val(distance / (height / 100));
                }, 500);
            }
            $(document).off("click", ".k-event-title").on("click", ".k-event-title", function () {
                    $div = $($(this).find(`.k-process-body`));
                    if ($div.css('display') === 'none')
                        $div.show();
                    else
                        $div.hide();
                    let height = $(element.find(".k-timeline")).height() - 40;
                    $(element.find(".k-timeline-range")).width(height);
                    let $top0 = $(element.find(".k-step-0")).offset().top;
                    let $topx = $step.offset().top;
                    let distance = ($topx - $top0);
                    distance = (step > 1) ? (distance + 15) : distance;
                    $(element.find(".k-timeline-range")).val(distance / (height / 100));
                });
            d.resolve(dt);
        })
        .fail(function (x) { d.reject(x); });
    return d.promise();
}
GetStep0 = function (JobTranId, dtStep, row, dtMsg) {
    let step0 = { STEP_ID: 0, STEP_EMPLOYEE_ID: dtStep[0]["EMPLOYEE_ID"], STEP_EMPLOYEE_NAME: dtStep[0]["EMPLOYEE_NAME"], STEP_EMPLOYEE_NAME_OTHER: dtStep[0]["EMPLOYEE_NAME_OTHER"] };
    let isEmployeeIdReg = false;
    switch (JobTranId) {
        case "HR_PLAN_OVERTIME":
            isEmployeeIdReg = true;
            break;
        case "HR_HOLIDAY_OVERTIME":
            isEmployeeIdReg = true;
            break;
        case "HR_INCURRED_OVERTIME":
            isEmployeeIdReg = true;
            break;
        case "HR_BS_TRAVEL_A":
            isEmployeeIdReg = true;
            break;
        case "HR_BS_TRAVEL_B":
            isEmployeeIdReg = true;
            break;
        case "HR_TRANSFER":
            isEmployeeIdReg = true;
            break;
        case "HR_TRANSFER_INTERNAL":
            isEmployeeIdReg = true;
            break;
        case "CHECK_IN_OUT_MAP":
            isEmployeeIdReg = true;
            break;
        case "EDIT_CHECK_IN_OUT":
            isEmployeeIdReg = true;
            break;
        case "EMPLOYEE_LEAVE":
            isEmployeeIdReg = true;
            break;
        case "EMPLOYEE_LEAVE_ADAY":
            isEmployeeIdReg = true;
            break;
        case "EMPLOYEE_LEAVE_NDAY":
            isEmployeeIdReg = true;
            break;
        case "EMPLOYEE_LEAVE_NEW":
            isEmployeeIdReg = true;
            break;
        case "EMP_LEAVE_NEW_HOUR":
            isEmployeeIdReg = true;
            break;
        case "HR_CONTRACT_APPENDIX":
            isEmployeeIdReg = true;
            break;
        default:
            break;
    }
    if (row.EMPLOYEE_ID_REG != undefined && row.EMPLOYEE_ID_REG != null && row.EMPLOYEE_ID_REG.trim() != "" && row.EMPLOYEE_ID !== row.EMPLOYEE_ID_REG) {
        isEmployeeIdReg = true;
        if (row.EMPLOYEE_ID_REG === sessionStorage.EMPLOYEE_ID && row.EMPLOYEE_NAME_REG !== undefined && (row.EMPLOYEE_NAME_REG === null || row.EMPLOYEE_NAME_REG === "")) {
            row.EMPLOYEE_NAME_REG = $.fn.Decode(sessionStorage.EMPLOYEE_NAME);
        }
    }
    if (isEmployeeIdReg) {
        if (row.EMPLOYEE_ID_REG != undefined && row.EMPLOYEE_ID_REG != null && row.EMPLOYEE_ID_REG.trim() != "" && row.EMPLOYEE_ID !== row.EMPLOYEE_ID_REG) {
            if (row.EMPLOYEE_NAME_REG === undefined || row.EMPLOYEE_NAME_REG === null || row.EMPLOYEE_NAME_REG === "") {
                if (dtMsg.length > 0 && row.EMPLOYEE_ID_REG == dtMsg[0].EMPLOYEE_ID_TRANSF) {
                    step0 = { STEP_ID: 0, STEP_EMPLOYEE_ID: row.EMPLOYEE_ID_REG, STEP_EMPLOYEE_NAME: dtMsg[0].EMPLOYEE_ID_TRANSF_NAME, STEP_EMPLOYEE_NAME_OTHER: dtMsg[0].EMPLOYEE_NAME_TRANSF_OTHER };
                }
            }
            else {
                step0 = { STEP_ID: 0, STEP_EMPLOYEE_ID: row.EMPLOYEE_ID_REG, STEP_EMPLOYEE_NAME: row.EMPLOYEE_NAME_REG, STEP_EMPLOYEE_NAME_OTHER: row.EMPLOYEE_NAME_REG_OTHER };
            }
        }
    }
    return step0;
},
LoadTran = function () {
    return new Promise(async (resolve, reject) => {
        if (sessionStorage.DM_JOB_TRAN && (!sessionStorage.RefreshJobTran || sessionStorage.RefreshJobTran !== "1")) {
            let dt = JSON.parse(sessionStorage.DM_JOB_TRAN);
            resolve(dt);
        }
        else {
            $.getJSON('/Job_Transaction/LoadTran').then((dt) => {
                sessionStorage.setItem("DM_JOB_TRAN", JSON.stringify(dt));
                sessionStorage.setItem("RefreshJobTran", "");
                resolve(dt);
            }, (er) => {
                reject(er);
            })
        }
    });
};
//add key device
//1. check browsers
InitBrowsers = function () {
    var sBrowser, sUsrAg = navigator.userAgent;
    // The order matters here, and this may report false positives for unlisted browsers.
    if (sUsrAg.indexOf("Firefox") > -1) {
        sBrowser = "Mozilla Firefox";
        // "Mozilla/5.0 (X11; Ubuntu; Linux x86_64; rv:61.0) Gecko/20100101 Firefox/61.0"
    } else if (sUsrAg.indexOf("SamsungBrowser") > -1) {
        sBrowser = "Samsung Internet";
        // "Mozilla/5.0 (Linux; Android 9; SAMSUNG SM-G955F Build/PPR1.180610.011) AppleWebKit/537.36 (KHTML, like Gecko) SamsungBrowser/9.4 Chrome/67.0.3396.87 Mobile Safari/537.36
    } else if (sUsrAg.indexOf("Opera") > -1 || sUsrAg.indexOf("OPR") > -1) {
        sBrowser = "Opera";
        // "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_14_0) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/70.0.3538.102 Safari/537.36 OPR/57.0.3098.106"
    } else if (sUsrAg.indexOf("Trident") > -1) {
        sBrowser = "Internet Explorer";
        // "Mozilla/5.0 (Windows NT 10.0; WOW64; Trident/7.0; .NET4.0C; .NET4.0E; Zoom 3.6.0; wbx 1.0.0; rv:11.0) like Gecko"
    } else if (sUsrAg.indexOf("Edge") > -1) {
        sBrowser = "Microsoft Edge (Legacy)";
        // "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/58.0.3029.110 Safari/537.36 Edge/16.16299"
    } else if (sUsrAg.indexOf("Edg") > -1) {
        sBrowser = "Microsoft Edge";
        // Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36 Edg/91.0.864.64
    } else if (sUsrAg.indexOf("Chrome") > -1) {
        sBrowser = "Google Chrome";
        // "Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Ubuntu Chromium/66.0.3359.181 Chrome/66.0.3359.181 Safari/537.36"
    } else if (sUsrAg.indexOf("Safari") > -1) {
        sBrowser = "Apple Safari";
        // "Mozilla/5.0 (iPhone; CPU iPhone OS 11_4 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/11.0 Mobile/15E148 Safari/604.1 980x1306"
    } else {
        sBrowser = "unknown";
    }

    return sBrowser;
};
//2. check mobile
InitMobile = function () {
    const toMatch = [
        /Android/i,
        /webOS/i,
        /iPhone/i,
        /iPad/i,
        /iPod/i,
        /BlackBerry/i,
        /Windows Phone/i
    ];
    return toMatch.some((toMatchItem) => {
        return navigator.userAgent.match(toMatchItem);
    });
};
//3.check pc
Initpc = function () {
    var isMac = navigator.platform.toUpperCase().indexOf('MAC') !== -1;
    var isWindows = navigator.platform.toUpperCase().indexOf('WIN') !== -1;
    var isLinux = navigator.platform.toUpperCase().indexOf('LINUX') !== -1;

    if (isMac) {
        return "MAC";
    } else if (isWindows) { return "WIN"; } else if (isLinux) { return "LINUX"; }
};

GenerateRandomChar = function (length) {
    var result = '';
    var characters = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789';
    var charactersLength = characters.length;
    for (var i = 0; i < length; i++) {
        result += characters.charAt(Math.floor(Math.random() *
            charactersLength));
    }
    return result;
};

//Hàm gửi thông báo web cho Room chat
function pushChatMessage(message_ids, prkey_jobtran) {
    $.ajax({
        type: "GET",
        url: "/ChatBox/PushMessage_Internal",
        contentType: "application/json; charset=utf-8",
        dataType: 'json',
        data: {
            message_ids: message_ids,
            prkey_jobtran: prkey_jobtran
        }
    })
        .done(function (Ex) {
            if (Ex.EXCEPTION_ID == 0) {
                var data = JSON.parse(Ex.EXCEPTION_DATA);
                if (data && data.IS_PUSH_NOTIFICATION_INTERNAL) {
                    if (data.NOTICE_STATUS) {
                        const payload = {
                            title: data.TITLE,
                            body: data.BODY,
                            icon: data.ICON_URL,
                            link: data.LINK
                        };
                        pushNotification(payload);
                    }
                }
            }
        })
        .fail(function (ex) {
            console.log(ex.status);
        });
}
function pushNotification(payload) {
    if (!("Notification" in window)) {
        alert("This browser does not support desktop notification!");
    }
    // Let's check whether notification permissions have already been granted
    else if (Notification.permission === "granted") {
        // If it's okay let's create a notification
        navigator.serviceWorker.ready.then(function (registration) {
            registration.showNotification(payload.title, {
                body: payload.body,
                icon: payload.icon,
                data: { url: payload.link },
                actions: [{ action: "open_url", title: "Click to View" }]
            });
        });
    }
    // Otherwise, we need to ask the user for permission
    else if (Notification.permission !== "denied") {
        Notification.requestPermission(function (result) {
            if (result === 'granted') {
                navigator.serviceWorker.ready.then(function (registration) {
                    registration.showNotification(payload.title, {
                        body: payload.body,
                        icon: payload.icon,
                        data: { url: payload.link },
                        actions: [{ action: "open_url", title: "Click to View" }]
                    });
                });
            }
        });
    }
}
//Lấy data từ dataSource grid nhưng ko binding
function getDataFromGridSource(dataGrid, columnArr) {
    data = [];
    dataGrid.forEach(function (row) {
        var nRow = {};
        columnArr.forEach(function (col) {
            if (row[col] != undefined) {
                nRow[col] = row[col];
            }
        })
        data.push(nRow);
    })
    return data;
}

function checkNumber(str) {
    let pattern = /^[0-9]+$/;
    return pattern.test(str);
}
function checkStringAz(str) {
    let pattern = /^[a-zA-Z]+$/;
    return pattern.test(str);
}
function checkCharSpecial(str) {
    let pattern = /[ `!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?~]/;
    return pattern.test(str);
}
/* đổi mã màu từ HEX sang RGBA */
function HexToRGBA(hexVal, opacity = 1) {
    // turn 3-HEX to 6-HEX
    hexVal = hexVal.replace("#", "");
    if (/^([a-fA-F0-9]{6}|[a-fA-F0-9]{3})$/i.test(hexVal)) {
        if (hexVal.length === 3) {
            hexVal = hexVal[0] + hexVal[0] + hexVal[1] + hexVal[1] + hexVal[2] + hexVal[2];
        }
        // extracting the hex values for RGB
        let red = hexVal.substr(0, 2),
            green = hexVal.substr(2, 2),
            blue = hexVal.substr(4, 2);

        // converting in decimal values
        let red10 = parseInt(red, 16),
            green10 = parseInt(green, 16),
            blue10 = parseInt(blue, 16);

        // stitching it together
        let rgb = red10 + ',' + green10 + ',' + blue10;
        // the final rgba CSS ouptut
        rgba = 'rgba(' + rgb + ',' + opacity + ')';
        return rgba;
    }
    else {
        console.warning('#' + hexVal + ' is not a valid HEX code. Please try again.');
        return 'rgba(255, 255, 255,' + opacity + ')';
    }
};
//convert HEX to RGB
function HexToRGB(hexVal) {
    // turn 3-HEX to 6-HEX
    hexVal = hexVal.replace("#", "");
    if (/^([a-fA-F0-9]{6}|[a-fA-F0-9]{3})$/i.test(hexVal)) {
        if (hexVal.length === 3) {
            hexVal = hexVal[0] + hexVal[0] + hexVal[1] + hexVal[1] + hexVal[2] + hexVal[2];
        }
        // extracting the hex values for RGB
        let red = hexVal.substr(0, 2),
            green = hexVal.substr(2, 2),
            blue = hexVal.substr(4, 2);

        let red10 = parseInt(red, 16),
            green10 = parseInt(green, 16),
            blue10 = parseInt(blue, 16);
        // stitching it together
        rgb = red10 + ',' + green10 + ',' + blue10;
        return rgb;
    }
    else {
        console.warning('#' + hexVal + ' is not a valid HEX code. Please try again.');
        return '';
    }
};
//Nút link màn hình nhiệm vụ portal
function GetTaskButton(item, source) {
    let bg = "#72c02c";
    let bt = "";
    let href = "";
    let status = "";
    let findrow = source.filter(x => x.JOB_TRAN_ID === item.JOB_TRAN_ID &&
        x.FR_KEY_REFERENCE.toUpperCase() === item.FR_KEY_REFERENCE.toUpperCase() &&
        x.JOB_TRAN_STATUS_ID != "MSG" && x.JOB_TRAN_STATUS_ID != "VIEW");
    let maxrow = $.fn.maxArray(findrow, "ID");
    if (maxrow.length > 0) {
        maxrow = maxrow[0];
        status = maxrow.JOB_TRAN_STATUS_ID;
        item.JOB_TRAN_STATUS_ID = maxrow["JOB_TRAN_STATUS_ID"];
        item.JOB_TRAN_STATUS_NAME = maxrow["JOB_TRAN_STATUS_NAME"];
        //if (maxrow[0].EMPLOYEE_ID_TRANSF === sessionStorage.EMPLOYEE_ID)
        //    bg = "#fd9233";
        //else if (maxrow[0].EMPLOYEE_ID_ASSIGN === sessionStorage.EMPLOYEE_ID)
        //    bg = "#e64b3b";
    }
    let links = GetUrlSelf(item.JOB_TRAN_ID, maxrow);
    href = GetUrlButton(item, links.linkApply, links.linkApproval, maxrow);
    switch (item.JOB_TRAN_ID) {
        case "HR_VM_REGISTER":
        {
            let find = source.find(x => x.FR_KEY_REFERENCE === item.FR_KEY_REFERENCE && x.JOB_TRAN_STATUS_ID === "APPROVED");
            if (find !== undefined) {
                bt = `
                    <a data-key='${item.FR_KEY}' class='cls-job btn-vehile-confirm k-grid-vehile-confirm' tkey="btn_vehicle_confirm"
                        style="margin-left: 5px; text-decoration: underline; font-weight: 500; color: #e7607b; cursor: pointer;" >
                        Di chuyển
                    </a>
                `;
            }
            break;
        }
        default:
            break;
    }
    let clsAssign = (maxrow && maxrow.EMPLOYEE_ID_ASSIGN == sessionStorage.EMPLOYEE_ID && maxrow.JOB_TRAN_STATUS_ID !== "APPROVED") ? "k-task-asign" : "";
    return `
            <a class='cls-job k-grid-view k-task-view ${clsAssign} p-0' href="${href}" tkey="btn_taskview" style="text-decoration: underline; font-weight: 500; cursor: pointer;">${TextKey("btn_taskview")}</a>
            ${bt}
        `;
}
function GetUrlButton(x, u1, u2, maxrow) {
    if (maxrow && sessionStorage.EMPLOYEE_ID == maxrow.EMPLOYEE_ID_ASSIGN && maxrow.JOB_TRAN_STATUS_ID == "REJECT") {
        return `${window.location.origin}${u1}?id=${x.FR_KEY_REFERENCE}`;
    }
    if (
        (
            ("," + x.EMPLOYEE_ID_ASSIGN_LIST + ",").indexOf("," + sessionStorage.EMPLOYEE_ID + ",") == -1 &&
            ("," + x.EMPLOYEE_ID_ASSIGN_ATTENDED + ",").indexOf("," + sessionStorage.EMPLOYEE_ID + ",") != -1
        )
        ||
        (
            x.EMPLOYEE_ID === sessionStorage.EMPLOYEE_ID &&
            x.EMPLOYEE_ID !== x.EMPLOYEE_ID_APPROVED &&
            ("," + x.EMPLOYEE_ID_ASSIGN_LIST + ",").indexOf("," + sessionStorage.EMPLOYEE_ID + ",") == -1
        )
    ) {
        return `${window.location.origin}${u1}?id=${x.FR_KEY_REFERENCE}`;
    }
    else {
        return `${window.location.origin}${u2}?id=${x.FR_KEY_REFERENCE}`;
    }
};

function SetUrlSelf(linkApply, linkApproval) {
    return {
        linkApply: linkApply,
        linkApproval: linkApproval
    }
};
function GetUrlSelf(job_tran_id, maxrow) {
    let objecturl = { linkApply: "", linkApproval: "" };
    switch (job_tran_id) {
        case "CHECKIN":
            {
                if (maxrow && maxrow.TYPE_PLAN == "WebImport" && sessionStorage.EMPLOYEE_ID == maxrow.EMPLOYEE_ID_ASSIGN && maxrow.JOB_TRAN_STATUS_ID == "REJECT") {
                    objecturl = SetUrlSelf("/apply-checkinout-register", "/hr-attendance");
                }
                else {
                    objecturl = SetUrlSelf("/Attendance", "/hr-attendance");
                }
                break;
            }
        case "CHECK_IN_OUT_MAP":
            {
                if (maxrow && maxrow.TYPE_PLAN == "WebImport" && sessionStorage.EMPLOYEE_ID == maxrow.EMPLOYEE_ID_ASSIGN && maxrow.JOB_TRAN_STATUS_ID == "REJECT") {
                    objecturl = SetUrlSelf("/apply-checkinout-register", "/hr-attendance");
                }
                else {
                    objecturl = SetUrlSelf("/Attendance", "/hr-attendance");
                }
                break;
            }
        case "EDIT_CHECK_IN_OUT":
            {
                if (maxrow && maxrow.TYPE_PLAN == "WebImport" && sessionStorage.EMPLOYEE_ID == maxrow.EMPLOYEE_ID_ASSIGN && maxrow.JOB_TRAN_STATUS_ID == "REJECT") {
                    objecturl = SetUrlSelf("/apply-checkinout-register", "/hr-attendance");
                }
                else {
                    objecturl = SetUrlSelf("/Attendance", "/hr-attendance");
                }
                break;
            }
        case "ERR_TIMEKEEPING":
            objecturl = SetUrlSelf("/apply-err-timekeeping", "/hr-err-timekeeping");
            break;
        case "REQUEST_ERR_FORGOT":
            objecturl = SetUrlSelf("/apply-err-timekeeping", "/hr-err-timekeeping");
            break;
        case "REQUEST_ERR_TECH":
            objecturl = SetUrlSelf("/apply-err-timekeeping", "/hr-err-timekeeping");
            break;
        case "REQUEST_ERR_MONTH":
            objecturl = SetUrlSelf("/apply-err-timekeeping", "/hr-err-timekeeping");
            break;
        case "LEAVE_ABOUT":
            {
                if (maxrow && maxrow.TYPE_PLAN == "WebImport" && sessionStorage.EMPLOYEE_ID == maxrow.EMPLOYEE_ID_ASSIGN && maxrow.JOB_TRAN_STATUS_ID == "REJECT") {
                    objecturl = SetUrlSelf("/apply-leaves-register", "/leave-application");
                }
                else {
                    objecturl = SetUrlSelf("/apply-leaves", "/leave-application");
                }
                break;
            }
        case "EMPLOYEE_LEAVE":
            {
                if (maxrow && maxrow.TYPE_PLAN == "WebImport" && sessionStorage.EMPLOYEE_ID == maxrow.EMPLOYEE_ID_ASSIGN && maxrow.JOB_TRAN_STATUS_ID == "REJECT") {
                    objecturl = SetUrlSelf("/apply-leaves-register", "/leave-application");
                }
                else {
                    objecturl = SetUrlSelf("/apply-leaves", "/leave-application");
                }
                break;
            }
        case "EMPLOYEE_LEAVE_ADAY":
            {
                if (maxrow && maxrow.TYPE_PLAN == "WebImport" && sessionStorage.EMPLOYEE_ID == maxrow.EMPLOYEE_ID_ASSIGN && maxrow.JOB_TRAN_STATUS_ID == "REJECT") {
                    objecturl = SetUrlSelf("/apply-leaves-register", "/leave-application");
                }
                else {
                    objecturl = SetUrlSelf("/apply-leaves", "/leave-application");
                }
                break;
            }
        case "EMPLOYEE_LEAVE_NDAY":
            {
                if (maxrow && maxrow.TYPE_PLAN == "WebImport" && sessionStorage.EMPLOYEE_ID == maxrow.EMPLOYEE_ID_ASSIGN && maxrow.JOB_TRAN_STATUS_ID == "REJECT") {
                    objecturl = SetUrlSelf("/apply-leaves-register", "/leave-application");
                }
                else {
                    objecturl = SetUrlSelf("/apply-leaves", "/leave-application");
                }
                break;
            }
        case "VEHICLE":
            objecturl = SetUrlSelf("/apply-vehicle", "/vehicle-application");
            break;
        case "HR_VM_REGISTER":
            objecturl = SetUrlSelf("/apply-vehicle", "/vehicle-application");
            break;
        case "HR_VM_REGISTER_IN":
            objecturl = SetUrlSelf("/apply-vehicle", "/vehicle-application");
            break;
        case "OVERTIME": {
            if (maxrow && maxrow.TYPE_PLAN == "WebImport" && sessionStorage.EMPLOYEE_ID == maxrow.EMPLOYEE_ID_ASSIGN && maxrow.JOB_TRAN_STATUS_ID == "REJECT") {
                objecturl = SetUrlSelf("/apply-overtime-register", "/overtime-application");
            }
            else {
                objecturl = SetUrlSelf("/apply-overtime", "/overtime-application");
            }
            break;
        }
        case "HR_PLAN_OVERTIME": {
            if (maxrow && maxrow.TYPE_PLAN == "WebImport" && sessionStorage.EMPLOYEE_ID == maxrow.EMPLOYEE_ID_ASSIGN && maxrow.JOB_TRAN_STATUS_ID == "REJECT") {
                objecturl = SetUrlSelf("/apply-overtime-register", "/overtime-application");
            }
            else {
                objecturl = SetUrlSelf("/apply-overtime", "/overtime-application");
            }
            break;
        }
        case "HR_HOLIDAY_OVERTIME": {
            if (maxrow && maxrow.TYPE_PLAN == "WebImport" && sessionStorage.EMPLOYEE_ID == maxrow.EMPLOYEE_ID_ASSIGN && maxrow.JOB_TRAN_STATUS_ID == "REJECT") {
                objecturl = SetUrlSelf("/apply-overtime-register", "/overtime-application");
            }
            else {
                objecturl = SetUrlSelf("/apply-overtime", "/overtime-application");
            }
            break;
        }
        case "HR_INCURRED_OVERTIME": {
            if (maxrow && maxrow.TYPE_PLAN == "WebImport" && sessionStorage.EMPLOYEE_ID == maxrow.EMPLOYEE_ID_ASSIGN && maxrow.JOB_TRAN_STATUS_ID == "REJECT") {
                objecturl = SetUrlSelf("/apply-overtime-register", "/overtime-application");
            }
            else {
                objecturl = SetUrlSelf("/apply-overtime", "/overtime-application");
            }
            break;
        }
        case "OT_PLAN":
            objecturl = SetUrlSelf("/apply-plan-overtime", "/overtime-plan-application");
            break;
        case "OT_REAL":
            objecturl = SetUrlSelf("/apply-plan-overtime", "/overtime-plan-application");
            break;
        case "OVERTIME_NEW_V1":
            objecturl = SetUrlSelf("/apply-overtime-multiple", "/hr-overtime-multiple");
            break;
        case "OT_NEW_V1_DETAIL":
            objecturl = SetUrlSelf("/apply-overtime-multiple", "/hr-overtime-multiple");
            break;
        case "OT_PLAN_ORG":
            objecturl = SetUrlSelf("/apply-overtime-org", "/hr-overtime-org");
            break;
        case "OT_REAL_ORG":
            objecturl = SetUrlSelf("/apply-overtime-org", "/hr-overtime-org");
            break;
        case "HR_WORK_ONLINE":
            objecturl = SetUrlSelf("/apply-workonline", "/hr-workonline");
            break;
        case "CONTRACT_EVALUATION":
            objecturl = SetUrlSelf("/e-confirm-contract", "/kpi-contract-approve");
            break;
        case "LEAVE_HOURS":
            if (maxrow && maxrow.TYPE_PLAN == "WebImport" && sessionStorage.EMPLOYEE_ID == maxrow.EMPLOYEE_ID_ASSIGN && maxrow.JOB_TRAN_STATUS_ID == "REJECT") {
                objecturl = SetUrlSelf("/apply-leave-hour-register", "/leave-by-hour-approved");
            }
            else {
                objecturl = SetUrlSelf("/leave-by-hour-apply", "/leave-by-hour-approved");
            }
            break;
        case "EMPLOYEE_LEAVE_NEW":
            if (maxrow && maxrow.TYPE_PLAN == "WebImport" && sessionStorage.EMPLOYEE_ID == maxrow.EMPLOYEE_ID_ASSIGN && maxrow.JOB_TRAN_STATUS_ID == "REJECT") {
                objecturl = SetUrlSelf("/apply-leave-hour-register", "/leave-by-hour-approved");
            }
            else {
                objecturl = SetUrlSelf("/leave-by-hour-apply", "/leave-by-hour-approved");
            }
            break;
        case "EMP_LEAVE_NEW_HOUR":
            if (maxrow && maxrow.TYPE_PLAN == "WebImport" && sessionStorage.EMPLOYEE_ID == maxrow.EMPLOYEE_ID_ASSIGN && maxrow.JOB_TRAN_STATUS_ID == "REJECT") {
                objecturl = SetUrlSelf("/apply-leave-hour-register", "/leave-by-hour-approved");
            }
            else {
                objecturl = SetUrlSelf("/leave-by-hour-apply", "/leave-by-hour-approved");
            }
            break;
        case "PLAN_OT_ITEM":
            objecturl = SetUrlSelf("/hr-plan-overtime-item", "/hr-plan-ot-jt");
            break;
        case "HR_TRAVEL_BUSSINESS":
            objecturl = SetUrlSelf("/apply-travel-business", "/hr-travel-business");
            break;
        case "HR_BS_TRAVEL":
            objecturl = SetUrlSelf("/apply-bs-travel", "/hr-bs-travel");
            break;
        case "HR_BS_TRAVEL_A":
            objecturl = SetUrlSelf("/apply-bs-travel", "/hr-bs-travel");
            break;
        case "HR_BS_TRAVEL_B":
            objecturl = SetUrlSelf("/apply-bs-travel", "/hr-bs-travel");
            break;
        case "HR_EM_UPDATE_INFO":
            objecturl = SetUrlSelf("/edit-profile", "/hr-profile");
            break;
        case "HR_EM_STATUS_OFF":
            objecturl = SetUrlSelf("/employe-quit-job-reg", "/employe-quit-job-app");
            break;
        case "HR_ASSETS_DETAIL":
            objecturl = SetUrlSelf("/assets-manage", "/assets-manage");
            break;
        case "HR_ASSET_ROTATION":
            objecturl = SetUrlSelf("/assets-rotation", "/assets-rotation-approval");
            break;
        case "ASM_RO_TYPE_ALLOC":
            objecturl = SetUrlSelf("/assets-rotation-alloc", "/assets-rotation-approval");
            break;
        case "ASM_RO_TYPE_BORROW":
            objecturl = SetUrlSelf("/assets-rotation-borr", "/assets-rotation-approval");
            break;
        case "ASM_RO_TYPE_LIQ":
            objecturl = SetUrlSelf("/assets-rotation-liq", "/assets-rotation-approval");
            break;
        case "ASM_RO_TYPE_P_LIQ":
            objecturl = SetUrlSelf("/assets-rotation-p-liq", "/assets-rotation-approval");
            break;
        case "ASM_RO_TYPE_RETURN":
            objecturl = SetUrlSelf("/assets-rotation-return", "/assets-rotation-approval");
            break;
        case "ASM_RO_TYPE_STUS":
            objecturl = SetUrlSelf("/assets-rotation-status", "/assets-rotation-approval");
            break;
        case "HR_EMPLOYEE_TLE":
            objecturl = SetUrlSelf("/apply-leave-early", "/hr-leave-early");
            break;
        case "DG_PLAN_SOURCE":
            objecturl = SetUrlSelf("/PlanSource-Apply", "/PlanSource-Application");
            break;
        case "DG_PLAN_IMPORT_TO":
            objecturl = SetUrlSelf("/PlanImport-TO-Apply", "/PlanImport-Application");
            break;
        case "DG_PLAN_IMPORT_DO":
            objecturl = SetUrlSelf("/PlanImport-FO-Apply", "/PlanImport-Application");
            break;
        case "DG_PLAN_IMPORT_FO":
            objecturl = SetUrlSelf("/PlanImport-DO-Apply", "/PlanImport-Application");
            break;
        case "DG_PLAN_IM_EXPORT":
            objecturl = SetUrlSelf("/PlanEx-Im-Apply", "/PlanEx-Im-Application");
            break;
        case "DG_EXPORT_ITEM":
            objecturl = SetUrlSelf("/Dg_Export_Items_Apply", "/Dg_Export_Items_Application");
            break;
        case "NEWS_CHECK":
            objecturl = SetUrlSelf("/apply-notification", "/publish-notification");
            break;
        case "CONTRACT_EVA_NEW":
            objecturl = SetUrlSelf("/self-eva-contract", "/man-eva-contract");
            break;
        case "SWITCH_SHIFT_PLAN":
            objecturl = SetUrlSelf("/plan-work-personal", "/approval-switch-shift");
            break;
        case "DM_PROJECT":
            objecturl = SetUrlSelf("/project-list", "/task-assign");
            break;
        case "TASK_ASSIGN":
            {
                if (maxrow && maxrow.TYPE_PLAN == "v1") {
                    objecturl = SetUrlSelf("/v1-task-receive", "/v1-task-assign");
                }
                else {
                    objecturl = SetUrlSelf("/task-progress", "/task-approval");
                }
                break;
            }
        case "HRM_TRANSFER":
            objecturl = SetUrlSelf("/apply-transfer", "/transfer-application");
            break;
        case "HR_TRANSFER":
            objecturl = SetUrlSelf("/apply-transfer", "/transfer-application");
            break;
        case "HR_TRANSFER_INTERNAL":
            objecturl = SetUrlSelf("/apply-transfer", "/transfer-application");
            break;
        case "HR_FEEDBACK":
            objecturl = SetUrlSelf("/Feedback", "/Hr_Feedback");
            break;
        case "EVALUATION_KPI":
            objecturl = SetUrlSelf("/kpi-evaluation-new", "/kpi-evaluation-new-general");
            break;
        case "HR_CONTRACT_APPENDIX":
            {
                objecturl = SetUrlSelf("/hr-contract-appendix", "/hr-contract-appendix");
                break;
            }
        case "OFM_WORK_INFOR":
            objecturl = SetUrlSelf("/dat-lich-khach", "/duyet-khach-den");
            break;
        case "MEETING_ROOM_SERVICE":
            objecturl = SetUrlSelf("/dang-ky-lich-phong-hop", "/duyet-lich-phong-hop");
            break;
        case "MEETING_ROOM":
            if (maxrow && maxrow.TYPE_PLAN == "Service") {
                objecturl = SetUrlSelf("/dang-ky-lich-phong-hop", "/duyet-lich-phong-hop");
            }
            else {
                objecturl = SetUrlSelf("/dang-ky-lich-hop", "/dang-ky-lich-hop");
            }
            //objecturl = SetUrlSelf("/dang-ky-lich-hop", "/dang-ky-lich-hop");
            break;
        case "LEAVE_PRIORITY":
            objecturl = SetUrlSelf("/employee-priority", "/employee-priority-app");
            break;
        case "EMPLOYEE_PRIORITY":
            objecturl = SetUrlSelf("/employee-priority", "/employee-priority-app");
            break;
        case "INTERNAL_REQUEST":
            objecturl = SetUrlSelf("/internal-request", "/internal-request-approve");
            break;
        case "WELFARE_REQUEST":
            objecturl = SetUrlSelf("/internal-request", "/internal-request-approve");
            break;
        case "CARD_RENEW":
            objecturl = SetUrlSelf("/internal-request", "/internal-request-approve");
            break;
        case "PREG_CONFIRM":
            objecturl = SetUrlSelf("/internal-request", "/internal-request-approve");
            break;
        case "WORKFLOW":
            objecturl = SetUrlSelf("/apply-jobrequest", "/Accept-jobrequest");
            break;
        case "SWITCH_SHIFT_PLAN_V2":
            objecturl = SetUrlSelf("/apply-switch-shift", "/approval-switch-shift-v2");
            break;
        case "EVALUATION_VIOLATION":
            objecturl = SetUrlSelf("/app-eva-emp-violation", "/acc-eva-emp-violation");
            break;
        case "HR_LEAVE_PLAN":
            objecturl = SetUrlSelf("/hr-leave-plan-app", "/hr-leave-plan-app");
            break;
        case "HR_EDIT_LEAVE_PLAN":
            objecturl = SetUrlSelf("/hr-leave-plan-app", "/hr-leave-plan-app");
            break;
        default:
        {
            if (maxrow && maxrow.JOB_TRAN_GROUP_ID && maxrow.JOB_TRAN_GROUP_ID == "WORKFLOW") {
                objecturl = SetUrlSelf("/apply-jobrequest", "/Accept-jobrequest");
            }
            break;
        }
        // code block
    }
    return objecturl;
};