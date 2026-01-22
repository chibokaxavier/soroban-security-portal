using SorobanSecurityPortalApi.Common.Data;
using SorobanSecurityPortalApi.Models.DbModels;
using Microsoft.EntityFrameworkCore;

namespace SorobanSecurityPortalApi.Data.Processors
{
    public class PersonalNoteProcessor : IPersonalNoteProcessor
    {
        private readonly IDbContextFactory<Db> _dbFactory;

        public PersonalNoteProcessor(IDbContextFactory<Db> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<PersonalNoteModel> AddOrUpdate(PersonalNoteModel personalNoteModel)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var existing = await db.PersonalNote.FirstOrDefaultAsync(n => n.LoginId == personalNoteModel.LoginId && n.VulnerabilityId == personalNoteModel.VulnerabilityId);

            if (existing != null)
            {
                existing.Note = personalNoteModel.Note;
                existing.UpdatedAt = DateTime.UtcNow;
                db.PersonalNote.Update(existing);
                await db.SaveChangesAsync();
                return existing;
            }
            else
            {
                personalNoteModel.UpdatedAt = DateTime.UtcNow;
                await db.PersonalNote.AddAsync(personalNoteModel);
                await db.SaveChangesAsync();
                return personalNoteModel;
            }
        }

        public async Task<PersonalNoteModel?> Get(int loginId, int vulnerabilityId)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            return await db.PersonalNote.AsNoTracking()
                .FirstOrDefaultAsync(n => n.LoginId == loginId && n.VulnerabilityId == vulnerabilityId);
        }

        public async Task<List<PersonalNoteModel>> GetList(int loginId)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            return await db.PersonalNote.AsNoTracking()
                .Include(n => n.Vulnerability)
                .Where(n => n.LoginId == loginId)
                .OrderByDescending(n => n.UpdatedAt)
                .ToListAsync();
        }

        public async Task Delete(int id, int loginId)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var existing = await db.PersonalNote.FirstOrDefaultAsync(n => n.Id == id && n.LoginId == loginId);
            if (existing == null) return;
            db.PersonalNote.Remove(existing);
            await db.SaveChangesAsync();
        }
    }
}
