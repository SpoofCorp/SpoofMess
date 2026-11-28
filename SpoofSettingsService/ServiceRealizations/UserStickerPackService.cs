using CommonObjects.DTO;
using CommonObjects.Requests.Stickers;
using CommonObjects.Results;
using SpoofSettingsService.Services;
using SpoofSettingsService.Services.Repositories;

namespace SpoofSettingsService.ServiceRealizations;

public class UserStickerPackService(
        IUserStickerPackRepository userStickerPackRepository,
        IStickerPackService stickerPackService,
        IUserService userService
    ) : IUserStickerPackService
{
    private readonly IUserStickerPackRepository _userStickerPackRepository = userStickerPackRepository;
    private readonly IStickerPackService _stickerPackService = stickerPackService;
    private readonly IUserService _userService = userService;

    public async Task<Result<IEnumerable<UserStickerPackDTO>>> GetUserStickerPacks(Guid userId, DateTime? since = null)
    {
        try
        {
            IEnumerable<UserStickerPackDTO> result = await _userStickerPackRepository.GetUserStickerPacks(userId, since);
            return result.Any() ? Result<IEnumerable<UserStickerPackDTO>>.OkResult(result) : Result<IEnumerable<UserStickerPackDTO>>.NoContent();
        }
        catch(Exception ex)
        {
            return Result<IEnumerable<UserStickerPackDTO>>.From(ex);
        }
    }
    
    public async Task<Result> AddStickerPackAsync(Guid userId, AddStickerPackRequest request)
    {
        try
        {
            Task<Result> task = _stickerPackService.Any(request.StickerPackId);
            Task<Result> task2 = _userService.Any(userId);
            await Task.WhenAll(task, task2);

            if (!task.Result)
                return task.Result;
            if (!task2.Result)
                return task2.Result;

            await _userStickerPackRepository.AddAsync(
                new()
                {
                    Key1 = userId,
                    Key2 = request.StickerPackId,
                }
            );

            return Result.OkResult();
        }
        catch(Exception ex)
        {
            return Result.From(ex);
        }
    }
}
