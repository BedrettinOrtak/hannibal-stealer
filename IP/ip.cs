using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;


namespace SHARP
{
    class IP
    {
        public static async Task ip()
        {

            string ipAddress = Help.IP;

            LocationInfo location = GetLocationInfo(ipAddress);


            Counting.country = location.Country;
        }

        static LocationInfo GetLocationInfo(string ipAddress)
        {
            try
            {
                string apiUrl = $"http://ip-api.com/json/{ipAddress}";
                WebRequest request = WebRequest.Create(apiUrl);
                request.Method = "GET";

                using (WebResponse response = request.GetResponse())
                {
                    using (Stream dataStream = response.GetResponseStream())
                    {
                        using (StreamReader reader = new StreamReader(dataStream))
                        {
                            string responseFromServer = reader.ReadToEnd();
                            string[] responseData = responseFromServer.Split(',');

                            LocationInfo location = new LocationInfo();

                            foreach (string data in responseData)
                            {
                                string[] keyValue = data.Split(':');
                                string key = keyValue[0].Trim().TrimStart('"').TrimEnd('"');
                                string value = keyValue[1].Trim().TrimStart('"').TrimEnd('"');

                                switch (key)
                                {
                                    case "country":
                                        location.Country = value;
                                        break;
                                }
                            }
                            return location;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении данных: {ex.Message}");
            }

            return null;
        }
    }

    class LocationInfo
    {
        public string Country { get; set; }
    }

}
