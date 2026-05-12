using Microsoft.AspNetCore.Mvc;
using Lilama_Ecommerce.Models.MVVM;

namespace Lilama_Ecommerce.ViewComponents
{
    public class Headers:ViewComponent
    {

        iakademi46Context context = new iakademi46Context();

        public IViewComponentResult Invoke()        //componentlerde ıviewcomponentresult tipinde olur
        {
            List<Category>? categories = context.Categories?.Where(c => c.Active==true).ToList();       
            //list tipinde active olanları getir. categories döndür

            return View(categories);
        }
    }
}
