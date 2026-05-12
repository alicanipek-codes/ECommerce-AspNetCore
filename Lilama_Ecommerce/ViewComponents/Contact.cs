using Microsoft.AspNetCore.Mvc;
using Lilama_Ecommerce.Models.MVVM;

namespace Lilama_Ecommerce.ViewComponents
{
    public class Contact:ViewComponent
    {

        public IViewComponentResult Invoke()
        {
            iakademi46Context context = new iakademi46Context();


            Setting? setting = context.Settings?.FirstOrDefault(s => s.SettingID == 1); //foooterda liste değil de kayıt döndüğümde bu şekilde getiriyorum. setting tipinde setting

            return View(setting);

        }
    }
}
