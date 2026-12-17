using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplicativoMAUI.Models.OpenWeatherAPI
{
    public class OpenWeatherAPIResponse
    {

        public class Weather
        {
            public string main { get; set; }
            public string description { get; set; }

            public string icon { get; set; }
        }

        public class Main
        {
            public double temp { get; set; }

            public double feels_like { get; set; }

            public double temp_min { get; set; }

            public double temp_max { get; set; }

        }

        public List<Weather> weather { get; set; }
        public Main main { get; set; }
    }

}
