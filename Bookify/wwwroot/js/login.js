// Login form handler
document.addEventListener('DOMContentLoaded', function() {
    const loginForm = document.getElementById('loginForm');
    if (!loginForm) return;

    loginForm.addEventListener('submit', async function(e) {
        e.preventDefault();
        
        const email = document.getElementById('email').value;
        const password = document.getElementById('password').value;
        const errorDiv = document.getElementById('errorMessage');
        const successDiv = document.getElementById('successMessage');
        const loginButton = document.getElementById('loginButton');
        const loginButtonText = document.getElementById('loginButtonText');
        const loginButtonLoader = document.getElementById('loginButtonLoader');
        
        // Hide previous messages
        errorDiv.classList.remove('show');
        successDiv.classList.remove('show');
        
        // Validate inputs
        if (!email || !password) {
            errorDiv.textContent = 'Please fill in all fields';
            errorDiv.classList.add('show');
            return;
        }
        
        // Show loading state
        loginButton.disabled = true;
        loginButtonText.style.display = 'none';
        loginButtonLoader.style.display = 'inline';
        document.querySelector('.login-form').classList.add('loading');
        
        try {
            // Call login API
            const result = await apiService.login({ email, password });
            
            if (result.success && result.data.token) {
                // Store user info
                const userInfo = authManager.getUserInfo();
                if (result.data.user) {
                    localStorage.setItem('userInfo', JSON.stringify(result.data.user));
                } else if (userInfo) {
                    localStorage.setItem('userInfo', JSON.stringify(userInfo));
                }
                
                // Show success message
                successDiv.textContent = 'Login successful! Redirecting...';
                successDiv.classList.add('show');
                
                // Redirect after short delay
                setTimeout(() => {
                    const redirectPath = sessionStorage.getItem('redirectAfterLogin') || '/';
                    sessionStorage.removeItem('redirectAfterLogin');
                    window.location.href = redirectPath;
                }, 1000);
            } else {
                // Show error - handle different error formats
                let errorMsg = 'Invalid email or password';
                
                if (result.error) {
                    errorMsg = result.error;
                } else if (result.data && result.data.message) {
                    errorMsg = result.data.message;
                } else if (result.data && typeof result.data === 'string') {
                    errorMsg = result.data;
                }
                
                errorDiv.textContent = errorMsg;
                errorDiv.classList.add('show');
                loginButton.disabled = false;
                loginButtonText.style.display = 'inline';
                loginButtonLoader.style.display = 'none';
                document.querySelector('.login-form').classList.remove('loading');
            }
        } catch (error) {
            console.error('Login error:', error);
            let errorMsg = 'An error occurred. Please try again.';
            
            if (error.message && error.message.includes('Failed to fetch')) {
                errorMsg = 'Cannot connect to server. Please ensure the backend is running on http://localhost:5151';
            } else if (error.message) {
                errorMsg = error.message;
            }
            
            errorDiv.textContent = errorMsg;
            errorDiv.classList.add('show');
            loginButton.disabled = false;
            loginButtonText.style.display = 'inline';
            loginButtonLoader.style.display = 'none';
            document.querySelector('.login-form').classList.remove('loading');
        }
    });
});

