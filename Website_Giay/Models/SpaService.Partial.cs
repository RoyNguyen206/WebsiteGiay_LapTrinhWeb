using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Website_Giay.Models
{
    public partial class SpaService
    {
        [NotMapped]
        public List<string> FeatureList => string.IsNullOrWhiteSpace(Features)
            ? new List<string>()
            : Features.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries)
                      .Select(f => f.Trim())
                      .Where(f => f.Length > 0)
                      .ToList();
    }
}
