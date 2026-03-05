using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharquarium.Models.Fishes
{
	public class herbivorousFish : Fish
	{
		public herbivorousFish(string name, bool gender, int age) : base(name, gender, age)
		{
		}

		public override Living ChooseTargetToEat()
		{
			if (this.Environnement is not null)
			{
				if (this.Environnement.seaWeeds.Count == 0)
				{
					return null;
				}
				else
				{
					SeaWeed target = this.Environnement.seaWeeds[new Random().Next(this.Environnement.seaWeeds.Count)];
					
					return target;
				}
			}
			else
			{
				return null;
			}
		}
		public override void Eat()
		{
			SeaWeed seaWeed = (SeaWeed)ChooseTargetToEat();

			if (seaWeed is not null)
			{
				Console.WriteLine($"{Name} mange une algue");
				seaWeed.PV -= 2;
				this.PV += 3;
			}
			else
			{
				Console.WriteLine($"{Name} n'a pas trouvé d'algue");
			}
		}
	}
}
