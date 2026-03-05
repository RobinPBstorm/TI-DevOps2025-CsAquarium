// See https://aka.ms/new-console-template for more information
using Csharquarium.Models;

Tank monAquarium = new Tank();

TankManager manager = new TankManager(monAquarium);

manager.Run();


//monAquarium.AddFish(new Fish("Colly", false));
