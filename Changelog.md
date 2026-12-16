# DS Text Editor Changelog

This document tracks notables changes to the DS Text Editor

---

## 1.1.1

### Changes

- Add fixed height to text preview box
- If an error occurs when calculating text preview, it defaults to being empty.
- Improve error handling and response during file update

---

## 1.1.0

### New

- Add text preview
  - To see what the targeted text looks like
  - Decodes bytes using ANSI (Windows-1252) format
- Allow drag-and-drop onto the file field
- Save As dialog populates with the selected file's name

### Changes

- Remove window resize option

---

## 1.0.0

### New

- Initial app release
  - Fill in fields to update an uncompressed DS text file and its address pointers
  - On update, a new file is created with the edits and the user can pick where to save it
  - Allows drag-and-drop onto any non-field area to fill in the file picker

---
