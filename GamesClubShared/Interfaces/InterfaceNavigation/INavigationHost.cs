using GamesClubShared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClubShared.Interfaces.InterfaceNavigation
{
    /// <summary>
    /// Interface يُنفَّذ من frmMain.
    /// يسمح لـ UserControls بطلب التنقل دون معرفة frmMain مباشرة.
    /// </summary>
    public interface INavigationHost
    {
        //void NavigateTo(NavigationRequest request);
        void NavigateTo(enScreenType screen, object? param = null);
    }
}