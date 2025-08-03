using MassTransit;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedMessage.Messages
{
    public interface ITopicMessage { };

    [Description("ORDER")]
    public record OrderPlaced : ITopicMessage
    {
        public Guid orderId { get; set; }
        public int Quantity { get; set; }
    }

    [Description("ORDER")]
    public record OrderPlacedNew
    {
        public Guid orderId { get; set; }
        public int Quantity { get; set; }
    }
}

