function register() {
    var data = {};
    data.Email = $("#email").val();
    data.Password = $("#pwd").val();
    data.ComfirmPassword = $("#confirmpwd").val();
    data.PhoneNumber = $("#phoneNo").val();

    if (data.Email != "" && data.Password != "" && data.ComfirmPassword != "" && data.PhoneNumber != "") {
        let registerDetails = JSON.stringify(data);
        $.ajax({
            type: 'post',
            url: '/Account/UserRegistration',
            dataType: 'json',
            data: {
                registerDetails: registerDetails
            },
            success: function (result) {
                if (!result.isError) {
                    var url = "/Account/Login";
                    SuccessAlertWithRedirecte(result.msg, url)
                } else {
                    ErrorAlert(result.msg) 
                }
            }
        })
       
    } else {
        ErrorAlert("Please Fill The Form Correctly") 
    }
}

function registerAdmin() {
    var data = {};
    data.Email = $("#email").val();
    data.Password = $("#pwd").val();
    data.ComfirmPassword = $("#confirmpwd").val();
    data.PhoneNumber = $("#phoneNo").val();

    if (data.Email != "" && data.Password != "" && data.ComfirmPassword != "" && data.PhoneNumber != "") {
        let registerAdminDetails = JSON.stringify(data);
        $.ajax({
            type: 'Post',
            url: '/Account/AdminRegistration',
            dataType: 'json',
            data: {
                registerAdminDetails: registerAdminDetails,
            },
            success: function (result) {
                debugger
                if (!result.isError) {
                    var url = "Account/Login";
                    SuccessAlertWithRedirecte(result.msg, url)
                } else {
                    ErrorAlert(result.msg)
                }
            }
        })

    } else {
        ErrorAlert("Please Fill The Form Correctly")
    }
}

function login() {
  
    var data = {};
    data.Email = $("#email").val();
    data.Password = $("#pwd").val();

    if (data.Email != "" && data.Password != "") {

        let loginDetails = JSON.stringify(data);
        $.ajax({
            type: 'Post',
            url: '/Account/Login',
            dataType: 'json',
            data: {
                loginDetails: loginDetails,
            },
            success: function (result) {
               
                if (!result.isError) {
                    location.replace(result.dashboard);
                    return;
                } else {
                    ErrorAlert(result.msg)
                }
            }
        })

    } else {
        ErrorAlert("Incorrect Password or Username")
    }
}

function CarsRegistration() {
    debugger
    var data = {};
    data.Name = $("#carName").val();
    data.Description = $("#carDescription").val();
    data.CarModel = $("#carModel").val();
    data.CarColor = $("#carColor").val();
    data.CarBrand = $("#carBrand").val();
    //data.CarImage = $("#carImage").val();
    data.CarHireRate = $("#carHireRate").val();
    //data.CarHireDuration = $("#carHireDuration").val();

    if (data.Name != "" && data.Description != "" && data.CarModel != "" && data.CarColor != "" && data.CarBrand != "" && data.CarHireRate != "") {
        let CarsDetails = JSON.stringify(data);
        debugger
        try {
            $.ajax({
                type: 'Post',
                url: '/Admin/AdminCarsRegistration',
                dataType: 'json',
                data: {
                    CarsDetails: CarsDetails,
                },
                success: function (result) {
                    debugger
                    if (!result.isError) {
                        var url = "/Admin/Index";
                        SuccessAlertWithRedirecte(result.msg, url)
                    } else {
                        ErrorAlert(result.msg)
                    }
                }
            })
        }
        catch (error) {
            console.log('error');
        }
        //$.ajax({
        //    type: 'Post',
        //    url: '/Admin/AdminCarsRegistration',
        //    dataType: 'json',
        //    data: {
        //        registerAdminCars: registerAdminCars,
        //    },
        //    success: function (result) {
        //        debugger
        //        if (!result.isError) {
        //            var url = "Admin/Index";
        //            SuccessAlertWithRedirecte(result.msg, url)
        //        } else {
        //            ErrorAlert(result.msg)
        //        }
        //    }
        //})

    } else {
        ErrorAlert("Please Fill The Form Correctly")
    }
}

function getHireCarModal(id) {
    debugger
    if (id != "") {
        $.ajax({
            type: 'Get',
            url: '/User/GetCarDetails',
            dataType: 'json',
            data: {
                id: id
            },
            success: function (result) {
                debugger
                if (!result.isError) {
                    $("#carId").val(result.id);
                    //$("#CarHireModal").modal('show');
                } else {
                    ErrorAlert(result.msg)
                }
            }
        })
    } else {
        ErrorAlert("Please Fill The Form Correctly")
    }
}


