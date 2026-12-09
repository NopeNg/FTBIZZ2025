using System;
using System.Collections.Generic;
using System.Text;

namespace Main.Dtos
{
    public class HashStepMap
    {
        public string ListView { get; set; } = string.Empty;
        public string ListStepJson { get; set; } = string.Empty;
        public string UpdateStepJson { get; set; } = string.Empty;
        public List<FrKey_Step> ListRuns { get; set; } = default!;
    }
}
