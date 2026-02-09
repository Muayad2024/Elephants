using System;
using System.Collections.Generic;
using System.Text;

namespace Elephants
{
    internal class Elephant
    {
        public string Name = "";
        public int EarSize = 0;

        public void WhoAmI()
        {
            Console.WriteLine($"My name is {Name}. \nmy ear size is {EarSize}.");
        }

        public void HearMessage(string message, Elephant whoSaidIt) //whoSaidIt is an object of type Elephant
        {
            Console.WriteLine(Name + " heard a message");
            Console.WriteLine(whoSaidIt.Name + " said this: " + message);

        }

        public void SpeakTo(Elephant whoToTalkTo, string message)
        {
            whoToTalkTo.HearMessage(message, this);   //method inside the method 

        }
    }
}

