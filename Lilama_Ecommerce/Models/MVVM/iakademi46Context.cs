using Microsoft.EntityFrameworkCore;

namespace Lilama_Ecommerce.Models.MVVM
{
    public class iakademi46Context:DbContext
    {
        //dbcontext'ten aldığım metodun internal'ini kaldırdım ve virtual'ı override yaptm
        protected  override  void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");

            var configuration = builder.Build();
            optionsBuilder.UseSqlServer(configuration["ConnectionStrings:iakademi46Connection"]);
        }

        public DbSet<Category>? Categories { get; set; }     //property tanımlar gibi tanımlıyoruz. int çıkan yere DbSet<Category> demek Category class'ından al demek. Cateories'te tablonun adı olacak
        //bi de null olunca problem olmasın diye soru işareti atıyoruz.
        public DbSet<Comment>? Comments { get; set; }
        public DbSet<Order>? Orders { get; set; }
        public DbSet<Product>? Products { get; set; }
        public DbSet<Setting>? Settings { get; set; }
        public DbSet<Status>? Statuses { get; set; }
        public DbSet<Supplier>? Suppliers { get; set; }
        public DbSet<User>? Users { get; set; }
        public DbSet<Message>? Messages { get; set; }


        public DbSet<Sp_Search> Sp_Searches { get; set; }

        public DbSet<Vw_MyOrder> Vw_MyOrders { get; set; }      //siparişlerim için property


    }
}
