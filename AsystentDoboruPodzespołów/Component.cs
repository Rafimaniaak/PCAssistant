using System.ComponentModel.DataAnnotations;

namespace AsystentDoboruPodzespołów
{
    public class Component
    {
        public int Id { get; set; }

        [Required]
        public string Category { get; set; } = "";

        public string Brand { get; set; } = "";

        [Required]
        public string Name { get; set; } = "";

        public decimal Price { get; set; }

        public int Score { get; set; } = 50;

        // Wspólne dla CPU / MOBO
        public string? Socket { get; set; }
        public string? RAMType { get; set; }
        public int TDP { get; set; }

        // Dla GPU i Case (wymiary)
        public int GPULength { get; set; }
        public int GPUHeight { get; set; }
        public int MaxGPULength { get; set; }
        public int MaxGPUHeight { get; set; }

        // Dla Cooler i Case
        public int CoolerHeight { get; set; }
        public int MaxCoolerClearance { get; set; }

        // Dla Cooler – maksymalne TDP
        public int MaxTDP { get; set; }

        // Dla PSU
        public int Wattage { get; set; }
        public string? AvailableConnectors { get; set; }

        // Dla CPU – czy ma zintegrowane GPU
        public bool HasIntegratedGPU { get; set; }

        // Dla GPU – czy to wpis "Zintegrowana"
        public bool IsIntegrated { get; set; }

        // Dla MOBO – liczba slotów RAM
        public int RAMSlots { get; set; } = 2;

        // Dla RAM – liczba kości
        public int ModuleCount { get; set; } = 1;

        // Wersja PCIe
        public string? PCIeVersion { get; set; }

        // Wymagane wtyczki dla GPU
        public string? PowerConnectors { get; set; }

        public string DisplayName => $"{Name} (Score: {Score})";
    }
}