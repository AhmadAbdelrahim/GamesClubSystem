using System;
using System.Collections.Generic;
using System.Text;

namespace GamesClub_PL.Helpers
{
    /// <summary>أنواع شاشات التطبيق</summary>

   
        public enum enScreenType { Dashboard, Games, Rooms, RoomDetail, Members, Reports, Settings }


        /// <summary>
        /// بيانات طلب التنقل — تُمرَّر مع كل Navigation Event.
        /// استخدام Record لأنها Immutable بالكامل.
        /// </summary>
        public sealed record NavigationRequest(enScreenType Screen, object? Parameter = null);

        /// <summary>EventArgs لحمل NavigationRequest</summary>
        public sealed class NavigationEventArgs : EventArgs
        {
            public NavigationRequest Request { get; }

            public NavigationEventArgs(NavigationRequest request) => Request = request ?? throw new ArgumentNullException(nameof(request));
        }

        /// <summary>
        /// Interface يُنفَّذ من frmMain.
        /// يسمح لـ UserControls بطلب التنقل دون معرفة frmMain مباشرة.
        /// </summary>
        public interface INavigationHost
        {
            void NavigateTo(NavigationRequest request);
            void NavigateTo(enScreenType screen, object? param = null);
        }
    
}
