using System;
using LabsUtil;

namespace Lab10
{
    public class Organisation : IComparable, IInit, ICloneable
    {

        public string Address { get; private set; }
        private string _name = "";
        public string Name
        {
            get => _name;
            private set
            {
                if (value == "")
                {
                    Console.WriteLine($"Tried setting an empty name to: {this._name}");
                    return;
                }
                _name = value;
            }
        }
        public int AnnualMoneyEarned { get; private set; }
        public Worker[] Workers { get; private set; }
        public int WorkerCount => Workers.Length;

        protected Random random = new();

        #region Constructors    

        public Organisation()
        {
            Address = "";
            Name = "placeholder";
            Workers = [];
        }

        public Organisation(string address, string name, int money, Worker[]? workers = null)
        {
            Address = address;
            Name = name;
            AnnualMoneyEarned = money;
            Workers = workers ?? [];
        }

        public Organisation(Organisation mold)
        {
            Address = mold.Address;
            Name = mold.Name;
            AnnualMoneyEarned = mold.AnnualMoneyEarned;
            Workers = CopyWorkers(mold.Workers);
        }

        #endregion

        #region Queries

        private static Worker[] CopyWorkers(Worker[] workers)
        {
            var copy = new Worker[workers.Length];
            for (int i = 0; i < workers.Length; i++)
            {
                copy[i] = new Worker(workers[i]);
            }

            return copy;
        }

        public string[] GetWorkerNamesWithMinExperience(int minExperience)
        {
            int count = 0;
            foreach (var worker in Workers)
            {
                if (worker.Experience >= minExperience)
                {
                    count++;
                }
            }

            var names = new string[count];
            int index = 0;
            foreach (var worker in Workers)
            {
                if (worker.Experience >= minExperience)
                {
                    names[index] = worker.Name;
                    index++;
                }
            }

            return names;
        }

        public string[] GetWorkerNamesByWorkshop(string workshop)
        {
            int count = 0;
            foreach (var worker in Workers)
            {
                if (worker.Workshop == workshop)
                {
                    count++;
                }
            }

            var names = new string[count];
            int index = 0;
            foreach (var worker in Workers)
            {
                if (worker.Workshop == workshop)
                {
                    names[index] = worker.Name;
                    index++;
                }
            }

            return names;
        }

        public string[] GetWorkerNamesByProfession(string profession)
        {
            int count = 0;
            foreach (var worker in Workers)
            {
                if (worker.Profession == profession)
                {
                    count++;
                }
            }

            var names = new string[count];
            int index = 0;
            foreach (var worker in Workers)
            {
                if (worker.Profession == profession)
                {
                    names[index] = worker.Name;
                    index++;
                }
            }

            return names;
        }
        #endregion

        public virtual void Show()
        {
            Console.WriteLine($"ORGANISATION: {Name}, located at: {Address}, earning: {AnnualMoneyEarned}");
        }

        #region Init
        
        public virtual void Init()
        {

            var name = PstuUtil.TryReadT<string>("Name: ");
            var address = PstuUtil.TryReadT<string>("Address: ");
            var money = PstuUtil.TryReadT<int>("Money earned annually:");
            Name = name;
            Address = address;
            AnnualMoneyEarned = money;
            Workers = [];
        }

        public virtual void RandomInit()
        {
            Name = Guid.NewGuid().ToString();
            Address = Guid.NewGuid().ToString();
            AnnualMoneyEarned = random.Next(100, 10000);
            int workerCount = random.Next(1, 15);
            Workers = new Worker[workerCount];
            for (int i = 0; i < workerCount; i++)
            {
                Workers[i] = new Worker(
                    Guid.NewGuid().ToString(),
                    random.Next(0, 40),
                    Guid.NewGuid().ToString(),
                    Guid.NewGuid().ToString());
            }
        }

        #endregion

        #region Comparable

        public override bool Equals(object? obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            var other = (Organisation)obj;
            if (GetHashCode() != other.GetHashCode())
            {
                return false;
            }

            if (other.Name != Name || other.Address != Address || other.AnnualMoneyEarned != AnnualMoneyEarned)
            {
                return false;
            }

            if (other.Workers.Length != Workers.Length)
            {
                return false;
            }

            for (int i = 0; i < Workers.Length; i++)
            {
                if (!Workers[i].Equals(other.Workers[i]))
                {
                    return false;
                }
            }

            return true;
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(GetType());
            hash.Add(Name);
            hash.Add(Address);
            hash.Add(AnnualMoneyEarned);
            foreach (var worker in Workers)
            {
                hash.Add(worker);
            }

            return hash.ToHashCode();
        }

        public int CompareTo(object? obj)
        {
            if (obj is not Organisation other)
            {
                throw new ArgumentException("Object is not a Organisation.");
            }
            return AnnualMoneyEarned.CompareTo(other.AnnualMoneyEarned);
        }

        #endregion

        public Organisation ShallowCopy() //поверхностное копирование
        {
            return (Organisation)this.MemberwiseClone();
        }

        public virtual object Clone()
        {
            return new Organisation("Клон " + this.Name, this.Address, this.AnnualMoneyEarned, CopyWorkers(this.Workers));
        }
    }
}
