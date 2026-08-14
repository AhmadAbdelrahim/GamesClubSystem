using GamesClubShared.Navigation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClubShared.Interfaces.Services
{
    public interface IScreenFactory
    {
        UserControl Build(NavigationRequest request);
    }
}
