using Microsoft.Data.SqlClient;

namespace Lilama_Ecommerce.Models.MVVM
{
    public class Connection
    {

        public static SqlConnection ServerConnect
        {
            //TrustServerCertificate=True;

            //detaylı aramayı veritabanına ado.net ile bağladık.
            get
            {

                SqlConnection sqlCon = new SqlConnection("Server=ALICAN\\SQLEXPRESS;Database=TEKRARCore_ProjeDB;Trusted_Connection=True;TrustServerCertificate=True;");

                return sqlCon;
            }

        }
    }
}
