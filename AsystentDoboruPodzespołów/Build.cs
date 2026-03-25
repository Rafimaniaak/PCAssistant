using System;

namespace AsystentDoboruPodzespołów
{
    public class Build
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public DateTime DateCreated { get; set; }

        public int? CPUId { get; set; }
        public int? GPUId { get; set; }
        public int? MOBOId { get; set; }
        public int? RAMId { get; set; }
        public int? CoolerId { get; set; }
        public int? SSDId { get; set; }
        public int? HDDId { get; set; }
        public int? PSUId { get; set; }
        public int? CaseId { get; set; }

        // Nawigacyjne właściwości
        public Component? CPU { get; set; }
        public Component? GPU { get; set; }
        public Component? MOBO { get; set; }
        public Component? RAM { get; set; }
        public Component? Cooler { get; set; }
        public Component? SSD { get; set; }
        public Component? HDD { get; set; }
        public Component? PSU { get; set; }
        public Component? Case { get; set; }
    }
}