

namespace Ado.net
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("WELCOME");
            DataAccess da = new DataAccess();
            string connectionString = "Data Source=srv2\\pupils;Initial Catalog=shop_215899980;Integrated Security=True;Trust Server Certificate=True";
            //da.InsertCategories(connectionString);
            da.InsertProducts(connectionString);
            da.readData(connectionString);
        }
    }
}
