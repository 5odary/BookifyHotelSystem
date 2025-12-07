// Forget password form handler
document.addEventListener('DOMContentLoaded', function() {
    const forgetForm = document.querySelector('.forget-form');
    if (!forgetForm) return;

    // Back link handler
    const backLink = document.querySelector('.back-link');
    if (backLink) {
        backLink.addEventListener('click', function(e) {
            e.preventDefault();
            window.location.href = '/AuthMvc/Login';
        });
    }

    // Forget password form handler
    forgetForm.addEventListener('submit', async function(e) {
        e.preventDefault();
        const email = document.getElementById('email').value;

        if (!email) {
            alert('Please enter your email address');
            return;
        }

        // TODO: Implement forgot password API endpoint
        alert('Password reset functionality will be implemented soon. Please contact support for now.');
    });
});

