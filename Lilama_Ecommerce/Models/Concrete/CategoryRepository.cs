using Microsoft.EntityFrameworkCore;
using Lilama_Ecommerce.Models.MVVM;

namespace Lilama_Ecommerce.Models.Concrete
{
    public class CategoryRepository
    {
        iakademi46Context context = new iakademi46Context();

      
        public List<Category> Get(string Value)         //string value değeri gönderdim.
        {
            List<Category>? categories;     //return categories kızarmasın diye dışarı aldık.

            if (Value == "all")
            {
                //select * from categories (ado.net)   
                //entityframeworkcore -----tüm ana kategorileri getir demek

               categories = context.Categories?.ToList();
                //liste döndürecek(category) categories nesnesini tanımlayacak.  daha sonra context'ten categories çağırıp Tolist() edecek.
            }
            else
            {
               categories = context.Categories?.Where(c =>c.ParentID==0).ToList();
                //select * from categories where parentID=0 olanları getir demek yukarıdaki gibi core'da
            }
                return categories;

        }

        public bool Add(Category category)
        {
            try
            {
                category.Active = true;     //category deki aktif kolonu true gelsin
                context.Categories?.Add(category);          //context le categories tablosunu çağır. Add yap içine de category değişkenindeki değerleri bas.

                context.SaveChanges();              //değişiklikleri kaydet.

                return true;
            }
            catch (Exception)
            {

                return false;
            }

        }

        //Category category = categoryRepository.Get(id);
        public Category Get(int? id)
        {
            Category? category = context.Categories?.FirstOrDefault(c => c.CategoryID == id);

            return category;
        }

        public bool Update(Category category)
        {
            try
            {
                context.Categories?.Update(category);       //context ile categories tablosuna ulaş ve category değerlerini update et

                context.SaveChanges();          //değişiklikleri kaydet

                return true;
            }
            catch (Exception)
            {

                return false;
            }
        }

        public bool Delete(int id)
        {
            //burada yapmak istediğim alt kategori varsa silme işlemini yapma aktifini pasif yap.
            //ana kategori sildiğinde de altındaki tüm kategoriler pasif olsun işlemi.
            try
            {
                Category category = context.Categories.FirstOrDefault(c => c.CategoryID==id);
                category.Active = false;

                //şimdi alt kategorileri yakalayalım.
                List<Category> categoryList = context.Categories.Where(c => c.ParentID == id).ToList();     //alt kategoriler için listeyi yakala id'ye eşit olanları bul.

                foreach (var item in categoryList)          //categoryList'te kaç tane var foreach le dön.
                {
                    item.Active = false;                    //döndüklerini itemla active olanları pasif yap
                }

                context.SaveChanges();      //değişiklikleri kaydet.

                return true;
            }
            catch (Exception)
            {

                throw;
            }
        }


        //select top 5 * from Products order by UnitPrice desc

        //ado.net te sıralama yukarıdaki gibiydi. diyelim ki biz en çok satış yapılan ürünleri getirmek istiyoruz. o zaman .net core da yazılışı da bu şekilde olacak. altına da foreach ile dönücez.
        public List<Order> Satıslar()
        {
            List<Order>? orders = context.Orders?.OrderByDescending(p => p.Quantity).ToList();

            return orders;
        }
        //masaüstünde tasarım öğrenmek istiyorsan. devexpress öğrenebilirsin.




        //Category category = categoryRepository.Details(id); bunun metodunu yaz.
        public async Task<Category> Details(int id)         //categorypage'in details metodu
        {
            Category? category;

          
            category = await context.Categories?.FirstOrDefaultAsync(c => c.CategoryID == id); //categoryıd   var mı yok mu diye yakala. id yi categoryid ye eşleştir

            return category;
            
            
           

            //return await context.Categories?.FirstOrDefaultAsync(c => c.CategoryID == id);
        }
    }
}

 