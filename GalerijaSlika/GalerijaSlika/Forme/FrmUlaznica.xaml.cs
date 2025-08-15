using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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

namespace GalerijaSlika.Forme
{
    /// <summary>
    /// Interaction logic for Ulaznica.xaml
    /// </summary>
    public partial class FrmUlaznica : Window
    {
        SqlConnection konekcija = new SqlConnection();
        Konekcija kon = new Konekcija();
        private bool azuriraj;
        private DataRowView red;

        public FrmUlaznica()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe();
            txtCena.Focus();
        }

        public FrmUlaznica(bool azuriraj, DataRowView red)
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe();
            txtCena.Focus();
            this.azuriraj = azuriraj;
            this.red = red;
        }

        private void PopuniPadajuceListe()
        {
            try
            {
                konekcija.Open();
                string vratiIzlozbe = @"Select IzlozbaID, NazivIzlozbe from tblIzlozba";
                DataTable dtIzlozba = new DataTable();
                SqlDataAdapter daIzlozba = new SqlDataAdapter(vratiIzlozbe, konekcija);
                daIzlozba.Fill(dtIzlozba);
                cbIzlozba.ItemsSource = dtIzlozba.DefaultView;
                dtIzlozba.Dispose();
                daIzlozba.Dispose();

                string vratiPosetioce = @"Select PosetilacID, Ime + ' ' + Prezime as Ime from tblPosetilac";
                DataTable dtPosetilac = new DataTable();
                SqlDataAdapter daPosetilac = new SqlDataAdapter(vratiPosetioce, konekcija);
                daPosetilac.Fill(dtPosetilac);
                cbPosetilac.ItemsSource = dtPosetilac.DefaultView;
                dtPosetilac.Dispose();
                daPosetilac.Dispose();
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
                cmd.Parameters.Add("@cena", SqlDbType.Money).Value = txtCena.Text;
                cmd.Parameters.Add("@izlozbaID", SqlDbType.Int).Value = cbIzlozba.SelectedValue;
                cmd.Parameters.Add("@posetilacID", SqlDbType.Int).Value = cbPosetilac.SelectedValue;
                if (azuriraj)
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"update tblUlaznica
                                        set Cena = @cena, IzlozbaID = @izlozbaID, PosetilacID = @posetilacID
                                        where UlaznicaID = @id";
                    red = null;
                }
                else
                {
                    cmd.CommandText = @"Insert into tblUlaznica(Cena, IzlozbaID, PosetilacID)
                                    values (@cena, @izlozbaID, @posetilacID)";
                }
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                this.Close();
            }
            catch (SqlException)
            {
                MessageBox.Show("Unos određenih vrednosti nije validan!", "Greška!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (FormatException)
            {
                MessageBox.Show("Unesite odgovarajuće podatke!", "Greška!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if (konekcija != null)
                {
                    konekcija.Close();
                }
                azuriraj = false;
            }
        }

        private void btnOtkazi_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
