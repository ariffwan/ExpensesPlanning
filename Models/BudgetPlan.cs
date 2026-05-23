using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpensesPlanning.Models
{
	public class BudgetPlan
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public Guid budgetplanid { get; set; }
		public DateOnly month { get; set; }
		public string year { get; set; }
		public string createddate { get; set; }
		public Guid accountid { get; set; } //foreign key linked to account table

	}
}
