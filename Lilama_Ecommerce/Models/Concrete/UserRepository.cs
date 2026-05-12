
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Net;
using System.Net.Mail;
using System.Text;
using Lilama_Ecommerce.Models.MVVM;

namespace Lilama_Ecommerce.Models.Concrete
{

    public class UserRepository
    {
        //kalıtsallık aldığımız değişken context tanımlayalım 
        iakademi46Context context = new iakademi46Context();

            //ORM=ado.net ile insert,update,delete,select yapıyorduk
        //bunu da select * from Users where Email="alican@gmail.com" diye kontrol ediyorduk

        //ORM=entityframeworkcore ile FirstOrDefault metodu ile yapıyoruz.

        public bool LoginControl(string Email)     //mail kontrol metodu aynı olan maillere bakıcak.
        {
            //lambda expression
            User result = context.Users?.FirstOrDefault(u => u.Email == Email);
            if (result == null)
            {
                return false;       //result null'a eşitse false döndürsün
            }
            else
            {
                return true;        //null'a eşit değilse true döndürsün.
            }
        }

        public bool Add(User user)
        {
            try
            {
                user.Active = true;

                context.Users?.Add(user);       //yukarıdaki context'ten Users tablosuna Add yap (user) parametresinin içindekileri.

                context.SaveChanges();          //contextteki değişiklikleri kaydet
                return true;
            }
            catch (Exception)
            {

                return false;
            }
        }

        //string answer = userRepository.LoginControl(user); buna bakarak metod yazalım.

        public string LoginControl(User user)
        {
            User? usr = context.Users?.FirstOrDefault(u => u.Email == user.Email && u.Password == user.Password);

            if (usr ==null)
            {
                //login/şifre yanlış

                return "error";
            }
            else
            {
                //login ve şifre doğru
                if (usr.IsAdmin)             //if (usr.IsAdmin == true)
                {
                    return usr.NameSurname;
                }
                else
                {
                    return usr.Email;
                }
            }
        }


       // User? user = UserRepository.Get(HttpContext.Session.GetString("Email")); buna metod yazalım

        public static User Get(string Email)        //ödeme sayfasında kullanılan Get metodu. burada kişinin oturumu var mı yok mu diye bakıyor. email ile eşleştiriyor.
        {

            using (iakademi46Context context = new iakademi46Context())
            {
                User? user = context.Users.FirstOrDefault(u => u.Email == Email);   //users tablosunda gelen email diğer email ile eşleşiyor mu diye bakıyor

                return user;

            }


        }

        //mail gönderen metod-smtpclient ile  29.03.2026 dakika 35:00ten itibaren bunu yap.
        public static void Send_Email(string OrderGroupGUID)
        {
            SmtpClient client = new SmtpClient("Host - 192.168.35.123");

            client.UseDefaultCredentials = false;
            client.Credentials = new NetworkCredential("user - sedat", "pass - 123.");
            MailMessage mailMessage = new MailMessage();
            mailMessage.From = new MailAddress("emailfrom - iakademi");
            mailMessage.To.Add("recipient@gmail.com");
            mailMessage.Body = "body";
            mailMessage.Subject = "subject";
            client.Send(mailMessage);
        }



    }
}
