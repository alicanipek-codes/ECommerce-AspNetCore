using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;
using System.Xml;
using System.Xml.Linq;
using Lilama_Ecommerce.Models.MVVM;

namespace Lilama_Ecommerce.Controllers
{
    public class WebAPIController : Controller
    {
        public async Task<IActionResult> PharmacyOnDuty()
        {
            /* //eski hali PharmacyOnDuty biz güncelini yaptık 
             public IActionResult PharmacyOnDutyy()   
            {
            string json = new WebClient().DownloadString("https://openapi.izmir.bel.tr/api/ibb/nobetcieczaneler");

            var pharmacy = JsonConvert.DeserializeObject<List<Pharmacy>>(json);

            return View(pharmacy);
            }

            */



            using var client = new HttpClient();  //httpclient güncel olan async olduğu için client değişkenine attık

            var json = await client.GetStringAsync("https://openapi.izmir.bel.tr/api/ibb/nobetcieczaneler");    //async olduğu için GetStringAsync oldu 

            var pharmacy = JsonConvert.DeserializeObject<List<Pharmacy>>(json);     //json formatına convert et deserialize et List  ile pharmacy dön json değişkeni verilerini bas

            
            return View(pharmacy);
        }

        public async Task<IActionResult> ArtAndCulture()
        {
            using var client = new HttpClient();        //httpclient tanımlandı

            var json = await client.GetStringAsync("https://openapi.izmir.bel.tr/api/ibb/kultursanat/etkinlikler");         //httpclient getstring ile link json değişkenine atıldı.

            var activite = JsonConvert.DeserializeObject<List<Activite>>(json); //json değişkeni ile Activite class'ı json tipinde deserialize yapılıp activit edeğişkenine atıldı.

            return View(activite);      //activite döndürüldü
        }

        

        public IActionResult ExchangeRate()
        {
            /* ExchangeRate async hali
        public async Task<IActionResult> ExchangeRate()
        {
            try
            {
                string url = "https://www.tcmb.gov.tr/kurlar/today.xml";

                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");

                var xmlString = await client.GetStringAsync(url);
                var xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(xmlString);

                var dolarAlis = xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='USD']/BanknoteBuying")?.InnerXml;
                var dolarSatis = xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='USD']/BanknoteSelling")?.InnerXml;
                var euroAlis = xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='EUR']/BanknoteBuying")?.InnerXml;
                var euroSatis = xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='EUR']/BanknoteSelling")?.InnerXml;

                ViewBag.dolaralis = dolarAlis?.Length >= 5 ? dolarAlis.Substring(0, 5) : dolarAlis;
                ViewBag.dolarsatis = dolarSatis?.Length >= 5 ? dolarSatis.Substring(0, 5) : dolarSatis;
                ViewBag.euroalis = euroAlis?.Length >= 5 ? euroAlis.Substring(0, 5) : euroAlis;
                ViewBag.eurosatis = euroSatis?.Length >= 5 ? euroSatis.Substring(0, 5) : euroSatis;
            }
            catch (Exception ex)
            {
                ViewBag.dolaralis = "N/A";
                ViewBag.dolarsatis = "N/A";
                ViewBag.euroalis = "N/A";
                ViewBag.eurosatis = "N/A";
            }

            return View();
        }
        */

            string url = "https://www.tcmb.gov.tr/kurlar/today.xml";

            var xmlDoc = new XmlDocument();

            xmlDoc.Load(url);       // URL'deki XML dosyasını indir ve yükle

            // XML içinden USD düğümünü bulup dolar alış fiyatını al
            string dolaralis = xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='USD']/BanknoteBuying").InnerXml;

            // İlk 5 karakteri al (örn: 38.45) ve View'a gönder
            ViewBag.dolaralis = dolaralis.Substring(0, 5);

            // XML içinden USD düğümünü bulup dolar satış fiyatını al
            string dolarsatis = xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='USD']/BanknoteSelling").InnerXml;
            ViewBag.dolarsatis = dolarsatis.Substring(0, 5);

           
            string euroalis = xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='EUR']/BanknoteBuying").InnerXml;
            ViewBag.euroalis = euroalis.Substring(0, 5);

            
            string eurosatis = xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='EUR']/BanknoteSelling").InnerXml;
            ViewBag.eurosatis = eurosatis.Substring(0, 5);

            return View();
        }


        


        //hava durumu
        
        public IActionResult WeatherForecast()
        {
            //openweathermap.com sitesinden alınan üyeli API-ücretsiz

            string apikey = "52b72dad903d5a0244a91d029fce3686";     //apıkey ve şehir ayrı ayrı tanımlandı
            string city = "izmir";

            //https://api.openweathermap.org/data/2.5/weather?q=izmir&mode=xml&lang=tr&units=metric&appid=52b72dad903d5a0244a91d029fce3686

            string url = "https://api.openweathermap.org/data/2.5/weather?q=" + city + "&mode=xml&lang=tr&units=metric&appid=" + apikey;    

            XDocument weather = XDocument.Load(url);    //xdocument tipinde weather değişkenşne url'yi indir yükle

            ViewBag.temperature = weather.Descendants("temperature").ElementAt(0).Attribute("value").Value;         //descendants ile temperatur olan etiketleri bul.
             //elementAt(0) ile listeden 0. elemanı al (ilk temperature değeri)
             //attribute ile o etiketin value değerini al. daha sonra da Value ile değeri bas.

            ViewBag.City = city.ToUpper();  //html'e gösterirken şehir adını büyük göster

            string icon = weather.Descendants("weather").ElementAt(0).Attribute("icon").Value;
            //icon değişkenine link ile icon değerini ver.

            ViewBag.iconurl = "https://openweathermap.org/img/wn/" + icon + ".png"; //string birleştirme yaparak iconu ekrana bas.

            
            return View();
        }


    }
}
