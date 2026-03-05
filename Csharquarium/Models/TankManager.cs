using Csharquarium.Models.Fishes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Csharquarium.Models
{
	public class TankManager
	{
		private Tank tank;

		public Tank Tank
		{
			get { return tank; }
		}

		public TankManager (Tank tank)
		{
			this.tank = tank;
		}

		public void Run()
		{
			string responseUser;
			do
			{
				AvailableAction();
				Console.WriteLine("Quel action choissisez vous ? \n");
				responseUser = Console.ReadLine();

				ApplyAction(responseUser);

				NextTurn();
				if (Tank.fishes.Count > 0)
				{
					FishAction();
				}

				DisplayTankInfo();
			} while (responseUser != "q");
		}

		private void FishAction()
		{
			AllFishNotBusy();
			while (!AllFishesActionDone())
			{

				int fishindex = new Random().Next(this.Tank.fishes.Count);

				Fish fish = this.Tank.fishes[fishindex];
				if (!fish.IsBusy)
				{
					if (fish.PV <= 5)
					{
						fish.Eat();
					}
					else
					{
						Fish partner = fish.ChooseTarget();

						if (partner is not null && partner.GetType() == fish.GetType() && !partner.IsBusy)
						{
							// Hermaphrodite opportuniste
							if ((fish is Clownfish || fish is Sole) && partner.Gender == fish.Gender) 
							{
								partner.Gender = !partner.Gender;
							}

							if (partner.Gender != fish.Gender)
							{
								Console.WriteLine($"Quel est le nom du bébé {fish.GetType().Name} ?");
								string name = Console.ReadLine();

								bool gender = new Random().Next(2) >= 1;

								switch (fish.GetType().Name.ToLower())
								{
									case "grouper":
										fish = new Grouper(name, gender);
										break;
									case "tuna":
										fish = new Tuna(name, gender);
										break;
									case "clowfish":
										fish = new Clownfish(name, gender);
										break;
									case "sole":
										fish = new Sole(name, gender);
										break;
									case "seabass":
										fish = new SeaBass(name, gender);
										break;
									case "carp":
										fish = new Carp(name, gender);
										break;
								}

							}

							partner.IsBusy = true;
						}
						else
						{
							Console.WriteLine($"{fish.Name} ne fait rien");
						}
					}
					fish.IsBusy = true;
				}
			}

		}
		private void NextTurn()
		{
			foreach (SeaWeed seaWeed in Tank.seaWeeds)
			{
				seaWeed.PV += 2;
				seaWeed.Age++;

				if (seaWeed.Age >= 20)
				{
					seaWeed.PV = 0;
				}
			}

			for( int i =0; i < this.Tank.fishes.Count; i++)
			{
				Fish fish = this.Tank.fishes[i];
				fish.PV--;
				fish.Age++;

				if (fish.Age >= 20)
				{
					fish.PV = 0;
					i--;
				}
			}
		} 
		private void AllFishNotBusy()
		{
			foreach (Fish fish in this.Tank.fishes)
			{
				fish.IsBusy = false;
			}
		}

		private bool AllFishesActionDone()
		{
			bool done = false;
			int index = 0;

			while (!done && index < this.Tank.fishes.Count)
			{
				if (!this.Tank.fishes[index].IsBusy)
				{
					done = true;
				}
			}
			return done;
		}

		private void ApplyAction(string? responseUser)
		{
			switch (responseUser.ToLower())
			{
				case "a":
					AddSeaWeeds();
					break;
				case "p":
					AddFishes();
					break;
				case "q":
					Console.WriteLine("Au revoir");
					break;
				default:
					Console.WriteLine("Commande incorecte");
					break;
			}
		}


		private void AvailableAction()
		{
			Console.WriteLine("Ajouter des algues - a");
			Console.WriteLine("Ajouter des poissons - p");
			Console.WriteLine("Quitter - q\n");
		}

		private void DisplayTankInfo()
		{
			Console.WriteLine("- - - - -");
			Console.WriteLine(this.Tank);
			Console.WriteLine("- - - - -");
		}

		private void AddSeaWeeds()
		{
			Console.WriteLine("Combien d'algue voulez-vous ?");
			string responseUser;
			int seaWeedNumber = 0;
			do
			{
				responseUser = Console.ReadLine();
			} while (!int.TryParse(responseUser, out seaWeedNumber) || seaWeedNumber < 0);


			for (int i = 0; i < seaWeedNumber; i++)
			{
				responseUser = null;
				int age;
				do
				{
					Console.WriteLine("Quel age a votre algue?");
					responseUser = Console.ReadLine();
				} while (!int.TryParse(responseUser, out age) || age < 0 || age > 20);

				this.tank.AddSeaWeed(new SeaWeed(age));
			}
		}

		private void AddFishes()
		{
			Console.WriteLine("Combien de poisson voulez-vous ?");
			string responseUser;
			int fishNumber = 0;
			do
			{
				responseUser = Console.ReadLine();
			} while (!int.TryParse(responseUser, out fishNumber) || fishNumber < 0);

			for (int i = 0; i < fishNumber; i++)
			{
				int species;
				responseUser = null;
				do {
					Console.WriteLine("Quel est l'espèce de ce poisson ?\n");
					Console.WriteLine("1 - Mérou\t2 - Thon\t3 - Poisson-Clown\t4 - Sole\t5 - Bar\t6 - Carpe");
					responseUser = Console.ReadLine();
				} while (!int.TryParse(responseUser, out species) || species < 1 || species > 6);

				Console.WriteLine("Donnez un nom à votre poisson");
				string name = Console.ReadLine();

				Console.WriteLine("Quel est son genre? 0 - Male et 1 - Female");
				string gender = Console.ReadLine();

				responseUser = null;
				int age;
				do
				{
					Console.WriteLine("Quel age a votre poisson?");
					responseUser = Console.ReadLine();
				} while (!int.TryParse(responseUser, out age) || age < 0 || age > 20);


				Fish fish = null;

				switch(species)
				{
					case 1:
						fish = new Grouper(name, gender == "1", age);
						break;
					case 2:
						fish = new Tuna(name, gender == "1", age);
						break;
					case 3:
						fish = new Clownfish(name, gender == "1", age);
						break;
					case 4:
						fish = new Sole(name, gender == "1", age);
						break;
					case 5:
						fish = new SeaBass(name, gender == "1", age);
						break;
					case 6:
						fish = new Carp(name, gender == "1", age);
						break;
				}

				if (fish is not null)
				{
					fish.Environnement = this.Tank;
					this.tank.AddFish(fish);
				}

			}
		}

	}
}
