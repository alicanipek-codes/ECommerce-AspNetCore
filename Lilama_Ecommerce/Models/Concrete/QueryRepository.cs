using Lilama_Ecommerce.Models.MVVM;

namespace Lilama_Ecommerce.Models.Concrete
{
    public class QueryRepository
    {

        iakademi46Context context = new iakademi46Context();

        public void Queries()
        {

            //sadece bir kayıt, bütün kolonların bilgisi

            Product? product = context.Products?.FirstOrDefault(p => p.ProductID == 4);

            //select * from products
            //burası tolist sorgusu olduğu için list döndürdük
            List<Product>? products = context.Products?.ToList();

            //select productname from products where productID=4
            string? productname = context.Products?.FirstOrDefault(p => p.ProductID == 4).ProductName;

            decimal? unitprice = context.Products?.FirstOrDefault(p => p.ProductID == 4).UnitPrice;
        }
    }
}
