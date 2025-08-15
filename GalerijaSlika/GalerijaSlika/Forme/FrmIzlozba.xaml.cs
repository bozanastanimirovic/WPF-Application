using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace GalerijaSlika.Forme
{
    /// <summary>
    /// Interaction logic for _1.xaml
    /// </summary>
    public partial class FrmIzlozba : Window
    {
        SqlConnection konekcija = new SqlConnection();
        Konekcija kon = new Konekcija();
        private bool azuriraj;
        private DataRowView red;

        public FrmIzlozba()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe();
            txtNazivIzlozbe.Focus();
        }

        public FrmIzlozba(bool azuriraj, DataRowView red)
        { 
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe();
            txtNazivIzlozbe.Focus();
            this.azuriraj = azuriraj;
            this.red = red;
        }

        private void PopuniPadajuceListe()
        {
            try
            {
                konekcija.Open();
                string vratiKorisnike = @"Select KorisnikID, ImeKorisnika + ' ' + PrezimeKorisnika as Ime from tblKorisnik";
                DataTable dtKorisnik = new DataTable();
                SqlDataAdapter daKorisnik = new SqlDataAdapter(vratiKorisnike, konekcija);
                daKorisnik.Fill(dtKorisnik);
                cbKorisnik.ItemsSource = dtKorisnik.DefaultView;
                dtKorisnik.Dispose();
                daKorisnik.Dispose();
            }
            catch
            {
                MessageBox.Show("Padajuće liste nisu popunjene!", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if (konekcija != null)
                {
                    konekcija.Close();
                }
            }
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
                DateTime date = (DateTime)dpDatumOtvaranja.SelectedDate;
                string datum = date.ToString("yyyy-MM-dd");
                cmd.Parameters.Add("@nazivIzlozbe", SqlDbType.NVarChar).Value = txtNazivIzlozbe.Text;
                cmd.Parameters.Add("@autorIzlozbe", SqlDbType.NVarChar).Value = txtAutorIzlozbe.Text;
                cmd.Parameters.Add("@datumOtvaranja", SqlDbType.DateTime).Value = datum;
                cmd.Parameters.Add("@korisnikID", SqlDbType.Int).Value = cbKorisnik.SelectedValue;
                if (azuriraj)
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"Update tblIzlozba
                                        set NazivIzlozbe=@nazivIzlozbe, AutorIzlozbe = @autorIzlozbe, DatumOtvaranja = @datumOtvaranja,
                                        KorisnikID=@korisnikID
                                        where IzlozbaID = @id";
                    red = null;
                }
                else
                {
                    cmd.CommandText = @"Insert into tblIzlozba(NazivIzlozbe, AutorIzlozbe, DatumOtvaranja, KorisnikID)
                                    values (@nazivIzlozbe, @autorIzlozbe, @datumOtvaranja, @korisnikID)";
                }
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                this.Close();
            }
            catch (SqlException)
            {
                MessageBox.Show("Unos određenih vrednosti nije validan!", "Greška!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show("Odaberite datum!", "Greška!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (FormatException)
            {
                MessageBox.Show("Nespešna konverzija podataka!", "Greška!", MessageBoxButton.OK, MessageBoxImage.Error);
            }/*
            catch (InvalidCastException)
            {
                MessageBox.Show("Nespešna konverzija podataka!", "Greška!", MessageBoxButton.OK, MessageBoxImage.Error);
            }*/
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
