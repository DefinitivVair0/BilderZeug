# BilderZeug
The project contains a C# program for handling PNG images, making them easy to share.

Note: *cursive* means that the feature is not yet implemented but planned.

It automates following workflow:
1. Anonymize images
1.1. Rename files
1.2. *Remove metadata*
2. *Sorting images of certain aspect ratios into own folders (e.g. 4:5 for Instagram)*
3. Create new folder, which can be uploaded later
4. Compress images to zip file
5. Create SHA256 checksum file

## Usage
1. Insert the Path of the folder which contains the images. (Can contain one layer of subdirectories)
2. Insert name of the new folder, which will be created in the root folder of 1.
3. Choose if the uncompressed images should be deleted.
4. Verify checksum to confirm correct hashing.
5. Share the folder with others.

## Requirements
Right now the program loads all images to RAM at once so its recommendet to use a machine with some memory headroom. (If easily doable this will be changed to a one-at-a-time approach to decrease memory load.)

## Notes
The program stil contains some bugs, which will be fixed soon.... hopefully. Also, at the moment this program will only work with PNG images but it is planned to support other image formats or in the future.