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
    /// Interaction logic for Slika.xaml
    /// </summary>
    public partial class FrmSlika : Window
    {
        SqlConnection konekcija = new SqlConnection();
        Konekcija kon = new Konekcija();
        private bool azuriraj;
        private DataRowView red;

        public FrmSlika()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe();
            txtNazivSlike.Focus();
        }

        public FrmSlika(bool azuriraj, DataRowView red)
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe();
            txtNazivSlike.Focus();
            this.azuriraj = azuriraj;
            this.red = red;
        }

        private void PopuniPadajuceListe()
        {
            try
            {
                konekcija.Open();

                string vratiStilove = @"Select StilID, NazivStila from tblStil";
                DataTable dtStil = new DataTable();
                SqlDataAdapter daStil = new SqlDataAdapter(vratiStilove, konekcija);
                daStil.Fill(dtStil);
                cbStil.ItemsSource = dtStil.DefaultView;
                dtStil.Dispose();
                daStil.Dispose();

                string vratiAutore = @"Select AutorID, ImeAutora from tblAutor";
                DataTable dtAutor = new DataTable();
                SqlDataAdapter daAutor = new SqlDataAdapter(vratiAutore, konekcija);
                daAutor.Fill(dtAutor);
                cbAutor.ItemsSource = dtAutor.DefaultView;
                dtAutor.Dispose();
                daAutor.Dispose();

                string vratiTehnike = @"Select TehnikaID, NazivTehnike from tblTehnika";
                DataTable dtTehnika = new DataTable();
                SqlDataAdapter daTehnika = new SqlDataAdapter(vratiTehnike, konekcija);
                daTehnika.Fill(dtTehnika);
                cbTehnika.ItemsSource = dtTehnika.DefaultView;
                dtTehnika.Dispose();
                daTehnika.Dispose();

                string vratiIzlozbe = @"Select IzlozbaID, NazivIzlozbe from tblIzlozba";
                DataTable dtIzlozba = new DataTable();
                SqlDataAdapter daIzlozba = new SqlDataAdapter(vratiIzlozbe, konekcija);
                daIzlozba.Fill(dtIzlozba);
                cbIzlozba.ItemsSource = dtIzlozba.DefaultView;
                dtIzlozba.Dispose();
                daIzlozba.Dispose();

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
                cmd.Parameters.Add("@nazivSlike", SqlDbType.NVarChar).Value = txtNazivSlike.Text;
                cmd.Parameters.Add("@vremeNastanka", SqlDbType.NVarChar).Value = txtVremeNastanka.Text;
                cmd.Parameters.Add("@mestoNastanka", SqlDbType.NVarChar).Value = txtMestoNastanka.Text;
                cmd.Parameters.Add("@stilID", SqlDbType.Int).Value = cbStil.SelectedValue;
                cmd.Parameters.Add("@autorID", SqlDbType.Int).Value = cbAutor.SelectedValue;
                cmd.Parameters.Add("@tehnikaID", SqlDbType.Int).Value = cbTehnika.SelectedValue;
                cmd.Parameters.Add("@izlozbaID", SqlDbType.Int).Value = cbIzlozba.SelectedValue;
                if (azuriraj)
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"Update tblSlika
                                        set NazivSlike=@nazivSlike, VremeNastanka = @vremeNastanka, MestoNastanka = @mestoNastanka,
                                        StilID = @stilID, AutorID = @autorID, TehnikaID = @tehnikaID, IzlozbaID = @izlozbaID
                                        where SlikaID = @id";
                    red = null;
                }
                else
                {
                    cmd.CommandText = @"Insert into tblSlika(NazivSlike, VremeNastanka, MestoNastanka, StilID, AutorID, TehnikaID, IzlozbaID)
                                    values (@nazivSlike, @vremeNastanka, @mestoNastanka, @stilID, @autorID, @tehnikaID, @izlozbaID)";
                }
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                this.Close();
            }
            catch (SqlException)
            {
                MessageBox.Show("Unos određenih vrednosti nije validan!", "Greska!", MessageBoxButton.OK, MessageBoxImage.Error);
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
