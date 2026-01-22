using SorobanSecurityPortalApi.Models.DbModels;

namespace SorobanSecurityPortalApi.Data.Processors
{
    public interface IPersonalNoteProcessor
    {
        Task<PersonalNoteModel> AddOrUpdate(PersonalNoteModel personalNoteModel);
        Task<PersonalNoteModel?> Get(int loginId, int vulnerabilityId);
        Task<List<PersonalNoteModel>> GetList(int loginId);
        Task Delete(int id, int loginId);
    }
}
