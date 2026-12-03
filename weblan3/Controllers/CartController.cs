using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json; // Hoặc dùng System.Text.Json tùy project của bạn
using System.Text.Json.Serialization;
using weblan3.AppData;
using weblan3.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace weblan3.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDBcontext _context;

        public CartController(AppDBcontext context)
        {
            _context = context;
        }

        // 1. Lấy giỏ hàng từ Session
        private List<CartItem> GetCartItems()
        {
            var session = HttpContext.Session;
            string jsoncart = session.GetString("CART_KEY");
            if (jsoncart != null)
            {
                return JsonConvert.DeserializeObject<List<CartItem>>(jsoncart) ?? new List<CartItem>();
            }
            return new List<CartItem>();
        }

        // 2. Lưu giỏ hàng vào Session
        private void SaveCartSession(List<CartItem> list)
        {
            var session = HttpContext.Session;
            string jsoncart = JsonConvert.SerializeObject(list);
            session.SetString("CART_KEY", jsoncart);
        }

        // 3. Hiển thị trang giỏ hàng (Khớp với ảnh mẫu)
        public IActionResult Index()
        {
            var cart = GetCartItems();
            return View(cart);
        }

        // 4. Thêm sản phẩm vào giỏ hàng
        public IActionResult AddToCart(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound("Không tìm thấy sản phẩm");
            }

            var cart = GetCartItems();
            var cartItem = cart.Find(p => p.ProductId == id);

            // Lấy giá sau khi đã tính discount (nếu có) hoặc giá gốc
            // Ép kiểu ép buộc (cast) mọi thứ về decimal để tính toán
            decimal finalPrice = (decimal)product.Price - (decimal)(product.Discount ?? 0);

            if (cartItem == null)
            {
                // Nếu chưa có trong giỏ thì thêm mới với số lượng = 1
                cart.Add(new CartItem()
                {
                    ProductId = product.Id,
                    ProductName = product.Name ?? "",
                    Price = finalPrice,
                    Image = product.image ?? "",
                    Quantity = 1
                });
            }
            else
            {
                // Nếu có rồi thì tăng số lượng lên 1
                cartItem.Quantity++;
            }

            SaveCartSession(cart);
            return RedirectToAction(nameof(Index));
        }

        // 5. Xóa 1 sản phẩm khỏi giỏ hàng
        public IActionResult RemoveCart(int id)
        {
            var cart = GetCartItems();
            var cartItem = cart.Find(p => p.ProductId == id);
            if (cartItem != null)
            {
                cart.Remove(cartItem);
            }
            SaveCartSession(cart);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult UpdateCart(Dictionary<int, int> quantities)
        {
            // Lấy giỏ hàng hiện tại từ Session
            var cart = GetCartItems();

            // Duyệt qua từng sản phẩm trong giỏ
            foreach (var item in cart)
            {
                // Nếu có ID sản phẩm này trong danh sách gửi lên
                if (quantities.ContainsKey(item.ProductId))
                {
                    // Lấy số lượng mới mà người dùng vừa nhập
                    int newQuantity = quantities[item.ProductId];

                    // Đảm bảo số lượng phải lớn hơn 0, nếu nhập bậy bạ số âm thì tự trả về 1
                    item.Quantity = newQuantity > 0 ? newQuantity : 1;
                }
            }

            // Lưu ngược lại vào Session
            SaveCartSession(cart);

            // Xong việc thì load lại trang giỏ hàng
            return RedirectToAction(nameof(Index));
        }

        // Thêm thẻ [Authorize] để hệ thống tự động chặn những ai chưa đăng nhập
        // 1. Hàm này dùng để hiển thị màn hình Xác nhận đơn hàng (GET)
        [Authorize]
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCartItems();
            if (cart.Count == 0)
            {
                return RedirectToAction("Index");
            }

            // Đẩy danh sách giỏ hàng ra View để khách hàng đối chiếu
            return View(cart);
        }

        // 2. Hàm này xử lý lưu Database khi khách bấm nút "Chốt đơn" ở màn hình trên (POST)
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ConfirmCheckout(string address)
        {
            var cart = GetCartItems();
            if (cart.Count == 0) return RedirectToAction("Index");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Bổ sung đầy đủ dữ liệu cho các cột bị NULL trong ảnh của bạn
            var order = new Order
            {
                UserId = userId,
                address = address ?? "Nhận tại cửa hàng", 
                Status = "Chờ xử lý",                     
                CreatedAt = DateTime.Now                  
            };

            _context.Add(order);
            await _context.SaveChangesAsync();

            // Đổ dữ liệu vào bảng OrderProduct
            foreach (var item in cart)
            {
                var orderDetail = new OrderProduct
                {
                    OrderId = (int)order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = (double)item.Price
                };
                _context.Add(orderDetail);
            }
            await _context.SaveChangesAsync();

            // Xóa giỏ hàng và chuyển sang trang thành công
            HttpContext.Session.Remove("CART_KEY");
            return RedirectToAction("CheckoutSuccess");
        }

        // Trang thông báo đặt hàng thành công
        public IActionResult CheckoutSuccess()
        {
            return View();
        }
    }
}