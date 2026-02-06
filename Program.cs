using System;
using System.Collections.Generic;

namespace SimplePaymentSystem
{
    public interface IPaymentMethod
    {
        void Pay(decimal amount);
        void Refund(decimal amount);
    }

    public class CreditCardPayment : IPaymentMethod
    {
        private Guid transactionId = Guid.NewGuid();
        private string cardNumber = "**** **** **** 1234";

        public void Pay(decimal amount)
        {
            Console.WriteLine($"Bankkártyás fizetés: {amount} Ft");
            LogTransaction(amount);
        }

        public void Refund(decimal amount)
        {
            Console.WriteLine($"Visszatérítés bankkártyára: {amount} Ft");
        }

        private void LogTransaction(decimal amount)
        {
            Console.WriteLine($"Tranzakció ID: {transactionId}");
        }
    }

    public class PayPalPayment : IPaymentMethod
    {
        private string email = "user@paypal.com";

        public void Pay(decimal amount)
        {
            Console.WriteLine($"PayPal fizetés ({email}): {amount} Ft");
        }

        public void Refund(decimal amount)
        {
            Console.WriteLine($"Visszatérítés PayPalra: {amount} Ft");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<IPaymentMethod> payments = new List<IPaymentMethod>
            {
                new CreditCardPayment(),
                new PayPalPayment()
            };

            foreach (var payment in payments)
            {
                payment.Pay(12000);
                payment.Refund(3000);
                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }
}
