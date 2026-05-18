function generateTime(startHour, startMinute, endHour, interval, formate) {
    var timeRange = [];
    var range = interval ? interval : 30;
    var startTime = startHour ? parseInt(startHour) : 0;
    var firstMinute = startMinute ? startMinute : 0;
    var endTime = (endHour == null) ? 23 : endHour;
    var timeFormat = formate ? formate : 12;
    var i = startTime;
    var first = (startTime * 60) + parseInt(firstMinute);
    var last = (endTime * 60) 
//    console.log('start', first);
//    console.log('start', last);
    while (first <= last) {
       
        
        var minute = (first % 60);

        var hour = Math.floor(first / 60);

        var hourString = hour;
        var minuteString = minute;

        if (hour < 10) {
            hourString = "0" + hour;
        }

        if (minute < 10) {
            minuteString = "0" + minute;
        }

        first += range;

         

        //var minuteString = (parseInt(minute) - (60*mul));

        //console.log("minuteString", minuteString)

        var time = hourString + ":" + minuteString;

        // console.log("time", time)

        var timeValue = hourString + ":" + minuteString;

        //console.log("timeValue", timeValue)

        timeRange.push({ value: timeValue, text: time });
        //i++;
    }
   // console.log(timeRange);
    return timeRange;

}
function checkDate(firstTime, dateToCompare) {


    var currentDate = (dateToCompare) ? dateToCompare : new Date();

    var firstDate = new Date(currentDate.getTime());
    firstDate.setHours(firstTime.split(":")[0]);
    firstDate.setMinutes(firstTime.split(":")[1]);




    var valid = firstDate > currentDate;
    return valid;
}