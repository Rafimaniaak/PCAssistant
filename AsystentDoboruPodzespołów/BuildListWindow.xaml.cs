using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;

namespace AsystentDoboruPodzespołów
{
    public partial class BuildListWindow : Window
    {
        private AppDbContext _dbContext;
        public Build? SelectedBuild { get; private set; }

        // Konstruktor dla projektanta (nie używa bazy danych)
        public BuildListWindow()
        {
            InitializeComponent();
        }

        // Główny konstruktor używany w aplikacji
        public BuildListWindow(AppDbContext context) : this()
        {
            _dbContext = context;
            LoadBuilds();
        }

        private void LoadBuilds()
        {
            if (_dbContext == null) return; // Bez bazy danych – tryb projektowania
            BuildsGrid.ItemsSource = _dbContext.Builds
                .OrderByDescending(b => b.DateCreated)
                .ToList();
        }

        private void BtnLoad_Click(object sender, RoutedEventArgs e)
        {
            if (_dbContext == null) return; // Zabezpieczenie
            if (BuildsGrid.SelectedItem is Build build)
            {
                SelectedBuild = _dbContext.Builds
                    .Include(b => b.CPU)
                    .Include(b => b.GPU)
                    .Include(b => b.MOBO)
                    .Include(b => b.RAM)
                    .Include(b => b.Cooler)
                    .Include(b => b.SSD)
                    .Include(b => b.HDD)
                    .Include(b => b.PSU)
                    .Include(b => b.Case)
                    .FirstOrDefault(b => b.Id == build.Id);
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("Wybierz zestaw z listy.");
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_dbContext == null) return;
            if (BuildsGrid.SelectedItem is Build build)
            {
                var result = MessageBox.Show($"Czy na pewno usunąć zestaw „{build.Name}”?", "Potwierdzenie", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    _dbContext.Builds.Remove(build);
                    _dbContext.SaveChanges();
                    LoadBuilds();
                }
            }
            else
            {
                MessageBox.Show("Wybierz zestaw z listy.");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}