using CommonObjects.DTO;
using CommonObjects.Requests.Stickers;
using CommonObjects.Results;

namespace SpoofSettingsService.Services;

public interface IUserStickerPackService
{
    public Task<Result<IEnumerable<UserStickerPackDTO>>> GetUserStickerPacks(Guid userId, DateTime? since = null);
    public Task<Result> AddStickerPackAsync(Guid userId, AddStickerPackRequest request);

}
