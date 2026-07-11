
using System.Data;
using GamesClub_DataAL;

namespace GamesClub_BeL
{
    public class PLAYERS_BL
    {
        public enum enMode { AddNew = 1, Update = 2 }
        public enMode mode = enMode.AddNew;

        public int PlayerId { get; set; }
        public string PlayerName { get; set; }
        public string PhoneNumber { get; set; }   // nullable — اختياري
        public string Email { get; set; }
        public int TotalSessions { get; set; }
        public decimal TotalSpent { get; set; }
        public bool IsRegular { get; set; }
        public double DiscountPercentage { get; set; }
        public int PreferredGameTypeId { get; set; }   // FK — int? مش string
        public int PreferredTableId { get; set; }   // FK — int? مش string
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime LastSessionDate { get; set; }   // nullable — قد لا يلعب بعد
        public DateTime UpdatedAt { get; set; }
        public string Notes { get; set; }


        public PLAYERS_BL()
        {
            this.PlayerId = 0;
            this.PlayerName = "";
            this.PhoneNumber = "";
            this.Email = "";
            this.TotalSessions = 0;
            this.TotalSpent = 0;
            this.IsRegular = false;
            this.DiscountPercentage = 0;
            this.PreferredGameTypeId = 0;
            this.PreferredTableId = 0;
            this.IsActive = true;
            this.CreatedAt = DateTime.Now;
            this.UpdatedAt = DateTime.Now;
            this.LastSessionDate = DateTime.Now;
            this.Notes = "";

            mode = enMode.AddNew;
        }
        private PLAYERS_BL(int playerId, string playername, string phoneNumber, string email, int totalSessions, decimal totalSpent, bool isRegular, double discountPercentage, int preferredGameTypeId, int preferredTableId, bool isActive, DateTime createdAt, DateTime updatedAt, DateTime lastSessionDate, string notes)
        {
            this.PlayerId = playerId;
            this.PlayerName = playername;
            this.PhoneNumber = phoneNumber;
            this.Email = email;
            this.TotalSessions = totalSessions;
            this.TotalSpent = totalSpent;
            this.IsRegular = isRegular;
            this.DiscountPercentage = discountPercentage;
            this.PreferredGameTypeId = preferredGameTypeId;
            this.PreferredTableId = preferredTableId;
            this.IsActive = isActive;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.LastSessionDate = lastSessionDate;
            this.Notes = notes;

            mode = enMode.Update;
        }

        public static PLAYERS_BL Find(int playerId)
        {
            string playername = ""; string phoneNumber = ""; string email = ""; int totalSessions = 0; decimal totalSpent = 0; bool isRegular = false; double discountPercentage = 0; int preferredGameTypeId = 0; int preferredTableId = 0; bool isActive = true; DateTime createdAt = DateTime.Now; DateTime updatedAt = DateTime.Now; DateTime lastSessionDate = DateTime.Now; string notes = "";

            bool found = PLAYERS_DA.GitPlayerByID(playerId, ref playername, ref phoneNumber, ref email, ref totalSessions, ref totalSpent, ref isRegular, ref discountPercentage, ref preferredGameTypeId, ref preferredTableId, ref isActive, ref createdAt, ref updatedAt, ref lastSessionDate, ref notes);
            if (found)
            {
                return new PLAYERS_BL(playerId, playername, phoneNumber, email, totalSessions, totalSpent, isRegular, discountPercentage, preferredGameTypeId, preferredTableId, isActive, createdAt, updatedAt, lastSessionDate, notes);
            }
            else
            {
                return null;
            }
        }

        public static PLAYERS_BL Find(string playerName)
        {
            int playerId = -1; string phoneNumber = ""; string email = ""; int totalSessions = 0; decimal totalSpent = 0; bool isRegular = false; double discountPercentage = 0; int preferredGameTypeId = 0; int preferredTableId = 0; bool isActive = true; DateTime createdAt = DateTime.Now; DateTime updatedAt = DateTime.Now; DateTime lastSessionDate = DateTime.Now; string notes = "";

            bool found = PLAYERS_DA.GetPlayerByName(playerName, ref playerId, ref phoneNumber, ref email, ref totalSessions, ref totalSpent, ref isRegular, ref discountPercentage, ref preferredGameTypeId, ref preferredTableId, ref isActive, ref createdAt, ref updatedAt, ref lastSessionDate, ref notes);
            if (found)
            {
                return new PLAYERS_BL(playerId, playerName, phoneNumber, email, totalSessions, totalSpent, isRegular, discountPercentage, preferredGameTypeId, preferredTableId, isActive, createdAt, updatedAt, lastSessionDate, notes);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewPlayer()
        {
            this.PlayerId = PLAYERS_DA.AddNewPlayer(this.PlayerName, this.PhoneNumber, this.Email, this.TotalSessions, this.TotalSpent, this.IsRegular, this.DiscountPercentage, this.PreferredGameTypeId, this.PreferredTableId, this.IsActive, this.CreatedAt, this.LastSessionDate, this.UpdatedAt, this.Notes);

            return this.PlayerId != -1;
        }

        private bool _UpdatePlayer()
        {
            return PLAYERS_DA.UpdatePlayer(this.PlayerId, this.PlayerName, this.PhoneNumber, this.Email, this.TotalSessions, this.TotalSpent, this.IsRegular, this.DiscountPercentage, this.PreferredGameTypeId, this.PreferredTableId, this.IsActive, this.CreatedAt, this.LastSessionDate, this.UpdatedAt, this.Notes);
        }

        public bool Save()
        {
            switch (mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewPlayer())
                        {
                            mode = enMode.Update; // Change mode to Update after successful addition
                            return true;
                        }
                        else
                        {
                            return false; // Addition failed
                        }
                    }
                case enMode.Update:
                    return _UpdatePlayer();
            }
            return false; // Default return if mode is not recognized
        }

        public static bool DeletePlayer(int playerId)
        {
            return PLAYERS_DA.DeletePlayer(playerId);
        }

        public static DataTable GetAllPlayers()
        {
            return PLAYERS_DA.GetAllPlayers();
        }

        public static bool IsPlayerExists(int playerId)
        {
            return PLAYERS_DA.IsPlayerExists(playerId);
        }

        public static bool IsPlayerExists(string playerName)
        {
            return PLAYERS_DA.IsPlayerExists(playerName);
        }
    }
}
