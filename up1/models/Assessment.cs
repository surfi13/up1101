using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace up1.models
{
    class Assessment
    {
        public int Id { get; set; }
        public int RehabilitationId { get; set; }
        public int ScaleId { get; set; }
        public bool IsImproved { get; set; }
        public int ScoreBefore { get; set; }
        public int ScoreAfter { get; set; }

        public Rehabilitation? Rehabilitation { get; set; }
        public Scale? Scale { get; set; }
    }
}
