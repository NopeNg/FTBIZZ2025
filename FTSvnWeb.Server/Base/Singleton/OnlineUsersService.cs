using FTSvnWeb.Server.Base.Hubs;
using System.Data;
namespace FTSvnWeb.Server.Base.Singleton
{
    public class OnlineUsersService
    {
        private readonly object _lock = new();
        private int _numUserOnline = 0;
        private List<Online> On = new List<Online>();
        private List<string> Users = new List<string>();
        public int GetNumUser()
        {
            lock (_lock)
            {
                return _numUserOnline;
            }
        }
        public List<string> GetUsers()
        {
            lock (_lock)
            {
                return Users.ToList();
            }
        }
        public List<Online> GetListUserOnline()
        {
            lock (_lock)
            {
                return On.ToList(); // clone để tránh modify ngược
            }
        }

        private void GetNumUserOnline()
        {
            _numUserOnline = On.Where(r => r?.User != null).Select(r => r.User!).Distinct().Count();
        }

        private void GetDistinctUserOnline()
        {
            Users = On.Where(r => r?.User != null).Select(r => r.User!).Distinct().ToList();
        }
        public int CountByUId(string user, string conn)
        {
            lock (_lock)
            {
                return On.Count(r => r.User == user && r.Conn == conn);
            }
        }
        public void AddConnected(string id, string conn, string user, string employee, string platform)
        {
            if (string.IsNullOrEmpty(conn) || string.IsNullOrEmpty(user))
                return;

            lock (_lock)
            {
                if (On.Any(r => r.Conn == conn))
                    return;

                On.Add(new Online
                {
                    Id = id,
                    Conn = conn,
                    User = user,
                    Employee = employee,
                    Platform = platform
                });

                GetNumUserOnline();
                GetDistinctUserOnline();
            }

            //try
            //{
            //    On.Add(new Online { Id = id, Conn = conn, User = user, Employee = employee, Platform = platform });
            //}
            //catch { }
            //this.GetNumUserOnline();
            //this.GetDistinctUserOnline();
        }
        public void RemoveConnected(Online del)
        {
            if (del == null || string.IsNullOrEmpty(del.Conn))
                return;

            lock (_lock)
            {
                // ❗ SỬA CỐT LÕI: xóa theo Conn, KHÔNG theo reference
                On.RemoveAll(r => r.Conn == del.Conn);

                GetNumUserOnline();
                GetDistinctUserOnline();
            }

            //try
            //{
            //    On.Remove(del);
            //}
            //catch { }
            //this.GetNumUserOnline();
            //this.GetDistinctUserOnline();
        }

    }
}
