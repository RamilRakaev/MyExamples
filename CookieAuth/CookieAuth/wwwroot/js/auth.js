async function performLogin(username, password, rememberMe) {
    try {
        const response = await fetch('/api/auth/login', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                username: username,
                password: password,
                rememberMe: rememberMe
            })
        });
        return response.ok;
    } catch {
        return false;
    }
}

async function performLogout() {
    try {
        const response = await fetch('/api/auth/logout', {
            method: 'POST'
        });
        return response.ok;
    } catch {
        return false;
    }
}
