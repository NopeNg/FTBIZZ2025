importScripts('https://www.gstatic.com/firebasejs/12.2.1/firebase-app-compat.js');
importScripts('https://www.gstatic.com/firebasejs/12.2.1/firebase-messaging-compat.js');

const { initializeApp } = self.firebase;
const { getMessaging, onBackgroundMessage } = self.firebase.messaging;
const firebaseConfig = {
    fcmApiBlock: false,
    apiKey: "AIzaSyChRfGwbEdAYuVFRR6xELv35VEMxo_ILBY",
    authDomain: "ftshrm-5587c.firebaseapp.com",
    databaseURL: "https://ftshrm-5587c-default-rtdb.asia-southeast1.firebasedatabase.app",
    projectId: "ftshrm-5587c",
    storageBucket: "ftshrm-5587c.appspot.com",
    messagingSenderId: "177978905638",
    appId: "1:177978905638:web:cee938e7cd1baac9e9c2e7",
    measurementId: "G-5PVMT5V0ZF",
    vapidKey: "BDtoUKBH2W8D1HoTwvfO-3PBGylyWzVIFVXwndKGRdrW5UsjooZq3t-KBQKl5D4L0QeM5TCufYE8suZXrWKaZg0"
};
const app = firebase.initializeApp(firebaseConfig);
const messaging = firebase.messaging();
// Giờ bạn có thể xử lý tin nhắn
messaging.onBackgroundMessage((payload) => {
    console.log('[firebase-messaging-sw.js] Tin nhắn nền đã nhận:', payload);
    const title = payload.notification.title;
    const options = {
        body: payload.notification.body,
        icon: payload.notification.icon,
        data: { url: payload.notification.click_action || payload.notification.href || payload.fcmOptions.link || "" },
        actions: [{ action: "open_url", title: "Click to View" }]
    };
    return self.registration.showNotification(title, options);
});

//self.addEventListener('activate', (event) => {
//    event.waitUntil(clients.claim());
//});

//// The first time the user starts up the PWA, 'install' is triggered.
//self.addEventListener('install', function (event) {
//    event.waitUntil(skipWaiting());
//});

self.addEventListener('notificationclick', function (event) {
    console.log('SW notification click event', event);
    const url = event.notification.data;
    event.waitUntil(
        clients.matchAll({ type: 'window' }).then(windowClients => {
            // Check if there is already a window/tab open with the target URL
            for (var i = 0; i < windowClients.length; i++) {
                var client = windowClients[i];
                // If so, just focus it.
                if (client.url === url && 'focus' in client) {
                    return client.focus();
                }
            }
            // If not, then open the target URL in a new window/tab.
            if (clients.openWindow) {
                if (url && url.url.trim() === "") {
                    return;
                }
                return clients.openWindow(url.url);
            }
        })
    );
});

//self.addEventListener('push', function (event) {
//    console.log('Received a push message', event);
//    var payload = event.data.json();
//    const title = payload.notification.title;
//    const options = {
//        body: payload.notification.body,
//        icon: payload.notification.icon,
//        data: { url: payload.notification.click_action || payload.notification.href || "" },
//        actions: [{ action: "open_url", title: "Click to View" }]
//    };
//    try {
//        if (Notification.permission == 'granted') {
//            event.waitUntil(
//                self.registration.showNotification(title, options)
//            );
//        }
//    } catch (err) {
//        console.log('Push error happened: ', err);
//    }
//});

//fetch("/Fcm_User_Device/getConfig")
//    .then(response => {
//        if (response.ok) {
//            return response.json();
//        }
//        else {
//            return Promise.reject('some other error: ' + response.status);
//        }
//    })
//    .then(data => {
//        const { fcmApiBlock, ...conf } = data;
//        if (!fcmApiBlock) {
//            firebase.initializeApp(conf);
//            const messaging = firebase.messaging();
//            messaging.setBackgroundMessageHandler((payload) => {
//                console.log('[firebase-messaging-sw.js] Received background message ', payload);
//                self.registration.hideNotification();
//            });
//        }
//    })
//    .catch((error) => {
//        console.error('Error: getConfig', error);
//    });




