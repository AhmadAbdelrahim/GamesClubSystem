using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Models;
using System.Data;

namespace GamesClub_BeL.Entities
{
    public class GameTables_BL
    {
        public enMode Mode { get; private set; } = enMode.AddNew;

        // خصائص الطاولة
        public int GameTableId { get; set; }
        public int GameTypeId { get; set; }
        public int TableNumber { get; set; }
        public string TableName { get; set; }
        public string? Location { get; set; }
        public decimal HourlyRate { get; set; }
        public bool IsAvailable { get; set; }
        public int MaxPlayers { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        private readonly IGameTableRepository _repository;

        public GameTables_BL(IGameTableRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            ResetToDefault();
            Mode = enMode.AddNew;
        }

        private GameTables_BL(IGameTableRepository repository, GameTableModel table) : this(repository)
        {
            this.GameTableId = table.GameTableId;
            this.GameTypeId = table.GameTypeId;
            this.TableNumber = table.TableNumber;
            this.TableName = table.TableName;
            this.Location = table.Location;
            this.HourlyRate = table.HourlyRate;
            this.IsAvailable = table.IsAvailable;
            this.MaxPlayers = table.MaxPlayers;
            this.Notes = table.Notes;
            this.CreatedAt = table.CreatedAt;
            this.UpdatedAt = table.UpdatedAt;
            Mode = enMode.Update;
        }

        // دوال البحث
        public GameTables_BL? Find(int tableId)
        {
            var table = _repository.GetTableById(tableId);
            return table == null ? null : new GameTables_BL(_repository, table);
        }

        public GameTables_BL? Find(string tableName)
        {
            var table = _repository.GetTableByName(tableName);
            return table == null ? null : new GameTables_BL(_repository, table);
        }

        // دوال CRUD
        private bool _AddNewTable()
        {
            var table = BuildTableModel();
            int newId = _repository.AddTable(table);

            if (newId > 0)
            {
                GameTableId = newId;
                Mode = enMode.Update;
                return true;
            }
            return false;
        }

        private bool _UpdateTable()
        {
            var table = BuildTableModel(this.GameTableId);
            return _repository.UpdateTable(table);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    return _AddNewTable();
                case enMode.Update:
                    return _UpdateTable();
                default:
                    return false;
            }
        }

        // دوال الاستعلام العامة
        public DataTable GetAllTables() => _repository.GetAllTables();
        public DataTable GetAvailableTables() => _repository.GetAvailableTables();
        public DataTable GetTablesByGameType(int gameTypeId) => _repository.GetTablesByGameType(gameTypeId);
        public bool DeleteTable(int tableId) => _repository.DeleteTable(tableId);
        public bool SetTableAvailability(int tableId, bool isAvailable) => _repository.SetTableAvailability(tableId, isAvailable);
        public bool IsTableExists(int tableId) => _repository.IsTableExists(tableId);
        public bool IsTableExists(string tableName) => _repository.IsTableExists(tableName);

        // دوال مساعدة
        private void ResetToDefault()
        {
            GameTableId = -1;
            GameTypeId = 0;
            TableNumber = 0;
            TableName = string.Empty;
            Location = null;
            HourlyRate = 0;
            IsAvailable = true;
            MaxPlayers = 2;
            Notes = null;
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }

        private GameTableModel BuildTableModel(int? tableId = null)
        {
            return new GameTableModel
            {
                GameTableId = tableId ?? this.GameTableId,
                GameTypeId = this.GameTypeId,
                TableNumber = this.TableNumber,
                TableName = this.TableName,
                Location = this.Location,
                HourlyRate = this.HourlyRate,
                IsAvailable = this.IsAvailable,
                MaxPlayers = this.MaxPlayers,
                Notes = this.Notes,
                CreatedAt = this.CreatedAt,
                UpdatedAt = this.UpdatedAt
            };
        }
    }
}