var geocoder;
var map;

//function initialize() {
//    var Address = new google.Address
//    var latlng = new google.maps.LatLng(40.716948, -74.003563);
//    var options = {
//        zoom: 14, center: latlng,
//        mapTypeId: google.maps.MapTypeId.ROADMAP
//    };

//    map = new google.maps.Map(document.getElementById("map"), options);
//}
function initialize(address) {
    geocoder = new google.maps.Geocoder();
    var latlng = new google.maps.LatLng(56.66157, 16.36163);
    var mapOptions = {
        zoom: 14,
        center: latlng
    };
    map = new google.maps.Map(document.getElementById('map'), mapOptions);

    geocoder.geocode({ 'address': address }, function (results, status) {
        if (status == 'OK') {
            map.setCenter(results[0].geometry.location);
            var marker = new google.maps.Marker({
                map: map,
                position: results[0].geometry.location
            });
        }
    });
}