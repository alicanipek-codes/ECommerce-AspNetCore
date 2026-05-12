using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lilama_Ecommerce.Models.MVVM
{
    public class Order
    {

        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DisplayName("ID")]
        public int OrderID { get; set; }    //siparişin ID si oalcak burada

        public DateTime OrderDate { get; set; }         //siparişin tarihi olacak ama bu otomatik olacak.

        [StringLength(30)]
        public string? OrderGroupGUID { get; set; }     //sipariş numaraları da datetime.now yapıcaz. O da bize o tarihe ait sipariş numarası verecek.2001202616113623 gibi bir sipariş no'su


        [DisplayName("KULLANICI ADI")]          
        public int UserID { get; set; }             //siparişi alırken hangi kullanıcı sipariş vermiş onun kaydını tutayım

        [DisplayName("Ürün AdıÜRÜN ADI")]
        public int ProductID { get; set; }      //ürünID sini tutayım

        [DisplayName("ADET")]
        public int Quantity { get; set; }       //ürün adetlerini tutsun bana
    }
}
