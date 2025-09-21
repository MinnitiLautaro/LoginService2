using System.Web.Http;
using AuthService.Data;
using AuthService.Models;
using AuthService.Security;

namespace AuthService.Controllers
{
    [RoutePrefix("api/auth")]    
    public class AuthController :ApiController
    {
        private readonly UsuarioRepo _repo = new UsuarioRepo();

        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login([FromBody] LoginRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrEmpty(req.Password))
                return Ok(new LoginResponse { IsValid = false, Message = "Usuario o contraseña incorrectos" });

            var user = _repo.GetByUsername(req.Username.Trim());
            if (user == null || !user.Activo)
                return Ok(new LoginResponse { IsValid = false, Message = "Usuario o contraseña incorrectos" });

            var ok = PasswordHasher.Verify(req.Password, user.Salt, user.Iterations, user.PasswordHash);
            return Ok(new LoginResponse
            {
                IsValid = ok,
                Message = ok ? "bienvenido al sitio" : "Usuario o contraseña incorrectos"
            });
        }
    }
}