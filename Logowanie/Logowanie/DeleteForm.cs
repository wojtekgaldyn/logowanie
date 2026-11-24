using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace Logowanie
{
    public partial class DeleteForm : Form
    {
        private Session session;
        ApiClient api;
        public DeleteForm(Session session)
        {
            InitializeComponent();
            this.session = session;
            this.api = new ApiClient(session.Token);
            if (session.IsExpired)
            {
                MessageBox.Show("Twoja sesja wygasła. Zaloguj się ponownie.");
                this.Close();
                return;
            }
        }
        private async void usunProfilButton_Click(object sender, EventArgs e)
        {
            string password = usunTextBox.Text;
            try
            {
                await api.DeleteProfile(password);
                MessageBox.Show("Konto zostało usunięte.");
                this.Close();
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "Błąd usuwania konta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show("Błąd połączenia: " + ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,"Nieoczekiwany błąd",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void wrocButton_Click(object sender, EventArgs e)
        {
            var profilForm = new ProfilForm(session);
            this.Close();
            profilForm.ShowDialog();
            this.Show();
        }
    }
}
