using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Models;
using System.Data;

namespace GamesClub_BeL.Entities
{
    public class GAMETYPES_BL
    {
        public enMode Mode { get; private set; } = enMode.AddNew;

        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        private readonly IGameTypeRepository _repository;

        public GAMETYPES_BL(IGameTypeRepository repository) 
        { 
            _repository = repository;
            ResetToDefault();
            Mode = enMode.AddNew; 
        }

        private GAMETYPES_BL(IGameTypeRepository repository, GameTypeModel item) : this(repository)
        { 
            this.Id = item.Id; 
            this.Name = item.Name; 
            this.Description = item.Description; 
            this.Icon = item.Icon; 
            this.Color = item.Color; 
            this.IsActive = item.IsActive; 
            this.DisplayOrder = item.DisplayOrder; 
            this.CreatedAt = item.CreatedAt; 
            this.UpdatedAt = item.UpdatedAt; 
            Mode = enMode.Update; 
        }

        public GAMETYPES_BL? Find(int id)
        { 
            var item = _repository.GetGameTypeById(id);
            return item == null ? null : new GAMETYPES_BL(_repository, item);
        }

        public GAMETYPES_BL? Find(string name) 
        { 
            var item = _repository.GetGameTypeByName(name); 
            return item == null ? null : new GAMETYPES_BL(_repository, item); 
        }

        private bool _AddNew() 
        { 
            var model = BuildModel();
            int newId = _repository.AddGameType(model); 
            if (newId > 0) 
            { 
                Id = newId; Mode = enMode.Update; 
                return true; 
            } 
            return false; 
        }

        private bool _Update() 
        { 
            var model = BuildModel(this.Id);
            return _repository.UpdateGameType(model); 
        }

        public bool Save()
        { 
            switch (Mode) 
            { 
                case enMode.AddNew:
                    return _AddNew();
                case enMode.Update:
                    return _Update();
                default: 
                    return false; 
            } 
        }

        public DataTable GetAllGameTypes() => _repository.GetAllGameTypes();
        public DataTable GetActiveGameTypes() => _repository.GetActiveGameTypes();

        public bool DeleteGameType(int id) => _repository.DeleteGameType(id);
        public bool IsGameTypeExists(int id) => _repository.IsGameTypeExists(id);
        public bool IsGameTypeExists(string name) => _repository.IsGameTypeExists(name);

        private void ResetToDefault() 
        { 
            Id = -1; 
            Name = string.Empty; 
            Description = null; 
            Icon = null; 
            Color = null; 
            IsActive = true; 
            DisplayOrder = 0; 
            CreatedAt = DateTime.Now; 
            UpdatedAt = DateTime.Now; 
        }

        private GameTypeModel BuildModel(int? id = null) => new() 
        { 
            Id = id ?? this.Id, 
            Name = this.Name, 
            Description = this.Description, 
            Icon = this.Icon, 
            Color = this.Color, 
            IsActive = this.IsActive, 
            DisplayOrder = this.DisplayOrder, 
            CreatedAt = this.CreatedAt, 
            UpdatedAt = this.UpdatedAt 
        };
    }
}