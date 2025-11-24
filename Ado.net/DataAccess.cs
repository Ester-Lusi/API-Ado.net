using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace Ado.net
{
    class DataAccess
    {
        public int InsertCategories(string conectionString)
        {
            string categoryName = "";
            int rowsAffected = 0;
            string queryCat = "INSERT INTO Categories(Category_name)"
                + "VALUES(@Category_name)";


            string continueEnter = "y";
            while (continueEnter=="y")
            {
                Console.WriteLine("insert category name");
                categoryName = Console.ReadLine();
                using (SqlConnection cn = new SqlConnection(conectionString))
                using (SqlCommand cmd = new SqlCommand(queryCat, cn))
                {
                                        cn.Open();
                    cmd.Parameters.Add("@Category_name", SqlDbType.VarChar, 100).Value = categoryName;
                    rowsAffected += cmd.ExecuteNonQuery();
                    cn.Close();
                }
                Console.WriteLine("would you like to continue? y/n");
                continueEnter = Console.ReadLine();
            }
            return rowsAffected;
        }

        public int InsertProducts(string conectionString)
        {
            string? name="", discription="",  url="";
            int categoryId=0, rowsAffected = 0, price=0;
            string queryPro = "INSERT INTO Products(Product_name, Product_discription,Product_price,Product_img_url)"
                + "VALUES(@Product_name,@Product_discription,@Product_price,@Product_img_url)";


            string continueEnter = "y";
            while (continueEnter == "y")
            {
                Console.WriteLine("insert product name");
                name = Console.ReadLine();
                Console.WriteLine("insert product category - num");
                categoryId = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("insert product discription");
                discription = Console.ReadLine();
                Console.WriteLine("insert product price");
                price = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("insert product picture-url");
                url = Console.ReadLine();

                using (SqlConnection cn = new SqlConnection(conectionString))
                using (SqlCommand cmd = new SqlCommand(queryPro, cn))
                {
                    cn.Open();
                    cmd.Parameters.Add("@Category_id", SqlDbType.Int, 100).Value = categoryId;
                    cmd.Parameters.Add("@Product_name", SqlDbType.VarChar, 100).Value = name;
                    cmd.Parameters.Add("@Product_discription", SqlDbType.VarChar, 100).Value = discription;
                    cmd.Parameters.Add("@Product_price", SqlDbType.Money).Value = price;
                    cmd.Parameters.Add("@Product_img_url", SqlDbType.VarChar, 100).Value = url;
                        rowsAffected += cmd.ExecuteNonQuery();
                    cn.Close();
                }
                Console.WriteLine("would you like to continue? y/n");
                continueEnter = Console.ReadLine();
            }
            return rowsAffected;
        }
        internal void readData(string connectionString)
        {
            string queryString = "select * from Products_tbl";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(queryString, connection);
                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        Console.WriteLine("\t{0}\t{1}\t{2}\t{3}\t{4}\t{5}",
                            reader[0], reader[1], reader[2], reader[3], reader[4], reader[5]);
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.ReadLine();
            }
        }

    }
}
