using System;
using System.Collections.Generic;
using System.Text;

namespace Main.Builders
{
    public interface IMessageBuilder<T> where T : class
    {
        string Message { get; }
        string PrepareMessage();
    }
}
