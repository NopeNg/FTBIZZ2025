using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace Main
{
    public interface ISystemVarCacheService
    {
        Task<ConcurrentDictionary<string, object>> GetSystemVar();
    }
}
