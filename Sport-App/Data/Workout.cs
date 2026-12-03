using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sport_App.Data
{
    public class Workout
    {
        [Key]
        public int Id { get; set; }
        public string FileName  { get; set; }

    }
}
