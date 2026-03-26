using System.ComponentModel.DataAnnotations;

namespace CrudWeb.Models
{
	public class CuentaBancaria
	{
		[Key]
		public int Id { get; set; }

		[Display(Name = "Saldo Actual")]
		public decimal Saldo { get; set; }

		// Relación con Persona (Para saber de quién es la cuenta)
		public int PersonaId { get; set; }
		public Persona? Persona { get; set; }

		// Métodos de lógica (adaptados para Web)
		public bool Depositar(decimal cantidad)
		{
			if (cantidad <= 0) return false;
			Saldo += cantidad;
			return true;
		}

		public bool Retirar(decimal cantidad)
		{
			if (cantidad <= 0 || cantidad > Saldo) return false;
			Saldo -= cantidad;
			return true;
		}
	}
}