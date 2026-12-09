const connection = new signalR.HubConnectionBuilder()
    .withUrl(`/_blazor?id=${localStorage.getItem('id')}&user=${sessionStorage.USER_ID}&employee=${sessionStorage.EMPLOYEE_ID}&platform=${window.navigator.platform}`)
    .build();

connection.on("receiveCustomMessage", (message) => {
    console.log(`Received custom message: ${message}`);
    // Hiển thị tin nhắn, ví dụ: alert(message) hoặc cập nhật UI
});

connection.on("recalculateOnlineUsers", (data) => {
    console.log("Online users updated:", data);
    // Cập nhật UI với data.num và data.DM_USER_ONLINE
});

connection.start().catch(err => console.error(err));