using System.Net.Http;
using System.Net.Http.Json;

namespace HomeSettlement
{

    public partial class LoginForm : Form
    {
        private readonly HttpClient _httpClient;
        internal int userId;

        public LoginForm()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7010/");

            passwordTextBox.PasswordChar = '*';
        }
        public class LoginResponse
        {
            public int UserID { get; set; }
        }       
        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void loginButton_Click(object sender, EventArgs e)
        {
            var loginText = this.loginTextBox.Text;
            var passwordText = this.passwordTextBox.Text;

            if (string.IsNullOrEmpty(loginText) || string.IsNullOrEmpty(passwordText))
            {
                lblResult.Text = "Niepoprawny login lub hasło.";
                return;
            }


            try
            {
                var loginData = new { Username = loginText, Password = passwordText };

                HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/User/login", loginData);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

                    userId = result.UserID;
                    this.DialogResult = DialogResult.OK;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                {
                    lblResult.Text = "Niepoprawny login lub hasło.";
                }
                else
                {
                    lblResult.Text = $"Błąd połączenia z serwerem.";
                }
            }
            catch (Exception ex)
            {
                lblResult.Text = $"Błąd połączenia z serwerem.";
                //log?
            }

        }
    }
}
