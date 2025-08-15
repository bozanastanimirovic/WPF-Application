using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Data;
using System.Data.SqlClient;

namespace GalerijaSlika.Forme
{
    /// <summary>
    /// Interaction logic for Posetilac.xaml
    /// </summary>
    public partial class FrmPosetilac : Window
    {
        SqlConnection konekcija = new SqlConnection();
        Konekcija kon = new Konekcija();
        private bool azuriraj;
        private DataRowView red;

        public FrmPosetilac()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            txtImePosetioca.Focus();
        }

        public FrmPosetilac(bool azuriraj, DataRowView red)
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            txtImePosetioca.Focus();
            this.azuriraj = azuriraj;
            this.red = red;
        }

        private void btnSacuvaj_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                konekcija.Open();
                SqlCommand cmd = new SqlCommand
                {
                    Connection = konekcija
                };
                DateTime date = (DateTime)dpDatumRodjenja.SelectedDate;
                string datum = date.ToString("yyyy-MM-dd");
                cmd.Parameters.Add("@ime", SqlDbType.NVarChar).Value = txtImePosetioca.Text;
                cmd.Parameters.Add("@prezime", SqlDbType.NVarChar).Value = txtPrezimePosetioca.Text;
                cmd.Parameters.Add("@datumRodjenja", SqlDbType.DateTime).Value = datum;
                cmd.Parameters.Add("@student", SqlDbType.Bit).Value = cbxStudent.IsChecked;
                cmd.Parameters.Add("@adresa", SqlDbType.NVarChar).Value = txtAdresaPosetioca.Text;
                if (azuriraj)
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"Update tblPosetilac
                                        set Ime = @ime, Prezime = @prezime, DatumRodjenja = @datumRodjenja,
                                        Student = @student, Adresa = @adresa
                                        where PosetilacID = @id";
                    red = null;
                }
                else
                {
                    cmd.CommandText = @"Insert into tblPosetilac(Ime, Prezime, DatumRodjenja, Student, Adresa)
                                    values (@ime, @prezime, @datumRodjenja, @student, @adresa)";
                }
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                this.Close();
            }
            catch (SqlException)
            {
                MessageBox.Show("Unos određenih vrednosti nije validan!", "Greska!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show("Odaberite datum!", "Greska!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (FormatException)
            {
                MessageBox.Show("Nespešna konverzija podataka!", "Greska!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if (konekcija != null)
                {
                    konekcija.Close();
                }
            }
        }

        private void btnOtkazi_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
