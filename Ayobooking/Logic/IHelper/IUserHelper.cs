using Core.Model;
using Core.ViewModels;
using Logic.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic.IHelper
{
    public interface IUserHelper
    {
       
        bool CheckIfUserEmailExist(string email);
        Task<bool> CreateAdmin(ApplicationUserViewmodel applicationUserViewModel);
        bool CreateCar(CarViewModel carViewModel);
        bool CreateRoom(RoomViewModel roomViewModel);
        Task<bool> CreateUser(ApplicationUserViewmodel applicationUserViewModel);
        ApplicationUser FindByEmail(string email);
        ApplicationUser FindByUserName(string username);
        List<CarViewModel> GetCarList();
        List<RoomViewModel> GetRoomList();
        int TotalNoCars();
        int TotalNoRooms();
        int TotalNoRegisteredUsers();
        List<CarViewModel> UserCarHireList();
        Task<bool> CreateUserCarHire(CarViewModel carViewModel);
        Task<bool> CreateUserRoomHire(UserRoomViewModel userRoomViewModel);
        Cars GetCarDetailsById(int id);
        bool ApproveHireCar(int id);
        bool DeclineHireCar(int id);
        Room GetRoomDetailsById(int id);
    }

}
