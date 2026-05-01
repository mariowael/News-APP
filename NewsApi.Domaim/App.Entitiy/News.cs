using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewsApi.Domaim.App.Entitiy
{
     public class News:BaseEntity
    {
      public string Title { get; set; }
        public string ImagUrl { get; set; }
        public string Author { get; set; }
        public string Desc { get; set; }
        public DateTime NewsData { get; set; }=DateTime.Now;
    }
}
