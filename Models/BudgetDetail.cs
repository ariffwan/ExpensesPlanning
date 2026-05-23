using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpensesPlanning.Models
{
	public class BudgetDetail
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public Guid budgetdetailid { get; set; }
		public string name { get; set; }
		public decimal plannedamount { get; set; }
		public decimal actualamount {  get; set; }
		public decimal differencesamount { get; set; }
		public string remarks { get; set; }
		public Guid budgetplanid { get; set; } //foreign key linked to budget plan table
	}
}
