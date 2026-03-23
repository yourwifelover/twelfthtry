using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace twelfthtry
{
    class BankCard
    {

        private string owner;
        private readonly int cardnum;
        private int limit;
        private static int countcards=0;
        private static HashSet<int> cards=new HashSet<int>();


        public BankCard(string owner, int number, int limit)
        {
            if (cards.Contains(number))
            {
                throw new Exception("Така картка вже iснує!");
            }
            
            this.owner = owner;
            this.cardnum = number;
            this.limit = limit;

            cards.Add(number);
            countcards++;
        }
        public BankCard(string owner, int number)
        {
            if (cards.Contains(number))
            {
                throw new Exception("Така картка вже iснує!");
            }

            this.owner = owner;
            this.cardnum = number;
            this.limit = 0;

            cards.Add(number);
            countcards++;
        }
        public static int Count() 
        { 
            return countcards;  
        }


        public int Limit
        {
            get { return limit; }

        }

        public bool CanPay(int amount)
        {
            if (amount <= limit)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public string Owner
        {
            get { return owner; }
        }

        public int CardNumber
        {
            get { return cardnum; }
        }

       
        public override string ToString()
        {

            return $"Власник: {Owner}, Номер: {CardNumber}, Лiмiт: {limit}";
        }
    }

}
