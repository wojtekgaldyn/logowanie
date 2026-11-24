using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Net.Http.Headers;
using System.Reflection.Emit;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Logowanie
{
    public partial class EditForm : Form
    {
        private Session session;
        private ApiClient api;
        public EditForm(Session session)
        {
            InitializeComponent();
            this.session = session;
            api = new ApiClient(session.Token);
        }

        private async void EdytujForm_Load(object sender, EventArgs e)
        {
            try
            {
                User user = await api.DownloadProfile();
                labelAktualnaNazwa.Text = user.displayName;
                labelAktualneBio.Text = user.bio;
            }
            catch (ApiException ex)
{
                ApiErrorHandler.Show(ex, ApiOperation.DownloadProfile);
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

        private async void buttonEdytujBio_Click(object sender, EventArgs e)
        {
            try
            {
                User user = await api.EditProfile("bio", textBoxBio.Text);
                labelAktualneBio.Text = user.bio;
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Show(ex, ApiOperation.EditProfile);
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

        private async void buttonEdytujNazwe_Click(object sender, EventArgs e)
        {
            try
            {
                User user = await api.EditProfile("displayName", textBoxNazwa.Text);
                labelAktualnaNazwa.Text = user.displayName;
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Show(ex, ApiOperation.EditProfile);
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

        private void butonPowrot_Click(object sender, EventArgs e)
        {
            var profilForm = new ProfilForm(session);
            this.Close();
            profilForm.ShowDialog();
            this.Show();
        }
    }
}
