using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpensesPlanning.Models
{
	public class Account
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public Guid accountid { get; set; }
		public string name { get; set; }
		public string email { get; set; }

		public string password { get; set; }
	}
}
