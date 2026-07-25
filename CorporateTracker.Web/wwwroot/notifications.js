window.notificationsInterop = {
    registerClickOutside: function (elementId, dotNetHelper) {
        window.addEventListener('click', function(e) {
            const el = document.getElementById(elementId);
            const btn = document.getElementById('notification-bell-btn');
            if (el && !el.contains(e.target) && btn && !btn.contains(e.target)) {
                dotNetHelper.invokeMethodAsync('CloseDropdown');
            }
        });
    }
};
