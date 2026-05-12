using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Collections.Specialized;
using System.Threading.Tasks;
using Lilama_Ecommerce.Models;
using Lilama_Ecommerce.Models.Concrete;
using Lilama_Ecommerce.Models.MVVM;
using X.PagedList;


namespace Lilama_Ecommerce.Controllers
{
    public class HomeController : Controller
    {
        //microsoft.entityframeworkcore
        //microsoft.entityframeworkcore.sqlserver
        //microsoft.entityframeworkcore.design
        //microsoft.entityframeworkcore.tools
        //visualstudio.web.codegeneration.design

        //PM> Add-Migration "iakademi46Create"
        //PM> Update-Database
        //ve nuget manager consolo'dan bu komutları yapıyoruz.

        //bunları her projede yüklüyoruz. farklı versiyonlar olabilir


        ProductRepository productRespository = new ProductRepository();
        UserRepository userRepository = new UserRepository();
        iakademi46Context context = new iakademi46Context();
        CategoryRepository categoryRepository = new CategoryRepository();
        SupplierRepository supplierRepository = new SupplierRepository();
        OrderRepository orderRepository = new OrderRepository();

        public HomeController()
        {
            productRespository.mainpagecount = context.Settings.FirstOrDefault(s => s.SettingID ==1).MainpageCount;

            productRespository.subpagecount = context.Settings.FirstOrDefault(s => s.SettingID == 1).SubpageCount;
        }
        //hardcode yazmıyorum. verileri veritabanından çekerek dinamik yapıyorum. bunu cv ye ekle

        MainPageModel mpm = new MainPageModel(); 

        public IActionResult Index()
        {
            mpm.SliderProducts = productRespository.Get("Slider",-1);
            mpm.NewProducts = productRespository.Get("New", -1);
            mpm.SpecialProducts = productRespository.Get("Special", -1);
            mpm.DiscountedProducts = productRespository.Get("Discounted", -1);
            mpm.HighlightedProducts = productRespository.Get("Highlighted",-1);
            mpm.TopsellerProducts = productRespository.Get("TopSeller",-1);
            mpm.StarProducts = productRespository.Get("Star", -1);
            mpm.OpportunityProducts = productRespository.Get("Opportunity", -1);
            mpm.NotableProducts = productRespository.Get("Notable", -1);

            mpm.Productofday = productRespository.Get(0);       //statüsü 6 olan ürünleri getirecek
            return View(mpm);
        }

       

        //yeni ürünler menü
        public IActionResult NewProducts()
        {
            ViewBag.Count = productRespository.Count("New");

            List<Product> NewProducts = productRespository.Get("New", 0);
            return View(NewProducts);
        }

        //yeni ürünler alt sayfa AJAX yaparken 
        public PartialViewResult _PartialNewProducts(int pageno)
        {
            
            List<Product> NewProducts = productRespository.Get("New", pageno); //yeni

            return PartialView(NewProducts);

        }

        //specialproducts menü
        public IActionResult SpecialProducts()
        {
            ViewBag.Count = productRespository.Count("Special");

            List<Product> SpecialProducts = productRespository.Get("Special", 0);
            return View(SpecialProducts);
        }

        // special ürünler alt sayfa AJAX yaparken 
        public PartialViewResult _PartialSpecialProducts(int pageno)
        {

            List<Product> SpecialProducts = productRespository.Get("Special", pageno); //yeni

            return PartialView(SpecialProducts);

        }

        //discounted ürünler menü
        public IActionResult DiscountedProducts()
        {
            ViewBag.Count = productRespository.Count("Discounted");

            List<Product> DiscountedProducts = productRespository.Get("Discounted", 0);
            return View(DiscountedProducts);
        }

        //discounted ürünler alt sayfa AJAX yaparken  
        public PartialViewResult _PartialDiscountedProducts(int pageno)
        {

            List<Product> DiscountedProducts = productRespository.Get("Discounted", pageno); //yeni

            return PartialView(DiscountedProducts);

        }

        //öne çıkanlar menü
        public IActionResult HighlightedProducts(int pageno)
        {
            ViewBag.Count = productRespository.Count("Highlighted");
            List<Product> HighlightedProducts = productRespository.Get("Highlighted", 0);
            return View(HighlightedProducts);
        }

        //öne çıkanlar menü alt sayfa AJAX yaparken
        public PartialViewResult _PartialHighlightedProducts(int pageno)
        {
            List<Product> HighlightedProducts = productRespository.Get("Highlighted", pageno);
            return PartialView(HighlightedProducts);
        }
        
