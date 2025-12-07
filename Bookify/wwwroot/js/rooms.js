// Room data - will be loaded from API
let rooms = [
  {
    id: 1,
    name: "Junior Rooms",
    price: 600,
    guests: 2,
    beds: 2,
    baths: 1,
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered.",
    image:
      "https://www.themarkhotel.com/app/uploads/2015/04/Courtyard-Junior-Suite-Bedroom-2000x1333.jpg",
  },
  {
    id: 2,
    name: "Family Rooms",
    price: 600,
    originalPrice: 800,
    guests: 2,
    beds: 2,
    baths: 1,
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered.",
    image:
      "https://th.bing.com/th/id/R.327f95df78b667c14f8f65e653681915?rik=gXEofZnE2FCxcQ&pid=ImgRaw&r=0",
  },
  {
    id: 3,
    name: "Single Rooms",
    price: 750,
    guests: 2,
    beds: 2,
    baths: 1,
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered.",
    image:
      "https://www.subicbaytravelershotel.com/wp-content/uploads/2020/06/20190603_170950-scaled.jpg",
  },
  {
    id: 4,
    name: "Deluxe Rooms",
    price: 800,
    guests: 2,
    beds: 2,
    baths: 1,
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered.",
    image:
      "https://tse2.mm.bing.net/th/id/OIP.fguG8RI9hUIpKQq40NHP2QHaE8?cb=ucfimg2&ucfimg=1&rs=1&pid=ImgDetMain&o=7&rm=3",
  },
  {
    id: 5,
    name: "Premium Rooms",
    price: 1000,
    guests: 2,
    beds: 2,
    baths: 1,
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered.",
    image:
      "https://tse2.mm.bing.net/th/id/OIP.3T2ADYWRNRgNSGzvGKzpogHaE8?cb=ucfimg2&ucfimg=1&rs=1&pid=ImgDetMain&o=7&rm=3",
  },
  {
    id: 6,
    name: "VIP Rooms",
    price: 1200,
    guests: 2,
    beds: 2,
    baths: 1,
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered.",
    image:
      "https://th.bing.com/th/id/R.508fb2450d4ce992371e08e564b562ef?rik=7XRcmwesw0fdsg&riu=http%3a%2f%2forussey1.com%2fuserfiles%2fthumbs%2f6u7b2128_29_30_tonemapped(1).jpg&ehk=el2QwalDsDHHmnnAYwj%2frGvHjWHqtyMCEc2hj937C2s%3d&risl=&pid=ImgRaw&r=0",
  },
];

// دالة لمعالجة أخطاء الصور
function handleImageError(imgElement) {
  // صورة افتراضية عندما تفشل الصورة الأصلية
  imgElement.style.backgroundColor = "#e0e0e0";
  imgElement.style.backgroundImage = "none";
  imgElement.innerHTML =
    '<div style="display: flex; align-items: center; justify-content: center; height: 100%; color: #888;">Image not available</div>';
  console.warn(
    "Failed to load image for:",
    imgElement.dataset.roomName || "Unknown room"
  );
}

// دالة لتحميل الصور بشكل صحيح
function loadImage(imgElement, url) {
  const img = new Image();
  img.onload = function () {
    imgElement.style.backgroundImage = `url('${url}')`;
  };
  img.onerror = function () {
    handleImageError(imgElement);
  };
  img.src = url;
}

// Load rooms from API
async function loadRoomsFromAPI() {
  try {
    // Try to get room types from API
    const result = await apiService.getRoomTypes();

    if (result.success && result.data && result.data.length > 0) {
      // Map API data to room format
      rooms = result.data.map((roomType, index) => ({
        id: roomType.roomTypeId,
        name: roomType.rName || roomType.RName,
        price: roomType.price,
        guests: 2, // Default, can be enhanced
        beds: 1,
        baths: 1,
        description:
          roomType.description || "Luxury room with modern amenities",
        image:
          rooms[index]?.image ||
          "https://via.placeholder.com/400x300?text=Room",
      }));
    }
    // If API fails, use hardcoded data as fallback
  } catch (error) {
    console.warn("Failed to load rooms from API, using fallback data:", error);
  }
}

