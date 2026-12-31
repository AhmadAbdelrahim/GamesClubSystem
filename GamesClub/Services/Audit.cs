using GamesClub_DataAL.Repositories;
using GamesClubShared.Models;
using GamesClubShared.Session;

namespace GamesClub.Services
{
    public static class Audit
    {
        public static void Write(string action, string entity, int? id, string details)
        {
            var user = UserSession.CurrentUser;
            if (user == null) return;

            new AuditLog_DA().AddLog(new AuditLogModel
            {
                UserId = user.UserId,
                Action = action,
                EntityType = entity,
                EntityId = id,
                Details = details,
                Timestamp = DateTime.Now
            });
        }
    }
}