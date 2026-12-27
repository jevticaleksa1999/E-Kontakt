using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using EKontakt.Models;
using EKontakt.Repositories;
using EKontakt.Services;

namespace EKontakt
{
    public partial class EKontakt : Form
    {
        private ContactRepository repository;
        private readonly ComboBox categoryFilter = new ComboBox();
        private bool ready;

        public EKontakt()
        {
            InitializeComponent();

            // Keep the original form layout. The separate filter avoids changing a
            // contact's category when the user only wants to filter the grid.
            var label = new Label { Text = "Filter kategorije", AutoSize = true, Location = new Point(488, 166) };
            categoryFilter.Location = new Point(655, 162);
            categoryFilter.Size = new Size(405, 24);
            categoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryFilter.SelectedIndexChanged += (sender, args) => RefreshContacts();
            Controls.Add(label);
            Controls.Add(categoryFilter);
            comboBox2Kategorija.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1Pol.DropDownStyle = ComboBoxStyle.DropDownList;
            textBoxPretraga.MaxLength = 200;
            textBox2Ime.MaxLength = 100;
            textBox3Prezime.MaxLength = 100;
            textBox4Broj.MaxLength = 32;
            textBox5Adresa.MaxLength = 255;
            dataGridListaKontakta.ReadOnly = true;
            dataGridListaKontakta.AllowUserToAddRows = false;
            dataGridListaKontakta.AllowUserToDeleteRows = false;
            dataGridListaKontakta.MultiSelect = false;
            dataGridListaKontakta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridListaKontakta.CellMouseClick += dataGridListaKontakta_RowHeaderMouseClick;
        }

        private void EKontakt_Load(object sender, EventArgs e)
        {
            TryDatabase(() =>
            {
                repository = ContactRepository.FromConfiguration();
                DataTable categories = repository.GetCategories();
                comboBox2Kategorija.Items.Clear();
                comboBox2Kategorija.DisplayMember = "NazivKategorije";
                comboBox2Kategorija.ValueMember = "IDKategorije";
                comboBox2Kategorija.DataSource = categories;
                DataTable filters = categories.Copy();
                DataRow all = filters.NewRow();
                all["IDKategorije"] = 0;
                all["NazivKategorije"] = "Sve kategorije";
                filters.Rows.InsertAt(all, 0);
                categoryFilter.DisplayMember = "NazivKategorije";
                categoryFilter.ValueMember = "IDKategorije";
                categoryFilter.DataSource = filters;
                categoryFilter.SelectedIndex = 0;
                ready = true;
                Clear();
                LoadContacts();
            });
        }