// Populate rooms list
function populateRooms() {
  const roomsList = document.getElementById("roomsList");
  if (!roomsList) return;

  roomsList.innerHTML = rooms
    .map(
      (room) => `
                <div class="room-card">
                    <div class="room-image" 
                         data-room-name="${room.name}"
                         style="background-image: url('${room.image}')">
                        <div class="price-tag">$${room.price} / Night</div>
                    </div>
                    <div class="room-info">
                        <h3>${room.name}</h3>
                        <div class="room-features">
                            <span>👥 ${room.guests} Guests</span>
                            <span>🛏 ${room.beds} beds</span>
                            <span>🚿 ${room.baths} Bath</span>
                        </div>
                        <p class="room-description">${room.description}</p>
                        ${
                          room.originalPrice
                            ? `<p class="original-price">Price: $${room.originalPrice}/per night</p>`
                            : ""
                        }
                        <div style="display: flex; gap: 10px; margin-top: 10px;">
                          <button class="btn-secondary" onclick="showRoomDetails(${
                            room.id
                          })">Read More →</button>
                          <button class="btn-add-to-cart" onclick="addRoomToCart(${
                            room.id
                          })" title="Add to Cart">
                            <i class="fas fa-shopping-cart"></i> Add to Cart
                          </button>
                        </div>
                    </div>
                </div>
            `
    )
    .join("");

  // تحميل الصور بعد إنشاء العناصر
  setTimeout(() => {
    document.querySelectorAll(".room-image").forEach((imgElement, index) => {
      if (rooms[index]) {
        loadImage(imgElement, rooms[index].image);
      }
    });
  }, 100);
}

// Show room details
function showRoomDetails(roomId) {
  const room = rooms.find((r) => r.id === roomId);
  if (!room) return;

  // تحديث البيانات في صفحة التفاصيل
  document.getElementById("breadcrumbRoomName").textContent = room.name;
  document.getElementById("detailRoomName").textContent = room.name;
  document.getElementById("detailPrice").textContent = `$${room.price}`;
  document.getElementById("detailGuests").textContent = `${room.guests} Guests`;
  document.getElementById("detailBeds").textContent = `${room.beds} Beds`;
  document.getElementById("detailBaths").textContent = `${room.baths} Bath`;
  document.getElementById("detailDescription").textContent = room.description;

  // تحميل الصورة الرئيسية
  const detailImage = document.getElementById("detailMainImage");
  loadImage(detailImage, room.image);
  detailImage.dataset.roomName = room.name;

  // تحديث خيارات النوع
  document.getElementById(
    "roomTypeSelect"
  ).innerHTML = `<option>${room.name}</option>`;

  // تحديث خيارات الحجز
  updateBookingFormOptions(room);

  showPage("details");
}

// تحديث خيارات نموذج الحجز
function updateBookingFormOptions(selectedRoom) {
  const roomTypeSelect = document.getElementById("bookingRoomType");
  const roomSelect = document.getElementById("bookingRoomSelect");

  // تحديث أنواع الغرف
  roomTypeSelect.innerHTML = "<option>Select Type</option>";
  rooms.forEach((room) => {
    const option = document.createElement("option");
    option.value = room.id;
    option.textContent = room.name;
    if (room.id === selectedRoom.id) {
      option.selected = true;
    }
    roomTypeSelect.appendChild(option);
  });

  // تحديث خيارات الغرف
  roomSelect.innerHTML = "<option>Select Room</option>";
  for (let i = 1; i <= 3; i++) {
    const option = document.createElement("option");
    option.value = `${selectedRoom.id}0${i}`;
    option.textContent = `Room ${selectedRoom.id}0${i}`;
    roomSelect.appendChild(option);
  }

  // تحديث التواريخ الافتراضية
  const today = new Date();
  const tomorrow = new Date(today);
  tomorrow.setDate(tomorrow.getDate() + 1);

  const formatDate = (date) => date.toISOString().split("T")[0];

  document.getElementById("bookingCheckIn").value = formatDate(today);
  document.getElementById("bookingCheckOut").value = formatDate(tomorrow);
}