function approveCarHire(id) {
    debugger
    if (id != "") {
        $.ajax({
            type: 'post',
            url: '/Admin/AppoveCarHire',
            dataType: 'json',
            data: {
                id: id
            },
            success: function (result) {
                debugger
                if (!result.isError) {
                    var url = "/Admin/CarHire";
                    SuccessAlertWithRedirecte(result.msg, url)
                } else {
                    ErrorAlert(result.msg)
                }
            }
        })
    } else {
        ErrorAlert("Please Fill The Form Correctly")
    }
}

function declineCarHire(id) {
    debugger
    if (id != "") {
        $.ajax({
            type: 'post',
            url: '/Admin/DeclineCarHire',
            dataType: 'json',
            data: {
                id: id
            },
            success: function (result) {
                debugger
                if (!result.isError) {
                    var url = "/Admin/CarHire";
                    SuccessAlertWithRedirecte(result.msg, url)
                } else {
                    ErrorAlert(result.msg)
                }
            }
        })
    } else {
        ErrorAlert("Please Fill The Form Correctly")
    }
}

function HireCar() {
    debugger
    var data = {};
    data.id = $("#carId").val();
    data.UserId = $("#userId").val();
    data.UserLocation = $("#userLocation").val();
    data.CarHireDuration = $("#userDuration").val();

    if (data.UserLocation != "" && data.CarHireDuration != "" && data.Id != "") {
        let hireCar = JSON.stringify(data);
        $.ajax({
            type: 'post',
            url: '/User/HireCar',
            dataType: 'json',
            data: {
                usersHireCarDetails: hireCar
            },
            success: function (result) {
                debugger
                if (!result.isError) {
                    var url = "/User/ListOfCar";
                    SuccessAlertWithRedirecte(result.msg, url)
                } else {
                    ErrorAlert(result.msg)
                }
            }
        })
    } else {
        ErrorAlert("Please Fill The Form Correctly")
    }
}


function RoomsRegistration() {
    debugger
    var data = {};
    data.RoomType = $("#roomType").val();
    data.Name = $("#roomName").val();
    data.Description = $("#roomDescription").val();
    data.RoomPrice = $("#roomPrice").val();
    //data.CarImage = $("#carImage").val();
    //data.CarHireRate = $("#carHireRate").val();
    //data.CarHireDuration = $("#carHireDuration").val();


    if (data.RoomType != "" && data.Name != "" && data.Description != "" && data.RoomPrice != "") {
        let registerAdminRooms = JSON.stringify(data);
        debugger
        $.ajax({
            type: 'Post',
            url: '/Admin/AdminRoomsRegistration',
            dataType: 'json',
            data: {
                registerAdminRooms: registerAdminRooms,
            },
            success: function (result) {
                debugger
                if (!result.isError) {
                    var url = "/Admin/Index";
                    SuccessAlertWithRedirecte(result.msg, url)
                } else {
                    ErrorAlert(result.msg)
                }
            }
        })

    } else {
        ErrorAlert("Please Fill The Form Correctly")
    }
}
function getHireRoomModal(id) {
    debugger
    if (id != "") {
        $.ajax({
            type: 'Get',
            url: '/User/GetRoomDetails',
            dataType: 'json',
            data: {
                id: id
            },
            success: function (result) {
                debugger
                if (!result.isError) {
                    $("#roomId").val(result.id);
                    //$("#CarHireModal").modal('show');
                } else {
                    ErrorAlert(result.msg)
                }
            }
        })
    } else {
        ErrorAlert("Please Fill The Form Correctly")
    }
}

function HireRoom() {
    debugger
    var data = {};
    data.RoomsId = $("#roomId").val();
    data.UserId = $("#userId").val();
    data.RoomDurationFrom = $("#dateFrom").val();
    data.RoomDurationTill = $("#dateTo").val();

    if (data.oomDurationFrom != "" && data.RoomDurationTill != "" && data.RoomsId != "") {
        let hireRoom = JSON.stringify(data);
        $.ajax({
            type: 'post',
            url: '/User/HireRoom',
            dataType: 'json',
            data: {
                usersHireRoomDetails: hireRoom
            },
            success: function (result) {
                debugger
                if (!result.isError) {
                    var url = "/User/ListOfRoom";
                    SuccessAlertWithRedirecte(result.msg, url)
                } else {
                    ErrorAlert(result.msg)
                }
            }
        })
    } else {
        ErrorAlert("Please Fill The Form Correctly")
    }
}
