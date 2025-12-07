// Authentication Management
class AuthManager {
  constructor() {
    this.token = localStorage.getItem("authToken");
    this.userInfo = this.getUserInfo();
    this.init();
  }

  init() {
    // Check if token is expired
    if (this.token && this.isTokenExpired()) {
      this.logout();
    }
  }

  // Check if user is authenticated
  isAuthenticated() {
    return !!this.token && !this.isTokenExpired();
  }

  // Get user info from token
  getUserInfo() {
    if (!this.token) return null;

    try {
      const payload = JSON.parse(atob(this.token.split(".")[1]));
      return {
        userId:
          payload.UserId ||
          payload[
            "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
          ],
        email:
          payload.email ||
          payload[
            "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"
          ],
        name:
          payload.name ||
          payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"],
        roles: payload.role || [],
      };
    } catch (e) {
      console.error("Error parsing token:", e);
      return null;
    }
  }

  // Check if token is expired
  isTokenExpired() {
    if (!this.token) return true;

    try {
      const payload = JSON.parse(atob(this.token.split(".")[1]));
      const exp = payload.exp * 1000; // Convert to milliseconds
      return Date.now() >= exp;
    } catch (e) {
      return true;
    }
  }

  // Set authentication token
  setToken(token) {
    this.token = token;
    if (token) {
      localStorage.setItem("authToken", token);
      this.userInfo = this.getUserInfo();
    } else {
      localStorage.removeItem("authToken");
      this.userInfo = null;
    }
  }

  // Get current token
  getToken() {
    return this.token;
  }

  // Get current user ID
  getUserId() {
    return this.userInfo?.userId;
  }

  // Logout
  logout() {
    this.token = null;
    this.userInfo = null;
    localStorage.removeItem("authToken");
    localStorage.removeItem("userInfo");
    // Redirect to login
    if (!window.location.pathname.includes("Login.html")) {
      window.location.href = "login & signup/Login.html";
    }
  }

  // Require authentication - redirect if not logged in
  requireAuth() {
    if (!this.isAuthenticated()) {
      // Store the page they were trying to access
      const currentPath = window.location.pathname;
      const currentHref = window.location.href;

      // Determine correct login path based on current location
      let loginPath = "login & signup/Login.html";
      if (
        currentPath.includes("login & signup") ||
        currentHref.includes("login")
      ) {
        // Already in login directory
        loginPath = "Login.html";
      } else if (!currentPath.includes("/") && !currentHref.includes("/")) {
        // Root level
        loginPath = "login & signup/Login.html";
      }

      if (
        currentPath &&
        !currentPath.includes("Login.html") &&
        !currentPath.includes("Signup.html")
      ) {
        // Store relative path
        const relativePath = currentPath.split("/").pop() || "home.html";
        sessionStorage.setItem("redirectAfterLogin", relativePath);
      }

      window.location.href = loginPath;
      return false;
    }
    return true;
  }
}

// Create global auth manager instance
const authManager = new AuthManager();

// Auth guard function to protect pages
function requireAuth() {
  return authManager.requireAuth();
}

// Check auth on page load
document.addEventListener("DOMContentLoaded", function () {
  // Skip auth check for login and signup pages
  const currentPath = window.location.pathname;
  const currentHref = window.location.href;

  if (
    currentPath.includes("Login.html") ||
    currentPath.includes("Signup.html") ||
    currentPath.includes("Forget_pass.html") ||
    currentPath.includes("Set_pass.html") ||
    currentHref.includes("Login.html") ||
    currentHref.includes("Signup.html")
  ) {
    // If already logged in, redirect to home
    if (authManager.isAuthenticated()) {
      const redirectPath =
        sessionStorage.getItem("redirectAfterLogin") || "../home.html";
      sessionStorage.removeItem("redirectAfterLogin");
      // Handle relative paths
      if (redirectPath.startsWith("../")) {
        window.location.href = redirectPath;
      } else {
        window.location.href = "../" + redirectPath;
      }
    }
    return;
  }

  // For all other pages, require authentication
  // Only check if not already on login page
  if (
    !currentPath.includes("Login.html") &&
    !currentHref.includes("Login.html")
  ) {
    requireAuth();
  }
});
