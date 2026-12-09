using FTSvnWeb.Server.Base.Singleton;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FTSvnWeb.Server.Base.Hubs
{
    public class FtsvnHub : Hub
    {
        
        private OnlineUsersService _onlineUsers;
        private int clientCounter => _onlineUsers.GetNumUser();
        private List<Online> On => _onlineUsers.GetListUserOnline();
        public FtsvnHub(OnlineUsersService onlineUsers)
        {
            _onlineUsers = onlineUsers;
        }
        private void CountClient(bool isUpdateAll)
        {
            //clientCounter = On.Where(r => r != null).Select(r => r.User).Distinct().Count();
            if (!isUpdateAll)
            {
                //clientCounter = _onlineUsers.GetNumUser();
            }
        }
        public async Task SendOnlineUsers()
        {
            var result = new { 
                num = _onlineUsers.GetNumUser(), 
                DM_USER_ONLINE = _onlineUsers.GetUsers() 
            };
            await Clients.All.SendAsync("recalculateOnlineUsers", result);
        }
        public override async Task OnConnectedAsync()
        {
            //bool isUpdateAll = false;
            var conn = Context.ConnectionId;
            var user = Context.GetHttpContext()?.Request.Query["user"].ToString();
            string id = Context.GetHttpContext()?.Request.Query["code"].ToString()!;
            string employee = Context.GetHttpContext()?.Request.Query["employee"].ToString()!;
            string platform = Context.GetHttpContext()?.Request.Query["platform"].ToString()!;

            if (!string.IsNullOrEmpty(user) && !string.IsNullOrEmpty(conn))
            {
                //int num = On.Count(r => r.User == user && r.Conn == conn);
                int num = _onlineUsers.CountByUId(user, conn);
                if (num == 0)
                {
                    //On.Add(new Online { Id = id, Conn = conn, User = user, Employee = employee, Platform = platform });
                    _onlineUsers.AddConnected(id, conn, user, employee, platform);
                    await Groups.AddToGroupAsync(conn, user);
                    await this.SendOnlineUsers();
                    //isUpdateAll = true;
                }
            }
            //CountClient(isUpdateAll);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var conn = Context.ConnectionId;
            var user = Context.GetHttpContext()?.Request.Query["user"].ToString();
            var id = Context.GetHttpContext()?.Request.Query["code"].ToString();

            if (!string.IsNullOrEmpty(conn))
            {
                var del = On.FirstOrDefault(r => r.Conn == conn);
                if (del != null)
                {
                    _onlineUsers.RemoveConnected(del);
                }
            }

            if (!string.IsNullOrEmpty(user))
            {
                await Groups.RemoveFromGroupAsync(conn, user);
            }

            await SendOnlineUsers();
            await base.OnDisconnectedAsync(exception);

            //if (!string.IsNullOrEmpty(user) && !string.IsNullOrEmpty(conn))
            //{
            //    var del = On.FirstOrDefault(r => r.User == user && r.Conn == conn);
            //    if (del != null)
            //    {
            //        _onlineUsers.RemoveConnected(del);
            //        await Groups.RemoveFromGroupAsync(conn, user);
            //        await this.SendOnlineUsers();
            //    }
            //}
            //await base.OnDisconnectedAsync(exception);
        }

        public async Task Logout(string user, string id)
        {
            var conns = On.Where(r => r.User == user && r.Id == id && !string.IsNullOrEmpty(r.Conn)).Select(r => r.Conn!).ToList();
            foreach (var conn in conns)
            {
                var del = On.FirstOrDefault(r => r.User == user && r.Conn == conn);
                if (del != null)
                {
                    _onlineUsers.RemoveConnected(del);
                    await Groups.RemoveFromGroupAsync(conn, user);
                    await this.SendOnlineUsers();
                }
            }
            await Clients.Clients(conns).SendAsync("logout");
        }

        public async Task LogoutDevice(string user, string id)
        {
            var conns = On.Where(r => r.User == user && r.Id != id && !string.IsNullOrEmpty(r.Conn)).Select(r => r.Conn!).ToList();
            await Clients.Clients(conns).SendAsync("logoutOtherDevice");
        }

        public string SyncUsers(string user, string id)
        {
            string?[] usersList = On.Where(x => x.Id == id).Select(x => x.User).Distinct().ToArray();
            if (usersList != null && usersList.Length > 0 && !usersList.Contains(user))
            {
                var conns = On.Where(r => r.Id == id && !string.IsNullOrEmpty(r.Conn)).Select(r => r.Conn!).ToList();
                if (conns.Count > 0)
                {
                    Clients.Clients(conns).SendAsync("resetUser");
                }
                return System.Text.Json.JsonSerializer.Serialize(1);
            }
            return System.Text.Json.JsonSerializer.Serialize(0);
        }

        public async Task SendJob(string id, string list)
        {
            if (!string.IsNullOrEmpty(list))
            {
                string[] employees = list.Split(',').Select(x => x.Trim()).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToArray();
                var conns = On.Where(r => employees.Contains(r.Employee) && !string.IsNullOrEmpty(r.Conn)).Select(r => r.Conn!).ToList();
                await Clients.Clients(conns).SendAsync("Job", id);
            }
        }

        public async Task SendMessage(string messageIds, string prkeyJobtran, string nameBase, string list)
        {
            string[] employees = list.Split(',').Select(x => x.Trim()).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToArray();
            List<string> conns = On.Where(r => employees.Contains(r.Employee) && !string.IsNullOrEmpty(r.Conn)).Select(r => r.Conn!).ToList();
            await Clients.Clients(conns).SendAsync("getMessagesChat", messageIds, prkeyJobtran, nameBase);
        }

        public async Task UserTypingStart(string employeeId, string nameBase, string list)
        {
            string[] employees = list.Split(',').Select(x => x.Trim()).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToArray();
            var conns = On.Where(r => employees.Contains(r.Employee) && !string.IsNullOrEmpty(r.Conn)).Select(r => r.Conn!).ToList();
            await Clients.Clients(conns).SendAsync("renderTyping", employeeId, nameBase);
        }

        public async Task UserTypingEnd(string employeeId, string nameBase, string list)
        {
            string[] employees = list.Split(',').Select(x => x.Trim()).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToArray();
            var conns = On.Where(r => employees.Contains(r.Employee) && !string.IsNullOrEmpty(r.Conn)).Select(r => r.Conn!).ToList();
            await Clients.Clients(conns).SendAsync("clearTyping", employeeId, nameBase);
        }
    }

    public class Online
    {
        public string? Id { get; set; }
        public string? Conn { get; set; }
        public string? User { get; set; }
        public string? Employee { get; set; }
        public string? Platform { get; set; }
    }
    
}