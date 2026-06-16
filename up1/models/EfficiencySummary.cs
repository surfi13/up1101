using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace up1.models
{
    internal class EfficiencySummary
    {
        public int Id { get; set; }
        public int ProgramId { get; set; }
        public int ScaleId { get; set; }
        public decimal AvgDelta { get; set; }
        public decimal ImprovementPercent { get; set; }

        public Program? Program { get; set; }
        public Scale? Scale { get; set; }
    }
}
