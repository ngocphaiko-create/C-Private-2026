using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Bai_3
{
    class Character
    {
        private int _id;
        private string _name;
        private int _hp;
        private int _damage;
        public int Id
        {
            get { return _id; }
        }
        public string Name { get; private set; }
        public int Hp
        {
            get { return _hp; }
        }
        public int Damage
        {
            get { return _damage; }
        }
        public Character()
        {
            _id = 0;
            Name = "Unknown";
            _hp = 100;
            _damage = 10;
        }
        public Character(int id, string name, int hp, int damage)
        {
            _id = id;
            _name = name;
            _hp=hp;
            _damage=damage;
        }
        public virtual string GetInfo()
        {
            return "ID:" + _id + "|Name:"  + _name +  "|HP: " + _hp + "|Damage" + _damage;
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int , Character> a = new Dictionary<int , Character>();
            Character b = new Character(1,"Knight",100,30);
            Console.WriteLine(b.GetInfo());
            Character c = new Character(2, "Goblin", 50, 10);
            Console.WriteLine(c.GetInfo());

        }
    }
}
