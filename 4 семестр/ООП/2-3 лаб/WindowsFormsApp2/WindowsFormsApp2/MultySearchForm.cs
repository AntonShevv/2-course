using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class MultySearchForm : Form
    {
        private List<Apartment> apartments;
        public List<Apartment> SearchResults { get; private set; }

        public MultySearchForm(List<Apartment> apartments)
        {
            InitializeComponent();
            this.apartments = apartments;
        }

        private void buttonSearch_Click_1(object sender, EventArgs e)
        {
            int? minRooms = string.IsNullOrEmpty(textBoxMinRooms.Text) ? (int?)null : int.Parse(textBoxMinRooms.Text);
            int? maxRooms = string.IsNullOrEmpty(textBoxMaxRooms.Text) ? (int?)null : int.Parse(textBoxMaxRooms.Text);
            int? minFloor = string.IsNullOrEmpty(textBoxMinFloor.Text) ? (int?)null : int.Parse(textBoxMinFloor.Text);
            int? maxFloor = string.IsNullOrEmpty(textBoxMaxFloor.Text) ? (int?)null : int.Parse(textBoxMaxFloor.Text);
            double? minSquareMeters = string.IsNullOrEmpty(textBoxMinSquareMeters.Text) ? (double?)null : double.Parse(textBoxMinSquareMeters.Text);
            double? maxSquareMeters = string.IsNullOrEmpty(textBoxMaxSquareMeters.Text) ? (double?)null : double.Parse(textBoxMaxSquareMeters.Text);
            string materialType = comboBoxMaterialType.SelectedItem?.ToString();

            SearchResults = apartments.Where(a =>
                (minRooms == null || a.RoomCount >= minRooms) &&
                (maxRooms == null || a.RoomCount <= maxRooms) &&
                (minFloor == null || a.Floor >= minFloor) &&
                (maxFloor == null || a.Floor <= maxFloor) &&
                (minSquareMeters == null || a.SquareMeters >= minSquareMeters) &&
                (maxSquareMeters == null || a.SquareMeters <= maxSquareMeters) &&
                (string.IsNullOrEmpty(materialType) || a.MaterialType == materialType)).ToList();



            DialogResult = DialogResult.OK;
            Close();
        }
    }
}