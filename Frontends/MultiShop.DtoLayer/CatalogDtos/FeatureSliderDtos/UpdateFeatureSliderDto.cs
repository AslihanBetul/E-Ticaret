using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiShop.DtoLayer.CatalogDtos.FeatureSliderDtos
{
    public class UpdateFeatureSliderDto
    {
        public String FeatureSliderId { get; set; }
        public String Title { get; set; }
        public String Description { get; set; }
        public String ImageUrl { get; set; }
        public bool Status { get; set; }
    }
}
