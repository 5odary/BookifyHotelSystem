// API Configuration
// Auto-detect the correct API URL based on current host
function getApiBaseUrl() {
  // If running from file:// protocol, use default localhost
  if (window.location.protocol === "file:") {
    return "http://localhost:5151/api";
  }

  // If running on localhost, try to match the port
  const host = window.location.hostname;
  const port = window.location.port;

  // If we're on localhost with a port, try to use the same port for API
  if (host === "localhost" || host === "127.0.0.1") {
    // Try common ASP.NET Core ports
    if (port === "7132" || port === "5000" || port === "5001") {
      return `http://localhost:5151/api`; // API typically runs on 5151
    }
    return "http://localhost:5151/api";
  }

  // For production, use relative URL
  return "/api";
}

const API_CONFIG = {
  // Auto-detect or use default
  BASE_URL: getApiBaseUrl(),
  // Fallback URLs (will be tried if primary fails)
  FALLBACK_URLS: [
    "http://localhost:5151/api",
    "https://localhost:7132/api",
    "http://localhost:5000/api",
  ],

  ENDPOINTS: {
    AUTH: {
      REGISTER: "/Auth/register",
      LOGIN: "/Auth/login",
    },
    ROOMS: {
      GET_ALL: "/Room",
      GET_BY_ID: "/Room",
      GET_AVAILABLE: "/Room/available",
    },
    ROOM_TYPES: {
      GET_ALL: "/RoomType",
      GET_BY_ID: "/RoomType",
    },
    BOOKINGS: {
      GET_ALL: "/Booking",
      GET_BY_ID: "/Booking",
      CREATE: "/Booking",
      UPDATE: "/Booking",
      DELETE: "/Booking",
      GET_USER_BOOKINGS: "/Booking/user",
    },
    PAYMENTS: {
      GET_ALL: "/Payment",
      GET_BY_ID: "/Payment",
      CREATE: "/Payment",
      CREATE_STRIPE_SESSION: "/Payment/create-session",
    },
  },
};

// API Helper Functions
class ApiService {
  constructor() {
    this.baseUrl = API_CONFIG.BASE_URL;
    this.token = localStorage.getItem("authToken");
  }

  // Set authentication token
  setToken(token) {
    this.token = token;
    if (token) {
      localStorage.setItem("authToken", token);
    } else {
      localStorage.removeItem("authToken");
    }
  }

  // Get authentication token
  getToken() {
    return this.token || localStorage.getItem("authToken");
  }

  // Get headers for API requests
  getHeaders(includeAuth = true) {
    const headers = {
      "Content-Type": "application/json",
    };

    if (includeAuth && this.getToken()) {
      headers["Authorization"] = `Bearer ${this.getToken()}`;
    }

    return headers;
  }

  // Generic fetch wrapper with retry logic
  async request(endpoint, options = {}, retryCount = 0) {
    let url = `${this.baseUrl}${endpoint}`;
    const config = {
      ...options,
      headers: {
        ...this.getHeaders(options.requireAuth !== false),
        ...options.headers,
      },
    };

    try {
      const response = await fetch(url, config);

      // Handle non-JSON responses
      const contentType = response.headers.get("content-type");
      let data;

      if (contentType && contentType.includes("application/json")) {
        data = await response.json();
      } else {
        data = await response.text();
      }

      if (!response.ok) {
        // Handle validation errors
        if (response.status === 400 && data.errors) {
          const errorMessages = Object.values(data.errors).flat().join(", ");
          throw new Error(errorMessages || data.message || "Validation failed");
        }
        throw new Error(
          data.message || data || `HTTP error! status: ${response.status}`
        );
      }

      return { success: true, data };
    } catch (error) {
      console.error("API Error:", error);

      // Retry with fallback URLs if primary fails
      if (
        retryCount < API_CONFIG.FALLBACK_URLS.length &&
        (error.message.includes("Failed to fetch") ||
          error.message.includes("NetworkError"))
      ) {
        const oldBaseUrl = this.baseUrl;
        this.baseUrl = API_CONFIG.FALLBACK_URLS[retryCount];
        console.log(`Retrying with fallback URL: ${this.baseUrl}`);
        const result = await this.request(endpoint, options, retryCount + 1);
        this.baseUrl = oldBaseUrl; // Restore original
        return result;
      }

      // Provide more helpful error messages
      let errorMessage = error.message || "An error occurred";

      if (
        error.message.includes("Failed to fetch") ||
        error.message.includes("NetworkError")
      ) {
        errorMessage =
          `Cannot connect to server. Please ensure the backend is running.\n\n` +
          `Tried: ${this.baseUrl}\n` +
          `To start the backend, run: cd backend/Bookify && dotnet run\n` +
          `Or use the 'http' profile: dotnet run --launch-profile http`;
      } else if (error.message.includes("CORS")) {
        errorMessage = "CORS error. Please check backend CORS configuration.";
      }

      return {
        success: false,
        error: errorMessage,
        details: error,
      };
    }
  }

