namespace Elephants
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Elephant lucinda = new Elephant() { Name = "Lucinda", EarSize = 33 };
            Elephant lloyd = new Elephant() { Name = "Lloyd", EarSize = 40 };


            /*lucinda.HearMessage("Hello", lloyd);
            lloyd.SpeakTo(lucinda, "Hello");*/


            while (true)
            {

                Console.WriteLine("Press 1 for Lloyd, 2 for Lucinda, 3 to swap, 4 to move Lloyd to Lcinda");
                string? Read = Console.ReadLine();
                if (int.TryParse(Read, out int pressed) && (pressed < 5))
                {

                }
                else
                {
                    Console.WriteLine("Please Enter Number eather 1,2,3 or 4");
                }
                if (pressed == 1)
                {
                    Console.WriteLine("You pressed 1");
                    Console.WriteLine("Calling lloyd.WhoAmI()");
                    lloyd.WhoAmI();
                }
                else if (pressed == 2)
                {
                    Console.WriteLine("You pressed 2");
                    Console.WriteLine("Calling lucinda.WhoAmI()");
                    lucinda.WhoAmI();

                }
                else if (pressed == 3)
                {
                    Console.WriteLine("You pressed 3");
                    Console.WriteLine("References have been swapped");

                    Elephant holder;
                    holder = lloyd;
                    lloyd = lucinda;
                    lucinda = holder;

                }
                else if (pressed == 4)
                {
                    Console.WriteLine("You pressed 4");
                    Console.WriteLine("References have been moved to another object");
                    lloyd = lucinda;
                    lloyd.EarSize = 4321;
                    lloyd.WhoAmI();

                }
                else if (pressed ==5)
                {
                    lucinda.SpeakTo(lloyd, "Hi, Lloyd!");
                }
                else
                {
                    return;

                }
            }


        }
    }
}
