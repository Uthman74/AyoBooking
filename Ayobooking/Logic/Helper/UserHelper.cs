using Core.DB;
using Core.Model;
using Core.ViewModels;
using Logic.IHelper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic.Helper
{
    public class UserHelper : IUserHelper
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public UserHelper(AppDbContext context, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public bool CheckIfUserEmailExist(string email)
        {
            if (email != null)
            {
                var checkEmail = _context.Users.Where(x => x.Email == email && !x.Deleted).FirstOrDefault();
                if (checkEmail != null)
                {
                    return true;
                }
            }
            return false;
        }
        public async Task<bool> CreateUser(ApplicationUserViewmodel applicationUserViewModel)
        {
            if (applicationUserViewModel != null)
            {
                var user = new ApplicationUser();
                user.Email = applicationUserViewModel.Email;
                user.UserName = applicationUserViewModel.Email;
                user.Password = applicationUserViewModel.Password;
                user.PhoneNumber = applicationUserViewModel.PhoneNumber;
                user.IsAdmin = false;
                user.Active = true;
                user.Deleted = false;

                var createUser = await _userManager.CreateAsync(user, applicationUserViewModel.Password).ConfigureAwait(false);
                if (createUser.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "User").ConfigureAwait(false);
                    return true;
                }
            }
            return false;
        }

        public async Task<bool> CreateAdmin(ApplicationUserViewmodel applicationUserViewModel)
        {
            if (applicationUserViewModel != null)
            {
                var user = new ApplicationUser();
                user.Email = applicationUserViewModel.Email;
                user.UserName = applicationUserViewModel.Email;
                user.Password = applicationUserViewModel.Password;
                user.PhoneNumber = applicationUserViewModel.PhoneNumber;
                user.IsAdmin = true;
                user.Active = true;
                user.Deleted = false;

                var createUser = await _userManager.CreateAsync(user, applicationUserViewModel.Password).ConfigureAwait(false);
                if (createUser.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Admin").ConfigureAwait(false);
                    return true;
                }
            }
            return false;
        }

        public ApplicationUser FindByEmail(string email)
        {
            var getUser = _context.Users.Where(x => x.Email == email && x.Active && !x.Deleted).FirstOrDefault();
            if (getUser != null)
            {
                return getUser;
            }
            return null;
        }
        public ApplicationUser FindByUserName(string username)
        {
            var getUser = _context.Users.Where(x => x.UserName == username && x.Active && !x.Deleted).FirstOrDefault();
            if (getUser != null)
            {
                return getUser;
            }
            return null;
        }

        //public bool CheckIfCarModelExist(string carModel)
        //{
        //    if (carModel != null)
        //    {
        //        var checkCarModel = _context.Cars.Where(x => x.CarModel == carModel && !x.Deleted).FirstOrDefault();
        //        if (checkCarModel != null)
        //        {
        //            return true;
        //        }
        //    }
        //    return false;
        //}

        public bool CreateCar(CarViewModel carViewModel)
        {
            if (carViewModel != null)
            {
                var car = new Cars()
                {
                    Name = carViewModel.Name,
                    CarBrand = carViewModel.CarBrand,
                    CarColor = carViewModel.CarColor,
                    CarModel = carViewModel.CarModel,
                    CarImage = "image",
                    //CarHireDuration = carViewModel.CarHireDuration,
                    CarHireRate = carViewModel.CarHireRate,
                    Description = carViewModel.Description,
                    DateCreated = DateTime.Now,
                    Active = true,
                    Deleted = false
                };
                _context.Cars.Add(car);
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        public bool CreateRoom(RoomViewModel roomViewModel)
        {
            if (roomViewModel != null)
            {
                var room = new Room()
                {
                    RoomType =  roomViewModel.RoomType, 
                    Name = roomViewModel.Name,
                    Description = roomViewModel.Description,
                    RoomImage = "image",
                    RoomPrice = roomViewModel.RoomPrice,
                    DateCreated = DateTime.Now,
                    Active = true,
                    Deleted = false,
                    IsAvailable = true,
                    
                };
                _context.Add(room);
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        public int TotalNoCars()
        {

            //var getNoOfCars = _context.Cars.Where(x => x.Id > 0).ToList();
            //if (getNoOfCars != null)
            //{
            //    return getNoOfCars.Count();
            //}

            //return 0;
            return _context.Cars.Where(x => x.Id > 0).Count();
        }

        public int TotalNoRooms() 
        {
            var getNOOfRooms = _context.Rooms.Where(x =>x.Id > 0).ToList();
            if (getNOOfRooms != null)
            {
                return getNOOfRooms.Count;
            }
            return 0;
        }
        public int TotalNoRegisteredUsers()
        {
            var getNOOfRegUsers = _context.Users.Where(x => x.Id != null).ToList();
            if (getNOOfRegUsers != null)
            {
                return getNOOfRegUsers.Count;
            }
            return 0;
        }
        public List<CarViewModel> GetCarList()
        {
            var carViewModel = new List<CarViewModel>();
            carViewModel = _context.Cars.Where(x => x.Id > 0 && x.Active && !x.Deleted)
            .Select(x => new CarViewModel()
            {
                CarBrand = x.CarBrand,
                CarColor = x.CarColor,
                CarHireDuration = x.CarHireDuration,
                CarHireRate = x.CarHireRate,
                CarModel = x.CarModel,
                Name = x.Name,
                Description = x.Description,
                Id = x.Id,
                IsHired = x.IsHired,
                
            }).ToList();
            return carViewModel;
        }
       
        public List<CarViewModel> UserCarHireList()
        {
            var carViewModel = new List<CarViewModel>();
            carViewModel = _context.Cars.Where(x => x.Id > 0 && x.Active && !x.Deleted && x.UserId != null).Include( x => x.Users)
            .Select(x => new CarViewModel()
            {
               
                Id = x.Id,
                UserId = x.UserId,
                Name = x.Name,
                CarHireDuration = x.CarHireDuration,
                IsHired = x.IsHired,
                PhoneNo = x.Users.PhoneNumber,
                UserLocation = x.UserLocation,
                DateHired = x.DateHired,
                Active = x.Active,
            }).ToList();
            return carViewModel;
        }
        
        public Cars GetCarDetailsById(int id)
        {
            if (id > 0)
            {
                var getDetails = _context.Cars.Where(x => x.Id == id && x.Active && !x.Deleted).FirstOrDefault();
                if (getDetails != null)
                {
                    return getDetails;
                }
            }
            return null;
        }
        
        public async Task<bool> CreateUserCarHire(CarViewModel carViewModel)
        {
            if (carViewModel != null)
            {
                var updateCarHire = _context.Cars.Where(x => x.Id == carViewModel.Id && x.Active && !x.Deleted).FirstOrDefault();
                if (updateCarHire != null) 
                {
                    updateCarHire.UserLocation = carViewModel.UserLocation;
                    updateCarHire.CarHireDuration = carViewModel.CarHireDuration;
                    updateCarHire.UserId = carViewModel.UserId;
                    updateCarHire.DateHired = DateTime.Now;
                    updateCarHire.IsHired = false;
                    updateCarHire.Active = true;
                  
                }

               _context.Update(updateCarHire);
               await _context?.SaveChangesAsync();
               return true;
            } 
            return false;
        }

        public bool ApproveHireCar(int id)
        {
            if (id > 0)
            {
                var approveCarHire = _context.Cars.Where(x => x.Id == id && x.Active && !x.Deleted && !x.IsHired ).FirstOrDefault();
                if (approveCarHire != null)
                {
                    approveCarHire.IsHired = true;
                }
                _context.Update(approveCarHire);
                _context?.SaveChanges();
                return true;
            }
            return false;
        }
        public bool DeclineHireCar(int id)
        {
            if (id > 0)
            {
                var declineCarHire = _context.Cars.Where(x => x.Id == id && x.Active && !x.Deleted && !x.IsHired).FirstOrDefault();
                if (declineCarHire != null)
                {
                    declineCarHire.IsHired = false;
                }
                _context.Update(declineCarHire);
                _context?.SaveChanges();
                return true;
            }
            return false;
        }

        public List<RoomViewModel> GetRoomList()
        {
            var roomViewModel = new List<RoomViewModel>();
            roomViewModel = _context.Rooms.Where(x => x.Id > 0 && x.Active && !x.Deleted)
            .Select(x => new RoomViewModel()
            {
                RoomType = x.RoomType,
                RoomPrice = x.RoomPrice,
                Name = x.Name,
                Description = x.Description,
                Id = x.Id,
               IsAvailable = x.IsAvailable,

            }).ToList();
            return roomViewModel;
        }

        public Room GetRoomDetailsById(int id)
        {
            if (id > 0)
            {
                var getDetails = _context.Rooms.Where(x => x.Id == id && x.Active && !x.Deleted).FirstOrDefault();
                if (getDetails != null)
                {
                    return getDetails;
                }
            }
            return null;
        }

        public async Task<bool> CreateUserRoomHire(UserRoomViewModel userRoomViewModel)
        {
            if (userRoomViewModel != null)
            {
                var userRooms = new UserRoom()
                {
                    RoomDurationFrom = userRoomViewModel.RoomDurationFrom,
                    RoomsId = userRoomViewModel.RoomsId,
                    RoomDurationTill = userRoomViewModel.RoomDurationTill,
                    UserId = userRoomViewModel.UserId,
                    DateBooked = DateTime.Now,
                    IsAvailable = true,
                    Active = true,
                    Deleted = false,

                };
                await _context.UserRooms.AddAsync(userRooms);
                await _context?.SaveChangesAsync();
                return true;

            }
            return false;
        }
    }

}

