using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lilama_Ecommerce.Models.MVVM
{
    public class Comment
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DisplayName("ID")]
        public int CommentID { get; set; }      //comment class'ında müşteri yorum yapacağı için önce yorum ID'sini tutayım. primary key ve identity yes olarak yapılmış.

        public int UserID { get; set; }         //hangi kullanıcı yorum yaptıysa diye bunun UserID'sini tutayım

        [DisplayName("ÜRÜN ADI")]
        public int ProductID { get; set; }      //hangi ürüne yorum yaptığını görebilmek için ürünID'sini kayıt altına alalım.

        // [StringLength(150,MinimumLength=10)]
        [Range(10, 150)]  //minimum = 10 , maximum = 150 karakter yorum yapılabilir
        [DisplayName("Yorum")]
        public string? Review { get; set; }         //burada da kullanıcının yorumu olsun min.10 max 150 şeklinde
        
    }
}
