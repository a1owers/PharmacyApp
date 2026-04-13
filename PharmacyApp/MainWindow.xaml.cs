using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

using PharmacyApp.Models;

namespace PharmacyApp
{
    public partial class MainWindow : Window
    {
        private readonly PharmacyServiceDbContext _db = new PharmacyServiceDbContext();

        public MainWindow()
        {
            InitializeComponent();
            RefreshData();
        }

        private void RefreshData()
        {
            DataGridStock.ItemsSource = _db.Stocks
                .Include(s => s.Pharmacy)
                .Include(s => s.Medicine)
                .ToList();
        }

        // КНОПКА ДОБАВЛЕНИЯ
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Создаем новый объект Stock на основе данных из TextBox
                var newStock = new Stock
                {
                    PharmacyId = int.Parse(TxtPharmacyId.Text),
                    MedicineId = int.Parse(TxtMedicineId.Text),
                    PackageCount = int.Parse(TxtCount.Text),
                    Price = decimal.Parse(TxtPrice.Text.Replace(".", ",")) // Обработка точки/запятой
                };

                _db.Stocks.Add(newStock);
                _db.SaveChanges(); // Сохранение в БД

                RefreshData(); // Обновляем таблицу
                ClearInputs(); // Очищаем поля
                MessageBox.Show("Запись успешно добавлена!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: проверьте правильность ID и форматов чисел. {ex.Message}");
            }
        }

        // КНОПКА УДАЛЕНИЯ
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridStock.SelectedItem is Stock selected)
            {
                var confirm = MessageBox.Show("Вы уверены, что хотите удалить запись?", "Удаление", MessageBoxButton.YesNo);
                if (confirm == MessageBoxResult.Yes)
                {
                    _db.Stocks.Remove(selected);
                    _db.SaveChanges();
                    RefreshData();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите строку в таблице.");
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string search = SearchBox.Text.ToLower().Trim();
            DataGridStock.ItemsSource = _db.Stocks
                .Include(s => s.Pharmacy)
                .Include(s => s.Medicine)
                .Where(s => s.Medicine.Title.ToLower().Contains(search) ||
                            s.Medicine.MedGroup.ToLower().Contains(search) ||
                            s.Pharmacy.Title.ToLower().Contains(search))
                .ToList();
        }

        private void ClearInputs()
        {
            TxtPharmacyId.Clear();
            TxtMedicineId.Clear();
            TxtCount.Clear();
            TxtPrice.Clear();
        }
    }
}