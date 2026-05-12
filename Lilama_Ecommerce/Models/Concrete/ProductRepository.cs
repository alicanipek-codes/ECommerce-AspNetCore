using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Plugins;
using System.Threading.Tasks;
using Lilama_Ecommerce.Models.MVVM;
using X.PagedList;
using Connection = Lilama_Ecommerce.Models.MVVM.Connection;

namespace Lilama_Ecommerce.Models.Concrete
{
    public class ProductRepository
    {
        public int mainpagecount { get; set; }

        public int subpagecount { get; set; }

        public int Page { get; set; }

        iakademi46Context context = new iakademi46Context();

        //bunları sonradan açtık details yaptıktan sonra.
        public int ProductID { get; set; }

        public string? ProductName { get; set; }

        public decimal UnitPrice { get; set; }

        public string? PhotoPath { get; set; }

        public string? Notes { get; set; }


        public List<Product> Get(int id, string TableName)
        {
            List<Product>? products;

            if (TableName == "Category")
            {
                //Home/Index    categorilere tıklanınca
                products = context.Products?.Where(p => p.CategoryID == id).ToList();
            }
            else if (TableName == "Supplier")
            {
                //Home/Index markaya tıklanınca
                products = context.Products?.Where(p => p.SupplierID == id).ToList();
            }
            else
            {
                //Admin/ProductIndex
                //select * from Products
                //select * from Products order by StatusID
                //products = context.Products?.ToList();

                products = context.Products.OrderBy(p => p.StatusID).ToList();
                //select * from Products order by AddDate desc
                //products = context.Products.OrderDescending(p => p.AddDate).ToList();

            }
            return products;
        }

        public bool Add(Product product)
        {
            try
            {

                product.AddDate = DateTime.Now;
                product.Active = true;
                context.Products?.Add(product);
                context.SaveChanges();


                return true;
            }
            catch (Exception)
            {

                return false;
            }

        }

        public Product Get(int? id)
        {
            Product? product;

            if (id >0)
            {
                //ürünün detayını döndüren id-yönetim panelinde listelerke yaptık
                product = context.Products?.FirstOrDefault(p => p.ProductID == id);
            }
            else
            {
                product = context.Products?.FirstOrDefault(p => p.StatusID == 6);
                //günün ürününü getirmek iççin yaptım
            }

            return product;
        }

