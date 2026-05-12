using Lilama_Ecommerce.Models.MVVM;

namespace Lilama_Ecommerce.Models.Concrete
{
    public class OrderRepository
    {
        iakademi46Context context = new iakademi46Context();
        public int ProductID { get; set; }

        public int Quantity { get; set; }

        public string? MyCart { get; set; }
        public decimal UnitPrice { get; set; }
        public string? ProductName { get; set; }

        public string? PhotoPath { get; set; }
        public int Kdv { get; set; }


        //AddToMyCart

        //MyCart = 10=1

        public bool AddToMyCart(string id)
        {
            //bu metod bittiğinde hala false ise ürün sepete eklendi. 
            bool exist = false;

            if (MyCart =="")    //mycart boşsa yani sepetim boşsa
            {
                MyCart = id + "=" + Quantity;       //10=1 
            }
            else                        //sepet doluysa
            {
                string[] MyCartArray = MyCart.Split('&');   //mycartarray değişkeninde sepetimi & ile split et yani ayır.

                //MyCart=10=1&20=1&30=1
                //10=1 MyCartArray[0]
                //20=1 MyCartArray[1]
                //30=1 MyCartArray[2]


                // string isim = "alican";         
                // string[] isimler = { "alican", "mehmet", "ilhan" };     

                for (global::System.Int32 i = 0; i < MyCartArray.Length; i++)
                {

                    //1. dönüş 10=1
                    //2. dönüş 20=1
                    //3. dönüş 30=1

                    string[] MyCartArrayLoop = MyCartArray[i].Split('='); //bu seferde mycartarray de 0,1,2. kısmı yani i'leri eşitlikle ayır dedim.

                    if (MyCartArrayLoop[0] ==id)        //sepettte aynı ürün varsa
                    {
                        // MyCartArrayLoop[0] =10       productID
                        // MyCartArrayLoop[1] =1        adet
                        //aynı ürünü sepete eklemeye çalışıyor

                        exist = true;

                        //aynı ürünü eklemek istesek 
                        //MyCartArrayLoop[1] = MyCartArrayLoop[0] +1; loop1 olana loop0 olanı yani productID'sine +1 yap dedim ve ya 

                        //MyCartArrayLoop[1] +=1;   bu şekilde gösteririm.
                    }
                }

                if (exist == false)         //ürün daha önce spete eklenmemişse. 40nolu ürünü ekleyelim
                {
                    MyCart = MyCart + "&" + id.ToString() + "=1";        //bu durumda string birleştirme ile sepete ürünü ekler. yani 

                    //MyCart=10=1&20=1&30=1 olsun

                    //Mycart a "&" ekle daha sonra id'yi ekle daha sonra "=1" ekle 
                    //Yani MyCart + &40=1 eklemiş oldu
                    //Bu durumda da MyCart'ın içi   10=1&20=1&30=1&40=1 olmuş oldu
                }
            }

            return exist;
        }       //sepete ekleme metodu

        public void DeleteFromMyCart(string id)     //sepet silme metodu
        {   
            int count = 1;      //sepetten sileceğim ürün = 1 tane ise 2. bir ürün yoksa

            string NewMyCart = "";          //yeni oluşturacağım sepet

            string[] MyCartArray = MyCart.Split('&');       //önce sepeti & ile split et ayır

            for (int i = 0; i < MyCartArray.Length; i++)
            {
                string[] MyCartArrayLoop = MyCartArray[i].Split('=');   //for ile dön eşitlik ile productId ve quantity'i ayır

                string ProductID = MyCartArrayLoop[0];      //sepetteki ürünün id'sini productID değişkenine koyduk

                string Quantity = MyCartArrayLoop[1];       //sepetin adet kısmını quantity'e koyduk

                
                if (ProductID != id)         //id ler eşit değilse yani sepette silinmeyecek ürünler buraya geliyor
                {
                    //MyCart=10=1&20=1&30=1

                    if (count ==1)      //sepete baştan ürün ekliyorsam & eklemeden yapacak 20=1
                    {
                        NewMyCart = ProductID + "=" + Quantity;
                        count++;    //yeni ürünler buraya gelmesin artık else'e gitsin-----count++;
                    }
                    else
                    {
                        NewMyCart += "&" + ProductID + "=" + Quantity;  //kendisinin üzerine yazmaya devam edecek artık. 20=1&30=1
                        //NewMyCart = NewMyCart + "&" + ProductID + "=" + Quantity;

                    }
                }
            }

            MyCart = NewMyCart;     //yeni sepeti  property'e gönderdik.
        }


