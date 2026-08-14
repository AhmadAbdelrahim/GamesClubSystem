using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClubShared.Navigation
{
    /// <summary>EventArgs لحمل NavigationRequest</summary>
    public sealed class NavigationEventArgs : EventArgs
    {
        public NavigationRequest Request { get; }

        public NavigationEventArgs(NavigationRequest request) => Request = request ?? throw new ArgumentNullException(nameof(request));
    }
}
