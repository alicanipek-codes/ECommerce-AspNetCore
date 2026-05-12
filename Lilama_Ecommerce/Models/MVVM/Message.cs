using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lilama_Ecommerce.Models.MVVM
{
    public class Message
    {

        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DisplayName("ID")]
        public int MessageID { get; set; }      //mesajın ID'sini tutayım. primarykey ve identity olsun

        public int UserID { get; set; }         //hangi kullanıcı mesaj atmış ona bakayım


        public string? Content { get; set; }    //mesajın içeriğine bakayım 
    }
}