// Page navigation
function showPage(page) {
  // إخفاء جميع الصفحات
  document.getElementById("roomsListPage").classList.add("hidden");
  document.getElementById("roomDetailsPage").classList.add("hidden");
  document.getElementById("bookingPage").classList.add("hidden");

  // إظهار الصفحة المطلوبة
  if (page === "rooms") {
    document.getElementById("roomsListPage").classList.remove("hidden");
  } else if (page === "details") {
    document.getElementById("roomDetailsPage").classList.remove("hidden");
  } else if (page === "booking") {
    document.getElementById("bookingPage").classList.remove("hidden");
    // إذا كانت هناك غرفة محددة، تحديث النموذج
    const detailRoomName =
      document.getElementById("detailRoomName").textContent;
    if (detailRoomName && detailRoomName !== "Luxury Double Bed") {
      const room = rooms.find((r) => r.name === detailRoomName);
      if (room) {
        updateBookingFormOptions(room);
      }
    }
  }

  // التمرير إلى الأعلى
  window.scrollTo(0, 0);
}

// Submit booking
async function submitBooking() {
  const firstName = document.getElementById("firstName")?.value;
  const lastName = document.getElementById("lastName")?.value;
  const email = document.getElementById("email")?.value;
  const phone = document.getElementById("phone")?.value;
  const bookingRoomType = document.getElementById("bookingRoomType")?.value;
  const bookingRoomSelect = document.getElementById("bookingRoomSelect")?.value;
  const bookingCheckIn = document.getElementById("bookingCheckIn")?.value;
  const bookingCheckOut = document.getElementById("bookingCheckOut")?.value;

  // Validation
  if (!firstName || !email || !bookingCheckIn || !bookingCheckOut) {
    alert(
      "Please fill in all required fields (First Name, Email, Check-in, and Check-out dates)."
    );
    return;
  }

  // Check authentication
  if (!authManager.isAuthenticated()) {
    alert("Please login to make a booking.");
    window.location.href = "login & signup/Login.html";
    return;
  }

  // Get user ID
  const userId = authManager.getUserId();
  if (!userId) {
    alert("User information not found. Please login again.");
    window.location.href = "login & signup/Login.html";
    return;
  }

  // Get room ID from selection
  const roomId = parseInt(bookingRoomSelect) || parseInt(bookingRoomType) || 1;

  // Show loading
  const submitButton = document.querySelector(
    '#bookingPage button[onclick="submitBooking()"]'
  );
  const originalText = submitButton?.textContent;
  if (submitButton) {
    submitButton.disabled = true;
    submitButton.textContent = "Processing...";
  }

  try {
    // Create booking via API
    const bookingData = {
      userId: parseInt(userId),
      roomId: roomId,
      checkIn: new Date(bookingCheckIn).toISOString(),
      checkOut: new Date(bookingCheckOut).toISOString(),
    };

    const result = await apiService.createBooking(bookingData);

    if (result.success) {
      alert(
        "Booking created successfully! Your reservation has been confirmed."
      );
      showPage("rooms");

      // Clear form
      if (document.getElementById("firstName"))
        document.getElementById("firstName").value = "";
      if (document.getElementById("lastName"))
        document.getElementById("lastName").value = "";
      if (document.getElementById("email"))
        document.getElementById("email").value = "";
      if (document.getElementById("phone"))
        document.getElementById("phone").value = "";
      if (document.getElementById("bookingMessage"))
        document.getElementById("bookingMessage").value = "";
    } else {
      alert("Booking failed: " + (result.error || "Please try again."));
    }
  } catch (error) {
    console.error("Booking error:", error);
    alert("An error occurred while creating your booking. Please try again.");
  } finally {
    if (submitButton) {
      submitButton.disabled = false;
      submitButton.textContent = originalText || "Book Appointment";
    }
  }
}

// Call Us Now function
function callUsNow() {
  alert("Calling (+1) 987 654 3210...");
}

// Newsletter subscription
function subscribeNewsletter() {
  const email = document.getElementById("newsletterEmail").value;
  if (email && email.includes("@")) {
    alert("Thank you for subscribing to our newsletter!");
    document.getElementById("newsletterEmail").value = "";
  } else {
    alert("Please enter a valid email address.");
  }
}

