using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class SearchForm : Form
    {
        private string searchType;
        private List<Apartment> apartments;
        public List<Apartment> SearchResults { get;  set; } 

        public SearchForm(string searchType, List<Apartment> apartments)
        {
            InitializeComponent();
            this.searchType = searchType;
            this.apartments = apartments;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string pattern = textBox1.Text;
            List<Apartment> results = new List<Apartment>();

            switch (searchType)
            {
                case "комнаты":
                    results = SearchByRegex(pattern, a => a.RoomCount.ToString());
                   
                    break;
                case "этажи":
                    results = SearchByRegex(pattern, a => a.Floor.ToString());
                   
                    break;
                case "материал":
                    results = SearchByRegex(pattern, a => a.MaterialType.ToString());
                   
                    break;
                case "метраж":
                    results = SearchByRegex(pattern, a => a.SquareMeters.ToString());
                   
                    break;
                case "год постройки":
                    results = SearchByRegex(pattern, a => a.YearBuilt.ToString());
                   
                    break;
                case "общий":
                    results = SearchByRegex(pattern, a => a.ToString());
                    break;
                case "диапозон":
                    results = SearchByRange(pattern, a => a.SquareMeters);
                   
                    break;
            }

            SearchResults = results;
            DialogResult = DialogResult.OK;
            Close();
            DisplayResults(results);
        }
        private List<Apartment> SearchByRange(string pattern, Func<Apartment, double> propertySelector)
        {
            Match match = Regex.Match(pattern, @"^(\d+)-(\d+)$"); 

            if (!match.Success) return new List<Apartment>();

            double min = double.Parse(match.Groups[1].Value);
            double max = double.Parse(match.Groups[2].Value);

            return apartments.Where(a => propertySelector(a) >= min && propertySelector(a) <= max).ToList();
        }
        private List<Apartment> SearchByRegex(string pattern, Func<Apartment, string> propertySelector)
        {
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
            return apartments.FindAll(a => regex.IsMatch(propertySelector(a)));
        }

        private void DisplayResults(List<Apartment> results)
        {
            if (results.Count == 0)
            {
                MessageBox.Show("Нет результатов", "Результаты поиска", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                ResultSearch resultsForm = new ResultSearch(results);
                resultsForm.ShowDialog();
            }
        }
    }
}