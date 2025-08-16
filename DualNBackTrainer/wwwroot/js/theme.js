// Theme management JavaScript functions
window.applyTheme = (theme) => {
    document.documentElement.setAttribute('data-theme', theme);
    
    // Store theme preference
    localStorage.setItem('dual-n-back-theme', theme);
    
    // Dispatch custom event for theme change
    window.dispatchEvent(new CustomEvent('themeChanged', { detail: { theme } }));
};

// Initialize theme on page load
window.initializeTheme = () => {
    const savedTheme = localStorage.getItem('dual-n-back-theme') || 'light';
    document.documentElement.setAttribute('data-theme', savedTheme);
    return savedTheme;
};

// Auto-initialize theme when script loads
document.addEventListener('DOMContentLoaded', () => {
    window.initializeTheme();
});

// Initialize immediately if DOM is already loaded
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', window.initializeTheme);
} else {
    window.initializeTheme();
}

// Additional theme utilities
window.getTheme = () => {
    return document.documentElement.getAttribute('data-theme') || 'light';
};

window.toggleTheme = () => {
    const currentTheme = window.getTheme();
    const newTheme = currentTheme === 'light' ? 'dark' : 'light';
    window.applyTheme(newTheme);
    return newTheme;
};