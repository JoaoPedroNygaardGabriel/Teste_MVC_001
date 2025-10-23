using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Teste_MVC_001.Models;
using MySql.Data.MySqlClient;
using Microsoft.AspNetCore.Identity;

namespace Teste_MVC_001.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
       
        public IActionResult Privacy()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
            
        }
        [HttpPost]
        public IActionResult Cadastrar(string usuario, string senha)
        {
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(senha))
            {
                ViewData["Message"] = "O nome do usuário e a senha não podem estar vazios";
                return View();
            }
                      string connectionString = "Server=localhost;Database=cad_login;Uid=root;Pwd=123456";
                      string query = "INSERT INTO login (Usuario, Senha) VALUES (@Usuario, @Senha);";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@Usuario", usuario);
                command.Parameters.AddWithValue("@Senha", senha);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "Usuário cadastrado com sucesso!"
                    : "Ocorreu um erro e o usuário não foi cadastrado.";
                
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"Erro de banco de dados: {  ex.Message }";
            }
            return View();
        }
        public IActionResult Editar()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Editar(string senha, string usuario, int id)
        {
            if (string.IsNullOrEmpty(usuario)|| string.IsNullOrEmpty(senha))
            {
                ViewData["Messagem"] = "Nome do usuário e a senha não pode ser nulo";
                return View();         
            }
            string connectionString = "Server=localhost;Database=cad_login;Uid=root;Pwd=123456;";
            string query = "UPDATE login SET usuario = @Usuario, senha = @Senha WHERE id = @Id";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@Usuario", usuario);
                command.Parameters.AddWithValue("@Senha", senha);
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();
                ViewData["Message"] = linhasAfetadas > 0
                    ? "Usuário alterado com sucesso!"
                    : "Ocorreu um erro e o usuário não foi alterado.";

            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"Erro de banco de dados: {ex.Message}";
            }
            return View();
        }
        public IActionResult Excluir()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Excluir(int Id, string senha, string usuario)
        {
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(senha))
            {
                ViewData["Message"] = "O nome de usuário e a senha não podem estar vazios";
                return View();
            }
            string connectionString = "Server=localhost;Database=cad_login;Uid=root;Pwd=123456";
            string query = "DELETE FROM login WHERE id = @Id AND usuario = @usuario AND senha = @senha;";
            try
            {
                using var connection = new MySqlConnection( connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@Id", Id);
                command.Parameters.AddWithValue("@usuario", usuario);
                command.Parameters.AddWithValue("@Senha", senha);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();
                ViewData["Message"] = linhasAfetadas > 0
                    ? "Usuário deletado com sucesso!"
                    : "Ocorreu um erro e o usuário não foi deletado🩻.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"Erro de banco de dados: {ex.Message}";
            }
            return View();
        }
        public IActionResult Listar()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Listar(int Id)
        {
            {
                string connectionString = "Server=localhost;Database=cad_login;Uid=root;Pwd=123456";
                string query = "Select * From login Where id = @Id";

                try
                {
                    using var connection = new MySqlConnection(connectionString);
                    using var command = new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@Id", Id);
                    connection.Open();

                    using var reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        ViewData["Message"] = "Usuário encontrado!";
                        ViewData["UsuarioEncontrado"] = reader["usuario"].ToString();
                        ViewData["SenhaEncontrado"] = reader["senha"].ToString();
                    }
                    else
                    {
                        ViewData["Message"] = "Usuário não encontrado!";
                    }

                }
                catch (MySqlException ex)
                {
                    ViewData["Message"] = $"Erro de banco de dados: {ex.Message}";
                }
                return View();
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
