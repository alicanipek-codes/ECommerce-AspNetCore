using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lilama_Ecommerce.Models.MVVM
{
    public class Vw_MyOrder
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]              //sıralı gitmesi için
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public string? OrderGroupGUID { get; set; }
        public int UserID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public string? ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public string? PhotoPath { get; set; }

    }
}
