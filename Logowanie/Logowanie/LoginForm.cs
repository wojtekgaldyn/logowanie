using System.Net.Http;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Logowanie
{
    public partial class LoginForm : Form
    {
        private Session session;
        private ApiClient apiClient;
        public LoginForm()
        {
            InitializeComponent();
            apiClient = new ApiClient(null);
        }
        private async void materialButtonLogowanie_Click(object sender, EventArgs e)
        {
            string email = TextBoxEmail.Text;
            string password = TextBoxHaslo.Text;

            try
            {
                LoginResponse loginResponse = await apiClient.LoginProfile(email, password);
                string token = loginResponse.Token;
                DateTime expiresAt = loginResponse.ExpiresAt;
                session = new Session(token, expiresAt);
                using var profilForm = new ProfilForm(session);
                this.Hide();
                try
                {
                    profilForm.ShowDialog(this);
                }
                finally
                {
                    this.Show();
                    this.Activate();
                }
            }

            catch (ApiException ex)
            {
                ApiErrorHandler.Show(ex, ApiOperation.Login);
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show("Błąd połączenia: " + ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nieoczekiwany błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonRejestracja_Click_1(object sender, EventArgs e)
        {
            string email = textBoxEmailRejestracja.Text.Trim();
            string haslo = textBoxHasloRejestracja.Text;
            string nazwa = textBoxNazwaRejestracja.Text.Trim();

            if (email == "" || haslo == "" || nazwa == "")
            {
                MessageBox.Show("Wypełnij wszystkie pola.");
                return;
            }
            try
            {
                await apiClient.Register(email, haslo, nazwa);
                MessageBox.Show("Konto zostało utworzone! Możesz się teraz zalogować.","Rejestracja",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Show(ex, ApiOperation.Register);
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show("Błąd połączenia: " + ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nieoczekiwany błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
