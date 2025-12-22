using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 using System.Collections.Generic;
namespace WindowsFormsApp1
{
   

    public class TahminSonucu

    {
        public bool ok { get; set; }
        public string best_model { get; set; }
        public double cancer_prob { get; set; }
        public int best_pred { get; set; }
        public double best_accuracy { get; set; }
        public double best_auc { get; set; }
        public Dictionary<string, double> all_probs { get; set; }
    }

}
