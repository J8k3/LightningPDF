# LightningPDF

A lightweight, fast-loading PDF viewer and manipulation tool designed for users who work with large volumes of PDFs.

## Why LightningPDF?

Traditional PDF readers like Adobe Acrobat can be slow to launch and resource-heavy, especially when you need to quickly review multiple documents. LightningPDF was built to solve this problem by providing a stripped-down viewer that loads PDFs significantly faster while still offering essential manipulation features.

## Features

- **Fast PDF Loading** - Optimized for quick document opening
- **Merge PDFs** - Combine multiple PDF files into one
- **Rotate Pages** - Rotate pages 90° or 180° clockwise or counter-clockwise
- **Reorder Pages** - Special double-sided scan reordering utility
- **Minimal Interface** - Clean, distraction-free viewing experience

## Requirements

**Adobe Acrobat Reader must be installed** on your system. LightningPDF uses the Adobe PDF ActiveX control for rendering, which requires Adobe Acrobat Reader to be present.

Download Adobe Acrobat Reader: https://get.adobe.com/reader/

## Use Case

LightningPDF is ideal for:
- Reviewing large numbers of PDF documents quickly
- Basic PDF manipulation tasks (merge, rotate, reorder)
- Users who find full-featured PDF readers too slow or bloated
- Workflows requiring rapid document access

## Technical Details

- Built with C# and Windows Forms
- Uses Adobe Acrobat ActiveX control for PDF rendering
- Uses iTextSharp for PDF manipulation operations
- Lazy-loads the PDF viewer only when needed for optimal performance

## Copyright

Copyright © 2017-2024 Jacob Marks
