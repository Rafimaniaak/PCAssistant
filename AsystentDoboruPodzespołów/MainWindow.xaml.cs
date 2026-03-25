using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AsystentDoboruPodzespołów
{
    public partial class MainWindow : Window
    {
        private AppDbContext? _dbContext;
        private Component? _noHdd;

        public MainWindow()
        {
            InitializeComponent();
            _dbContext = new AppDbContext();
            _dbContext.Database.EnsureCreated();
            SeedDataIfEmpty();
            LoadDatabase();
            ComboBrandPref.SelectionChanged += Filter_Changed;
        }

        private void SeedDataIfEmpty()
        {
            System.Diagnostics.Debug.WriteLine("Seeding data...");
            if (_dbContext == null) return; // zabezpieczenie
            if (_dbContext.Components.Any()) return;

            var components = new List<Component>
            {
                // CPU (lista bez zmian)
                // ... (pozostałe komponenty bez zmian)
            };

            _dbContext.Components.AddRange(components);
            _dbContext.SaveChanges();
            System.Diagnostics.Debug.WriteLine($"Seeded {components.Count} components");
        }

        private void LoadDatabase()
        {
            _noHdd = new Component { Category = "HDD", Name = "[Brak dysku HDD]", Price = 0, Score = 0 };
            UpdateComponentLists();
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!IsInitialized) return;
            var currentCpu = ComboCPU.SelectedItem as Component;
            var currentGpu = ComboGPU.SelectedItem as Component;
            var currentMobo = ComboMOBO.SelectedItem as Component;

            UpdateComponentLists();

            TryRestoreSelection(ComboCPU, currentCpu);
            TryRestoreSelection(ComboGPU, currentGpu);
            TryRestoreSelection(ComboMOBO, currentMobo);
            RefreshLogic();
        }

        private void TryRestoreSelection(ComboBox combo, Component? previousItem)
        {
            if (previousItem == null || combo.ItemsSource == null) return;
            var items = combo.ItemsSource as List<Component>;
            var match = items?.FirstOrDefault(x => x.Name == previousItem.Name);
            if (match != null) combo.SelectedItem = match;
        }

        private void UpdateComponentLists()
        {
            if (_dbContext == null) return;

            var selectedCpu = ComboCPU?.SelectedItem as Component;

            // Pobierz wszystkie komponenty (bez filtrów marki)
            IQueryable<Component> allParts = _dbContext.Components.AsNoTracking();

            // Filtr marki tylko dla CPU i GPU
            IQueryable<Component> filteredParts = allParts;
            if (ComboBrandPref?.SelectedIndex == 1) // Tylko AMD
                filteredParts = allParts.Where(x => x.Brand == "AMD" || x.Brand == "");
            else if (ComboBrandPref?.SelectedIndex == 2) // Tylko Intel/NVIDIA
                filteredParts = allParts.Where(x => x.Brand == "Intel" || x.Brand == "Nvidia" || x.Brand == "");

            // ----- CPU -----
            var cpuList = filteredParts.Where(x => x.Category == "CPU")
                                       .OrderByDescending(x => x.Score)
                                       .ToList();
            ComboCPU.ItemsSource = cpuList;
            System.Diagnostics.Debug.WriteLine($"CPU count: {cpuList.Count}");

            // ----- GPU -----
            var gpuQuery = filteredParts.Where(x => x.Category == "GPU");
            if (selectedCpu == null || !selectedCpu.HasIntegratedGPU)
                gpuQuery = gpuQuery.Where(x => !x.IsIntegrated);
            ComboGPU.ItemsSource = gpuQuery.OrderByDescending(x => x.Score).ToList();

            // ----- Pozostałe komponenty (bez filtra marki) -----
            ComboMOBO.ItemsSource = allParts.Where(x => x.Category == "MOBO")
                                            .OrderByDescending(x => x.Score)
                                            .ToList();

            ComboRAM.ItemsSource = allParts.Where(x => x.Category == "RAM")
                                           .OrderByDescending(x => x.Score)
                                           .ToList();

            ComboCooler.ItemsSource = allParts.Where(x => x.Category == "Cooler")
                                              .OrderByDescending(x => x.Score)
                                              .ToList();

            ComboSSD.ItemsSource = allParts.Where(x => x.Category == "SSD")
                                           .OrderByDescending(x => x.Score)
                                           .ToList();

            // HDD + opcja "Brak"
            var hddList = allParts.Where(x => x.Category == "HDD")
                                  .OrderByDescending(x => x.Score)
                                  .ToList();
            hddList.Insert(0, _noHdd!);
            ComboHDD.ItemsSource = hddList;

            ComboPSU.ItemsSource = allParts.Where(x => x.Category == "PSU")
                                           .OrderByDescending(x => x.Score)
                                           .ToList();

            ComboCase.ItemsSource = allParts.Where(x => x.Category == "Case")
                                            .OrderByDescending(x => x.Score)
                                            .ToList();
        }

        private void Combo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender == ComboCPU)
            {
                UpdateGPUList();
            }
            RefreshLogic();
        }

        private void Budget_Changed(object sender, TextChangedEventArgs e) => RefreshLogic();

        private void RefreshLogic()
        {
            if (!IsInitialized || TxtTotalCost == null) return;

            var cpu = ComboCPU?.SelectedItem as Component;
            var cooler = ComboCooler?.SelectedItem as Component;
            var mobo = ComboMOBO?.SelectedItem as Component;
            var gpu = ComboGPU?.SelectedItem as Component;
            var ram = ComboRAM?.SelectedItem as Component;
            var ssd = ComboSSD?.SelectedItem as Component;
            var hdd = ComboHDD?.SelectedItem as Component;
            var psu = ComboPSU?.SelectedItem as Component;
            var pccase = ComboCase?.SelectedItem as Component;

            TxtPriceCPU.Text = $"[{(cpu?.Price ?? 0):N0} PLN]";
            TxtPriceCooler.Text = $"[{(cooler?.Price ?? 0):N0} PLN]";
            TxtPriceMOBO.Text = $"[{(mobo?.Price ?? 0):N0} PLN]";
            TxtPriceGPU.Text = $"[{(gpu?.Price ?? 0):N0} PLN]";
            TxtPriceRAM.Text = $"[{(ram?.Price ?? 0):N0} PLN]";
            TxtPriceSSD.Text = $"[{(ssd?.Price ?? 0):N0} PLN]";
            TxtPriceHDD.Text = $"[{(hdd?.Price ?? 0):N0} PLN]";
            TxtPricePSU.Text = $"[{(psu?.Price ?? 0):N0} PLN]";
            TxtPriceCase.Text = $"[{(pccase?.Price ?? 0):N0} PLN]";

            var selectedParts = new[] { cpu, cooler, mobo, gpu, ram, ssd, hdd, psu, pccase }
                .OfType<Component>()
                .Where(x => x.Price > 0)
                .ToList();

            decimal total = selectedParts.Sum(x => x.Price);
            decimal budget = decimal.TryParse(BudgetInput?.Text, out var b) ? b : 0;
            double avgScore = selectedParts.Any() ? selectedParts.Average(x => x.Score) : 0;

            TxtTotalCost.Text = $"Wydano: {total:N0} / {budget:N0} PLN  (Śr. klasa PC: {avgScore:F0}/100)";

            if (BudgetProgress != null)
            {
                BudgetProgress.Maximum = (double)Math.Max(budget, 1);
                BudgetProgress.Value = (double)total;
                BudgetProgress.Foreground = total > budget ? Brushes.Red : Brushes.Green;
            }

            int totalTDP = (cpu?.TDP ?? 0) + (gpu?.TDP ?? 0) + 50;
            int recommendedPSU = (int)(totalTDP * 1.3);
            TxtTDP.Text = $"Szacowana Moc TDP: {totalTDP} W";
            TxtRecPSU.Text = $"Rekomendowany Zasilacz: min. {recommendedPSU} W";

            List<string> logs = new List<string>();
            bool hasErrors = false;

            // Walidacje (bez zmian)
            if (cpu != null && cooler != null && cooler.MaxTDP < cpu.TDP)
            {
                logs.Add($"❌ Chłodzenie ma za małą moc (max {cooler.MaxTDP}W) dla CPU ({cpu.TDP}W).");
                hasErrors = true;
            }

            if (cooler != null && pccase != null && cooler.CoolerHeight > pccase.MaxCoolerClearance)
            {
                logs.Add($"❌ Chłodzenie ({cooler.CoolerHeight}mm) nie wejdzie do obudowy (max {pccase.MaxCoolerClearance}mm).");
                hasErrors = true;
            }

            if (cpu != null && mobo != null && cpu.Socket != mobo.Socket)
            {
                logs.Add($"❌ Gniazdo CPU ({cpu.Socket}) nie pasuje do płyty ({mobo.Socket}).");
                hasErrors = true;
            }

            if (ram != null && mobo != null && ram.RAMType != mobo.RAMType)
            {
                logs.Add($"❌ Płyta wymaga RAM {mobo.RAMType}, a wybrano {ram.RAMType}.");
                hasErrors = true;
            }

            if (ram != null && mobo != null && ram.ModuleCount > mobo.RAMSlots)
            {
                logs.Add($"❌ Zestaw RAM ma {ram.ModuleCount} kości, a płyta ma tylko {mobo.RAMSlots} slotów.");
                hasErrors = true;
            }

            if (gpu != null && mobo != null && !string.IsNullOrEmpty(gpu.PCIeVersion) && !string.IsNullOrEmpty(mobo.PCIeVersion))
            {
                if (ParsePCIeVersion(gpu.PCIeVersion) > ParsePCIeVersion(mobo.PCIeVersion))
                {
                    logs.Add($"⚠️ Karta graficzna PCIe {gpu.PCIeVersion} może być ograniczona przez płytę PCIe {mobo.PCIeVersion}.");
                }
            }

            if (gpu != null && psu != null && !string.IsNullOrEmpty(gpu.PowerConnectors) && !string.IsNullOrEmpty(psu.AvailableConnectors))
            {
                if (!CheckPowerConnectors(gpu.PowerConnectors, psu.AvailableConnectors))
                {
                    logs.Add($"❌ Zasilacz nie ma wymaganych wtyczek dla GPU: {gpu.PowerConnectors} (posiada: {psu.AvailableConnectors}).");
                    hasErrors = true;
                }
            }

            if (gpu != null && pccase != null)
            {
                if (gpu.GPULength > pccase.MaxGPULength)
                {
                    logs.Add($"❌ Karta graficzna za długa ({gpu.GPULength}mm > max {pccase.MaxGPULength}mm).");
                    hasErrors = true;
                }
                if (gpu.GPUHeight > pccase.MaxGPUHeight)
                {
                    logs.Add($"❌ Karta graficzna za wysoka ({gpu.GPUHeight}mm > max {pccase.MaxGPUHeight}mm).");
                    hasErrors = true;
                }
            }

            if (psu != null && psu.Wattage < recommendedPSU)
            {
                logs.Add($"❌ Zasilacz zbyt słaby (min {recommendedPSU}W).");
                hasErrors = true;
            }

            if (total > budget && budget > 0)
            {
                logs.Add($"⚠️ Przekroczono budżet o {total - budget:N0} PLN!");
                hasErrors = true;
            }

            if (cpu != null && cooler != null && cpu.Score >= 70 && cooler.Score <= 30)
            {
                logs.Add("❌ Słabe chłodzenie do mocnego CPU! Ryzykujesz przegrzanie.");
                hasErrors = true;
            }

            if (TxtCompatibility != null)
            {
                if (selectedParts.Count == 0)
                {
                    TxtCompatibility.Text = "Wybierz podzespoły, aby sprawdzić kompatybilność.";
                    TxtCompatibility.Foreground = Brushes.Black;
                }
                else if (logs.Any())
                {
                    TxtCompatibility.Text = string.Join("\n", logs);
                    TxtCompatibility.Foreground = hasErrors ? Brushes.DarkRed : Brushes.DarkGreen;
                }
                else
                {
                    TxtCompatibility.Text = "✅ Zestaw technicznie zgodny.";
                    TxtCompatibility.Foreground = Brushes.DarkGreen;
                }
            }
        }

        private int ParsePCIeVersion(string version)
        {
            if (string.IsNullOrEmpty(version)) return 0;
            var parts = version.Split('.');
            if (parts.Length >= 1 && int.TryParse(parts[0], out int major))
                return major * 10 + (parts.Length > 1 && int.TryParse(parts[1], out int minor) ? minor : 0);
            return 0;
        }

        private bool CheckPowerConnectors(string required, string available)
        {
            if (string.IsNullOrEmpty(required)) return true;
            if (string.IsNullOrEmpty(available)) return false;

            var requiredDict = new Dictionary<string, int>();
            var availableDict = new Dictionary<string, int>();
            var pattern = new Regex(@"(\d+)x([a-zA-Z0-9\-]+)");

            // Parsowanie wymaganych wtyczek
            var requiredParts = required.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in requiredParts)
            {
                var trimmed = part.Trim();
                var match = pattern.Match(trimmed);
                if (match.Success)
                {
                    int count = int.Parse(match.Groups[1].Value);
                    string type = match.Groups[2].Value;
                    requiredDict[type] = requiredDict.GetValueOrDefault(type) + count;
                }
            }

            // Parsowanie dostępnych wtyczek
            var availableParts = available.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in availableParts)
            {
                var trimmed = part.Trim();
                var match = pattern.Match(trimmed);
                if (match.Success)
                {
                    int count = int.Parse(match.Groups[1].Value);
                    string type = match.Groups[2].Value;
                    availableDict[type] = availableDict.GetValueOrDefault(type) + count;
                }
            }

            // Sprawdzenie, czy zasilacz spełnia wymagania
            foreach (var req in requiredDict)
            {
                if (!availableDict.TryGetValue(req.Key, out int availableCount) || availableCount < req.Value)
                    return false;
            }
            return true;
        }

        private void UpdateGPUList()
        {
            if (_dbContext == null) return;

            var selectedCpu = ComboCPU.SelectedItem as Component;

            // Wszystkie komponenty
            IQueryable<Component> allParts = _dbContext.Components.AsNoTracking();

            // Filtr marki dla GPU
            IQueryable<Component> filteredParts = allParts;
            if (ComboBrandPref?.SelectedIndex == 1) // Tylko AMD
                filteredParts = allParts.Where(x => x.Brand == "AMD" || x.Brand == "");
            else if (ComboBrandPref?.SelectedIndex == 2) // Tylko Intel/NVIDIA
                filteredParts = allParts.Where(x => x.Brand == "Intel" || x.Brand == "Nvidia" || x.Brand == "");

            var gpuQuery = filteredParts.Where(x => x.Category == "GPU");
            if (selectedCpu == null || !selectedCpu.HasIntegratedGPU)
                gpuQuery = gpuQuery.Where(x => !x.IsIntegrated);

            ComboGPU.ItemsSource = gpuQuery.OrderByDescending(x => x.Score).ToList();
        }

        private void BtnAutoFill_Click(object sender, RoutedEventArgs e)
        {
            decimal.TryParse(BudgetInput.Text, out decimal budget);
            if (budget <= 0) budget = 5000;
            string profile = (ComboProfile?.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Gaming";

            // Reset wyborów, jeśli nie są zablokowane
            if (ChkLockCPU?.IsChecked != true) ComboCPU.SelectedItem = null;
            if (ChkLockGPU?.IsChecked != true) ComboGPU.SelectedItem = null;
            if (ChkLockMOBO?.IsChecked != true) ComboMOBO.SelectedItem = null;
            if (ChkLockRAM?.IsChecked != true) ComboRAM.SelectedItem = null;
            if (ChkLockCooler?.IsChecked != true) ComboCooler.SelectedItem = null;
            if (ChkLockSSD?.IsChecked != true) ComboSSD.SelectedItem = null;
            if (ChkLockPSU?.IsChecked != true) ComboPSU.SelectedItem = null;
            if (ChkLockCase?.IsChecked != true) ComboCase.SelectedItem = null;
            ComboHDD.SelectedItem = _noHdd;

            // Budżety dla CPU i GPU w zależności od profilu
            decimal cpuBudget = budget * 0.25m;
            decimal gpuBudget = budget * 0.40m;

            if (profile == "Biuro") { cpuBudget = budget * 0.40m; gpuBudget = budget * 0.15m; }
            else if (profile == "Render") { cpuBudget = budget * 0.20m; gpuBudget = budget * 0.50m; }

            var cpuList = ComboCPU.ItemsSource as List<Component>;
            var lockedCase = ChkLockCase?.IsChecked == true ? ComboCase.SelectedItem as Component : null;

            // Wybór CPU
            if (ComboCPU.SelectedItem == null) ComboCPU.SelectedItem = PickBestCore(cpuList, cpuBudget);
            var cpu = ComboCPU.SelectedItem as Component;
            if (cpu == null) return;
            System.Diagnostics.Debug.WriteLine($"CPU selected: {cpu.Name}, Price: {cpu.Price}");

            // Odśwież listę GPU po wyborze CPU (aby uwzględnić ewentualną zintegrowaną grafikę)
            UpdateGPUList();

            // Wybór GPU
            if (ComboGPU.SelectedItem == null)
            {
                var currentGpuList = ComboGPU.ItemsSource as List<Component>;
                if (currentGpuList != null)
                {
                    if (profile == "Biuro" && cpu.HasIntegratedGPU)
                    {
                        var integrated = currentGpuList.FirstOrDefault(x => x.IsIntegrated);
                        if (integrated != null)
                        {
                            ComboGPU.SelectedItem = integrated;
                            System.Diagnostics.Debug.WriteLine($"Biuro profile: using integrated GPU: {integrated.Name}");
                        }
                        else
                        {
                            var validGpus = currentGpuList.Where(x => !x.IsIntegrated &&
                                (lockedCase == null || (x.GPULength <= lockedCase.MaxGPULength && x.GPUHeight <= lockedCase.MaxGPUHeight)));
                            var selectedGpu = PickBestCore(validGpus, gpuBudget, 40);
                            if (selectedGpu != null)
                            {
                                var original = currentGpuList.FirstOrDefault(x => x.Id == selectedGpu.Id);
                                ComboGPU.SelectedItem = original ?? selectedGpu;
                                System.Diagnostics.Debug.WriteLine($"Biuro profile: using low-end GPU: {(ComboGPU.SelectedItem as Component)?.Name}");
                            }
                        }
                    }
                    else
                    {
                        int? gpuScoreLimit = profile == "Biuro" ? 40 : (int?)null;
                        var validGpus = currentGpuList.Where(x => !x.IsIntegrated &&
                            (lockedCase == null || (x.GPULength <= lockedCase.MaxGPULength && x.GPUHeight <= lockedCase.MaxGPUHeight)));
                        var selectedGpu = PickBestCore(validGpus, gpuBudget, gpuScoreLimit);
                        if (selectedGpu != null)
                        {
                            var original = currentGpuList.FirstOrDefault(x => x.Id == selectedGpu.Id);
                            ComboGPU.SelectedItem = original ?? selectedGpu;
                            System.Diagnostics.Debug.WriteLine($"Assigned GPU: {(ComboGPU.SelectedItem as Component)?.Name}");
                        }
                    }
                }
            }

            var gpu = ComboGPU.SelectedItem as Component;
            if (gpu == null)
            {
                System.Diagnostics.Debug.WriteLine("GPU not selected, aborting autofill");
                return;
            }
            System.Diagnostics.Debug.WriteLine($"GPU selected: {gpu.Name}, Price: {gpu.Price}");

            // Określenie docelowego wyniku dla reszty podzespołów
            int targetScore = 50;
            if (profile == "Gaming") targetScore = (cpu.Score + gpu.Score) / 2;
            else if (profile == "Biuro") targetScore = cpu.Score;
            else if (profile == "Render") targetScore = gpu.Score;

            // Lokalna funkcja pomocnicza do inteligentnego doboru
            void SmartAssign(ComboBox combo, CheckBox? lockBox, Func<Component, bool>? reqs = null)
            {
                if (lockBox?.IsChecked == true && combo.SelectedItem != null) return;
                var items = combo.ItemsSource as List<Component>;
                if (items == null || !items.Any()) return;
                decimal remaining = budget - GetCurrentTotal();
                int maxAllowedScore = targetScore + 15;
                if (profile == "Biuro" && (items.First().Category == "Cooler" || items.First().Category == "Case"))
                    maxAllowedScore = 40;

                var candidates = items.Where(x => x.Price <= remaining);
                if (reqs != null) candidates = candidates.Where(reqs);

                // ---------- Specjalne traktowanie chłodzenia ----------
                if (combo == ComboCooler)
                {
                    // Ustal minimalne wymagania chłodzenia w zależności od procesora
                    int requiredMinTDP = cpu.TDP;
                    int requiredMinScore = 40;
                    if (cpu.Score >= 80 || cpu.TDP > 150)
                        requiredMinScore = 70;
                    else if (cpu.Score >= 60 || cpu.TDP > 100)
                        requiredMinScore = 50;

                    // Próbuj w ramach budżetu
                    var goodCandidates = candidates.Where(x => x.MaxTDP >= requiredMinTDP && x.Score >= requiredMinScore).ToList();
                    if (goodCandidates.Any())
                    {
                        combo.SelectedItem = goodCandidates.OrderBy(x => Math.Abs(x.Score - targetScore)).ThenByDescending(x => x.Score).First();
                        return;
                    }

                    // Jeśli brak w ramach budżetu, spróbuj przekroczyć budżet o 10% całkowitego budżetu lub 200 PLN
                    decimal extraBudget = Math.Max(budget * 0.10m, 200);
                    var extendedCandidates = items.Where(x => x.Price <= remaining + extraBudget);
                    if (reqs != null) extendedCandidates = extendedCandidates.Where(reqs);
                    goodCandidates = extendedCandidates.Where(x => x.MaxTDP >= requiredMinTDP && x.Score >= requiredMinScore).ToList();
                    if (goodCandidates.Any())
                    {
                        combo.SelectedItem = goodCandidates.OrderBy(x => Math.Abs(x.Score - targetScore)).ThenByDescending(x => x.Score).First();
                        System.Diagnostics.Debug.WriteLine($"Cooler selected with budget exceed by up to {extraBudget} PLN");
                        return;
                    }
                    // Jeśli nadal nic, przejdź do standardowej logiki (ostatnia deska ratunku)
                }

                // Standardowa logika: wybierz element mieszczący się w budżecie, zbalansowany pod względem wyniku
                var balancedCandidates = candidates.Where(x => x.Score <= maxAllowedScore).ToList();
                if (balancedCandidates.Any())
                    combo.SelectedItem = balancedCandidates.OrderBy(x => Math.Abs(x.Score - targetScore)).ThenByDescending(x => x.Score).First();
                else
                    combo.SelectedItem = items.Where(x => reqs == null || reqs(x)).OrderBy(x => x.Price).FirstOrDefault();
            }

            // Dobór pozostałych podzespołów
            SmartAssign(ComboMOBO, ChkLockMOBO, x => x.Socket == cpu.Socket);
            var mobo = ComboMOBO.SelectedItem as Component;

            SmartAssign(ComboRAM, ChkLockRAM, x => mobo == null || x.RAMType == mobo.RAMType);
            SmartAssign(ComboSSD, ChkLockSSD, x => x.Price > 0);
            SmartAssign(ComboCase, ChkLockCase, x => x.MaxGPULength >= gpu.GPULength && x.MaxGPUHeight >= gpu.GPUHeight);
            var pccase = ComboCase.SelectedItem as Component;
            SmartAssign(ComboCooler, ChkLockCooler, x => pccase == null || x.CoolerHeight <= pccase.MaxCoolerClearance);

            int totalTDP = (cpu.TDP) + (gpu.TDP) + 50;
            int reqPSU = (int)(totalTDP * 1.3);
            SmartAssign(ComboPSU, ChkLockPSU, x => x.Wattage >= reqPSU);

            if (ChkLockHDD?.IsChecked != true)
            {
                var hddList = ComboHDD.ItemsSource as List<Component>;
                if (hddList != null && hddList.Any())
                {
                    decimal currentSpent = GetCurrentTotal();
                    decimal leftForDisk = budget - currentSpent;
                    var hddCandidates = hddList.Where(x => x.Price <= leftForDisk).ToList();
                    if (hddCandidates.Any())
                    {
                        var bestHdd = hddCandidates.OrderBy(x => Math.Abs(x.Score - targetScore)).ThenByDescending(x => x.Score).First();
                        ComboHDD.SelectedItem = bestHdd;
                    }
                }
            }

            RefreshLogic();
        }

        private Component? PickBestCore(IEnumerable<Component>? source, decimal maxPrice, int? maxScoreLimit = null)
        {
            if (source == null || !source.Any())
            {
                System.Diagnostics.Debug.WriteLine("PickBestCore: source is null or empty");
                return null;
            }

            var valid = source.Where(x => x.Price <= maxPrice).ToList();
            System.Diagnostics.Debug.WriteLine($"PickBestCore: source count = {source.Count()}, valid count = {valid.Count}, maxPrice = {maxPrice}");

            if (maxScoreLimit.HasValue)
            {
                valid = valid.Where(x => x.Score <= maxScoreLimit.Value).ToList();
                System.Diagnostics.Debug.WriteLine($"After score limit ({maxScoreLimit.Value}), valid count = {valid.Count}");
            }

            if (valid.Any())
            {
                var best = valid.OrderByDescending(x => x.Score).First();
                System.Diagnostics.Debug.WriteLine($"PickBestCore: selected {best.Name} with price {best.Price}, score {best.Score}");
                return best;
            }
            else
            {
                // Jeśli żaden nie mieści się w budżecie, wybierz najtańszy z całej listy
                var cheapest = source.OrderBy(x => x.Price).First();
                System.Diagnostics.Debug.WriteLine($"PickBestCore: no component fits budget, selecting cheapest: {cheapest.Name} with price {cheapest.Price}");
                return cheapest;
            }
        }

        private decimal GetCurrentTotal()
        {
            var parts = new[] { ComboCPU, ComboGPU, ComboMOBO, ComboRAM, ComboCooler, ComboSSD, ComboHDD, ComboPSU, ComboCase };
            return parts.Select(c => c?.SelectedItem as Component).OfType<Component>().Sum(x => x.Price);
        }

        private void BtnSaveBuild_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtBuildName.Text))
            {
                MessageBox.Show("Podaj nazwę zestawu.");
                return;
            }

            var build = new Build
            {
                Name = TxtBuildName.Text,
                DateCreated = DateTime.Now,
                CPUId = (ComboCPU.SelectedItem as Component)?.Id,
                GPUId = (ComboGPU.SelectedItem as Component)?.Id,
                MOBOId = (ComboMOBO.SelectedItem as Component)?.Id,
                RAMId = (ComboRAM.SelectedItem as Component)?.Id,
                CoolerId = (ComboCooler.SelectedItem as Component)?.Id,
                SSDId = (ComboSSD.SelectedItem as Component)?.Id,
                HDDId = (ComboHDD.SelectedItem as Component)?.Id == 0 ? null : (ComboHDD.SelectedItem as Component)?.Id,
                PSUId = (ComboPSU.SelectedItem as Component)?.Id,
                CaseId = (ComboCase.SelectedItem as Component)?.Id
            };

            _dbContext.Builds.Add(build);
            _dbContext.SaveChanges();
            MessageBox.Show("Zestaw zapisany pomyślnie.");
        }

        private void BtnLoadBuild_Click(object sender, RoutedEventArgs e)
        {
            if (_dbContext == null) return; // zabezpieczenie
            var loadWindow = new BuildListWindow(_dbContext);
            if (loadWindow.ShowDialog() == true && loadWindow.SelectedBuild != null)
            {
                LoadBuild(loadWindow.SelectedBuild);
            }
        }

        private void LoadBuild(Build build)
        {
            SetComboSelection(ComboCPU, build.CPUId);
            SetComboSelection(ComboGPU, build.GPUId);
            SetComboSelection(ComboMOBO, build.MOBOId);
            SetComboSelection(ComboRAM, build.RAMId);
            SetComboSelection(ComboCooler, build.CoolerId);
            SetComboSelection(ComboSSD, build.SSDId);
            SetComboSelection(ComboHDD, build.HDDId);
            SetComboSelection(ComboPSU, build.PSUId);
            SetComboSelection(ComboCase, build.CaseId);

            RefreshLogic();
        }

        private void SetComboSelection(ComboBox combo, int? componentId)
        {
            if (combo == null) return; // zabezpieczenie przed null

            var items = combo.ItemsSource as List<Component>;
            var comp = items?.FirstOrDefault(x => x.Id == componentId);
            if (comp != null)
                combo.SelectedItem = comp;
            else
                combo.SelectedItem = null;
        }
    }
}