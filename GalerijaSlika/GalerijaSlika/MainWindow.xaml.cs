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
using System.Windows.Navigation;
using System.Windows.Shapes;
using GalerijaSlika.Forme;

namespace GalerijaSlika
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string ucitanaTabela;
        Konekcija kon = new Konekcija();
        SqlConnection konekcija = new SqlConnection();
        bool azuriraj;
        
        #region Select upiti
        static string korisniciSelect = @"Select KorisnikID as ID, ImeKorisnika + ' ' + PrezimeKorisnika as 'Ime i prezime',
                                          DatumRodjenjaKorisnika as N'Datum Rođenja', AdresaKorisnika as 'Adresa',
                                          KorisnickoIme as N'Korisničko ime', Lozinka
                                          From tblKorisnik";
        static string izlozbeSelect = @"Select IzlozbaID as ID, NazivIzlozbe as N'Naziv izložbe', AutorIzlozbe as N'Autor izložbe',
                                        DatumOtvaranja as 'Datum otvaranja', ImeKorisnika + ' ' + PrezimeKorisnika as 'Korisnik'
                                        from tblIzlozba join tblKorisnik on tblIzlozba.KorisnikID = tblKorisnik.KorisnikID";
        static string slikeSelect = @"Select SlikaID as ID, NazivSlike as 'Naziv slike', VremeNastanka as 'Vreme nastanka', MestoNastanka as 'Mesto nastanka', 
                                      ImeAutora as 'Ime autora', NazivStila as 'Naziv stila', NazivTehnike as 'Naziv tehnike',
                                      NazivIzlozbe as N'Naziv izložbe'
                                      from tblSlika join tblStil on tblSlika.StilID = tblStil.StilID
			                                        join tblAutor on tblAutor.AutorID = tblSlika.AutorID
			                                        join tblTehnika on tblTehnika.TehnikaID = tblSlika.TehnikaID
			                                        join tblIzlozba on tblIzlozba.IzlozbaID = tblSlika.IzlozbaID";
        static string autoriSelect = @"Select AutorID as ID, ImeAutora as 'Ime autora'
                                       from tblAutor";
        static string stiloviSelect = @"Select StilID as ID, NazivStila as 'Naziv stila'
                                        from tblStil";
        static string tehnikeSelect = @"Select TehnikaID as ID,  NazivTehnike as 'Naziv tehnike'
                                        from tblTehnika";
        static string ulazniceSelect = @"Select UlaznicaID as ID, Cena, NazivIzlozbe as 'Naziv izlozbe',
                                         Ime + ' ' + Prezime as 'Ime i prezime posetioca'
                                         from tblUlaznica join tblIzlozba on tblIzlozba.IzlozbaID = tblUlaznica.IzlozbaID
                                                          join tblPosetilac on tblUlaznica.PosetilacID = tblPosetilac.PosetilacID";
        static string posetiociSelect = @"Select PosetilacID as ID, Ime + ' ' + Prezime as 'Ime i prezime',
                                          DatumRodjenja as N'Datum rođenja', Student, Adresa
                                          From tblPosetilac";
        #endregion

        #region Select upiti sa uslovom
        static string selectUslovKorisnici = @"Select * from tblKorisnik where KorisnikID=";
        static string selectUslovIzlozbe = @"Select * from tblIzlozba where IzlozbaID=";
        static string selectUslovSlike = @"Select * from tblSlika where SlikaID=";
        static string selectUslovAutori = @"Select * from tblAutor where AutorID=";
        static string selectUslovStilovi = @"Select * from tblStil where StilID=";
        static string selectUslovTehnike = @"Select * from tblTehnika where TehnikaID=";
        static string selectUslovUlaznice = @"Select * from tblUlaznica where UlaznicaID=";
        static string selectUslovPosetioci = @"Select * from tblPosetilac where PosetilacID=";
        #endregion

        #region Delete upiti
        static string korisniciDelete = @"Delete from tblKorisnik where KorisnikID=";
        static string izlozbeDelete = @"Delete from tblIzlozba where IzlozbaID=";
        static string slikeDelete = @"Delete from tblSlika where SlikaID=";
        static string autoriDelete = @"Delete from tblAutor where AutorID=";
        static string stiloviDelete = @"Delete from tblStil where StilID=";
        static string tehnikeDelete = @"Delete from tblTehnika where TehnikaID=";
        static string ulazniceDelete = @"Delete from tblUlaznica where UlaznicaID=";
        static string posetiociDelete = @"Delete from tblPosetilac where PosetilacID=";
        #endregion

        public MainWindow()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            UcitajPodatke(dataGridCentralni, korisniciSelect);
        }

        private void UcitajPodatke(DataGrid grid, string select)
        {
            try
            {
                konekcija.Open();
                SqlDataAdapter dataAdapter = new SqlDataAdapter(select, konekcija);
                DataTable dt = new DataTable();
                dataAdapter.Fill(dt);
                if (grid != null)
                {
                    grid.ItemsSource = dt.DefaultView;
                }
                ucitanaTabela = select;
                dt.Dispose();
                dataAdapter.Dispose();
            }
            catch(SqlException)
            {
                MessageBox.Show("Neuspešno učitani podaci!", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if(konekcija != null)
                {
                    konekcija.Close();
                }
            }
        }

        private void btnKorisnici_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, korisniciSelect);
        }

        private void btnIzlozbe_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, izlozbeSelect);
        }

        private void btnSlike_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, slikeSelect);
        }

        private void btnAutori_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, autoriSelect);
        }

        private void btnStilovi_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, stiloviSelect);
        }

        private void btnTehnike_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, tehnikeSelect);
        }

        private void btnUlaznice_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, ulazniceSelect);
        }

        private void btnPosetioci_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, posetiociSelect);
        }

        private void btnDodaj_Click(object sender, RoutedEventArgs e)
        {
            Window prozor;

            if(ucitanaTabela.Equals(korisniciSelect))
            {
                prozor = new FrmKorisnik();
                prozor.ShowDialog();
                UcitajPodatke(dataGridCentralni, korisniciSelect);
            }
            else if (ucitanaTabela.Equals(izlozbeSelect))
            {
                prozor = new FrmIzlozba();
                prozor.ShowDialog();
                UcitajPodatke(dataGridCentralni, izlozbeSelect);
            }
            else if (ucitanaTabela.Equals(slikeSelect))
            {
                prozor = new FrmSlika();
                prozor.ShowDialog();
                UcitajPodatke(dataGridCentralni, slikeSelect);
            }
            else if (ucitanaTabela.Equals(stiloviSelect))
            {
                prozor = new FrmStil();
                prozor.ShowDialog();
                UcitajPodatke(dataGridCentralni, stiloviSelect);
            }
            else if (ucitanaTabela.Equals(tehnikeSelect))
            {
                prozor = new FrmTehnika();
                prozor.ShowDialog();
                UcitajPodatke(dataGridCentralni, tehnikeSelect);
            }
            else if (ucitanaTabela.Equals(autoriSelect))
            {
                prozor = new FrmAutor();
                prozor.ShowDialog();
                UcitajPodatke(dataGridCentralni, autoriSelect);
            }
            else if (ucitanaTabela.Equals(ulazniceSelect))
            {
                prozor = new FrmUlaznica();
                prozor.ShowDialog();
                UcitajPodatke(dataGridCentralni, ulazniceSelect);
            }
            else if (ucitanaTabela.Equals(posetiociSelect))
            {
                prozor = new FrmPosetilac();
                prozor.ShowDialog();
                UcitajPodatke(dataGridCentralni, posetiociSelect);
            }
        }

        private void btnIzmeni_Click(object sender, RoutedEventArgs e)
        {
            if (ucitanaTabela.Equals(korisniciSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovKorisnici);
                UcitajPodatke(dataGridCentralni, korisniciSelect);
            }
            else if (ucitanaTabela.Equals(izlozbeSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovIzlozbe);
                UcitajPodatke(dataGridCentralni, izlozbeSelect);
            }
            else if (ucitanaTabela.Equals(slikeSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovSlike);
                UcitajPodatke(dataGridCentralni, slikeSelect);
            }
            else if (ucitanaTabela.Equals(autoriSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovAutori);
                UcitajPodatke(dataGridCentralni, autoriSelect);
            }
            else if (ucitanaTabela.Equals(stiloviSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovStilovi);
                UcitajPodatke(dataGridCentralni, stiloviSelect);
            }
            else if (ucitanaTabela.Equals(tehnikeSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovTehnike);
                UcitajPodatke(dataGridCentralni, tehnikeSelect);
            }
            else if (ucitanaTabela.Equals(ulazniceSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovUlaznice);
                UcitajPodatke(dataGridCentralni, ulazniceSelect);
            }
            else if (ucitanaTabela.Equals(posetiociSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovPosetioci);
                UcitajPodatke(dataGridCentralni, posetiociSelect);
            }
        }

        private void PopuniFormu(DataGrid grid, string selectUslov)
        {
            try
            {
                konekcija = kon.KreirajKonekciju();
                konekcija.Open();
                azuriraj = true;
                DataRowView red = (DataRowView)grid.SelectedItems[0];
                SqlCommand cmd = new SqlCommand
                {
                    Connection = konekcija
                };
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                cmd.CommandText = selectUslov + "@id";
                SqlDataReader citac = cmd.ExecuteReader();
                cmd.Dispose();
                if (citac.Read())
                {
                    if (ucitanaTabela.Equals(korisniciSelect))
                    {
                        FrmKorisnik prozorKorisnik = new FrmKorisnik(azuriraj, red);
                        prozorKorisnik.txtImeKorisnika.Text = citac["ImeKorisnika"].ToString();
                        prozorKorisnik.txtPrezimeKorisnika.Text = citac["PrezimeKorisnika"].ToString();
                        prozorKorisnik.dpDatumRodjenjaKorisnika.SelectedDate = (DateTime?)citac["DatumRodjenjaKorisnika"];
                        prozorKorisnik.txtAdresaKorisnika.Text = citac["AdresaKorisnika"].ToString();
                        prozorKorisnik.txtKorisnickoIme.Text = citac["KorisnickoIme"].ToString();
                        prozorKorisnik.txtLozinka.Text = citac["Lozinka"].ToString();
                        prozorKorisnik.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(izlozbeSelect))
                    {
                        FrmIzlozba prozorIzlozba = new FrmIzlozba(azuriraj, red);
                        prozorIzlozba.txtNazivIzlozbe.Text = citac["NazivIzlozbe"].ToString();
                        prozorIzlozba.txtAutorIzlozbe.Text = citac["AutorIzlozbe"].ToString();
                        prozorIzlozba.dpDatumOtvaranja.SelectedDate = (DateTime?)citac["DatumOtvaranja"];
                        prozorIzlozba.cbKorisnik.SelectedValue = citac["KorisnikID"];
                        prozorIzlozba.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(slikeSelect))
                    {
                        FrmSlika prozorSlika = new FrmSlika(azuriraj, red);
                        prozorSlika.txtNazivSlike.Text = citac["NazivSlike"].ToString();
                        prozorSlika.txtVremeNastanka.Text = citac["VremeNastanka"].ToString();
                        prozorSlika.txtMestoNastanka.Text = citac["MestoNastanka"].ToString();
                        prozorSlika.cbAutor.SelectedValue = citac["AutorID"];
                        prozorSlika.cbStil.SelectedValue = citac["StilID"];
                        prozorSlika.cbTehnika.SelectedValue = citac["TehnikaID"];
                        prozorSlika.cbIzlozba.SelectedValue = citac["IzlozbaID"];
                        prozorSlika.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(autoriSelect))
                    {
                        FrmAutor prozorAutor = new FrmAutor(azuriraj, red);
                        prozorAutor.txtImeAutora.Text = citac["ImeAutora"].ToString();
                        prozorAutor.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(stiloviSelect))
                    {
                        FrmStil prozorStil = new FrmStil(azuriraj, red);
                        prozorStil.txtNazivStila.Text = citac["NazivStila"].ToString();
                        prozorStil.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(tehnikeSelect))
                    {
                        FrmTehnika prozorTehnika = new FrmTehnika(azuriraj, red);
                        prozorTehnika.txtNazivTehnike.Text = citac["NazivTehnike"].ToString();
                        prozorTehnika.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(ulazniceSelect))
                    {
                        FrmUlaznica prozorUlaznica = new FrmUlaznica(azuriraj, red);
                        prozorUlaznica.txtCena.Text = citac["Cena"].ToString();
                        prozorUlaznica.cbIzlozba.SelectedValue = citac["IzlozbaID"];
                        prozorUlaznica.cbPosetilac.SelectedValue = citac["PosetilacID"];
                        prozorUlaznica.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(posetiociSelect))
                    {
                        FrmPosetilac prozorPosetilac = new FrmPosetilac(azuriraj, red);
                        prozorPosetilac.txtImePosetioca.Text = citac["Ime"].ToString();
                        prozorPosetilac.txtPrezimePosetioca.Text = citac["Prezime"].ToString();
                        prozorPosetilac.dpDatumRodjenja.SelectedDate = (DateTime?)citac["DatumRodjenja"];
                        prozorPosetilac.cbxStudent.IsChecked = (bool?)citac["Student"];
                        prozorPosetilac.txtAdresaPosetioca.Text = citac["Adresa"].ToString();
                        prozorPosetilac.ShowDialog();
                    }
                }

            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show("Niste selektovali red!", "Obavještenje", MessageBoxButton.OK, MessageBoxImage.Information);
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

        private void btnObrisi_Click(object sender, RoutedEventArgs e)
        {
            if (ucitanaTabela.Equals(korisniciSelect))
            {
                ObrisiZapis(dataGridCentralni, korisniciDelete);
                UcitajPodatke(dataGridCentralni, korisniciSelect);
            }
            else if (ucitanaTabela.Equals(izlozbeSelect))
            {
                ObrisiZapis(dataGridCentralni, izlozbeDelete);
                UcitajPodatke(dataGridCentralni, izlozbeSelect);
            }
            else if (ucitanaTabela.Equals(slikeSelect))
            {
                ObrisiZapis(dataGridCentralni, slikeDelete);
                UcitajPodatke(dataGridCentralni, slikeSelect);
            }
            else if (ucitanaTabela.Equals(autoriSelect))
            {
                ObrisiZapis(dataGridCentralni, autoriDelete);
                UcitajPodatke(dataGridCentralni, autoriSelect);
            }
            else if (ucitanaTabela.Equals(stiloviSelect))
            {
                ObrisiZapis(dataGridCentralni, stiloviDelete);
                UcitajPodatke(dataGridCentralni, stiloviSelect);
            }
            else if (ucitanaTabela.Equals(tehnikeSelect))
            {
                ObrisiZapis(dataGridCentralni, tehnikeDelete);
                UcitajPodatke(dataGridCentralni, tehnikeSelect);
            }
            else if (ucitanaTabela.Equals(ulazniceSelect))
            {
                ObrisiZapis(dataGridCentralni, ulazniceDelete);
                UcitajPodatke(dataGridCentralni, ulazniceSelect);
            }
            else if (ucitanaTabela.Equals(posetiociSelect))
            {
                ObrisiZapis(dataGridCentralni, posetiociDelete);
                UcitajPodatke(dataGridCentralni, posetiociSelect);
            }
        }
        private void ObrisiZapis(DataGrid grid, string deleteUpit)
        {
            try
            {
                konekcija.Open();
                DataRowView red = (DataRowView)grid.SelectedItems[0];
                string upit = deleteUpit + red["ID"];
                MessageBoxResult rezultat = MessageBox.Show("Da li ste sigurni da želite da obrišete?", "Upozorenje",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (rezultat == MessageBoxResult.Yes)
                {
                    SqlCommand cmd = new SqlCommand
                    {
                        Connection = konekcija
                    };
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = deleteUpit + "@id";
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                }
            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show("Niste selektovali red!", "Obavještenje", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (SqlException)
            {
                MessageBox.Show("Postoje povezani podaci u drugim tabelama!", "Obavještenje", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            finally
            {
                if (konekcija != null)
                {
                    konekcija.Close();
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Resize_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
            {
                this.WindowState = WindowState.Normal;
            }
            else
            {
                this.WindowState = WindowState.Maximized;
            }
            
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }
    }
}