// إعداد التواريخ الافتراضية عند تحميل الصفحة
function setupDates() {
  const today = new Date();
  const tomorrow = new Date(today);
  tomorrow.setDate(tomorrow.getDate() + 1);

  const formatDate = (date) => date.toISOString().split("T")[0];

  // صفحة التفاصيل
  document.getElementById("checkInDate").value = formatDate(today);
  document.getElementById("checkOutDate").value = formatDate(tomorrow);

  // صفحة الحجز
  document.getElementById("bookingCheckIn").value = formatDate(today);
  document.getElementById("bookingCheckOut").value = formatDate(tomorrow);

  // تعيين التواريخ الدنيا
  const dateInputs = document.querySelectorAll('input[type="date"]');
  dateInputs.forEach((input) => {
    input.min = formatDate(today);
  });
}

// Add room to cart function
function addRoomToCart(roomId) {
  const room = rooms.find((r) => r.id === roomId);
  if (!room) return;

  const checkInDate =
    document.getElementById("checkInDate")?.value ||
    document.getElementById("bookingCheckIn")?.value;
  const checkOutDate =
    document.getElementById("checkOutDate")?.value ||
    document.getElementById("bookingCheckOut")?.value;

  if (!checkInDate || !checkOutDate) {
    alert("Please select check-in and check-out dates first.");
    return;
  }

  const roomData = {
    roomId: room.id,
    roomName: room.name,
    price: room.price,
    guests: room.guests,
    beds: room.beds,
    baths: room.baths,
    image: room.image,
    checkIn: checkInDate,
    checkOut: checkOutDate,
  };

  // Load cart script if not already loaded
  if (typeof addToCart === "function") {
    addToCart(roomData);
  } else {
    // Fallback: save to localStorage directly
    const cartData = JSON.parse(localStorage.getItem("hotelCart") || "[]");
    cartData.push(roomData);
    localStorage.setItem("hotelCart", JSON.stringify(cartData));

    // Update badge
    const badge = document.getElementById("cartBadge");
    if (badge) {
      badge.textContent = cartData.length;
      badge.style.display = "flex";
    }

    alert("Room added to cart!");
  }
}

// Add current room details to cart
function addCurrentRoomToCart() {
  const detailRoomName = document.getElementById("detailRoomName")?.textContent;
  if (!detailRoomName) {
    alert("Please select a room first.");
    return;
  }

  const room = rooms.find((r) => r.name === detailRoomName);
  if (!room) return;

  const checkInDate = document.getElementById("checkInDate")?.value;
  const checkOutDate = document.getElementById("checkOutDate")?.value;

  if (!checkInDate || !checkOutDate) {
    alert("Please select check-in and check-out dates.");
    return;
  }

  addRoomToCart(room.id);
}

// Load cart data for checkout
function loadCartForCheckout() {
  const urlParams = new URLSearchParams(window.location.search);
  if (urlParams.get("checkout") === "true") {
    const cartData = JSON.parse(localStorage.getItem("hotelCart") || "[]");
    if (cartData.length > 0) {
      // Pre-fill booking form with first cart item
      const firstItem = cartData[0];
      const bookingRoomType = document.getElementById("bookingRoomType");
      const bookingCheckIn = document.getElementById("bookingCheckIn");
      const bookingCheckOut = document.getElementById("bookingCheckOut");

      if (bookingCheckIn) bookingCheckIn.value = firstItem.checkIn;
      if (bookingCheckOut) bookingCheckOut.value = firstItem.checkOut;
      if (bookingRoomType) {
        // Find and select the room type
        for (let option of bookingRoomType.options) {
          if (option.textContent === firstItem.roomName) {
            option.selected = true;
            break;
          }
        }
      }

      // Show booking page
      showPage("booking");
    }
  }
}

// Update cart badge
function updateCartBadge() {
  const cartData = JSON.parse(localStorage.getItem("hotelCart") || "[]");
  const badge = document.getElementById("cartBadge");
  if (badge) {
    const count = cartData.length;
    badge.textContent = count;
    badge.style.display = count > 0 ? "flex" : "none";
  }
}

// Initialize the application
async function init() {
  // Load rooms from API first
  await loadRoomsFromAPI();

  populateRooms();
  setupDates();
  updateCartBadge();
  loadCartForCheckout();

  // إضافة event listeners للروابط
  document.querySelectorAll("a").forEach((link) => {
    link.addEventListener("click", function (e) {
      if (this.getAttribute("href") === "#") {
        e.preventDefault();
      }
    });
  });

  console.log("Fixyland Hotel Booking initialized successfully");
}

// تشغيل التطبيق عند تحميل الصفحة
document.addEventListener("DOMContentLoaded", init);
