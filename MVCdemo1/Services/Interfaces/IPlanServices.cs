using MVCdemo1.ViewModels.Plan;

namespace MVCdemo1.Services.Interfaces
{
    public interface IPlanServices
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default);
        Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id , EditPlanViewModel plan , CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int id , CancellationToken ct = default);
    }
}
