using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class MainForm : Form
    {
        List<Apartment> apartments = new List<Apartment>();
        List<Apartment> tempApartments = new List<Apartment>();
        private List<Apartment> searchResults; 
        private int currentIndex = -1;
        Address address;
        Timer timer = new Timer();
        int timerCounter = 0;
        bool isClicked = false;
        string currentAction = "";
        public MainForm()
        {
            InitializeComponent();
            clearButton.Click += (sender, e) => очисткаToolStripMenuItem_Click(sender, e);
            deleteButton.Click += DeleteButton_Click; 
            nextButton.Click += NextButton_Click; 
            backButton.Click += BackButton_Click;
            timer.Interval = 1000;
            timer.Tick += new EventHandler(timer_Tick);
            timer.Start();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            timerCounter = timerCounter + 1;
            toolStripStatusLabel1.Text = $"Количество обьектов = {apartments.Count},\r\nтекущее дата и время = {DateTime.Now},\r\nпоследнее действие \r\n{currentAction}";
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            currentAction = "Нажали на кнопку сохранение в формат json";
            var valid = validation();
            if (valid)
            {

                Apartment apartment = new Apartment
                {
                    SquareMeters = double.TryParse(textBoxSquareMeters.Text, out double squareMetersValue) ? squareMetersValue : 0,
                    RoomCount = trackBarRoomCount.Value,
                    YearBuilt = dateTimePickerYearBuilt.Value,
                    MaterialType = comboBoxMaterialType.SelectedItem?.ToString() ?? "",
                    Floor = int.TryParse(textBoxFloor.Text, out int floorValue) ? floorValue : 0,
                    Address = address,
                    Options = new List<string>()
                };

                if (checkBoxKitchen.Checked) apartment.Options.Add("Кухня");
                if (checkBoxBathroom.Checked) apartment.Options.Add("Ванна");
                if (checkBoxToilet.Checked) apartment.Options.Add("Туалет");
                if (checkBoxSomething.Checked) apartment.Options.Add("Кладовая");
                if (checkBoxBalcony.Checked) apartment.Options.Add("Балкон");
                if (checkBoxBasement.Checked) apartment.Options.Add("Подвал");



                apartments.Add(apartment);

                try
                {
                    string json = JsonConvert.SerializeObject(apartments, Newtonsoft.Json.Formatting.Indented);
                    File.WriteAllText("apartments.json", json);
                    MessageBox.Show("Данные сохранены в JSON!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Введите все данные в форме", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DisplayCurrentApartment()
        {
            if (currentIndex >= 0 && currentIndex < apartments.Count)
            {
                Apartment apartment = apartments[currentIndex];
                textBoxSquareMeters.Text = apartment.SquareMeters.ToString();
                trackBarRoomCount.Value = apartment.RoomCount;
                labelNameOfSpaces.Text = $"Количество комнат {trackBarRoomCount.Value}";
                dateTimePickerYearBuilt.Value = apartment.YearBuilt;
                comboBoxMaterialType.SelectedItem = apartment.MaterialType;
                textBoxFloor.Text = apartment.Floor.ToString();

                checkBoxKitchen.Checked = apartment.Options.Contains("Кухня");
                checkBoxBathroom.Checked = apartment.Options.Contains("Ванна");
                checkBoxToilet.Checked = apartment.Options.Contains("Туалет");
                checkBoxSomething.Checked = apartment.Options.Contains("Кладовая");
                checkBoxBalcony.Checked = apartment.Options.Contains("Балкон");
                checkBoxBasement.Checked = apartment.Options.Contains("Подвал");
            }
        }


        private void buttonLoad_Click(object sender, EventArgs e)
        {
            currentAction = "Нажали на кнопку загрузку из формата json";
            try
            {
                if (File.Exists("apartments.json"))
                {
                    string json = File.ReadAllText("apartments.json");
                    apartments = JsonConvert.DeserializeObject<List<Apartment>>(json);

                    if (apartments != null && apartments.Count > 0)
                    {
                        isClicked = true;
                        resultBox.Clear();
                        int count = 0;
     
                        foreach (var apartment in apartments)
                        {
                            resultBox.Text += $"Квартира {++count}" + Environment.NewLine;
                            resultBox.Text += apartment.ToString() + Environment.NewLine;
                        }

    
                        currentIndex = apartments.Count - 1;
                        DisplayCurrentApartment();
                    }
                    else
                    {
                        MessageBox.Show("В файле apartments.json нет данных!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Файл apartments.json не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            currentAction = "Меняете значения количества комнат";
            labelNameOfSpaces.Text = String.Format("Количество комнат {0}", trackBarRoomCount.Value);
        }

        bool isOpened = false;
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            currentAction = "Перешли на 2 форму адресс по ссылке";
            AggObject form2 = new AggObject();
            DialogResult result = form2.ShowDialog();

            if (result == DialogResult.OK)
            {
                address = form2.Address;
            }
            else
            {
                MessageBox.Show("Вы закрыли форму и не ввели данные", "Введите данные пожалуйста в вторую форму", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            isOpened = true;
        }

        private void textBoxSquareMeters_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            currentAction = "Вводите данные в поле ввода метраж";
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        private void textBoxFloor_KeyPress(object sender, KeyPressEventArgs e)
        {
            currentAction = "Вводите данные в поле ввода этаж";
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private bool validation()
        {
            errorProvider1.Clear();

            bool isValid = true;

            if (address == null)
            {
                if (isClicked)
                {
                    return true;
                }
                if (!isOpened)
                {
                    isValid = false;
                    errorProvider1.SetError(linkLabel1, "Пожалуйста, введите адресс.");
                }

            }

            if (string.IsNullOrWhiteSpace(textBoxSquareMeters.Text))
            {
                errorProvider1.SetError(textBoxSquareMeters, "Пожалуйста, введите метраж.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(textBoxFloor.Text))
            {
                errorProvider1.SetError(textBoxFloor, "Пожалуйста, введите этаж.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(comboBoxMaterialType.Text))
            {
                errorProvider1.SetError(comboBoxMaterialType, "Пожалуйста, введите тип материала.");
                isValid = false;
            }

            if (dateTimePickerYearBuilt.Value.ToShortDateString() == DateTime.Now.ToShortDateString())
            {
                errorProvider1.SetError(dateTimePickerYearBuilt, "Пожалуйста, введите дату");
                isValid = false;
            }



            if (!isValid)
            {
                return false;
            }
            return true;
        }
        private void buttonAdd_Click_1(object sender, EventArgs e)
        {
            currentAction = "Нажали на кнопку рассчитать";
            var valid = validation();


            if (valid)
            {
                try
                {
                    double apartmentPrice = CalculatePrice(
                        Convert.ToDouble(textBoxSquareMeters.Text),
                        trackBarRoomCount.Value,
                        dateTimePickerYearBuilt.Value,
                        Convert.ToInt32(textBoxFloor.Text),
                        comboBoxMaterialType.SelectedItem.ToString());
                    MessageBox.Show($"Стоимость квартиры: {apartmentPrice}руб", "Расчет стоимости", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {
                    MessageBox.Show($"Ошибка ", "Введеные данные некорректны", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Введите все данные в форме", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private double CalculatePrice(double squareMeters, int roomCount, DateTime yearBuilt, int floor, string materialType)
        {
            double basePricePerSquareMeter = 500;
            double roomMultiplier = 1.2;
            double floorMultiplier = 1.1;
            double materialMultiplier = 1.0;

            switch (materialType)
            {
                case "Кирпичный":
                    materialMultiplier = 1.3;
                    break;
                case "Панельный":
                    materialMultiplier = 0.9;
                    break;
                case "Монолитный":
                    materialMultiplier = 0.7;
                    break;
                default:
                    materialMultiplier = 1.0;
                    break;
            }

            int buildingAge = DateTime.Now.Year - yearBuilt.Year;
            double ageFactor = Math.Max(0.5, 1 - (buildingAge * 0.01));

            double price = basePricePerSquareMeter * squareMeters * roomMultiplier * floorMultiplier * materialMultiplier * ageFactor;

            return price;
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentAction = "Нажали на кнопку в меню о программе";
            MessageBox.Show("Имя разработчика = Шевчик Антон Владимирович, версия = 2.0", "О программе \r\t", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void поискПоКомнатамToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentAction = "Нажали на кнопку в меню поиск по комнатам";
            searchResults = OpenSearchForm("комнаты");
        }
        private List<Apartment> OpenSearchForm(string searchType)
        {
            SearchForm searchForm = new SearchForm(searchType, apartments);
            if (searchForm.ShowDialog() == DialogResult.OK)
            {
                searchResults = searchForm.SearchResults;
            }
            return searchResults;
        }
        private void поискПоЭтажуToolStripMenuItem_Click(object sender, EventArgs e)
        {

            currentAction = "Нажали на кнопку в меню поиск по этажу";
            searchResults = OpenSearchForm("этажи");
        }

        private void поискПоТипуМатериалаToolStripMenuItem_Click(object sender, EventArgs e)
        {

            currentAction = "Нажали на кнопку в меню поиск по типу материала";
            searchResults = OpenSearchForm("материал");
        }

        private void поискПоГодуПостройкиToolStripMenuItem_Click(object sender, EventArgs e)
        {

            currentAction = "Нажали на кнопку в меню поиск по году постройки";
            searchResults = OpenSearchForm("год постройки");
        }

        private void поискПоМетражуToolStripMenuItem_Click(object sender, EventArgs e)
        {

            currentAction = "Нажали на кнопку в меню поиск по метражу";
            searchResults = OpenSearchForm("метраж");
        }

        private void поискПоКлЭлементамToolStripMenuItem_Click(object sender, EventArgs e)
        {

            currentAction = "Нажали на кнопку в меню поиск по рег выр";
            searchResults = OpenSearchForm("общий");
        }

        private void сортировкаПоМетражуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentAction = "Нажали на кнопку сортировка по(возврастание) метражу";
            var selected = apartments
                .OrderBy(apartment => apartment.SquareMeters)
                .ThenBy(apartment => apartment.Floor)
                .ToList();

            if (selected.Count == 0)
            {
                MessageBox.Show("Нет таких квартир", "Результат сортировки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                tempApartments.Clear();
                foreach (var item in selected)
                {
                    MessageBox.Show($"{item}", "Результат сортировки", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    tempApartments.Add(item);
                }
            }
        }


  

        private void сортировкаПоМетражуToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            currentAction = "Нажали на кнопку сортировка по(убывание) метражу";
            var selected = apartments
                .OrderByDescending(apartment => apartment.SquareMeters)
                .ThenByDescending(apartment => apartment.Floor)
                .ToList();

            if (selected.Count == 0)
            {
                MessageBox.Show("Нет таких квартир", "Результат сортировки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                tempApartments.Clear();
                foreach (var item in selected)
                {
                    MessageBox.Show($"{item}", "Результат сортировки", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    tempApartments.Add(item);
                }
            }
        }



        private void возврастаниюToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void убываниюToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

  

        private void очисткаToolStripMenuItem_Click(object sender, EventArgs e)
        {

            currentAction = "Нажали на кнопку в меню очистку полей";
            textBoxSquareMeters.Text = "";
            trackBarRoomCount.Value = 1;
            labelNameOfSpaces.Text = "Количество комнат 1";
            dateTimePickerYearBuilt.Value = DateTime.Now;
            comboBoxMaterialType.SelectedIndex = -1;
            textBoxFloor.Text = "";
            resultBox.Text = "";

            checkBoxKitchen.Checked = false;
            checkBoxBathroom.Checked = false;
            checkBoxToilet.Checked = false;
            checkBoxSomething.Checked = false;
            checkBoxBalcony.Checked = false;
            checkBoxBasement.Checked = false;

            errorProvider1.Clear();
            textBoxSquareMeters.Focus();
  

        MessageBox.Show("Очистка выполнена успешно", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
           
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripButton1_Click_1(object sender, EventArgs e)
        {
            currentAction = "Нажали на кнопку показать/скрыть панель";
            if (toolStrip1.Visible)
            {
                toolStrip1.Visible = false;
                EnabledButton.Enabled = true;
            } else
            {
                toolStrip1.Visible = true;
                EnabledButton.Enabled = false;
            }
                

        }
        private void DeleteButton_Click(object sender, EventArgs e)
        {
            currentAction = "Нажали на кнопку удалить в панеле";
            if (apartments.Count > 0)
            {
                apartments.RemoveAt(currentIndex); 
                currentIndex = Math.Min(currentIndex, apartments.Count - 1); 
                DisplayCurrentApartment(); 

                try
                {
                    string json = JsonConvert.SerializeObject(apartments, Newtonsoft.Json.Formatting.Indented);
                    File.WriteAllText("apartments.json", json);
                    MessageBox.Show("Квартира успешно удалена.", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Нет выбранной квартиры для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void NextButton_Click(object sender, EventArgs e)
        {
            currentAction = "Нажали на кнопку далее в панели";
            if (apartments.Count == 0)
            {
                MessageBox.Show("Список квартир пуст.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentIndex = (currentIndex + 1) % apartments.Count; 
            DisplayCurrentApartment();
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            currentAction = "Нажали на кнопку назад в панели";
            if (apartments.Count == 0)
            {
                MessageBox.Show("Список квартир пуст.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentIndex = (currentIndex - 1 + apartments.Count) % apartments.Count;
            DisplayCurrentApartment();
        }

        private void поДиапозонуToolStripMenuItem_Click(object sender, EventArgs e)
        {

            currentAction = "Нажали на кнопку в меню поиск по рег. выр(диапозон)";
            OpenSearchForm("диапозон");
        }

        private void общийПоискToolStripMenuItem_Click(object sender, EventArgs e)
        {

            currentAction = "Нажали на кнопку в меню поиск по рег. выр(общий поиск)";
            OpenSearchForm("общий");
        }

        private void поискПоНесколькимКритериямToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentAction = "Нажали на кнопку в меню поиск по нескольким критериям";
            MultySearchForm advancedSearchForm = new MultySearchForm(apartments);
            if (advancedSearchForm.ShowDialog() == DialogResult.OK)
            {
                searchResults = advancedSearchForm.SearchResults;
                DisplaySearchResults(searchResults);
            }
        }
        private void DisplaySearchResults(List<Apartment> results)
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

        private void сохранитьПоискToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentAction = "Нажали на кнопку в меню сохранить поиск";
            if (searchResults == null || searchResults.Count == 0)
            {
                MessageBox.Show("Нет результатов поиска для сохранения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string json = JsonConvert.SerializeObject(searchResults, Formatting.Indented);
                string filePath = "search.json";
                File.WriteAllText(filePath, json);
                MessageBox.Show("Результаты поиска успешно сохранены в JSON.", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void сохранитьСортировкуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentAction = "Нажали на кнопку в меню сохранить сортировку";
            if (tempApartments == null || tempApartments.Count == 0)
            {
                MessageBox.Show("Нет результатов сортировки для сохранения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string json = JsonConvert.SerializeObject(tempApartments, Formatting.Indented);
                string filePath = "sort.json";
                File.WriteAllText(filePath, json);
                MessageBox.Show("Результаты сортировки успешно сохранены в JSON.", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void сортировкаПоМетражуИЭтажуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentAction = "Нажали на кнопку в меню сортировка(возврастание) по метражу и этажу";
            var selected = apartments
              .OrderBy(apartment => apartment.SquareMeters)
              .ThenBy(apartment => apartment.Floor)
              .ToList();

            if (selected.Count == 0)
            {
                MessageBox.Show("Нет таких квартир", "Результат сортировки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                tempApartments.Clear();
                foreach (var item in selected)
                {
                    MessageBox.Show($"{item}", "Результат сортировки", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    tempApartments.Add(item);
                }
            }
        }

        private void сортировкаПоМетражуИЭтажуToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            currentAction = "Нажали на кнопку в меню сортировка(убывание) по метражу и этажу";
            var selected = apartments
               .OrderByDescending(apartment => apartment.SquareMeters)
               .ThenByDescending(apartment => apartment.Floor)
               .ToList();

            if (selected.Count == 0)
            {
                MessageBox.Show("Нет таких квартир", "Результат сортировки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                tempApartments.Clear();
                foreach (var item in selected)
                {
                    MessageBox.Show($"{item}", "Результат сортировки", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    tempApartments.Add(item);
                }
            }
        }

        private void общийПоискToolStripMenuItem1_Click(object sender, EventArgs e)
        {

            currentAction = "Нажали на кнопку в меню поиск по рег. выр";
            OpenSearchForm("общий");
        }

        private void EnabledButton_Click(object sender, EventArgs e)
        {
            toolStrip1.Visible = true;
            EnabledButton.Enabled = false;
        }
    }
}
