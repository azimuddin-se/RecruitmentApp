function clickElement(id) {
    document.getElementById(id).click();
}
// Initialize photo camera handler
function initializePhotoCameraHandler(dotNetHelper) {
    const fileInput = document.getElementById('photoCameraInput');

    if (fileInput) {
        // Remove any existing event listeners
        fileInput.replaceWith(fileInput.cloneNode(true));
        const newFileInput = document.getElementById('photoCameraInput');

        newFileInput.addEventListener('change', async function (event) {
            const file = event.target.files[0];
            if (file) {
                try {
                    // Convert file to base64
                    const base64 = await fileToBase64(file);

                    // Send to Blazor
                    await dotNetHelper.invokeMethodAsync('ProcessCapturedPhoto', base64, file.type, file.name);

                    // Reset the input
                    event.target.value = '';
                } catch (error) {
                    console.error('Error processing photo:', error);
                    await dotNetHelper.invokeMethodAsync('HandlePhotoError', error.message);
                }
            }
        });
    }
}

// Convert file to base64
function fileToBase64(file) {
    return new Promise((resolve, reject) => {
        const reader = new FileReader();
        reader.onload = () => {
            // Remove the data:image/...;base64, part
            const base64 = reader.result.split(',')[1];
            resolve(base64);
        };
        reader.onerror = error => reject(error);
        reader.readAsDataURL(file);
    });
}


