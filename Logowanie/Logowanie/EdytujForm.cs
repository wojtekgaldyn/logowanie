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
    public partial class EdytujForm : Form
    {
        private string token;
        private KlientApi api;
        public EdytujForm(string token)
        {
            InitializeComponent();
            this.token = token;
            api = new KlientApi(token);
        }

        private async void EdytujForm_Load(object sender, EventArgs e)
        {
            Uzytkownik uzytkownik = await api.PobierzProfil();
            labelAktualnaNazwa.Text = uzytkownik.NazwaUzytkownika;
            labelAktualneBio.Text = uzytkownik.Bio;
        }

        private async void buttonEdytujBio_Click(object sender, EventArgs e)
        {
            Uzytkownik uzytkownik = await api.EditProfile("bio", textBoxBio.Text);
            labelAktualneBio.Text = uzytkownik.Bio;

        }

        private async void buttonEdytujNazwe_Click(object sender, EventArgs e)
        {
            Uzytkownik uzytkownik = await api.EditProfile("displayName", textBoxNazwa.Text);
            labelAktualnaNazwa.Text = uzytkownik.NazwaUzytkownika;
        }

        private void butonPowrot_Click(object sender, EventArgs e)
        {
            var profilForm = new ProfilForm(token);
            this.Close();
            profilForm.ShowDialog();
            this.Show();
        }
    }
}
