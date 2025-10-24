// wwwroot/js/idle-timer.js

window.idleLogout = (dotNetObjectRef, timeoutMinutes = 10) => {
    const idleLimit = timeoutMinutes * 60 * 1000;
    let idleTimeout;

    function resetTimer() {
        clearTimeout(idleTimeout);
        idleTimeout = setTimeout(() => {
            dotNetObjectRef.invokeMethodAsync('OnUserIdle');
        }, idleLimit);
    }

    ['click', 'mousemove', 'keydown', 'scroll', 'touchstart'].forEach(evt =>
        document.addEventListener(evt, resetTimer)
    );

    resetTimer(); // initialize on load
};
