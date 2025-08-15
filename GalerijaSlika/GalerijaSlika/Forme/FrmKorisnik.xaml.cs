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
    /// Interaction logic for Korisnik.xaml
    /// </summary>
    public partial class FrmKorisnik : Window
    {
        SqlConnection konekcija = new SqlConnection();
        Konekcija kon = new Konekcija();
        private bool azuriraj;
        private DataRowView red;

        public FrmKorisnik()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            txtImeKorisnika.Focus();
        }

        public FrmKorisnik(bool azuriraj, DataRowView red)
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            txtImeKorisnika.Focus();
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
                DateTime date = (DateTime)dpDatumRodjenjaKorisnika.SelectedDate;
                string datum = date.ToString("yyyy-MM-dd");
                cmd.Parameters.Add("@imeKorisnika", System.Data.SqlDbType.NVarChar).Value = txtImeKorisnika.Text;
                cmd.Parameters.Add("@prezimeKorisnika", System.Data.SqlDbType.NVarChar).Value = txtPrezimeKorisnika.Text;
                cmd.Parameters.Add("@datumRodjenjaKorisnika", System.Data.SqlDbType.DateTime).Value = datum;
                cmd.Parameters.Add("@adresaKorisnika", System.Data.SqlDbType.NVarChar).Value = txtAdresaKorisnika.Text;
                cmd.Parameters.Add("@korisnickoIme", System.Data.SqlDbType.NVarChar).Value = txtKorisnickoIme.Text;
                cmd.Parameters.Add("@lozinka", System.Data.SqlDbType.NVarChar).Value = txtLozinka.Text;
                if (azuriraj)
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"update tblKorisnik
                                        set ImeKorisnika = @imeKorisnika, PrezimeKorisnika = @prezimeKorisnika, DatumRodjenjaKorisnika = @datumRodjenjaKorisnika,
                                        AdresaKorisnika=@adresaKorisnika, KorisnickoIme = @korisnickoIme, Lozinka = @lozinka
                                        where KorisnikID = @id";
                    red = null;
                }
                else
                {
                    cmd.CommandText = @"Insert into tblKorisnik(ImeKorisnika, PrezimeKorisnika, DatumRodjenjaKorisnika, AdresaKorisnika,
                                     KorisnickoIme, Lozinka)
                                    values(@imeKorisnika, @prezimeKorisnika, @datumRodjenjaKorisnika, @adresaKorisnika, @korisnickoIme, @lozinka)";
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
