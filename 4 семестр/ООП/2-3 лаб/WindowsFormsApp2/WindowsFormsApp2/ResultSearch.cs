using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{

    public partial class ResultSearch: Form
    {
        private List<Apartment> results;
        public List<Apartment> SearchResults { get; set; } = new List<Apartment>(); 

        public ResultSearch()
        {
            InitializeComponent();
        }
        public ResultSearch(List<Apartment> results)
        {
            InitializeComponent();
            this.results = results;
            DisplayResults();
        }

        private void DisplayResults()
        {
            foreach (var apartment in results)
            {
                listBox1.Items.Add(apartment.ToString());
                SearchResults.Add(apartment);
            }
        }

        public  List<Apartment> getApartments()
        {
            return SearchResults;
        }
    }
}
