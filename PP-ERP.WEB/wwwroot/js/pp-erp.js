// Small helpers used by Blazor components (via IJSRuntime)
window.ppErp = {
    // Must match the mobile breakpoint in css/theme.css
    isMobile: () => window.matchMedia('(max-width: 991.98px)').matches
};
