
function CarsRegistration() {
    debugger
    var data = {};
    data.CarName = $("#carName").val();
    data.CarDescription = $("#carDescription").val();
    data.CarModel = $("#carModel").val();
    data.CarColor = $("#carColor").val();
    data.CarBrand = $("#carBrand").val();
    data.CarImage = $("#carImage").val();
    data.CarHireRate = $("#carHireRate").val();
    data.CarHireDuration = $("#carHireDuration").val();

    if (data.CarName != "" && data.CarDescription != "" && data.CarModel != "" && data.CarColor != "" && data.CarBrand != "" && data.CarHireRate != "" && data.CarHireDuration != "" ) {
        debugger
        let registerAdminCars = JSON.stringify(data);
        $.ajax({
            type: 'Post',
            url: '/Admin/AdminCarsRegistration',
            dataType: 'json',
            data: {
                registerAdminCars: registerAdminCars,
            },
            success: function (result) {
                debugger
                if (!result.isError) {
                    var url = "Admin/Index";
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