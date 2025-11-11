using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MvcProdCodeGen.Models
{
    public class ProductVm
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}