using MVCdemo1.Entities;
using MVCdemo1.Reposatories.Interfaces;
using MVCdemo1.Services.Interfaces;
using MVCdemo1.ViewModels.Plan;

namespace MVCdemo1.Services.Classes
{
    public class PlanService : IPlanServices
    {
        private readonly IplanReposatory planRepo;
        private readonly IMembershipReposatory membershipRepo;

        public PlanService(IplanReposatory planRepo , IMembershipReposatory membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var Plans = await planRepo.GetAllAsync();
            // cast from plan to palnviewmodel
            var PlanVM = Plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Price = P.Price,
                Description = P.Description,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive

            });
            return (PlanVM);
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;
            
            //you cannot update a plan already has membership
            //has membership or not ?
            var HasMemberships = await membershipRepo
                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships) return null;

            // plan -> planviewmodel
            EditPlanViewModel PlanVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
            };
            return PlanVM;
        }


        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var planDB = await planRepo.GetByIdAsync(id);

            if (planDB is null || !planDB.IsActive) return false;            
            var HasMemberships = await membershipRepo
                    .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships) return false;

            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedAt = DateTime.Now;
            var result = await planRepo.UpdateAsync(ct);
            if (result > 0)
            {
                return true;
            }
            {
                return false;
            }

        }
        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            //get plan from DB
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null) return false;
            var HasMemberships = await membershipRepo
                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now);
            if (HasMemberships) return false;

            //soft delete 
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            // save changes 
            return await  planRepo.UpdateAsync(ct) > 0; // if update occured then return updateasync()
        }

    }
}
