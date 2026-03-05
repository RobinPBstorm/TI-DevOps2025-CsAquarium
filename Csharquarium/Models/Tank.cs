using Csharquarium.Models.Fishes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharquarium.Models
{
	public class Tank
	{
		public List<SeaWeed> seaWeeds;
		public List<Fish> fishes;

		public Tank () :this (new List<SeaWeed>(), new List<Fish>()) { }
		public Tank(List<SeaWeed> seaWeeds, List<Fish> fishes)
		{
			this.seaWeeds = seaWeeds;
			this.fishes = fishes;
		}

		public void AddFish(Fish fish)
		{
			this.fishes.Add(fish);
		}
		public void AddFishes(params Fish[] fishes)
		{
			this.fishes.AddRange(fishes);
		}


		public void AddSeaWeed(SeaWeed seaWeed)
		{
			this.seaWeeds.Add(seaWeed);
		}
		public void AddSeaWeeds(params SeaWeed[] seaWeeds)
		{
			this.seaWeeds.AddRange(seaWeeds);
		}

		public override string ToString()
		{
			string message = "Dans mon aquarium, il y a:\n";
			message += $"- {seaWeeds.Count} algue(s)\n";
			message += $"- {fishes.Count} poisson(s)\n";

			foreach (Fish fish in this.fishes)
			{
				message += fish.ToString() + "\n" ;
			}

			return message;
		}

		public void Remove(Living living)
		{
			if (living is  Fish fish)
			{
				this.fishes.Remove(fish);
			}
			else if (living is SeaWeed seaWeed)
			{
				this.seaWeeds.Remove(seaWeed);
			}
		}

	}
}
