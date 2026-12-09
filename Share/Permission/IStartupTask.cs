using System;
using System.Collections.Generic;
using System.Text;

namespace Share.Permission
{
    public interface IStartupTask
    {
        Task ExecuteAsync(IServiceProvider sp);
    }
}
