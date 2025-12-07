// Social Media Authentication Handler
class SocialAuth {
  constructor() {
    this.init();
  }

  init() {
    // Initialize social login buttons
    this.setupSocialButtons();
  }

  setupSocialButtons() {
    // Facebook login
    const facebookBtns = document.querySelectorAll(".social-btn.facebook");
    facebookBtns.forEach((btn) => {
      btn.addEventListener("click", (e) => {
        e.preventDefault();
        e.stopPropagation();
        this.loginWithFacebook();
      });
    });

    // Google login
    const googleBtns = document.querySelectorAll(".social-btn.google");
    googleBtns.forEach((btn) => {
      btn.addEventListener("click", (e) => {
        e.preventDefault();
        e.stopPropagation();
        this.loginWithGoogle();
      });
    });

    // Apple login
    const appleBtns = document.querySelectorAll(".social-btn.apple");
    appleBtns.forEach((btn) => {
      btn.addEventListener("click", (e) => {
        e.preventDefault();
        e.stopPropagation();
        this.loginWithApple();
      });
    });
  }

  // Facebook Login
  async loginWithFacebook() {
    try {
      // Check if Facebook SDK is loaded
      if (typeof FB !== "undefined") {
        FB.login(
          function (response) {
            if (response.authResponse) {
              // User logged in, send token to backend
              const accessToken = response.authResponse.accessToken;
              handleSocialAuthCallback("facebook", accessToken);
            } else {
              alert("Facebook login was cancelled.");
            }
          },
          { scope: "email,public_profile" }
        );
      } else {
        // Show helpful message with setup instructions
        const message =
          "Facebook login requires configuration.\n\n" +
          "To enable Facebook login:\n" +
          "1. Create a Facebook App at developers.facebook.com\n" +
          "2. Add Facebook SDK to the page\n" +
          "3. Configure OAuth in backend\n\n" +
          "For now, please use email/password registration.";
        alert(message);
      }
    } catch (error) {
      console.error("Facebook login error:", error);
      alert(
        "Facebook login is not yet configured. Please use email/password registration."
      );
    }
  }

  // Google Login
  async loginWithGoogle() {
    try {
      // Check if Google Sign-In is available
      if (typeof google !== "undefined" && google.accounts) {
        google.accounts.id.initialize({
          client_id: "YOUR_GOOGLE_CLIENT_ID", // Replace with actual client ID
          callback: function (response) {
            // Handle the credential response
            handleSocialAuthCallback("google", response.credential);
          },
        });
        google.accounts.id.prompt();
      } else {
        const message =
          "Google login requires configuration.\n\n" +
          "To enable Google login:\n" +
          "1. Create OAuth 2.0 Client ID in Google Cloud Console\n" +
          "2. Add Google Sign-In library to the page\n" +
          "3. Configure OAuth in backend\n\n" +
          "For now, please use email/password registration.";
        alert(message);
      }
    } catch (error) {
      console.error("Google login error:", error);
      alert(
        "Google login is not yet configured. Please use email/password registration."
      );
    }
  }

  // Apple Login
  async loginWithApple() {
    try {
      const message =
        "Apple login requires configuration.\n\n" +
        "To enable Apple login:\n" +
        "1. Configure Sign In with Apple in Apple Developer Portal\n" +
        "2. Add Apple Sign In button to frontend\n" +
        "3. Configure OAuth in backend\n\n" +
        "For now, please use email/password registration.";
      alert(message);
    } catch (error) {
      console.error("Apple login error:", error);
      alert(
        "Apple login is not yet configured. Please use email/password registration."
      );
    }
  }
}

// Handle social auth callback
async function handleSocialAuthCallback(provider, token) {
  try {
    // In production, send token to backend endpoint
    // For now, show message
    alert(
      `${
        provider.charAt(0).toUpperCase() + provider.slice(1)
      } login is not yet fully configured. Please use email/password for now.`
    );

    // TODO: Uncomment when backend endpoint is ready
    // const result = await apiService.post(`/Auth/${provider}-login`, { token });
    // if (result.success && result.data.token) {
    //   authManager.setToken(result.data.token);
    //   window.location.href = '../home.html';
    // }
  } catch (error) {
    console.error(`${provider} login error:`, error);
    alert(
      `${
        provider.charAt(0).toUpperCase() + provider.slice(1)
      } login failed. Please use email/password.`
    );
  }
}

// Initialize social auth when DOM is ready
let socialAuth;
document.addEventListener("DOMContentLoaded", () => {
  if (typeof apiService !== "undefined") {
    socialAuth = new SocialAuth();
  }
});
