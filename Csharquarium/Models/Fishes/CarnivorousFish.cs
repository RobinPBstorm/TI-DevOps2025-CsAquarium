using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharquarium.Models.Fishes
{
	public class CarnivorousFish : Fish
	{
		public CarnivorousFish(string name, bool gender, int age) : base(name, gender, age)
		{
		}

		public override Living ChooseTargetToEat()
		{
			Fish target = this.ChooseTarget();

			if (target.GetType() == this.GetType())
			{
				return null;
			}
			return target;
		}
		public override void Eat()
		{
			Fish target = (Fish)ChooseTargetToEat();

			if (target is not null)
			{
				Console.WriteLine($" {Name} attaque {target.Name} ");
				target.PV -= 4;
				target.IsBusy = true;

				this.PV += 5;
			}
			else
			{
				Console.WriteLine($"{Name} rate sa nourriture");
			}
		}
	}
}
