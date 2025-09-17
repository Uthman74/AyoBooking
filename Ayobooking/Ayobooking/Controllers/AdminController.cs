using Core.DB;
using Core.Model;
using Core.ViewModels;
using Logic.Helper;
using Logic.IHelper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Newtonsoft.Json;

namespace Ayobooking.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IUserHelper _userHelper;

        public AdminController(AppDbContext context, IUserHelper userHelper)
        {
            _context = context;
            _userHelper = userHelper;
        }

        public IActionResult Index()
        {
            var noOfCars = _userHelper.TotalNoCars();
            var noOfRooms = _userHelper.TotalNoRooms();
            var noOfRegisteredUsers = _userHelper.TotalNoRegisteredUsers();

            var model = new AdminDashboardViewModel()
            {
                TotalNoCars = noOfCars,
                TotalNoRooms = noOfRooms,
                TotalNoRegisteredUsers = noOfRegisteredUsers,
            };
            return View(model);

        }
        public IActionResult Profile()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Cars()
        {
            return View();
        }
        [HttpPost]
        public JsonResult AdminCarsRegistration(string CarsDetails)
        {
            try
            {
                if (CarsDetails != null)
                {
                    var carsViewModel = JsonConvert.DeserializeObject<CarViewModel>(CarsDetails);
                    if (carsViewModel != null)
                    {
                        var createCar = _userHelper.CreateCar(carsViewModel);
                        if (createCar)
                        {
                            return Json(new
                            {
                                isError = false,
                                msg = "Car Registration Successfull"
                            });
                        }
                    }
                    return Json(new { isError = true, msg = "Unable to Create" });
                }
                return Json(new
                {
                    isError = true,
                    msg = "Unable To Create"
                });

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public IActionResult Rooms()
        {
            return View();
        }
        [HttpPost]
        public JsonResult AdminRoomsRegistration(string registerAdminRooms)
        {
            if (registerAdminRooms != null)
            {
                var roomViewModel = JsonConvert.DeserializeObject<RoomViewModel>(registerAdminRooms);
                if (roomViewModel != null)
                {
                    var createRoom = _userHelper.CreateRoom(roomViewModel);
                    if (createRoom)
                    {
                        return Json(new
                        {
                            isError = false,
                            msg = "Room Registration Successfull"
                        });
                    }
                }
                return Json(new { isError = true, msg = "Unable to Create" });
            }
            return Json(new
            {
                isError = true,
                msg = "Unable To Create"
            });
        }


        public IActionResult CarList()
        {
            //var carList = _context.Cars.ToList();
            var carList = _userHelper.GetCarList();
            return View(carList);
        }

        public IActionResult CarsNo()
        {
            return View();
        }

        public IActionResult RoomsNo()
        {
            return View();
        }

        public IActionResult UsersNo()
        {
            return View();
        }
      
        public IActionResult CarHire()
        {
            var carHire = _userHelper.UserCarHireList();
            return View(carHire);
        }

        [HttpPost]
        public JsonResult ApproveCarHire(int id)
        {
            if (id > 0)
            {
                var approveCarHire = _userHelper.ApproveHireCar(id);
                if (approveCarHire)
                {
                    return Json(new { isError = false, msg = "Car Hire Approved Successfull" });
                }
                return Json(new { isError = true, msg = "Car not Approve" });

            }
           return Json(new { isError = true, msg = "Car not Found" });

        }

        [HttpPost]
        public JsonResult DeclineCarHire(int id)
        {
            if (id > 0)
            {
                var declineCarHire = _userHelper.DeclineHireCar(id);
                if (declineCarHire)
                {
                    return Json(new { isError = false, msg = "Car hire Decliined" });
                }
                return Json(new { isError = true, msg = "Can't Decline" });

            }
            return Json(new { isError = true, msg = "Can't Decline" });

        }
    }

}
