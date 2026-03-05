using Csharquarium.Models.Fishes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharquarium.Models
{
	/// <summary>
	/// Classe abstraite de nos créature vivante
	/// </summary>
	public abstract class Living
	{
		/// <summary>
		/// Les points de vie de créature
		/// </summary>
		private int _pv = 10;

		public int PV
		{
			get { return _pv; }
			set 
			{ 
				_pv = value; 
				if (_pv < 0)
				{
					OnDeath.Invoke(this);
				}
			}
		}


		/// <summary>
		/// La créature est-elle encore vivante ?
		/// </summary>
		public bool IsAlive { 
			get { 
				return PV > 0;
			} 
		}
		/// <summary>
		/// Nombre de tour qu'a vécu la créature
		/// </summary>
		public int Age { get; set; } = 0;

		private Tank _environnement;
		public Tank Environnement { 
			get { return _environnement; }
			set
			{
				_environnement = value;
				OnDeath += _environnement.Remove;
			}
		}

		public event Action<Living> OnDeath;
	}
}
