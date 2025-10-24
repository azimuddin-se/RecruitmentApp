function clickElement(id) {
    document.getElementById(id).click();
}

window.preventNonNumericInput = function (event) {
    // ✅ Here, event is a real browser event
    const isControlKey = [
        "Backspace", "Delete", "Tab", "Enter", "ArrowLeft", "ArrowRight", "Home", "End"
    ].includes(event.key);

    const isCtrlAction = event.ctrlKey === true || event.metaKey === true;
    const isDigit = /^\d$/.test(event.key);

    if (!isDigit && !isControlKey && !isCtrlAction) {
        event.preventDefault(); // now works ✅
    }
};

let blazorComponentReference = null;

// This function will be called from Blazor when the component is ready
window.setBlazorComponentReference = function (dotNetObjectRef) {
    blazorComponentReference = dotNetObjectRef;
};

///**
// * Resizes an image file using an HTML canvas.
// * @param {File} file The image file to resize.
// * @param {number} maxWidth The maximum width of the output image.
// * @param {number} maxHeight The maximum height of the output image.
// * @param {number} quality The quality of the output JPEG image (0.0 to 1.0).
// * @returns {Promise<string>} A promise that resolves with the resized image as a Base64 string.
// */
function resizeImage(file, maxWidth, maxHeight, quality) {
    return new Promise((resolve, reject) => {
        const img = document.createElement("img");
        img.src = URL.createObjectURL(file);
        img.onload = () => {
            const canvas = document.createElement("canvas");
            let width = img.width;
            let height = img.height;

            // Calculate the new dimensions
            if (width > height) {
                if (width > maxWidth) {
                    height = Math.round(height * (maxWidth / width));
                    width = maxWidth;
                }
            } else {
                if (height > maxHeight) {
                    width = Math.round(width * (maxHeight / height));
                    height = maxHeight;
                }
            }

            canvas.width = width;
            canvas.height = height;

            const ctx = canvas.getContext("2d");
            ctx.drawImage(img, 0, 0, width, height);

            // Get the resized image as a Base64 string with compression
            resolve(canvas.toDataURL("image/jpeg", quality));
        };
        img.onerror = (error) => {
            reject(error);
        };
    });
}

window.uploadPhotojs = async function (inputFileElement, mobileNumber) {
    if (!blazorComponentReference) {
        console.error("Blazor component reference not set.");
        return;
    }

    const file = inputFileElement.files[0];
    if (!file) return;

    // We no longer need the size check here, as we are about to resize it anyway.

    try {
        // --- THIS IS THE NEW, CRITICAL STEP ---
        // Resize the image to a max of 1920x1080 and 90% JPEG quality.
        // This dramatically reduces the size before uploading.
        const resizedBase64String = await resizeImage(file, 1920, 1080, 0.9);
        // --- END OF NEW STEP ---

        // Show an instant preview with the resized image
        blazorComponentReference.invokeMethodAsync('SetPhotoPreview', resizedBase64String);

        const response = await fetch('/api/uploadphoto', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                base64ImageData: resizedBase64String, // Send the smaller, resized string
                fileName: file.name,
                mobileNumber: mobileNumber.toString()
            })
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error('File upload failed on the server: ' + errorText);
        }

        const result = await response.json();
        blazorComponentReference.invokeMethodAsync('UpdatePhotoPath', result.fileName, result.filePath);

    } catch (error) {
        console.error('Upload error:', error);
        blazorComponentReference.invokeMethodAsync('ShowUploadError', 'Failed to process or upload photo.');
    }
};


