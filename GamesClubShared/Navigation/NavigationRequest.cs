using GamesClubShared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClubShared.Navigation
{
    /// <summary>
    /// بيانات طلب التنقل — تُمرَّر مع كل Navigation Event.
    /// استخدام Record لأنها Immutable بالكامل.
    /// </summary>
    public sealed record NavigationRequest(enScreenType Screen, object? Parameter = null);
}
