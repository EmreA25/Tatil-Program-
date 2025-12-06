using System;

namespace PublicHolidayTracker
{
    public class Holiday
    {
        public string date { get; set; }
        public string localName { get; set; }
        public string name { get; set; }
        public string countryCode { get; set; }
        public bool fixedHoliday { get; set; }
        public bool global { get; set; }
    }
}
