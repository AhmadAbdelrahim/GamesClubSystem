using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClubShared.Network
{
    public sealed class MessageEventArgs : EventArgs
    {
        public NetworkMessage Message { get; }

        public MessageEventArgs(NetworkMessage message)
        {
            Message = message;
        }
    }
}