        private bool TryDatabase(Action action)
        {
            try { action(); return true; }
            catch (SqlException ex)
            {
                Trace.TraceError(ex.ToString());
                MessageBox.Show("Greška pri radu sa bazom. Proverite SQL Server i konfiguraciju konekcije.", "EKontakt", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (InvalidOperationException ex)
            {
                Trace.TraceError(ex.ToString());
                MessageBox.Show("Operacija nije dostupna. Proverite konfiguraciju aplikacije.", "EKontakt", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (System.Configuration.ConfigurationErrorsException ex)
            {
                Trace.TraceError(ex.ToString());
                MessageBox.Show("Proverite konfiguraciju baze u App.config.", "EKontakt", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (ArgumentException ex)
            {
                Trace.TraceError(ex.ToString());
                MessageBox.Show("Konfiguracija konekcije ili ulazni podaci nisu ispravni.", "EKontakt", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void LoadContacts()
        {
            int categoryId = categoryFilter.SelectedValue is int ? (int)categoryFilter.SelectedValue : 0;
            dataGridListaKontakta.DataSource = repository.GetContacts(textBoxPretraga.Text, categoryId > 0 ? (int?)categoryId : null);
            dataGridListaKontakta.Columns["IDKategorije"].Visible = false;
            dataGridListaKontakta.Columns["NazivKategorije"].HeaderText = "Kategorija";
            dataGridListaKontakta.ClearSelection();
        }

        private void RefreshContacts()
        {
            if (ready) TryDatabase(LoadContacts);
        }

        private Contact ReadForm()
        {
            int id;
            int.TryParse(textBox1IDKorisnika.Text, out id);
            return new Contact
            {
                Id = id,
                FirstName = textBox2Ime.Text.Trim(),
                LastName = textBox3Prezime.Text.Trim(),
                Phone = textBox4Broj.Text.Trim(),
                Address = textBox5Adresa.Text.Trim(),
                Gender = comboBox1Pol.Text.Trim(),
                CategoryId = comboBox2Kategorija.SelectedValue is int ? (int)comboBox2Kategorija.SelectedValue : 0
            };
        }

        private bool IsValid(Contact contact)
        {
            string error = ContactValidator.Validate(contact);
            if (error == null) return true;
            MessageBox.Show(error, "EKontakt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void CompleteOperation(Func<bool> operation, string success)
        {
            if (!ready) return;
            bool changed = false;
            if (!TryDatabase(() => changed = operation())) return;
            if (!changed)
            {
                MessageBox.Show("Kontakt nije pronađen ili promena nije sačuvana.");
                return;
            }
            Clear();
            RefreshContacts();
            MessageBox.Show(success);
        }

        private void button1Dodaj_Click(object sender, EventArgs e)
        {
            if (!ready) return;
            Contact contact = ReadForm();
            if (IsValid(contact)) CompleteOperation(() => repository.Insert(contact), "Kontakt uspešno unet.");
        }

        private void button2Ažuriraj_Click(object sender, EventArgs e)
        {
            if (!ready) return;
            Contact contact = ReadForm();
            if (contact.Id <= 0) { MessageBox.Show("Izaberite kontakt iz tabele."); return; }
            if (IsValid(contact)) CompleteOperation(() => repository.Update(contact), "Kontakt uspešno ažuriran.");
        }

        private void button3Izbriši_Click(object sender, EventArgs e)
        {
            if (!ready) return;
            int id;
            if (!int.TryParse(textBox1IDKorisnika.Text, out id) || id <= 0)
            { MessageBox.Show("Izaberite kontakt iz tabele."); return; }
            if (MessageBox.Show("Da li želite trajno da izbrišete ovaj kontakt?", "Potvrda", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                CompleteOperation(() => repository.Delete(id), "Kontakt uspešno izbrisan.");
        }

        private void dataGridListaKontakta_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (!ready || e.RowIndex < 0 || e.RowIndex >= dataGridListaKontakta.Rows.Count) return;
            var row = dataGridListaKontakta.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row == null) return;
            textBox1IDKorisnika.Text = Convert.ToString(row["IDKorisnika"]);
            textBox2Ime.Text = Convert.ToString(row["Ime"]);
            textBox3Prezime.Text = Convert.ToString(row["Prezime"]);
            textBox4Broj.Text = Convert.ToString(row["Broj"]);
            textBox5Adresa.Text = Convert.ToString(row["Adresa"]);
            comboBox1Pol.SelectedIndex = comboBox1Pol.FindStringExact(Convert.ToString(row["Pol"]).Trim());
            comboBox2Kategorija.SelectedValue = Convert.ToInt32(row["IDKategorije"]);
        }

        public void Clear()
        {
            textBox1IDKorisnika.Clear();
            textBox2Ime.Clear();
            textBox3Prezime.Clear();
            textBox4Broj.Clear();
            textBox5Adresa.Clear();
            comboBox1Pol.SelectedIndex = -1;
            comboBox2Kategorija.SelectedIndex = -1;
            dataGridListaKontakta.ClearSelection();
        }

        private void button4Očisti_Click(object sender, EventArgs e) { Clear(); }
        private void textBoxPretraga_TextChanged(object sender, EventArgs e) { RefreshContacts(); }
        private void pictureBox2Izlaz_Click(object sender, EventArgs e) { Close(); }
        private void label1IDKorisnika_Click(object sender, EventArgs e) { }
        private void label7Pretraga_Click(object sender, EventArgs e) { }
    }
}
