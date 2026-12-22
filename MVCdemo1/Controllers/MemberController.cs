using Microsoft.AspNetCore.Mvc;
using MVCdemo1.Services.Interfaces;

namespace MVCdemo1.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        // inject memberservice from DI container 
        public MemberController( IMemberService memberService)
        {
            this.memberService = memberService;
        }

        #region Get All Members

        // baseURL/Member/Index -> Get All Members
        public async Task <IActionResult> Index( CancellationToken ct = default)
        {
            var result =await memberService.GetAllMembersAsync(ct);
            return View(result);
        }
        #endregion

        #region Get Members Details
        public async Task<IActionResult> Details (int id , CancellationToken ct = default)
        {
            var result = await memberService.GetMemberDetailsAsync(id,ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        #endregion

        #region Create Member
        // show member registraion form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        #endregion
    }
}
