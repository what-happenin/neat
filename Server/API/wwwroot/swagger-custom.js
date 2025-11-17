(function () {
    var storageKey = 'swagger_bearer_token';

    function saveToken() {
        var authWrappers = document.querySelectorAll('.auth-wrapper');
        if (authWrappers.length > 0) {
            var bearerInput = authWrappers[0].querySelector('input[type="text"]');
            if (bearerInput && bearerInput.value.toLowerCase().startsWith('bearer ')) {
                localStorage.setItem(storageKey, bearerInput.value);
                console.log('Swagger UI: Bearer token saved.');
            }
        }
    }

    function loadToken() {
        var token = localStorage.getItem(storageKey);
        if (token) {
            var authWrappers = document.querySelectorAll('.auth-wrapper');
            if (authWrappers.length > 0) {
                var bearerInput = authWrappers[0].querySelector('input[type="text"]');
                if (bearerInput && !bearerInput.value) {
                    bearerInput.value = token;
                    // Manually trigger the input event to notify Swagger UI of the change
                    var event = new Event('input', { bubbles: true, cancelable: true });
                    bearerInput.dispatchEvent(event);
                    console.log('Swagger UI: Bearer token loaded.');
                }
            }
        }
    }

    function setupTokenPersistence() {
        // Try to load the token every 500ms for 5 seconds, 
        // as the input field is rendered dynamically.
        var interval = setInterval(function () {
            var authWrappers = document.querySelectorAll('.auth-wrapper');
            if (authWrappers.length > 0) {
                loadToken();
                var authorizeButton = authWrappers[0].querySelector('.auth-btn-wrapper button.authorize');
                if (authorizeButton) {
                    authorizeButton.addEventListener('click', saveToken);
                }
                // Also save on logout
                var logoutButton = authWrappers[0].querySelector('.auth-btn-wrapper button.authorize.locked');
                if (logoutButton) {
                    var logoutWrapper = logoutButton.parentNode;
                    if(logoutWrapper){
                        var realLogoutButton = logoutWrapper.querySelector('button:not(.locked)');
                        if(realLogoutButton){
                            realLogoutButton.addEventListener('click', function(){
                                localStorage.removeItem(storageKey);
                                console.log('Swagger UI: Bearer token cleared on logout.');
                            });
                        }
                    }
                }
                clearInterval(interval); // Stop trying once the elements are found
            }
        }, 500);

        setTimeout(function(){
            clearInterval(interval); // Ensure we stop trying after 5 seconds
        }, 5000);
    }

    // Wait for Swagger UI to be ready before setting up.
    window.addEventListener('load', function () {
        setTimeout(setupTokenPersistence, 1000); // Delay to ensure Swagger UI scripts have run
    });
})();

