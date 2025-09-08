using ASP_DATA_BASE.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace ASP_DATA_BASE.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private SqlConnection connect = new("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\2\\source\\repos\\ASP-DATA-BASE\\DataBase\\Database1.mdf;Integrated Security=True");

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            connect.Open();
            return View();
        }
        [HttpPost]
        public ActionResult Register(UsersModel usersModel) 
        {
            SqlCommand command = new(
                $"insert into [Users] (Email, Password, Data)" +
                $"values (@email, @password, @data)",
                connect
                );
            command.Parameters.AddWithValue("email", usersModel.Email);
            command.Parameters.AddWithValue("password", usersModel.Password);
            command.Parameters.AddWithValue("data", DateTime.Now.ToString());
            command.ExecuteNonQuery();
            return View("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Table()
        {
            SqlCommand command = new(
                $"select * from Users", 
                connect
                );
            SqlDataReader reader = command.ExecuteReader();

            List<UsersModel> listUsers = new();
            UsersModel usersModel = new UsersModel();

            while (reader.Read()) 
            {
                usersModel.Email = Convert.ToString(reader["Email"]);
                usersModel.Password = Convert.ToString(reader["Password"]);
                listUsers.Add(usersModel);
            }
            reader.Close();
            ViewBag.Item = listUsers;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
