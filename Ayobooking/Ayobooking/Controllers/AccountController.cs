using Core.DB;
using Core.Model;
using Core.ViewModels;
using Logic.Helper;
using Logic.IHelper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace Ayobooking.Controllers
{
    public class AccountController : Controller 
    {
        private readonly AppDbContext _context;
        private readonly IUserHelper _userHelper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(AppDbContext context, IUserHelper userHelper, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
           _context = context;
            _userHelper = userHelper;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<JsonResult> UserRegistration(string registerDetails)
        {
            if (registerDetails != null)
            {
                var applicationUserViewModel = JsonConvert.DeserializeObject<ApplicationUserViewmodel>(registerDetails);
                if (applicationUserViewModel != null)
                {
                    var checkEmail = _userHelper.CheckIfUserEmailExist(applicationUserViewModel.Email);
                    if (checkEmail == true)
                    {
                        return Json(new { isError = true, msg = "This Email Already Exist" });
                    }
                    if (applicationUserViewModel.Password != applicationUserViewModel.ComfirmPassword)
                    {
                        return Json(new
                        {
                            isError = true,
                            msg = "Password Must Match Comfirm Password"
                        });
                    }
                    if (applicationUserViewModel.PhoneNumber == null)
                    {
                        return Json(new
                        {
                            isError = true,
                            msg = "Input Phone Number"
                        });
                    }
                    var createUser = await _userHelper.CreateUser(applicationUserViewModel).ConfigureAwait(false);
                    if (createUser == true)
                    {
                        return Json(new
                        {
                            isError = false,
                            msg = "Registration Successfull"
                        });
                    }
                }
                    return Json(new { isError = true, msg = "Unable to Register" });
            }
            return Json(new
            {
                isError = true,
                msg = "Unable To Register"
            });
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> Login(string loginDetails)
        {
            try
            {
                if (loginDetails != null)
                {
                    var loginUserViewModel = JsonConvert.DeserializeObject<LoginViewModel>(loginDetails);
                    if (loginUserViewModel != null)
                    {
                        var getUser = _userHelper.FindByEmail(loginUserViewModel.Email);
                        if (getUser != null)
                        {
                            var signUser = await _signInManager.PasswordSignInAsync(getUser, loginUserViewModel.Password, true, true).ConfigureAwait(false);
                            if (signUser.Succeeded)
                            {
                                var url = "";
                                var userRole = await _userManager.GetRolesAsync(getUser).ConfigureAwait(false);
                                if (userRole.Contains("Admin"))
                                {
                                    url = "/Admin/Index";
                                }
                                else
                                {
                                    url = "/User/Index";
                                }
                                return Json(new { isError = false, dashboard = url });
                            }
                        }
                    }
                    return Json(new { isError = true, msg = "User does not exist" });
                }
                return Json(new { isError = true, msg = "Email and Password Required" });
            
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        //public IActionResult Verify()
        //{
        //    return View();
        //}

        [HttpGet]
        public IActionResult RegisterAdmin()
        {
            return View();
        }
        [HttpPost]
        public async Task<JsonResult> AdminRegistration(string registerAdminDetails)
        {
            if (registerAdminDetails != null)
            {
                var applicationUserViewModel = JsonConvert.DeserializeObject<ApplicationUserViewmodel>(registerAdminDetails);
                if (applicationUserViewModel != null)
                {
                    var checkEmail = _userHelper.CheckIfUserEmailExist(applicationUserViewModel.Email);
                    if (checkEmail == true)
                    {
                        return Json(new
                        {
                            isError = true,
                            msg = "This Email Already Exist"
                        });
                    }
                    if (applicationUserViewModel.Password != applicationUserViewModel.ComfirmPassword)
                    {
                        return Json(new
                        {
                            isError = true,
                            msg = "Password Must Match Confirm Password"
                        });
                    }
                    if (applicationUserViewModel.PhoneNumber == null)
                    {
                        return Json(new
                        {
                            isError = true,
                            msg = "Input Phone Number"
                        });
                    }
                    var createAdmin = await _userHelper.CreateAdmin(applicationUserViewModel).ConfigureAwait(false);
                    if (createAdmin == true)
                    {
                        return Json(new
                        {
                            isError = false,
                            msg = "Registration Successfull"
                        });
                    }
                }
                return Json(new { isError = true, msg = "Unable to Register" });
            }
            return Json(new
                {
                  isError = true,
                  msg = "Unable to Register"
            });
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

    }
}
