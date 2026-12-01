// Author: Layan
// Purpose: MVC controller for UC7 Earn and Redeem Loyalty Points: the customer's Rewards page.

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrailKit.Application.Services;

namespace TrailKit.Web.Controllers
{
    /// <summary>
    /// Pages for customers to see their loyalty points (UC7).
    /// </summary>
    [Authorize(Roles = "Customer")]
    public class LoyaltyController : Controller
    {
        /// <summary>The UC7 business logic.</summary>
        private readonly ILoyaltyService _loyaltyService;

        /// <summary>
        /// Creates the controller.
        /// </summary>
        /// <param name="loyaltyService">The UC7 business logic.</param>
        public LoyaltyController(ILoyaltyService loyaltyService)
        {
            _loyaltyService = loyaltyService;
        }

        /// <summary>
        /// GET /Loyalty/Rewards: the signed-in customer's points, tier and what they are worth.
        /// </summary>
        /// <returns>The Rewards page.</returns>
        public IActionResult Rewards()
        {
            return View(_loyaltyService.GetRewards(GetCustomerId()));
        }

        /// <summary>
        /// Gets the signed-in customer's ID, saved in the login cookie at sign-in.
        /// </summary>
        /// <returns>The customer ID.</returns>
        private int GetCustomerId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }
    }
}
