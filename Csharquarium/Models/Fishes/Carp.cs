using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharquarium.Models.Fishes
{
	public class Carp : herbivorousFish
	{
		public Carp(string name, bool gender, int age = 0) : base(name, gender, age)
		{
		}

		public override string ToString()
		{
			return $"Cette carpe {base.ToString()}";
		}
	}
}
