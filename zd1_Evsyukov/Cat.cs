using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd1_Evsyukov
{
    class Cat
    {
        private string name;
        private double ves;
        public Cat(string CatName, double CatVes)
        {
            Name = CatName;
            Ves = CatVes;
        }
        public void Meow()
        {
            Console.WriteLine($"{name}: МЯЯЯЯУ!!!!");
        }
        public void SetCatName(string CatName)
        {

            bool OnlyLetters = true;

            foreach (var ch in CatName)
            {
                if (!char.IsLetter(ch)) OnlyLetters = false;
            }

            if (OnlyLetters)
                name = CatName;
            else
                Console.WriteLine($"{CatName} - неправильное имя!!!");
        }

        public double Ves
        {
            get
            {
                return ves;
            }
            set
            {
                try
                {
                    bool InitConfirm = true;
                    if (value < 0)
                    {
                        Console.WriteLine("Вес не может быть < 0");
                        InitConfirm = false;
                    }
                    else if (value == 0)
                    {
                        Console.WriteLine("Вес не может быть = 0");
                        InitConfirm = false;
                    }
                    if (InitConfirm)
                    {
                        ves = value;
                    }
                }
                catch(Exception ex) { Console.WriteLine($"Ошибка:{ex}"); }
                
            }
        }

        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                bool OnlyLetters = true;
                foreach (var ch in value)
                {
                    if (!char.IsLetter(ch))
                    {
                        OnlyLetters = false;
                    }
                }

                if (OnlyLetters)
                {
                    name = value;
                }
                else
                {
                    Console.WriteLine($"{value} - неправильное имя!!!");
                }
            }
        }
    }
}
