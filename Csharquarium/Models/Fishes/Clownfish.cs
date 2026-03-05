using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharquarium.Models.Fishes
{
	public class Clownfish : CarnivorousFish
	{
		public Clownfish(string name, bool gender, int age = 0) : base(name, gender, age)
		{
		}

		public override string ToString()
		{
			return $"Ce poisson-clown {base.ToString()}";
		}
	}
}
