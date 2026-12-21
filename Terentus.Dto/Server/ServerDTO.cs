using System;
using System.Collections.Generic;
using System.Text;

namespace Terentus.Dto.Server
{
    public class ServerJoin
    {
        public ulong ServerId { get; set; }
        public string ServerName { get; set; } = string.Empty;
        public int? ServerUsers { get; set; }
        public ulong ServerOwnerId { get; set; }
    }
}
