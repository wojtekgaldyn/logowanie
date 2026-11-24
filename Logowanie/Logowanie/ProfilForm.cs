using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Net;
using System.Net.Http;
using System.Windows.Forms;
namespace Logowanie
{
    public partial class ProfilForm : Form
    {
        private ApiClient api;
        private Session session;
        public ProfilForm(Session session)
        {
            InitializeComponent();
            this.session = session;
            api = new ApiClient(session.Token);
            if (session.IsExpired)
            {
                MessageBox.Show("Twoja sesja wygasła. Zaloguj się ponownie.");
                this.Close();
                return;
            }
        }
        private async void ProfilForm_Load(object sender, EventArgs e)
        {
            try
            {
                User uzytkownik = await api.DownloadProfile();
                materialListView1.Columns.Clear();
                materialListView1.Items.Clear();
                materialListView1.Columns.Add("", 200, HorizontalAlignment.Left);
                materialListView1.Columns.Add("", 500, HorizontalAlignment.Left);
                ListViewItem row1 = new ListViewItem("Email:");
                row1.SubItems.Add(uzytkownik.email);
                ListViewItem row2 = new ListViewItem("Nazwa uzytkownika:");
                row2.SubItems.Add(uzytkownik.displayName);
                ListViewItem row3 = new ListViewItem("Bio:");
                row3.SubItems.Add(uzytkownik.bio);
                materialListView1.Items.AddRange(new ListViewItem[] { row1, row2, row3 });
            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == HttpStatusCode.Unauthorized)
                {
                    MessageBox.Show("Twoja sesja wygasła. Zaloguj się ponownie.");
                }
                else if (ex.StatusCode == HttpStatusCode.InternalServerError)
                {
                    MessageBox.Show("Serwer ma obecnie problemy.");
                }
                else
                {
                    MessageBox.Show("Błąd API: " + ex.Message);
                }
            }
            catch (HttpRequestException)
            {
                MessageBox.Show("Brak połączenia z serwerem.", "Błąd połączenia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nieoczekiwany błąd:\n" + ex.Message,"Błąd ładowania profilu");
            }
        }


        private void buttonEdytuj_Click(object sender, EventArgs e)
        {
            EditForm editForm = new EditForm(session);
            this.Close();
            editForm.ShowDialog();
            this.Show();
        }

        private async void buttonWyloguj_Click_1(object sender, EventArgs e)
        {
            using HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(ApiClient.AuthScheme, session.Token);

            try
            {
                HttpResponseMessage apiResponse = await client.PostAsync($"{ApiClient.BaseUrl}/api/auth/logout", null);
                string result = await apiResponse.Content.ReadAsStringAsync();
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception("Nie udało się wylogować: " + result);
                }
                else
                {
                    MessageBox.Show("Wylogowano pomyślnie.");
                    this.Close();
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show("Błąd: " + ex.Message,"Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd wylogowania" + ex.Message,"Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void usunButton_Click(object sender, EventArgs e)
        {
            DeleteForm deleteForm = new DeleteForm(session);
            this.Close();
            deleteForm.ShowDialog();
            this.Show();
        }
    }
}
