using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCdemo1.Context;
using MVCdemo1.Entities;
using MVCdemo1.Reposatories.Classes;
using MVCdemo1.Reposatories.Interfaces;
using MVCdemo1.Services.Interfaces;
using MVCdemo1.ViewModels.Plan;

namespace MVCdemo1.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanServices planServices;

        public PlanController(IPlanServices planServices) 
        {
            this.planServices = planServices;
        }

        #region Index action

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var PlanVM = await planServices.GetAllPlanAsync(ct);
            return View(PlanVM); //return variable plans that have the data of Plans table (in dbset in gymdbcontext file) , present data
        }
        #endregion

        #region edit actions
        [HttpGet]
        public async Task<IActionResult> Edit (int id, CancellationToken ct = default) 
        {
            var PlanVM = await planServices.GetPlanToUpdateAsync(id , ct);
            if (PlanVM is null)
            {
                TempData["ErrorMessage"] = "This Plan Can't be Updated !";
                return RedirectToAction(nameof(Index));
            }
            return View(PlanVM);

        }
        [HttpPost]
        public async Task<IActionResult> Edit (int id , EditPlanViewModel plan , CancellationToken ct)
        {
            if (! ModelState.IsValid) return View(plan);
            var result = await planServices.UpdatePlanAsync(id , plan , ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {

              ModelState.AddModelError(string.Empty, "failed to update plan , try again later ....");
              return View(plan);
            }
        }



        #endregion

        #region Active and Decative plan
        [HttpPost] //chage the value in DB
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await planServices.ToggleActivationAsync(id , ct);
            if (result)
                TempData["SuccessMessage"] = "Plan Updated Successfully";
            else
                TempData["ErrorMessage"] = "Faild to chage plan status";
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
