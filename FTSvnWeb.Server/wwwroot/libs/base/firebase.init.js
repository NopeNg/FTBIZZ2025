import { initializeApp } from "https://www.gstatic.com/firebasejs/12.2.1/firebase-app.js";
import { getMessaging, getToken, onMessage } from "https://www.gstatic.com/firebasejs/12.2.1/firebase-messaging.js";

async function InitFirebase(config) {
    const app = initializeApp(config);
    const messaging = getMessaging(app);
    try {
        // Yêu cầu quyền và lấy token thiết bị.
        const token = await getToken(messaging, { vapidKey: config.vapidKey });
        if (token) {
            // Send the token to your server and update the UI if necessary
            SavesToken(token);
        }
    } catch (err) {
        console.error('Không thể lấy token hoặc yêu cầu quyền.', err);
    }

    // Xử lý tin nhắn khi ứng dụng đang chạy ở foreground.
    onMessage(messaging, (payload) => {
        console.log('Tin nhắn foreground nhận được:', payload);
        // Bạn có thể hiển thị thông báo hoặc cập nhật giao diện người dùng tại đây.
        const title = payload.notification.title;
        const options = {
            body: payload.notification.body,
        };
        //new Notification(title, options);
        //if (Notification.permission == 'granted') {
        //    navigator.serviceWorker.getRegistration().then(function (reg) {
        //        reg.showNotification(title, options);
        //    });
        //}
    });
}
function SavesToken(token) {
    const dotNetHelper = dotNetBridge.JsBridge
    if (dotNetHelper) {
        const employee_id = sessionStorage.getItem('EMPLOYEE_ID');
        if (token && employee_id) {
            dotNetHelper.invokeMethodAsync('SavesToken', token, employee_id)
                .catch(error => {
                    console.error('Lỗi khi gọi C#:', error);
                });
        }
        
    } else {
        console.error("Tham chiếu DotNetHelper chưa sẵn sàng.");
    }
}

Delay("isReady", function (func) {
    DotNet.invokeMethodAsync('FTSvnWeb.Server', 'GetFirebaseClientSDK')
        .then(rs => {
            let { fcmApiBlock, ...conf } = rs;
            if (!fcmApiBlock) {
                InitFirebase(conf);
            }
        })
        .catch(error => {
            console.error('Lỗi khi gọi phương thức C#:', error);
        });
});

