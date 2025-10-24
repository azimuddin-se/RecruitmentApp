window.generateApplicantPdf = async function (application) {
    const { PDFDocument, rgb, StandardFonts } = PDFLib;

    const pdfDoc = await PDFDocument.create();
    const page = pdfDoc.addPage([595, 842]); // A4 size
    const helveticaFont = await pdfDoc.embedFont(StandardFonts.Helvetica);
    const boldFont = await pdfDoc.embedFont(StandardFonts.HelveticaBold);

    const width = page.getWidth();
    let y = page.getHeight() - 40;

    const fontSize = 10;
    const titleSize = 14;
    const labelColor = rgb(0, 0, 0);
    const lineSpacing = 16;

    function drawText(label, value, x, y, bold = false) {
        page.drawText(`${label}:`, {
            x,
            y,
            size: fontSize,
            font: boldFont,
            color: labelColor
        });
        page.drawText(` ${value || ''}`, {
            x: x + 70,
            y,
            size: fontSize,
            font: helveticaFont,
            color: labelColor
        });
    }

    async function fetchImageAutoEmbed(url) {
        const response = await fetch(url);
        const contentType = response.headers.get("Content-Type");
        const imageBytes = await response.arrayBuffer();
        if (contentType != null && contentType.includes("png")) {
            return await pdfDoc.embedPng(imageBytes);
        } else if ((contentType != null && contentType.includes("jpeg")) || (contentType != null && contentType.includes("jpg"))) {
            return await pdfDoc.embedJpg(imageBytes);
        }
    }

    const logoImage = await fetchImageAutoEmbed('/Image/prg_1981.png');
    const photoImage = await fetchImageAutoEmbed(application.photo);
    const signatureImage = await fetchImageAutoEmbed(application.signature);

    // Header
    // Align logo left
    page.drawImage(logoImage, { x: 40, y: y - 30, width: 180, height: 45 });

    // Align photo right (same Y)
    if (photoImage)
        page.drawImage(photoImage, { x: width - 100, y: y - 20, width: 60, height: 60 });

    // Centered title under logo & photo
    const titleText = "Application Form (Applicant's Copy)";
    const textWidth = boldFont.widthOfTextAtSize(titleText, titleSize);
    page.drawText(titleText, {
        x: (width - textWidth) / 2,
        y: y - 60,
        size: titleSize,
        font: boldFont,
        color: rgb(0.1, 0.1, 0.6)
    });

    y -= 40;
    y -= 40;
    drawText("Ref No", application.requisitionId || '', 30, y);
    drawText("Tracking ID", application.trackingNo || '', 300, y);
    y -= lineSpacing;
    drawText('Post Name', application.postName, 30, y);
    y -= 30;
    y -= lineSpacing;

    // Personal Info
    page.drawRectangle({ x: 25, y: y + 15, width: width - 50, height: 20, color: rgb(0.9, 0.9, 0.95) });
    page.drawText('Personal Information', { x: 30, y: y + 20, size: fontSize + 2, font: boldFont });

    drawText('Name', application.name, 30, y);
    //drawText('Post Name', application.postName, 300, y); 
    y -= lineSpacing;
    drawText('Father\'s Name', application.fatherName, 30, y);
    /*drawText('Mother\'s Name', application.motherName, 300, y);*/
    page.drawText("Mother's Name:", { x: 300, y, font: boldFont, size: fontSize });
    page.drawText(application.motherName || '', { x: 410, y, font: helveticaFont, size: fontSize });
    y -= lineSpacing;
    drawText('Date of Birth', application.dob?.split('T')[0], 30, y);
    drawText('Gender', application.gender, 300, y); y -= lineSpacing;
    drawText('Religion', application.religionName, 30, y);
    drawText('Marital Status', application.maritalStatus, 300, y); y -= lineSpacing;
    drawText('Mobile No', application.mobile, 30, y);
    drawText('Email', application.email, 300, y); y -= lineSpacing;

    y -= 10;
    //address
    // Address Section Header
    function drawWrappedText(page, text, x, y, options) {
        const { font, size, maxWidth, lineHeight } = options;
        const words = text.split(' ');
        let line = '';
        let lines = [];
        for (let n = 0; n < words.length; n++) {
            const testLine = line + words[n] + ' ';
            const testWidth = font.widthOfTextAtSize(testLine, size);
            if (testWidth > maxWidth && n > 0) {
                lines.push(line);
                line = words[n] + ' ';
            } else {
                line = testLine;
            }
        }
        lines.push(line);
        lines.forEach((l, i) => {
            page.drawText(l.trim(), { x, y: y - i * lineHeight, font, size });
        });
        return lines.length;
    }

    // Draw section header
    page.drawRectangle({ x: 25, y: y - 5, width: width - 50, height: 20, color: rgb(0.9, 0.9, 0.95) });
    page.drawText("Address Information", { x: 30, y, size: fontSize + 2, font: boldFont });
    y -= 20;

    const labelWidth = 120;
    const maxTextWidth = width - 60 - labelWidth;
    const lineHeight = 12;

    // Permanent Address
    page.drawText("Permanent Address:", { x: 30, y, font: boldFont, size: fontSize });
    let lines = drawWrappedText(page, application.permanentAddress || '', 30 + labelWidth, y, {
        font: helveticaFont,
        size: fontSize,
        maxWidth: maxTextWidth,
        lineHeight: lineHeight
    });
    y -= lines * lineHeight + 5;

    page.drawText("Permanent District:", { x: 30, y, font: boldFont, size: fontSize });
    page.drawText(application.perDistrictName || '', { x: 30 + labelWidth, y, font: helveticaFont, size: fontSize });
    y -= lineHeight;

    page.drawText("Permanent P.S./Upazila:", { x: 30, y, font: boldFont, size: fontSize });
    page.drawText(application.perThanaName || '', { x: 30 + labelWidth, y, font: helveticaFont, size: fontSize });
    y -= lineHeight + 10;

    // Present Address
    page.drawText("Present Address:", { x: 30, y, font: boldFont, size: fontSize });
    lines = drawWrappedText(page, application.presentAddress || '', 30 + labelWidth, y, {
        font: helveticaFont,
        size: fontSize,
        maxWidth: maxTextWidth,
        lineHeight: lineHeight
    });
    y -= lines * lineHeight + 5;

    page.drawText("Present District:", { x: 30, y, font: boldFont, size: fontSize });
    page.drawText(application.prDistrictName || '', { x: 30 + labelWidth, y, font: helveticaFont, size: fontSize });
    y -= lineHeight;

    page.drawText("Present P.S./Upazila:", { x: 30, y, font: boldFont, size: fontSize });
    page.drawText(application.prThanaName || '', { x: 30 + labelWidth, y, font: helveticaFont, size: fontSize });
    y -= lineHeight;

    y -= 10; // Final spacing after address section



    // Address Section finish

    y -= 10;

    // Education Table
    function drawTable(headers, rows, colWidths, startX, startY) {
        const rowHeight = 20;
        let y = startY;

        // Header Row
        let x = startX;
        headers.forEach((header, i) => {
            page.drawRectangle({ x, y, width: colWidths[i], height: rowHeight, borderColor: rgb(0, 0, 0), borderWidth: 0.5, color: rgb(0.85, 0.9, 0.95) });
            page.drawText(header, { x: x + 3, y: y + 5, size: fontSize, font: boldFont });
            x += colWidths[i];
        });
        y -= rowHeight;

        // Data Rows
        rows.forEach(row => {
            let x = startX;
            row.forEach((cell, i) => {
                page.drawRectangle({ x, y, width: colWidths[i], height: rowHeight, borderColor: rgb(0, 0, 0), borderWidth: 0.5 });
                page.drawText(cell, { x: x + 3, y: y + 5, size: fontSize, font: helveticaFont });
                x += colWidths[i];
            });
            y -= rowHeight;
        });

        return y;
    }

    y -= 10;
    page.drawRectangle({ x: 25, y: y + 15, width: width - 50, height: 20, color: rgb(0.9, 0.9, 0.95) });
    page.drawText('Education', { x: 30, y: y + 20, size: fontSize + 2, font: boldFont });
    y -= lineSpacing;

    const eduHeaders = ['Exam', 'Subject', 'Board', 'Year', 'CGPA', 'OutOf'];
    const eduColWidths = [80, 80, 80, 60, 60, 60];
    const eduRows = application.educationList.map(edu => [
        String(edu.examName || ''),
        String(edu.subject || ''),
        String(edu.board || ''),
        String(edu.passingYear || ''),
        String(edu.cgpa || ''),
        String(edu.outOf || '')
    ]);
    y = drawTable(eduHeaders, eduRows, eduColWidths, 35, y);

    // Experience Table
    y -= 20;
    page.drawRectangle({ x: 25, y: y + 15, width: width - 50, height: 20, color: rgb(0.9, 0.9, 0.95) });
    page.drawText('Experience', { x: 30, y: y + 20, size: fontSize + 2, font: boldFont });
    y -= lineSpacing;

    const expHeaders = ['Organization', 'Designation', 'From', 'To'];
    const expColWidths = [140, 120, 80, 80];
    const expRows = application.experienceList.map(exp => [
        exp.organization || '',
        exp.designation || '',
        exp.formDate || '',
        exp.toDate || ''
    ]);
    y = drawTable(expHeaders, expRows, expColWidths, 35, y);

    // Declaration
    y -= 20;
    const declaration = "I declare that the information provided is true and correct to the best of my knowledge.";
    page.drawRectangle({
        x: 25,
        y: y - 5,
        width: width - 50,
        height: 20,
        color: rgb(0.95, 0.95, 0.95),
        borderColor: rgb(0.6, 0.6, 0.6),
        borderWidth: 0.5
    });
    page.drawText(declaration, {
        x: 30,
        y,
        size: fontSize,
        font: helveticaFont,
        color: rgb(0.2, 0.2, 0.2)
    });

    y -= 60; // Move signature clearly below line
    if (signatureImage) {
        page.drawImage(signatureImage, { x: width - 150, y: y + 10, width: 100, height: 40 });
    }
    page.drawText("Applicant's Signature", { x: width - 150, y, font: helveticaFont, size: 10 });
    y -= 30; // Increase space above signature
    page.drawLine({ start: { x: 30, y }, end: { x: width - 30, y }, thickness: 0.5, color: rgb(0.7, 0.7, 0.7) });

    const pdfBytes = await pdfDoc.save();
    const blob = new Blob([pdfBytes], { type: 'application/pdf' });
    const link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = `Application_${application.trackingNo}.pdf`;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
};
