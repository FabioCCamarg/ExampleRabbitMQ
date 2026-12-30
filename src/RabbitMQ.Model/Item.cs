using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RabbitMQ.Model
{
    public class Item
    {
        public required string NomeProduto { get; set; }
        public required int Quantidade { get; set; }
        public required decimal PrecoUnitario { get; set; }
    }
}
