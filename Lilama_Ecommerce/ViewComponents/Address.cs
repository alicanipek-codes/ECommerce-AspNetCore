using Microsoft.AspNetCore.Mvc;
using Lilama_Ecommerce.Models.MVVM;

namespace Lilama_Ecommerce.ViewComponents
{
    public class Address:ViewComponent
    {

        iakademi46Context context = new iakademi46Context();

        public string Invoke()
        {
            string? address = context.Settings?.FirstOrDefault(s => s.SettingID == 1)?.Address;
            //tablonun kaydı döndüğünde yani adresi bastığımızda bu şekilde oldu

            return $"{address}";

        }
    }
}
