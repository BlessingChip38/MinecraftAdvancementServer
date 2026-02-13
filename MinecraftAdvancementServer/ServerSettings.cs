using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinecraftAdvancementServer
{
    public class ServerSettings
    {
        public PathsSettings Paths { get; set; } = new PathsSettings();
        public ServerPortSettings Server { get; set; } = new ServerPortSettings();

        public class PathsSettings
        {
            public string AdvancementURL { get; set; } = "";
            public string PlayersURL { get; set; } = "";
        }

        public class ServerPortSettings
        {
            public int Port { get; set; } = 5001;
        }

    }
}
