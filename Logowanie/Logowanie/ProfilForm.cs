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
                DialogResult = DialogResult.Abort;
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


        private void buttonEdytuj_Click(object sender, EventArgs e)
        {
            using var editForm = new EditForm(session);
            Hide();
            try
            {
                editForm.ShowDialog(this);
            }
            finally
            {
                Show();
                Activate();
            }

            ProfilForm_Load(this, EventArgs.Empty);
        }

        private async void buttonWyloguj_Click_1(object sender, EventArgs e)
        {
            try
            {
                await api.LogoutProfile();
                DialogResult = DialogResult.OK;
            }
            catch (ApiException ex)
            {
                ApiErrorHandler.Show(ex, ApiOperation.DownloadProfile);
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
            using var deleteForm = new DeleteForm(session);
            Hide();
            DialogResult result;
            try
            {
                result = deleteForm.ShowDialog(this);
            }
            finally
            {
                Show();
                Activate();
            }

            if (result == DialogResult.OK)
            {
                DialogResult = DialogResult.Abort;
            }
        }
    }
}
