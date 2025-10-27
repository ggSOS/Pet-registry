using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet_registry
{
    public abstract class Animal
    {
        private Guid _id;
        public Guid Id {
            get {  return _id; }
        }

        private string _name;
        public String Name {
            get { return _name; }
        }

        private int _age;
        public int Age {
            get { return _age; }
        }

        private string _especie;
        public String Especie
        {
            get { return _especie; }
        }

        private static ObservableCollection<Animal> _animals = new ObservableCollection<Animal>();
        public static ObservableCollection<Animal> Animals
        {
            get { return _animals; }
        }


        public Animal(string name, int age, string especie)
        {
            _animals.Add(this);
            this._id = Guid.NewGuid();
            this._name = name;
            this._age = age;
            this._especie = especie;
        }

        public void DeleteAnimal()
        {
            _animals.Remove(this);
        }


        public virtual int GetFee() {  return 0; }
    }
}
