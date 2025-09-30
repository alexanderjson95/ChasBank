using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bank 
{




    public class Transaction
    {
        public string Id { get; set; }
        public string AccountNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime Timestamp { get; set; }
        public string Type { get; set; } 

        public Transaction(string id, string accountNumber, decimal amount, string type)
        {
            Id = id;
            AccountNumber = accountNumber;
            Amount = amount;
            Timestamp = DateTime.Now;
            Type = type;
        }
    }
}





