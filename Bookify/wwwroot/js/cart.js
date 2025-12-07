// Shopping Cart Management
class ShoppingCart {
  constructor() {
    this.items = this.loadCart();
    this.updateCartBadge();
    this.renderCart();
  }

  // Load cart from localStorage
  loadCart() {
    const cartData = localStorage.getItem("hotelCart");
    return cartData ? JSON.parse(cartData) : [];
  }

  // Save cart to localStorage
  saveCart() {
    localStorage.setItem("hotelCart", JSON.stringify(this.items));
    this.updateCartBadge();
  }

  // Update cart badge in navigation
  updateCartBadge() {
    const badge = document.getElementById("cartBadge");
    if (badge) {
      const count = this.items.length;
      badge.textContent = count;
      badge.style.display = count > 0 ? "flex" : "none";
    }
  }

  // Add item to cart
  addItem(room) {
    // Check if room already exists in cart
    const existingItem = this.items.find(
      (item) =>
        item.roomId === room.roomId &&
        item.checkIn === room.checkIn &&
        item.checkOut === room.checkOut
    );

    if (existingItem) {
      alert("This room is already in your cart for these dates.");
      return false;
    }

    this.items.push(room);
    this.saveCart();
    this.renderCart();
    return true;
  }

  // Remove item from cart
  removeItem(index) {
    this.items.splice(index, 1);
    this.saveCart();
    this.renderCart();
  }

  // Clear cart
  clearCart() {
    this.items = [];
    this.saveCart();
    this.renderCart();
  }

  // Calculate subtotal
  calculateSubtotal() {
    return this.items.reduce((total, item) => {
      const nights = this.calculateNights(item.checkIn, item.checkOut);
      return total + item.price * nights;
    }, 0);
  }

  // Calculate tax (10%)
  calculateTax() {
    return this.calculateSubtotal() * 0.1;
  }

  // Calculate total
  calculateTotal() {
    return this.calculateSubtotal() + this.calculateTax();
  }

  // Calculate number of nights
  calculateNights(checkIn, checkOut) {
    const checkInDate = new Date(checkIn);
    const checkOutDate = new Date(checkOut);
    const diffTime = Math.abs(checkOutDate - checkInDate);
    const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));
    return diffDays > 0 ? diffDays : 1;
  }

  // Format date for display
  formatDate(dateString) {
    const date = new Date(dateString);
    return date.toLocaleDateString("en-US", {
      year: "numeric",
      month: "short",
      day: "numeric",
    });
  }

  // Render cart items
  renderCart() {
    const cartItemsContainer = document.getElementById("cartItems");
    const emptyCart = document.getElementById("emptyCart");
    const checkoutBtn = document.getElementById("checkoutBtn");

    if (!cartItemsContainer) return;

    if (this.items.length === 0) {
      emptyCart.style.display = "block";
      checkoutBtn.disabled = true;
      this.updateSummary();
      return;
    }

    emptyCart.style.display = "none";
    checkoutBtn.disabled = false;

    cartItemsContainer.innerHTML = this.items
      .map(
        (item, index) => `
      <div class="cart-item">
        <div class="cart-item-image" style="background-image: url('${
          item.image || "https://via.placeholder.com/150"
        }')"></div>
        <div class="cart-item-details">
          <div class="cart-item-header">
            <div class="cart-item-title">${item.roomName || "Room"}</div>
            <button class="cart-item-remove" onclick="cart.removeItem(${index})" title="Remove">
              <i class="fas fa-times"></i>
            </button>
          </div>
          <div class="cart-item-info">
            <span><i class="fas fa-users"></i> ${item.guests || 2} Guests</span>
            <span><i class="fas fa-bed"></i> ${item.beds || 1} Bed${
          item.beds > 1 ? "s" : ""
        }</span>
            <span><i class="fas fa-bath"></i> ${item.baths || 1} Bath</span>
          </div>
          <div class="cart-item-dates">
            <div class="date-group">
              <span class="date-label">Check In</span>
              <span class="date-value">${this.formatDate(item.checkIn)}</span>
            </div>
            <div class="date-group">
              <span class="date-label">Check Out</span>
              <span class="date-value">${this.formatDate(item.checkOut)}</span>
            </div>
          </div>
        </div>
        <div class="cart-item-price">
          <span class="price-per-night">$${item.price}/night</span>
          <span class="price-total">$${(
            item.price * this.calculateNights(item.checkIn, item.checkOut)
          ).toFixed(2)}</span>
        </div>
      </div>
    `
      )
      .join("");

    this.updateSummary();
  }

  // Update summary section
  updateSummary() {
    const subtotal = this.calculateSubtotal();
    const tax = this.calculateTax();
    const total = this.calculateTotal();

    const subtotalEl = document.getElementById("subtotal");
    const taxEl = document.getElementById("tax");
    const totalEl = document.getElementById("total");

    if (subtotalEl) subtotalEl.textContent = `$${subtotal.toFixed(2)}`;
    if (taxEl) taxEl.textContent = `$${tax.toFixed(2)}`;
    if (totalEl) totalEl.textContent = `$${total.toFixed(2)}`;

    // Update cart subtitle
    const cartSubtitle = document.getElementById("cartSubtitle");
    if (cartSubtitle) {
      const itemCount = this.items.length;
      cartSubtitle.textContent = `${itemCount} ${
        itemCount === 1 ? "room" : "rooms"
      } in your cart`;
    }
  }

  // Get cart data for checkout
  getCartData() {
    return {
      items: this.items,
      subtotal: this.calculateSubtotal(),
      tax: this.calculateTax(),
      total: this.calculateTotal(),
    };
  }
}

