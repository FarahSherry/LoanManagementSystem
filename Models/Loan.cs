using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoanManagementSystem.Enums;
namespace LoanManagementSystem.Models
{
    public class Loan
    {
        [Key]
        public int LoanId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal LoanAmount { get; set; }


        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal InterestRate { get; set; } // Annual interest rate as a percentage


        [Required]
        public int LoanTermMonths { get; set; }

        [Required]
        public DateTime StartDate { get; set; } = DateTime.Now;

        [Required]
        public LoanTypes LoanType { get; set; }

        [Required]
        public LoanStatus Status { get; set; } = LoanStatus.Active;

        public Customer Customer { get; set; } = null!;

        public ICollection<Payment> Payments { get; set; } = new List<Payment>();

        public DateTime DueDate => StartDate.AddMonths(LoanTermMonths);



        //interest = fayde
        [NotMapped]
        public decimal TotalInterest
        {
            get
            {
                // Simple interest calculation 
                return LoanAmount * (InterestRate / 100) * (LoanTermMonths / 12m);


            }
        }

        //Computed property, not stored in database
        [NotMapped]
        public decimal TotalAmountDue => LoanAmount + TotalInterest;

        [NotMapped]
        public decimal TotalPaid => Payments?.Sum(p => p.PaymentAmount) ?? 0;


        [NotMapped]
        public decimal RemainingBalance => TotalAmountDue - TotalPaid;

        [NotMapped]
        public bool IsOverdue  => Status == LoanStatus.Active && DateTime.Now > DueDate;


    }
}
