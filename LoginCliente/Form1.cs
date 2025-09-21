using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;


namespace LoginCliente
{
    public partial class Form1 : Form
    {
        //username: admin, password: Admin123!
        // Cambiar esta URL por la HTTPS del servicio (ver Propiedades del proyecto Web API → SSL URL)
        private static readonly HttpClient http = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:44339/") // <-- REEMPLAZAR
        };
        public Form1()
        {
            InitializeComponent();
        }
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            await DoLoginAsync();
        }
        private async Task DoLoginAsync()
        {
            btnLogin.Enabled = false;
            lblEstado.Text = "Conectando...";

            try
            {
                var payload = new { Username = txtUser.Text.Trim(), Password = txtPass.Text };
                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var resp = await http.PostAsync("api/auth/login", content);
                var body = await resp.Content.ReadAsStringAsync();

                var data = JsonConvert.DeserializeObject<LoginResponse>(body);
                lblEstado.Text = data?.Message ?? "Error";
            }
            catch (Exception)
            {
                lblEstado.Text = "Error de conexión";
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

    
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
    public class LoginResponse
    {
        public bool IsValid { get; set; }
        public string Message { get; set; } = "";
    }
}
