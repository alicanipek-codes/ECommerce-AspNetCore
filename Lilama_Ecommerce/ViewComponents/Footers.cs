using Microsoft.AspNetCore.Mvc;
using Lilama_Ecommerce.Models.MVVM;

namespace Lilama_Ecommerce.ViewComponents
{
    public class Footers:ViewComponent
    {
        iakademi46Context context = new iakademi46Context();

        public IViewComponentResult Invoke()        //componentlerde ıviewcomponentresult tipinde olur
        {
            List<Supplier>? suppliers = context.Suppliers?.Where(c => c.Active == true).ToList();
            //list tipinde active olanları getir. suppliers döndür

            return View(suppliers);
        }

    }
}
