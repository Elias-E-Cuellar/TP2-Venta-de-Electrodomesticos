using MySql.Data.MySqlClient;
 
namespace tienda
{
    public static class DB
    {
        private const string ConnectionString =
            "Server=localhost;Database=ElectroHogar;Uid=root;Pwd=T34arMI66;";
 
        public static MySqlConnection ObtenerConexion()
        {
            var conn = new MySqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}
 
