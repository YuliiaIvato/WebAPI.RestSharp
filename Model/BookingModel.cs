using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3Test.Model
{
    public class BookingDatesModel
    {
        public string checkin { get; set; }
        public string checkout { get; set; }
    }

    public class BookingModel
    {
        public string firstname { get; set; }
        public string lastname { get; set; }
        public double totalprice { get; set; }
        public bool depositpaid { get; set; }
        public BookingDatesModel bookingdates { get; set; }
        public string additionalneeds { get; set; }
    }
}
