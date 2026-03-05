using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharquarium.Models.Fishes
{
	public class Grouper : CarnivorousFish
	{
		public Grouper(string name, bool gender, int age = 0) : base(name, gender, age)
		{
			if (age < 10)
			{
				gender = false;
			}
			else
			{
				gender = true;
			}
		}

		public override string ToString()
		{
			return $"Ce mérou {base.ToString()}";
		}
	}
}
