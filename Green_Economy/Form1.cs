using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Green_Economy
{
    public partial class Form1: Form
    {
        private API api = new API();
        public List<Paese> Paesi { get; set; } = new List<Paese>();
        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            Paesi = await api.GetPaesi();
            comboBox_paesi.DataSource = Paesi;
            comboBox_paesi.DisplayMember = "Nome";
            comboBox_paesi.ValueMember = "Codice";
            comboBox_paesi.SelectedIndex = 0;
        }
        
        private async void comboBox_paesi_SelectedIndexChanged(object sender, EventArgs e)
        {
            //caricare i sensori del paese selezionato
            if(comboBox_paesi.SelectedItem == null) 
            {
                return;
            } 
            var paese = (Paese) comboBox_paesi.SelectedItem;
            
            var locations = await api.GetLocationsDaPaese(paese);

            paese.Locations = locations;

            //MessageBox.Show($"Selezionato: {paese}, con {locations.Count} locations");

            // aggiorno la combobox per le locations
            comboBox_location.DataSource = paese.Locations;
            comboBox_location.DisplayMember = "Name";
            comboBox_location.ValueMember = "ID";
            comboBox_location.SelectedIndex = 0;

        }
        private void MostraDashboardSensori(List<Sensore> sensori)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private async void comboBox_location_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_location.SelectedItem == null)
            {
                return;
            }
            var location = (Location)comboBox_location.SelectedItem;




            // aggiorno la lista dei sensori per la location selezionata
            var sensori = await api.GetSensoriDaLocation(location);

            location.Sensori = sensori;
            comboBox_sensori.DataSource = sensori;
            comboBox_sensori.DisplayMember = "Nome";
            comboBox_sensori.ValueMember = "ID";
            comboBox_sensori.SelectedIndex = 0;




        }

        private async void comboBox_sensori_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_sensori.SelectedItem == null)
            {
                return;
            }
            var sensore = (Sensore)comboBox_sensori.SelectedItem;

            await api.AggiornaValoriSensore(sensore);

            dataGridView_sensori.DataSource = new List<ParametroAmbientale> { sensore.Parametro };
            

        }
    }
}
