# DS Text Editor

Tool for editing DS ROM text files.

## How to Install

1. Install [.NET Desktop Runtime 11.0.0](https://dotnet.microsoft.com/en-us/download/dotnet/11.0)
1. Download [DsTextEditor.zip](https://github.com/bjyoung/DsTextEditor/releases) and unzip it

## Requirements

1. Text file must be uncompressed
1. Hex addresses pointing to each text must be in one group in the file and ordered sequentially
1. Stored text addresses are 8 digits long (Ex: 0x3C030000)

## How to Use

1. Run `DsTextEditor.exe`
1. Select a decompressed DS text file
1. Set `Pointer Offset Start` to the hex address where address pointing to the original text starts
1. Set `Pointer Offset End` to the hex address at the end of all of the address section
1. Set `Text Offset Start` to the hex address of the first character in the text you want to replace
1. Set `Text Offset End` to the hex address of the last character in the text you want to replace
1. Set `New Text` to what you want the new text to be
1. Click on the `Update` button
1. Select where you want to save the new file

## Links

- [Source code](https://github.com/bjyoung/DsTextEditor)

## License

DS Text Editor

Copyright (c) 2026 Brandon Young

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
