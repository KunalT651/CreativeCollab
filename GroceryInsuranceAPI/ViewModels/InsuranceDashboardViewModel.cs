using System.Collections.Generic;
using GroceryInsuranceAPI.DTOs;

namespace GroceryInsuranceAPI.ViewModels
{
    public class InsuranceDashboardViewModel
    {
        public IEnumerable<InsurancePolicyDTO> Policies { get; set; }
        public IEnumerable<ClaimDTO> Claims { get; set; }
        public IEnumerable<ReimbursementDTO> Reimbursements { get; set; }
    }
}