        public bool Update(Product product)
        {
            try
            {
                context.Products?.Update(product);
                context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }


        public bool Delete(int id)
        {
            try

            {
                Product? product = context.Products?.FirstOrDefault(c => c.ProductID == id);

                product.Active = false;

                context.SaveChanges();

                return true;

            }

            catch (Exception)
            {
                return false;
            }

        }

        //metod overload
        //Get
        //Get(int)
        //Get(string,int)
        public List<Product> Get(string mainPageName, int pagenumber)
        {
            List<Product>? products;

            if (mainPageName == "Slider")
            {
                products = context.Products?.Where(p => p.StatusID == 1 && p.Active ==true).Take(mainpagecount).ToList();
            }

            else if (mainPageName == "New")
            {
                if (pagenumber==-1)
                {
                    //home/index
                    products = context.Products?.Where(p => p.Active==true).OrderByDescending(p => p.AddDate).Take(mainpagecount).ToList();

                }
                else if (pagenumber ==0)
                {
                    //üstteki menüde en yeni ürünler
                    products = context.Products?.Where(p => p.Active == true).OrderByDescending(p => p.AddDate).Take(subpagecount).ToList();
                }
                else
                {
                    //üstteki menüde en yeni ürünler gelecek, o sayfada daha fazla ürün getir ajax - sql de fetch next

                    products = context.Products?.Where(p => p.Active == true).OrderByDescending(p => p.AddDate).Skip(subpagecount * pagenumber).Take(subpagecount).ToList();
                    //ajax yaptığımızda skip yaparak burası sayfa numarasıyla çarpıp getirecek
                }

            }

            else if (mainPageName == "Special")
            {
                

                //mainpagecount veritabanında 10sa 10 adet ürün getirir. 8se 8 ürün basar

                if (pagenumber == -1)
                {
                    products = context.Products?.Where(p => p.StatusID == 2 && p.Active == true).Take(mainpagecount).ToList();

                }
                else if (pagenumber == 0)
                {
                    products = context.Products?.Where(p => p.StatusID == 2 && p.Active == true).Take(subpagecount).ToList();

                    
                }
                else
                {
                    //üstteki menüde en yeni ürünler gelecek, o sayfada daha fazla ürün getir ajax - sql de fetch next

                    products = context.Products?.Where(p => p.StatusID == 2 && p.Active == true).Skip(subpagecount * pagenumber).Take(subpagecount).ToList();

                    
                }
            }

            else if (mainPageName == "Discounted")
            {
                if (pagenumber == -1)
                {
                    //home/index
                    products = context.Products?.Where(p => p.Active == true).OrderByDescending(p => p.Discount).Take(mainpagecount).ToList();

                }
                else if (pagenumber == 0)
                {
                    //üstteki menüde en yeni ürünler
                    products = context.Products?.Where(p => p.Active == true).OrderByDescending(p => p.Discount).Take(subpagecount).ToList();
                }
                else
                {
                    //üstteki menüde en yeni ürünler gelecek, o sayfada daha fazla ürün getir ajax - sql de fetch next

                    products = context.Products?.Where(p => p.Active == true).OrderByDescending(p => p.Discount).Skip(subpagecount * pagenumber).Take(subpagecount).ToList();
                    //ajax yaptığımızda skip yaparak burası sayfa numarasıyla çarpıp getirecek
                } 
            }

            else if (mainPageName == "Highlighted")
            {
                if (pagenumber == -1)
                {
                    //home/index
                    products = context.Products?.Where(p => p.Active == true).OrderByDescending(p => p.HighLighted).Take(mainpagecount).ToList();

                }
                else if (pagenumber == 0)
                {
                    //üstteki menüde en yeni ürünler ilk defa tıklanınca 
                    products = context.Products?.Where(p => p.Active == true).OrderByDescending(p => p.HighLighted).Take(subpagecount).ToList();

                }
                else
                {
                    //üstteki menüde en yeni ürünler gelecek, o sayfada daha fazla ürün getir ajax -   fetch-nex(veri tabanında)
                    products = context.Products?.Where(p => p.Active == true).OrderByDescending(p => p.HighLighted).Skip(subpagecount * pagenumber).Take(subpagecount).ToList();

                }
            }

            else if (mainPageName == "TopSeller")
            {
                products = context.Products?.OrderByDescending(p => p.TopSeller).Take(mainpagecount).ToList();

            }
            else if (mainPageName == "Star")
            {
                products = context.Products?.Where(p => p.StatusID == 3 && p.Active == true).Take(mainpagecount).ToList();
            }
            else if (mainPageName == "Opportunity")
            {
                products = context.Products?.Where(p => p.StatusID == 4 && p.Active == true).Take(mainpagecount).ToList();
            }
            else if (mainPageName == "Notable")
            {
                products = context.Products?.Where(p => p.StatusID == 5 && p.Active == true).Take(mainpagecount).ToList();
            }
            else
            {
                products = context.Products?.ToList();
            }

            return products;
        }

        public int? Count(string Value)
        {
            if (Value == "Special")
            {
                ////select count(*) from Products where StatusID=2
                return context.Products?.Where(p => p.StatusID ==2 && p.Active==true).Count();
            }
            else
            {
            }
            //select count(*) from Products
            return context.Products?.Where(p => p.Active == true).Count();
        }

        //topseller için get metodu-sayfalama
      public PagedList<Product> Get()       //topseller için pagedlist
      {

            PagedList<Product> model = new PagedList<Product>(context.Products.OrderByDescending(p => p.TopSeller),Page,mainpagecount);

            return model;
      }


        //arama kısmı category,supplier,product
        public static List<Sp_Search> gettingSearchProducts(string id)
        {
            //metod static olduğunda using metod içinde yazılır
            using(iakademi46Context context = new iakademi46Context())
            {
                var products = context.Sp_Searches.FromSqlRaw($"sp_arama {id}").ToList();

                //sp_arama stored procedure 
                //Sp_Searches aiakademicontext içinde property olacak Dbset verilecek

                return products;
            }

        }


        //ürünün detayına tıklayınca higlighted'ı 1 arttıran metod
        //ProductRespository.Higlighted_Increase(id);
        public static void Higlighted_Increase(int id)
        {
            using (iakademi46Context context = new iakademi46Context())         //veritabanına ulaş
            {
                Product? product = context.Products?.FirstOrDefault(p => p.ProductID == id);    //product değişkeni veritabnındaki tabloda var mı yok mu

                if (product != null)                //Null kontrolü
                {
                    product.HighLighted += 1;       //Product ile higlighted'ı 1 arttır

                    context.Update(product);        //update et 

                    context.SaveChanges();          //değişiklikleri kaydet
                    
                }
            }

        }

        //detaylı arama için getirdiğimiz metod
        //ViewBag.Products = productRespository.SelectProductsByDetails(query);
        public List<ProductRepository> SelectProductsByDetails(string query)
        {
            List<ProductRepository> products = new List<ProductRepository>();   //bir tane liste yap.


            SqlConnection sqlConnection = Connection.ServerConnect; //veritabanı bağlantısını yaptık

            SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);  //sorguyu command'a attık


            sqlConnection.Open();       //open yaptık

            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();    //verileri okuduk

            while (sqlDataReader.Read())        //sqldatareader'daki verileri okurken
            {
                ProductRepository product = new ProductRepository();    //veritabnındaki product'a git

                product.ProductID = Convert.ToInt32(sqlDataReader["ProductID"]);    //sqldatareader'daki ProductID'yi yakala ve property'e at
                product.ProductName = sqlDataReader["ProductName"].ToString();
                //diğerleri de aynı şekilde.
                product.UnitPrice = Convert.ToDecimal(sqlDataReader["UnitPrice"]);
                product.PhotoPath = sqlDataReader["PhotoPath"].ToString();
                product.Notes = sqlDataReader["Notes"].ToString();

                //doldurulan ürünleri listeye ekle.
                products.Add(product);

            }
            return products;
        }

    }
}
