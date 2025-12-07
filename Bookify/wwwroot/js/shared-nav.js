// Shared navigation functionality for all pages
document.addEventListener("DOMContentLoaded", function () {
  // Update user info in navigation
  function updateNavUserInfo() {
    const navUserInfo = document.querySelectorAll("#navUserInfo");
    const userName = document.querySelectorAll("#userName");

    const userInfo = authManager.getUserInfo();

    navUserInfo.forEach((el) => {
      if (userInfo && userInfo.name) {
        el.style.display = "block";
      }
    });

    userName.forEach((el) => {
      if (userInfo && userInfo.name) {
        el.textContent = userInfo.name;
      }
    });
  }

  // Logout function
  window.logout = function () {
    if (confirm("Are you sure you want to logout?")) {
      authManager.logout();
    }
  };

  // Update nav on load
  updateNavUserInfo();
});