// Initialize cart
const cart = new ShoppingCart();

// Proceed to checkout
async function proceedToCheckout() {
  if (cart.items.length === 0) {
    alert("Your cart is empty!");
    return;
  }

  // Check authentication
  if (!authManager.isAuthenticated()) {
    alert("Please login to proceed with checkout.");
    window.location.href = "login & signup/Login.html";
    return;
  }

  const userId = authManager.getUserId();
  if (!userId) {
    alert("User information not found. Please login again.");
    window.location.href = "login & signup/Login.html";
    return;
  }

  // Show loading
  const checkoutBtn = document.getElementById("checkoutBtn");
  const originalText = checkoutBtn?.textContent;
  if (checkoutBtn) {
    checkoutBtn.disabled = true;
    checkoutBtn.textContent = "Processing...";
  }

  try {
    // Create bookings for all cart items
    const bookings = [];
    let totalAmount = 0;

    for (const item of cart.items) {
      const checkIn = new Date(item.checkIn);
      const checkOut = new Date(item.checkOut);
      const nights = Math.ceil((checkOut - checkIn) / (1000 * 60 * 60 * 24));
      const itemTotal = item.price * nights;

      const bookingData = {
        userId: parseInt(userId),
        roomId: item.roomId || 1, // Default to 1 if not specified
        checkIn: checkIn.toISOString(),
        checkOut: checkOut.toISOString(),
      };

      const result = await apiService.createBooking(bookingData);

      if (result.success) {
        bookings.push(result.data);
        totalAmount += itemTotal;
      } else {
        throw new Error(
          result.error || "Failed to create booking for " + item.roomName
        );
      }
    }

    // Create payment for total amount
    if (bookings.length > 0 && totalAmount > 0) {
      // For now, just redirect to success page
      // In production, integrate with Stripe here
      cart.clearCart();
      window.location.href = "/Bookify.web/Payment/Success.html";
    } else {
      throw new Error("No bookings were created");
    }
  } catch (error) {
    console.error("Checkout error:", error);
    alert("Checkout failed: " + error.message);
    if (checkoutBtn) {
      checkoutBtn.disabled = false;
      checkoutBtn.textContent = originalText || "Proceed to Checkout";
    }
  }
}

// Function to add room to cart (called from rooms page)
function addToCart(roomData) {
  if (cart.addItem(roomData)) {
    // Show success message
    const message = document.createElement("div");
    message.className = "cart-success-message";
    message.innerHTML =
      '<i class="fas fa-check-circle"></i> Room added to cart!';
    document.body.appendChild(message);

    setTimeout(() => {
      message.classList.add("show");
    }, 10);

    setTimeout(() => {
      message.classList.remove("show");
      setTimeout(() => message.remove(), 300);
    }, 2000);
  }
}

// Update cart badge on all pages
function updateCartBadgeGlobal() {
  const cartData = localStorage.getItem("hotelCart");
  const items = cartData ? JSON.parse(cartData) : [];
  const badge = document.getElementById("cartBadge");
  if (badge) {
    const count = items.length;
    badge.textContent = count;
    badge.style.display = count > 0 ? "flex" : "none";
  }
}

// Initialize cart badge on page load
document.addEventListener("DOMContentLoaded", () => {
  updateCartBadgeGlobal();
});
