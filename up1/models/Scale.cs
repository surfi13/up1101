using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace up1.models
{
    internal class Scale
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Unit { get; set; } = "";
        public int MinScore { get; set; }
        public int MaxScore { get; set; }
    }
}
