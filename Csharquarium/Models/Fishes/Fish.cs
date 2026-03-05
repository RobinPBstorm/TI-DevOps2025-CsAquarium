using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Csharquarium.Models.Fishes
{
	public abstract class Fish: Living
	{
		public string Name { get; set; }
		public bool Gender { get; set; }

		public bool IsBusy { get; set; } = false;

		public Fish (string name, bool gender, int age)
		{
			Name = name;
			Gender = gender;
			Age = age;
		}

		public virtual void Eat()
		{
			ChooseTargetToEat();
		}
		public abstract Living ChooseTargetToEat();

		public Fish ChooseTarget()
		{
			if (this.Environnement is not null)
			{
				if (this.Environnement.fishes.Count <= 1)
				{
					return null;
				}
				else
				{
					Fish target;
					do
					{
						target = this.Environnement.fishes[new Random().Next(this.Environnement.fishes.Count)];
					} while (target != this);

					return target;
				}
			}
			else
			{
				return null;
			}
		}

		public override string ToString()
		{
			return $"se nomme {Name}, est du genre {(Gender ? "féminin" : "masculin")}, est âgé {Age} tours et ont {PV} PV.";
		}
	}
}
