// Set password form handler
document.addEventListener('DOMContentLoaded', function() {
    const setPasswordForm = document.getElementById('setPasswordForm');
    if (!setPasswordForm) return;

    setPasswordForm.addEventListener('submit', async function(e) {
        e.preventDefault();
        const password = document.getElementById('password').value;
        const confirmPass = document.getElementById('confirm-pass').value;
        
        if (!password || !confirmPass) {
            alert('Please fill in all fields');
            return;
        }

        if (password !== confirmPass) {
            alert('Passwords do not match');
            return;
        }

        if (password.length < 6) {
            alert('Password must be at least 6 characters long');
            return;
        }

        // TODO: Implement set password API endpoint
        alert('Password reset functionality will be implemented soon.');
    });
});

