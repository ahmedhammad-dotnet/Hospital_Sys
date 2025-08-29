using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using The_End.Models;
using The_End.Repository.IRepository;

namespace The_End.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartRepository cartRepository;
        private readonly UserManager<ApplicationUser> userManager;

        public CartController(ICartRepository cartRepository, UserManager<ApplicationUser> userManager)
        {
            this.cartRepository = cartRepository;
            this.userManager = userManager;
        }
        public IActionResult AddToCart(int count, int productId)
        {
            Cart cart = new Cart()
            {
                Count = count,
                ProductId = productId,
                ApplicationUserId = userManager.GetUserId(User)
            };
            cartRepository.Add(cart);
            cartRepository.Save();
            TempData["success"] = "Add Product To Cart Successfuly";

            return RedirectToAction("Index", "Home");
        }
        public IActionResult Index()
        {
            var ApplicationUserId = userManager.GetUserId(User);

            var cartProduct = cartRepository.GetAll([e => e.Product], e => e.ApplicationUserId == ApplicationUserId).ToList();

            ViewBag.Total = cartProduct.Sum(e => e.Product.ConsultationFee * e.Count);
            return View(cartProduct.ToList());
        }
        public IActionResult Increment(int productId)
        {
            var ApplicationUserId = userManager.GetUserId(User);

            var product = cartRepository.GetOne(expression: e => e.ApplicationUserId == ApplicationUserId && e.ProductId == productId);

            if (product != null)
            {
                product.Count++;
                cartRepository.Save();

                return RedirectToAction("Index");
            }

            return RedirectToAction("NotFound");
        }
        public IActionResult Decrement(int productId)
        {
            var ApplicationUserId = userManager.GetUserId(User);

            var product = cartRepository.GetOne(expression: e => e.ApplicationUserId == ApplicationUserId && e.ProductId == productId);

            if (product != null)
            {
                product.Count--;
                if (product.Count > 0)

                    cartRepository.Save();

                else
                    product.Count = 1;

                return RedirectToAction("Index");
            }

            return RedirectToAction("NotFound");
        }
        public IActionResult Delete(int productId)
        {
            var ApplicationUserId = userManager.GetUserId(User);

            var product = cartRepository.GetOne(expression: e => e.ApplicationUserId == ApplicationUserId && e.ProductId == productId);

            if (product != null)
            {
                cartRepository.Delete(product);
                cartRepository.Save();

                return RedirectToAction("Index");
            }

            return RedirectToAction("NotFound");
        }
    }
}