  // GET request
  async get(endpoint, requireAuth = false) {
    return this.request(endpoint, {
      method: "GET",
      requireAuth,
    });
  }

  // POST request
  async post(endpoint, data, requireAuth = false) {
    return this.request(endpoint, {
      method: "POST",
      body: JSON.stringify(data),
      requireAuth,
    });
  }

  // PUT request
  async put(endpoint, data, requireAuth = true) {
    return this.request(endpoint, {
      method: "PUT",
      body: JSON.stringify(data),
      requireAuth,
    });
  }

  // DELETE request
  async delete(endpoint, requireAuth = true) {
    return this.request(endpoint, {
      method: "DELETE",
      requireAuth,
    });
  }

  // Auth methods
  async register(userData) {
    // Map to backend DTO format (PascalCase)
    const data = {
      FirstName: userData.firstName || userData.FirstName,
      LastName: userData.lastName || userData.LastName,
      Email: userData.email || userData.Email,
      Phone: userData.phone || userData.Phone,
      Password: userData.password || userData.Password,
    };
    return this.post(API_CONFIG.ENDPOINTS.AUTH.REGISTER, data, false);
  }

  async login(credentials) {
    // Map to backend DTO format
    const data = {
      Email: credentials.email || credentials.Email,
      Password: credentials.password || credentials.Password,
    };
    const result = await this.post(
      API_CONFIG.ENDPOINTS.AUTH.LOGIN,
      data,
      false
    );
    if (result.success && result.data.token) {
      this.setToken(result.data.token);
      // Store user info if provided
      if (result.data.user) {
        localStorage.setItem("userInfo", JSON.stringify(result.data.user));
      }
    }
    return result;
  }

  logout() {
    this.setToken(null);
    localStorage.removeItem("userInfo");
  }

  // Room methods
  async getRooms() {
    return this.get(API_CONFIG.ENDPOINTS.ROOMS.GET_ALL, false);
  }

  async getRoomById(id) {
    return this.get(`${API_CONFIG.ENDPOINTS.ROOMS.GET_BY_ID}/${id}`, false);
  }

  // Room Type methods
  async getRoomTypes() {
    return this.get(API_CONFIG.ENDPOINTS.ROOM_TYPES.GET_ALL, false);
  }

  // Booking methods
  async createBooking(bookingData) {
    return this.post(API_CONFIG.ENDPOINTS.BOOKINGS.CREATE, bookingData, true);
  }

  async getUserBookings(userId) {
    return this.get(
      `${API_CONFIG.ENDPOINTS.BOOKINGS.GET_USER_BOOKINGS}/${userId}`,
      true
    );
  }

  // Payment methods
  async createPayment(paymentData) {
    return this.post(API_CONFIG.ENDPOINTS.PAYMENTS.CREATE, paymentData, true);
  }
}

// Create global API service instance
const apiService = new ApiService();
