using Core.DB;
using Core.ViewModels;
using Logic.IHelper;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Ayobooking.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IUserHelper _userHelper;

        public UserController(AppDbContext context, IUserHelper userHelper)
        {
            _context = context;
            _userHelper = userHelper;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Rent()
        {
            return View();
        }

        public IActionResult Profile()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ListOfCar() 
        {

            var userName = User?.Identity?.Name;
            var getUserId = _userHelper.FindByUserName(userName);
            var carList = _userHelper.GetCarList();

            var model = new CarViewModel()
            {
                UserId = getUserId.Id,
                Cardetails = carList,
            };
            return View(model);
           
        }
        public IActionResult ListOfRoom()
        {
            var userName = User?.Identity?.Name;
            var getUserId = _userHelper?.FindByUserName(userName);
            var roomList = _userHelper.GetRoomList();

            var model = new UserRoomViewModel()
            {
                UserId = getUserId.Id,
                RoomDetails = roomList,
            };
            return View(model);
        }

        [HttpGet]
        public JsonResult GetCarDetails(int id) 
        {
            if (id > 0)
            {
                var getCarDetails = _userHelper.GetCarDetailsById(id);
                if (getCarDetails != null)
                {
                    return Json(getCarDetails);
                }
            }
            return Json(null);
        }
        public JsonResult GetRoomDetails(int id)
        {
            if (id > 0)
            {
                var getRoomDetails = _userHelper.GetRoomDetailsById(id);
                if (getRoomDetails != null)
                {
                    return Json(getRoomDetails);
                }
            }
            return Json(null);
        }

        [HttpPost]
        public async Task<JsonResult> HireCar(string usersHireCarDetails)
        {
            if (usersHireCarDetails != null)
            {
                var carViewModel = JsonConvert.DeserializeObject<CarViewModel>(usersHireCarDetails);
                if (carViewModel != null)
                {
                    if (carViewModel.UserLocation == null)
                    {
                        return Json(new
                        {
                            isError = true,
                            msg = "Input your Location"
                        });
                    }
                    if (carViewModel.CarHireDuration == null)
                    {
                        return Json(new
                        {
                            isError = true,
                            msg = "Input Duration"
                        });
                    }
                    var createuserCarHire = _userHelper.CreateUserCarHire(carViewModel).Result;
                    if (createuserCarHire)
                    {
                        return Json(new
                        {
                            isError = false,
                            msg = "Car Hired"
                        });
                    }
                }
                return Json(new { isError = true, msg = "Unable to Hire" });
            }
            return Json(new
            {
                isError = true,
                msg = "Unable to Hire"
            });
        }

        public async Task<JsonResult> HireRoom(string usersHireRoomDetails)
        {
            if (usersHireRoomDetails != null)
            {
                var roomViewModel = JsonConvert.DeserializeObject<UserRoomViewModel>(usersHireRoomDetails);
                if (roomViewModel != null)
                {
                    if (roomViewModel.RoomDurationFrom == null)
                    {
                        return Json(new
                        {
                            isError = true,
                            msg = "Input Date From"
                        });
                    }
                    if (roomViewModel.RoomDurationTill == null)
                    {
                        return Json(new
                        {
                            isError = true,
                            msg = "Input Date To"
                        });
                    }
                    var createuserRoomHire = _userHelper.CreateUserRoomHire(roomViewModel).Result;
                    if (createuserRoomHire)
                    {
                        return Json(new
                        {
                            isError = false,
                            msg = "Room Hired"
                        });
                    }
                }
                return Json(new { isError = true, msg = "Unable to Hire" });
            }
            return Json(new
            {
                isError = true,
                msg = "Unable to Hire"
            });
        }
    }

}
