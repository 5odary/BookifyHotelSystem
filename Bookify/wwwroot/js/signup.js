// Signup form handler
document.addEventListener('DOMContentLoaded', function() {
    const signupForm = document.getElementById('signupForm');
    if (!signupForm) return;

    signupForm.addEventListener('submit', async function(e) {
        e.preventDefault();
        
        const firstName = document.getElementById('f-name').value;
        const lastName = document.getElementById('l-name').value;
        const email = document.getElementById('email').value;
        const phone = document.getElementById('phone').value;
        const password = document.getElementById('password').value;
        const confirmPassword = document.getElementById('confirm-pass').value;
        
        const errorDiv = document.getElementById('errorMessage');
        const successDiv = document.getElementById('successMessage');
        const signupButton = document.getElementById('signupButton');
        const signupButtonText = document.getElementById('signupButtonText');
        const signupButtonLoader = document.getElementById('signupButtonLoader');
        
        // Hide previous messages
        errorDiv.classList.remove('show');
        successDiv.classList.remove('show');
        
        // Validate inputs
        if (!firstName || !lastName || !email || !phone || !password || !confirmPassword) {
            errorDiv.textContent = 'Please fill in all fields';
            errorDiv.classList.add('show');
            return;
        }
        
        if (password !== confirmPassword) {
            errorDiv.textContent = 'Passwords do not match';
            errorDiv.classList.add('show');
            return;
        }
        
        if (password.length < 6) {
            errorDiv.textContent = 'Password must be at least 6 characters';
            errorDiv.classList.add('show');
            return;
        }
        
        // Show loading state
        signupButton.disabled = true;
        signupButtonText.style.display = 'none';
        signupButtonLoader.style.display = 'inline';
        document.querySelector('.signup-form').classList.add('loading');
        
        try {
            // Call register API
            const result = await apiService.register({
                firstName,
                lastName,
                email,
                phone,
                password
            });
            
            if (result.success) {
                // Show success message
                successDiv.textContent = 'Account created successfully! Redirecting to login...';
                successDiv.classList.add('show');
                
                // Redirect to login after short delay
                setTimeout(() => {
                    window.location.href = '/AuthMvc/Login';
                }, 2000);
            } else {
                // Show error - handle different error formats
                let errorMsg = 'Registration failed. Please try again.';
                
                if (result.error) {
                    errorMsg = result.error;
                } else if (result.data) {
                    if (result.data.message) {
                        errorMsg = result.data.message;
                        // Append errors if available
                        if (result.data.errors && Array.isArray(result.data.errors)) {
                            errorMsg += ': ' + result.data.errors.join(', ');
                        }
                    } else if (result.data.errors && Array.isArray(result.data.errors)) {
                        errorMsg = result.data.errors.join(', ');
                    } else if (typeof result.data === 'string') {
                        errorMsg = result.data;
                    }
                }
                
                errorDiv.textContent = errorMsg;
                errorDiv.classList.add('show');
                signupButton.disabled = false;
                signupButtonText.style.display = 'inline';
                signupButtonLoader.style.display = 'none';
                document.querySelector('.signup-form').classList.remove('loading');
            }
        } catch (error) {
            console.error('Signup error:', error);
            let errorMsg = 'An error occurred. Please try again.';
            
            if (error.message && error.message.includes('Failed to fetch')) {
                errorMsg = 'Cannot connect to server. Please ensure the backend is running on http://localhost:5151';
            } else if (error.message) {
                errorMsg = error.message;
            }
            
            errorDiv.textContent = errorMsg;
            errorDiv.classList.add('show');
            signupButton.disabled = false;
            signupButtonText.style.display = 'inline';
            signupButtonLoader.style.display = 'none';
            document.querySelector('.signup-form').classList.remove('loading');
        }
    });
});

