using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ИС_Raffine.Classes
{
    /// <summary>
    /// Глобальные величины проекта
    /// </summary>
    internal class Helper
    {
        //Строка подключения к БД
        //public static string ConnectionString = "Data Source=localhost;Initial Catalog=DBRaffine;Integrated Security=True";
        public static string ConnectionString = "Server=DESKTOP-D08RGSP\\SQLEXPRESS;User=DESKTOP-D08RGSP\\kalas;database=DBRaffine;Integrated Security=True";
        //Объект подключения к БД
        public static SqlConnection Connection = null;
        //Объект команды Sql-запроса
        public static SqlCommand Command = null;

        public static int CurrentEmployeeId;
        public static string CurrentRole = "";
    }
}
