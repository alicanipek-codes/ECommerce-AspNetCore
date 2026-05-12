using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Lilama_Ecommerce.Models.MVVM;

namespace Lilama_Ecommerce.Models.Concrete
{
    public class SupplierRepository
    {
        iakademi46Context context = new iakademi46Context();

        public List<Supplier> Get()         //listeleme yapması için Get() metodunu yazdı.
        {
            List<Supplier>? suppliers = context.Suppliers?.ToList();        //List tipinde supplier'ı al. context ile supplier tablosuna ulaş ve tolist ile ekrana bas. return suppliers yap.

            return suppliers;
        }

        public bool Add(Supplier supplier)
        {
            try
            {
               
                context.Suppliers?.Add(supplier);          //context le Suppliers tablosunu çağır. Add yap içine de supplier değişkenindeki değerleri bas.

                context.SaveChanges();              //değişiklikleri kaydet.

                return true;
            }
            catch (Exception)
            {

                return false;
            }

        }

        //Supplier supplier = supplierRepository.Get(id);
        public Supplier Get(int? id)
        {
            Supplier? supplier = context.Suppliers?.FirstOrDefault(c => c.SupplierID == id);

            return supplier;
        }

        public bool Update(Supplier supplier)
        {
            try
            {
                context.Suppliers?.Update(supplier);       //context ile Suppliers tablosuna ulaş ve supplier değerlerini update et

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
            
            try
            {
                Supplier? supplier = context.Suppliers?.FirstOrDefault(c => c.SupplierID == id);
                supplier.Active = false;

                context.SaveChanges();      

                return true;
            }
            catch (Exception)
            {

                return false;
            }

        }


        //Supplier supplier = supplierRepository.Details(id);
        public async Task<Supplier> Details(int id)
        {
            return await context.Suppliers?.FirstOrDefaultAsync(s => s.SupplierID == id);

        }


    }
}