        //çok satanlar menü pagedList ile
        public IActionResult TopsellerProducts(int page =1)
        {   
            //manage nuget pacgages install
            //x.PagedList 10.5.9
            //X.PagedList.Mvc.Core 10.5.9

            //using X.PagedList;
            productRespository.Page = page;
            PagedList<Product> model = productRespository.Get();        //ürünleri al gel get ile sonra modele gönder demek istedim

            return View("TopsellerProducts" ,model);            //return View(model); böyle de çalışır
        }  

        //ürünün ID'sini yakalar ve detayını açar
        public IActionResult Details(int id)
        {
            //Higlighted kolonunun değerini arttırdım (öne çıkanlar)

            ProductRepository.Higlighted_Increase(id);  //ürün detayına tıklayınca highlig.. arttıran metod

            //ORM =ado.net , efcore ,linq(bunu örneklendiriyoruz) , dapper(buna bakarsın netten)

            Product product = productRespository.Get(id);   //Get(metodunu çağırdık

            //efcore ile 
           // mpm.ProductDetails = context?.Products.FirstOrDefault(p => p.ProductID == id);

            //linq ile productdetails'i çağırma bu şekilde
            mpm.ProductDetails = (from p in context.Products where p.ProductID == id select p).FirstOrDefault();

            //categoryname yakalamak için 
            mpm.CategoryName = (from p in context.Products
                                join c in context.Categories
                                on p.CategoryID equals c.CategoryID
                                where p.ProductID == id
                                select c.CategoryName).FirstOrDefault();

            //ef core ile yazsam 
            /* mpm.CategoryName = context.Products.Join(context.Categories, p => p.CategoryID, c => c.CategoryID, (p, c) => new { p, c }).Where(x => x.p.ProductID == id).Select(x => x.c.CategoryName).FirstOrDefault(); */


            //marka adı yakalamak için linq
            mpm.BrandName = (from p in context.Products
                                join s in context.Suppliers
                                on p.SupplierID equals s.SupplierID
                             where p.ProductID == id
                                select s.BrandName).FirstOrDefault();


            //burası önemli relatedproducts için

            mpm.RelatedProducts = context.Products.Where(p => p.Related == mpm.ProductDetails!.Related && p.ProductID != id).ToList();


            //related kolonuna productdetails'teki related kolonunu bas ve productid 'si gönderdiğim id'den farklı olsun diyorum yani aynı ürün olmasın.
            

            return View(mpm);
        }


      


        //kayıt sayfası
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        //Registerdan gelen veriler User'da kayıt olacak o yüzden buraya User tanımlamak istiyorum fakat home'da olduğu için model'e ulaşamıyor bu yüzden ctrl +. ile ulaşmasını sağlayalım. sonra da User tanımlayıpp küçük harfli nesnesini yapalım.

        [HttpPost]
        [ValidateAntiForgeryToken]          //güvenliği ben koydum beni içeri al demenin yolu.
        public IActionResult Register([Bind("NameSurname", "Email", "Password", "Telephone", "InvoicesAddress")] User user)
        {

            if (ModelState.IsValid)
            {
                bool answer = userRepository.LoginControl(user.Email);  //class'tan metodu çağırdık.
                if (answer == false)
                {
                    bool answer2 = userRepository.Add(user);     //repository'deki add metodunu çağır içine de user'a gelen değeri bas.

                    if (answer2 == true)      //if (answer2 == true) hiçbirşey yazmasanda onu true algılar.
                    {
                        TempData["Message"] = "Başarıyla Kaydedildi";   //ekrana mesaj yansıtır
                        return RedirectToAction("Index");           //kaydedince ındex'e yönlendir
                    }
                    else
                    {
                        TempData["Message"] = "Kayıt Başarısız";        //kaydedemedi register'a yönlendir
                        return RedirectToAction("Register");

                    }
                }
                else
                {
                    TempData["Message"] = "Email adresi mevcut. Farklı bir mail adresiyle kayıt olunuz";
                    return RedirectToAction("Register");
                }
            }
            return View();                //httpGet'e gider

        }

