using System.Text.Json;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace twelfthtry
{
    class Program
    {
        static void Main(string[] args)
        {
            List<BankCard> listforbank = new List<BankCard>();
            bool work = true;

            while (work)
            {
                Console.WriteLine("___________________________________________________");
                Console.WriteLine("Ви хочете отримати картку?");
                Console.WriteLine("Введiть yes для продовження, та no для вiдмови");

                string work_or_no = Console.ReadLine()!.ToLower();

                if (work_or_no == "no")
                {
                    
                    break;
                }
                else if (work_or_no != "yes")
                {
                    Console.WriteLine("Неправильний ввiд");
                    continue;
                }

                Console.WriteLine("Введiть ваше iм'я");
                string owner = Console.ReadLine()!;

                Console.WriteLine("Введiть бажаний номер ");
                int number = int.Parse(Console.ReadLine()!);


                BankCard card1;

                try
                {
                    Console.WriteLine("Ви хочете задати лiмiт? yes/no");
                    string limitChoice = Console.ReadLine()!.ToLower();

                    if (limitChoice == "yes")
                    {
                        Console.WriteLine("Який встановити лiмiт");
                        int limit = int.Parse(Console.ReadLine()!);

                        card1 = new BankCard(owner, number, limit);
                    }
                    else
                    {
                        card1 = new BankCard(owner, number);
                    }

                    listforbank.Add(card1);


                    Console.WriteLine("Введiть суму для перевiрки:");
                    int sum = int.Parse(Console.ReadLine()!);

                    if (card1.CanPay(sum))
                    {
                        Console.WriteLine("Операцiя дозволена");
                    }
                    else
                    {
                        Console.WriteLine("Перевищено лiмiт");
                    }
                    Console.WriteLine(card1.ToString());
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    continue;
                }
                
            }


            Console.WriteLine($"Створено карток: {BankCard.Count()}");


            string allCardsInfo = string.Join("\n", listforbank.Select(card => card.ToString()));
            Console.WriteLine("Уся iнформацiя про картки:");
            string json = JsonConvert.SerializeObject(listforbank);
            Console.WriteLine(json);
            File.WriteAllText("bankcards.json", json);
            File.ReadAllBytes("bankcards.json");
        }
    }
}






