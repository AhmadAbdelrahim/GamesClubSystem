using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClubShared
{
    public interface INavigationAware
    {
        INavigationHost Navigation { get; set; }
    }
}
