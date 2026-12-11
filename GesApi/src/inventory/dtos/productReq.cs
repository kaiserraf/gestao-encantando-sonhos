using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace gesApi.src.inventory.dtos {
    public class productReq {
        public string Name { get; set; }
        public string[] Categories { get; set; }
        public string UnitType { get; set; }
        public string UnitExibe { get; set; }
        public float ConversionFactor { get; set; }
        public float SaleValue { get; set; }
    }
}