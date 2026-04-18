using QuickBookApp.ViewModel.SpaceVM;

namespace QuickBookApp.Services.Interfaces.ISpaceService
{
    public interface ISpaceService
    {
        Task<List<SpaceListVM>> GetAllAsync();
        Task CreateAsync(SpaceCreateVM vm);
        Task UpdateAsync(SpaceEditVM vm);
        Task<SpaceEditVM> GetByIdForEditAsync(int id);
        Task<SpaceDetailsVM?> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