        //giriş sayfası sesion
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]          //güvenliği ben koydum beni içeri al demenin yolu.
        public IActionResult Login([Bind("Email", "Password", "NameSurname", "Telephone")] User user)
        {
          
            if (ModelState.IsValid)
            {
                string answer = userRepository.LoginControl(user);  //string döndürücez 3 çeşit bilgi var 


                if (answer == "error")
                {                
                    //login-şifre yanlış  ise error mesajı verebiliriz

                    TempData["Message"] = "Login/Şifre Yanlış";
                    return View();      //sayfada kalsın
                }
                else    //login-şifre doğru
                {
                    if (answer.Contains("@"))       //contains = sql deki "like" gibi içeren demek
                    {
                        //login-şifre doğru müşteri-kulanıcı isadmin=false  ise      ,return email döndürsün

                        HttpContext.Session.SetString("Email",answer);          //email'e göre oturum açar
                        return RedirectToAction("Index");

                    }
                    else
                    {
                        //login-şifre doğru ise çalışan kişi ısadmin=true     ,return namesurname döndürsün
                        HttpContext.Session.SetString("Admin",answer);          //admin'e göre oturum açar

                        return RedirectToAction("Index", "Admin");
                    }
                }
            }

            return View();               //httpGet'e gider
        }

        //çıkış sayfası session
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("Email");
            return RedirectToAction("Index");
        }

        //index'te arama sayfası
        public PartialViewResult gettingSearch(string id)
        {
            id = id.ToUpper(new System.Globalization.CultureInfo("tr-TR"));     //Kullanıcının yazdığı metni Türkçe karaktere göre büyük harfe çevirir.

            List<Sp_Search> ulist = ProductRepository.gettingSearchProducts(id);       //repository'e gider veritabanında arama yapar ve storedprocedure'ü list tipinde döner 

            string json = JsonConvert.SerializeObject(ulist);       //gelen listeyi json formatına çeviriyor

            var response = JsonConvert.DeserializeObject<List<Search>>(json);   //JSON’u tekrar List<Search> tipine çeviriyor.

            return PartialView(response);       //response sonuçlarını partialview'e basar

        } 


        //categorypage index-kategori
        //select * from Products where CategoryID=id
        public async Task<IActionResult> CategoryPage(int id)
        {
            List<Product> products = productRespository.Get(id, "Category");

            Category category = await categoryRepository.Details(id);
            ViewBag.Header = category.CategoryName;
            ViewBag.Count = products.Count;

            return View(products);
        }


        //SupplierPage  index-supplier
        //select * from Products where SupplierID=id
        public async Task<IActionResult> SupplierPage(int id)
        {
            List<Product> products = productRespository.Get(id ,"Supplier");

            Supplier supplier = await supplierRepository.Details(id);
            ViewBag.Header = supplier.BrandName;
            ViewBag.Count = products.Count;

            return View(products);
        }


        public IActionResult Cart()
        {
            if (HttpContext.Request.Query["ProductID"].ToString() == "") //mevcut httpcontext request'ine erişim sağla. request ile kullanıcının isteğine, url'deki query string kısmını oku. query string içinden ProductID'yi yakala
            {

                //menüde sağ üst köşeden geldik.
                var cookie = Request.Cookies["sepetim"];    //sepetim'e gidip tarayıcıdan alalım

                if (cookie == null)
                {
                    //sepet boş
                    orderRepository.MyCart = "";    //null olsa bile property'i yani sepeti boşalt

                    ViewBag.Sepetim = orderRepository.SelectMyCart();

                }
                else
                {
                    //sepet dolu
                    orderRepository.MyCart = Request.Cookies["sepetim"];    //sepetim cookie'sindeki bilgileri al property'e koy

                    ViewBag.Sepetim = orderRepository.SelectMyCart();

                }

            }
            else
            {
                //silme butonu ile geldik
                string? ProductID = HttpContext.Request.Query["ProductID"];     //productID yakaladığım kısmı string değişkene attım

                orderRepository.MyCart = Request.Cookies["sepetim"];    //sepetim cookiesinin içini mycart'a attım

                orderRepository.DeleteFromMyCart(ProductID);    //gelen productID yi yakalayıp silme metoduna gönderdim

                var cookieOptions = new CookieOptions();        //tarayıcıdan alıp property'e göndermiştim onu tekrar cookie'ye geri göndermem lazım onun için cookieOptions'ı new ile çağırdım

                Response.Cookies.Append("sepetim", orderRepository.MyCart, cookieOptions);    //mycart property'sinin son halini cookiee'ye append ettim

                cookieOptions.Expires = DateTime.Now.AddDays(1);    //1 günlük cookie oluşturdu

                TempData["Message"] = "Ürün sepetinizden silindi";      //mesaj verdim

                ViewBag.Sepetim = orderRepository.SelectMyCart();       //tarayıcıda silindi fakat sepet sayfasının da güncel görünmesi lazım bunun için selectmycart metodunu çağırdım

            }
            return View();

        }

        //sepete eklenen ürünlerde URL yakalayarak alışveriş kısmı cookie oluşturma
        public IActionResult CartProcess(int id)
        {
            //10=1&20=1&30=1        sol taraf productID = sağ taraf ürün adedi

            string refererUrl = Request.Headers["Referer"].ToString();  //url yakalama string
            string url = "";            //url de sadece istediğimiz kısmı yakalamak için url boş tanımladık

            if (id > 0)
            {
                ProductRepository.Higlighted_Increase(id);  //ürün detayına tıklayınca highlig.. arttıran metod

                orderRepository.ProductID = id;
                orderRepository.Quantity = 1;

                var cookieOptions = new CookieOptions();        //cokieoptions paketini çağırdım.

                var cookie = Request.Cookies["sepetim"];        //Cookies'e istek at sepetim cookie'sini oluştur. oku gel

                if (cookie == null)
                {
                    //sepet boş
                    cookieOptions.Expires = DateTime.Now.AddDays(1);    //expires ile 1 günlük cookie oluşturuyorum
                    cookieOptions.Path = "/";       //path ile yol verilir. / ile Root'tan başla dedim

                    orderRepository.MyCart = "";        //sepetim boş başlayacak
                    orderRepository.AddToMyCart(id.ToString()); //ürün eklendiğinde property'e ürün id'sini ekler.

                    Response.Cookies.Append("sepetim", orderRepository.MyCart, cookieOptions);  //cookies'e append et ve sepetim cookie'sine mycart property'sindeki değeri bas. cookieoptions'la birlikte

                    TempData["Message"] = "Ürün Sepetinize Eklendi";
                }
                else              //sepet doluysa
                {

                    orderRepository.MyCart = cookie;    //bizim daha önceden cookie'miz vardı onun içinde de ürünler vardı. o ürünleri property'e koysana dedim

                    //sepet dolu aynı ürün var mı
                    if (orderRepository.AddToMyCart(id.ToString()) == false)    //eklenen ürün mycart'ta yoksa yani sepette yoksa
                    {
                        HttpContext.Response.Cookies.Append("sepetim", orderRepository.MyCart, cookieOptions);

                        cookieOptions.Expires = DateTime.Now.AddDays(1);

                        TempData["Message"] = "Ürün Sepetinize Eklendi";
                    }
                    else                //sepette varsa
                    {
                        TempData["Message"] = "Bu Ürün Sepetinizde zaten var";
                    }

                }


                Uri refererUri = new Uri(refererUrl, UriKind.Absolute);

                url = refererUri.AbsolutePath;      //Get the path part of the URL

                // Check the path for specific criteria and redirect accordingly
                //bu kısmı detaylı arama yaptığımda (kategori-marka-fiyat aralığı şeklinde) o zaman istediğim kelimeyi yakalasın ve url kısmına versin diye gönderdim.


                if (url.Contains("DpProducts") || refererUrl.Contains("http://localhost:7075"))
                {
                    return RedirectToAction("Index");
                }
                return Redirect(url);

            }
            else
            {
                // Handle cases where id is not greater than 0

                Uri refererUri = new Uri(refererUrl, UriKind.Absolute);
                url = refererUri.AbsolutePath; // Get the path part of the URL

                if (url.Contains("DpProducts"))
                {
                    return RedirectToAction("Index");
                }
                return Redirect(url);

                //denemelerde id 10 gönderdik önce id yakaladı daha sonra id'yi sıfır olarak verdi ve başa döndürdü. biz bu durumun önüne geçmek için if else yaptık id>0 ise ve else olduğunda dedik bu yüzden patlamasını engelledik. bu işlemde id'yi sıfırlasa bile url onu sepete yönlendirecek ve işlemi tamamlayacak

            }

        }



        [HttpGet]
        public IActionResult Order()
        {
            if (HttpContext.Session.GetString("Email") != null)
            {
                //kullanıcı Login.cshtml den giriş yapıp, session alıp gelmiştir. Modelle kullanıcının bilgisini alıp geleceğim
                User? user = UserRepository.Get(HttpContext.Session.GetString("Email"));


                return View(user);
            }
            else
            {
                //kullanıcı Login.cshtmlden giriş yapmamış, session alıp gelmemiş.
                return RedirectToAction(nameof(Login));
            }

            //else kısmında oturum açılmadan alışveriş yapılmıyor anlamına geliyor fakat şöyle yapalım.
            //biz kullanıcı bilgilerini giriş yapmadan da alalım tabloya kaydettirelim. alışveriş yapabilsin. ileride yani
        }

        [HttpPost]
        public IActionResult Order(IFormCollection frm)         //kayıtlı ve ya kaydedilmeyecek verileri yakalamak için yapılan yöntem
        {
            //1. yol
            //string kredikartno = Request.Form["kredikartno"];   //kredikartno olan name'i request ile formdan string değişkene attım.


            //2.yol 
            // string kredikartay = frm["kredikartno"];


            string txt_indivual = Request.Form["txt_individual"];   //bireysel id yakaladık 

            string txt_corporate = Request.Form["txt_corporate"];   // kurumsal id yakaladık 

            if (txt_indivual != null)
            {
                //bireysel fatura
                //digital planet

                //OrderRepository.tckimlik_vergi_no = txt_indivual;
                // OrderRepository.EfaturaIndivualCreate();             xml dosyası
            }
            else
            {
                //kurumsal fatura
                //digital planet

                //OrderRepository.tckimlik_vergi_no = txt_corporate;
                //OrderRepository.EfaturaCorporateCreate();              xml dosyası
            }

            string kredikartno = Request.Form["kredikartno"];          //iki farklı yöntemle bilgileri yakaladık
            string kredikartay = frm["kredikartay"];
            string kredikartyil = frm["kredikartyil"];
            string kredikartcvs = frm["kredikartcvs"];

            return RedirectToAction("backref");         //bankadan dönen verileri buraya atar banka

            //buradan sonraki kodlar payu - iyzico 

            //payu dan gelen örnek kodlar

            /*
              AŞAĞIDAKİ KODLAR GERÇEK HAYATTA AÇILACAK

            NameValueCollection data = new NameValueCollection();       bu paketi new ile çağırmış

            string url = "https://www.sedattefci.com/backref";          onun sonucunu nereye göndericem onun linkini yaz diyor bana 

            data.Add("BACK_REF" , "url");                       dönüş cevabını adamın back_ref değişkenine atıcam.
            data.Add("CC_CVV" , kredikartcvs);               cvs bilgilerini CC_CVV ye kaydet gibi sırayla gidecek
            data.Add("CC_NUMBER" , kredikartno);
            data.Add("EXP_MONTH" , kredikartay);
            data.Add("EXP_YEAR" , "20" + kredikartyil);

            var deger ="";

            foreach (var item in data)                      //foreach ile datayı dönecek ve o da zipleyecek
            {
                var value = item as string;
                var byteCount = Encoding.UTF8.GetByteCount(data.Get(value));
                deger += byteCount + data.Get(value);
            }

            var signatureKey = "size verilen SECRET_KEY buraya yazılacak";      //iyzicô'nun verdiği keyler. burada haberleşme yapacak

            var hash = HashWithSignature(deger, signatureKey);      //değerleri bu metoda atacak 

            data.Add("ORDER_HASH", hash);                           //attığı değerleri hash değişkeniyle aşağıdaki linke atacak

            var x = POSTFormPAYU("https://secure.payu.com.tr/order/....", data);        //bu linke atınca o da bana cevap dönecek

            //sanal kart                //dönen cevapta xml dosyaları var
            //dönen cevapta status'u success'se ve aynı zamanda returncode xml alanı var 3D security enrolled ise  o zaman sanal kartla alışveriş yaptı
            if (x.Contains("<STATUS>SUCCESS</STATUS>") && x.Contains("<RETURN_CODE>3DS_ENROLLED</RETURN_CODE>"))
            {
                //sanal kart (debit kart) ile alış veriş yaptı , bankadan onay aldı
            }   
            else            //else ise normal kartla alışveriş yaptı mesajını veriyorum
            {
                //gerçek kart ile alış veriş yaptı , bankadan onay aldı
            }
            */

        }

        public static string OrderGroupGUID = "";       //rastgele sipariş numarası için boş tanımladık


        public IActionResult backref()
        {

            //sipariş tablosuna kaydet
            //sepetim cookie'sinden sepeti temizleyeceğiz
            //e-fatura oluştur metodunu çağırıcaz

            var cookieOptions = new CookieOptions();        //var tipinde cookieOptions metodunu çağır

            var cookie = Request.Cookies["sepetim"];        //sepetim cookie'sine istek at ve onu cookie değişkenine koy 

            if (cookie != null)             
            {
                orderRepository.MyCart = cookie;        //null değilse mycart'ı cookie değişkenine koy

                OrderGroupGUID = orderRepository.Add(HttpContext.Session.GetString("Email").ToString());    //httpcontext session ile oturumdaki bilgileri repository'deki add metoduna at bunu da OrderGroupGUID'e at.

                cookieOptions.Expires = DateTime.Now.AddDays(1);    // Çerezin son kullanma tarihi 1 gün sonrası olarak ayarlanıyor

                Response.Cookies.Delete("sepetim");     // Sipariş kaydedildikten sonra "sepetim" çerezi temizleniyor (sepet boşaltılıyor)

                //tarayıcıdan sepeti sil
                //userRepository.Send_Sms(OrderGroupGUID);
                //userRepository.Send_Email(OrderGroupGUID);
            }

            return RedirectToAction("ConfirmPage");         // İşlem tamamlandıktan sonra kullanıcı onay sayfasına yönlendiriliyor


        }

        public IActionResult ConfirmPage()      //sipariş onay sayfası
        {
            ViewBag.OrderGroupGUID = OrderGroupGUID;    //ordergroupguid'i viewbag içine atıp bunu view'de göstericez.

            return View();

        }

        //siparişlerimi gösterdiğim sayfa
        public IActionResult MyOrders()
        {
            if (HttpContext.Session.GetString("Email") != null)
            {
                //daha önce giriş yapmış

                List<Vw_MyOrder> orders = orderRepository.GetMyOrders(HttpContext.Session.GetString("Email").ToString());     //bir tane view oluştur.oradan ihtiyaın olan bilgileri al. repostitorydeki getmyorders 

                return View(orders);
                
            }
            else
            {
                //giriş yapmamış

                RedirectToAction(nameof(Login));
                
            }
            return View();
        }
        
        //hakkımızda
        public IActionResult AboutUs()
        {
            return View();
        }

        //iletişim
        public IActionResult ContactUs()
        {
            return View();
        }



        //detaylı arama yapılan sayfa- ADO.NET ile yazıcaz.


        //detalı arama
        public IActionResult DetailedSearch()
        {
            ViewBag.Categories = categoryRepository.Get("all");         //kategorileri dinamik getirmek için viewbag ile  göster
            ViewBag.Suppliers = supplierRepository.Get();               //markaları dinamik getirmek için viewbag ile  göster

            return View();


        }

        
        //arama listesinin yakalama metodu
        [HttpPost]
        public IActionResult DProducts(int CategoryID , int[] SupplierID, string amount, string IsInStock)
        {
            //TL 15 - TL 45000  önce fiyatı replace ile arama kısmına getirelim.
            //TL15 - TL45000 bu hale getiricez.

            amount = amount.Replace(" ", "").Replace("TL", ""); //boşluk gördüğün yeri sıfırla, tl gördüğün yeri  sıfırla

            string[] PriceArray = amount.Split('-'); //fiyatı - ile ayır

            string startprice = PriceArray[0];  //15
            string endprice = PriceArray[1];    //45000

            string suppliervalue = "";      //markalar için değişken 

            for (int i = 0; i < SupplierID.Length; i++)
            {
                if (i ==0)
                {
                    //ilk marka - SupplierID=1
                    suppliervalue = "SupplierID = " + SupplierID[i];   //string birleştirme ile 0 yani  
                }
                else
                {
                    //ikinci marka ve sonrası
                    suppliervalue += " or SupplierID = " + SupplierID[i];  //string birleştirme ile kaç tane marka varsa onları ekliyor.
                }
            }

            string sign = ">";      //sign'a baştan string > değeri verelim.
            if (sign =="0")
            {
                sign = ">=";        //sign değeri "0"'a eşit olursa sign ">=" olsun deyip stoğu 0 olanları seçtiricez.
            }

            //şimdi string birleştirme ile yapabiliriz.

            string query = "select * from Products where (CategoryID = " + CategoryID + ") and (" + suppliervalue + ") and (UnitPrice > " + startprice + " and UnitPrice < " + endprice + ") and Stock " + sign + " 0 ";


            //(bu kodun string birleştirme ile dinamik hale alınması----- select * from Products where CategoryID = 4 and (SupplierID = 2 or SupplierID = 3 or SupplierID = 6) and (UnitPrice >= 100 and UnitPrice <= 7000) and Stock > 0)

            ViewBag.Products = productRespository.SelectProductsByDetails(query);

            
            return View();
        }


    }
}


    