        public List<OrderRepository> SelectMyCart()         //ürünün bilgilerini alır gelir foreach'le
        {
            //MyCart=10=1&20=1&30=1

            List<OrderRepository> list = new List<OrderRepository>();   //önce new ile list değişkeni tanımlayalım.

            string[] MyCartArray = MyCart.Split('&');   //ürünleri ayırdı.

            if (MyCart != "")   //sepette ürün varken for yapsın. sepet boş değilse
            {

                for (int i = 0; i < MyCartArray.Length; i++)
                {
                    string[] MyCartArrayLoop = MyCartArray[i].Split('=');   //for ile dön eşitlik ile productId ve quantity'i ayır

                    int ProductID = Convert.ToInt32(MyCartArrayLoop[0]);    //ürünün id'sini int dönüştürsüm ProductID değişkenine attım
                    int Quantity = Convert.ToInt32(MyCartArrayLoop[1]);     //ürünün adetini int değiştirdimQuantity değişkenine attım


                    //product değişkeni içine veritabanındaki kayıtları getirdim. ve bunları propertylere yazdırıyorum 
                    Product? product = context.Products?.FirstOrDefault(p => p.ProductID == ProductID);

                    OrderRepository orderRepository = new OrderRepository();    //yukarıdaki list değişkenine veri atmak için OrderRepository tipinde bir değişken oluşturmak zorundayım.

                    orderRepository.ProductID = product.ProductID; //veritabanından gelen veriyi property'e koymuş olduk.

                    orderRepository.Quantity = Convert.ToInt32(Quantity);   //veritabanında adet tutmuyoruz. html sayfadaki adet kısmını property'e attık
                    orderRepository.UnitPrice = Convert.ToDecimal(product.UnitPrice);
                    orderRepository.ProductName = product.ProductName.ToString();
                    orderRepository.PhotoPath = product.PhotoPath.ToString();
                    orderRepository.Kdv = Convert.ToInt32(product.Kdv);

                    list.Add(orderRepository);      //tanımladığımız order respository değişkenini list'e atıyoruz.

                }
                
            }

            return list;
        }


        //OrderGroupGUID = orderRepository.Add(HttpContext.Session.GetString("Email").ToString());

        public string Add(string Email)     //email yakalayarak siparişlere oluşturan metod
        {

            List<OrderRepository> sipList = SelectMyCart();    //bizim selectmycart metodu siparişleri yakalıyordu. o zaman bunu list tipinde OrderRepository olarak döndürelim ve List değişkenşne atalım

            DateTime OrderDate = DateTime.Now;  //sipariş tarihine o an ki saati versin

            string OrderGroupGUID = DateTime.Now.ToString().Replace(":", "").Replace(" ", "").Replace(".","");    //ordergroupguid değişkenine şuanki zamanı al replace ile :,boşluk " " ve .'yı sıfırla dedik

            foreach (var item in sipList)
            {
                Order order = new Order();      //sipariş tablosuna kayıt atacağım için nesne oluşturdum

                order.OrderDate = OrderDate;        //sip tarihini yukarıdan aldı
                order.OrderGroupGUID = OrderGroupGUID;  //sip. no'yu yukarıdan aldı.

                order.UserID = context.Users.FirstOrDefault(u => u.Email == Email).UserID;  //user.ID'yi users tablosuna gitti email ile eşitledi ve UserID'yi bastı.

                order.ProductID = item.ProductID;       //productID yi item'la yakaladı
                order.Quantity = item.Quantity;         //quaantity'i itemla yakala

                context.Orders?.Add(order);     //add ile ekle savechanges ile değişiklikleri kaydet.
                context.SaveChanges();

            }

            return OrderGroupGUID;          //boş tanımladığımıza gidecek ve yeni sipariş no oluşturacak.
        }


        //siparişlerimi gösterdiğim ekranın metodu
        public List<Vw_MyOrder> GetMyOrders(string Email)  
        {
            int? UserID = context.Users?.FirstOrDefault(u => u.Email == Email).UserID;  //sana email değişkeni göndereyim, users tablosuna git email'le eşleşiyot mu git bak. eşleşiyorsa onun UserID'sini bas. ve onu UserId değişkenine koy.

            List<Vw_MyOrder> myOrders = context.Vw_MyOrders.Where(o => o.UserID ==UserID).ToList();    //context ile  Vw_MyOrders propertysi ile veritabanından UserID'yi kontrol et list tipinde Vw_MyOrder'ı myORders değişkenine at. sonra da dön 

            //context ile gittiğimizden DbSet ile Vw_MyOrders property'si aç.

            return myOrders;
        }
        
    }
}
