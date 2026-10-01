import fs from 'node:fs';
import path from 'node:path';

// Configuration
const TARGET_DIR = path.resolve(process.argv[2] || '../modules');
const DRY_RUN = process.argv.includes('--dry-run');

console.log(`Scanning directory: ${TARGET_DIR}`);
console.log(`Mode: ${DRY_RUN ? 'DRY RUN' : 'EXECUTE'}`);

// Stats
let renamedCount = 0;
let skippedCount = 0;
let errorsCount = 0;
const renames = []; // Store { oldPath, newPath } for potential link fixing

// Helper to check if file should be renamed
function shouldRename(name) {
  // Pattern: Starts with 1 or more digits, followed by - or _, or .
  // Examples: 01-intro.md, 02_setup.md, 1.introduction.md
  // But strictly per user request: "Remove numeric prefixes"
  return /^\d+[-_.]/.test(name);
}

function getNewName(name) {
  // Remove leading digits and separators
  return name.replace(/^\d+[-_.]/, '');
}

// Recursive walker that processes children FIRST (post-order traversal)
// This ensures we rename files inside a directory before renaming the directory itself
function processDirectory(dir) {
  let items;
  try {
    items = fs.readdirSync(dir, { withFileTypes: true });
  } catch (err) {
    console.error(`Error reading directory ${dir}:`, err);
    errorsCount++;
    return;
  }

  // Separate files and directories
  const files = items.filter(i => i.isFile());
  const subdirs = items.filter(i => i.isDirectory());

  // 1. Recurse into subdirectories first
  for (const subdir of subdirs) {
    processDirectory(path.join(dir, subdir.name));
  }

  // 2. Rename files in current directory
  for (const file of files) {
    const oldName = file.name;
    if (shouldRename(oldName)) {
      const newName = getNewName(oldName);
      if (!newName) {
        console.warn(`Skipping ${oldName}: New name would be empty.`);
        skippedCount++;
        continue;
      }
      
      const oldPath = path.join(dir, oldName);
      const newPath = path.join(dir, newName);

      if (fs.existsSync(newPath)) {
        console.warn(`Skipping ${oldName} -> ${newName}: Target exists.`);
        skippedCount++;
        continue;
      }

      console.log(`[FILE] ${oldName} -> ${newName}`);
      if (!DRY_RUN) {
        try {
          fs.renameSync(oldPath, newPath);
          renames.push({ oldPath, newPath, oldName, newName, type: 'file' });
          renamedCount++;
        } catch (err) {
          console.error(`Failed to rename ${oldPath}:`, err);
          errorsCount++;
        }
      }
    }
  }

  // 3. Rename subdirectories in current directory (after their contents are processed)
  // Re-read items because subdirectories might have been renamed? 
  // Wait, no. We are iterating `subdirs` which are handles to the *current* names.
  // But we recurse using `subdir.name`. If we renamed inside, the *contents* changed, but the `subdir.name` itself hasn't changed yet.
  // So we are safe to rename `subdir.name` now.
  
  for (const subdir of subdirs) {
    const oldName = subdir.name;
    if (shouldRename(oldName)) {
      const newName = getNewName(oldName);
      if (!newName) {
        console.warn(`Skipping dir ${oldName}: New name would be empty.`);
        skippedCount++;
        continue;
      }

      const oldPath = path.join(dir, oldName);
      const newPath = path.join(dir, newName);

      if (fs.existsSync(newPath)) {
        console.warn(`Skipping dir ${oldName} -> ${newName}: Target exists.`);
        skippedCount++;
        continue;
      }

      console.log(`[DIR ] ${oldName} -> ${newName}`);
      if (!DRY_RUN) {
        try {
          fs.renameSync(oldPath, newPath);
          renames.push({ oldPath, newPath, oldName, newName, type: 'dir' });
          renamedCount++;
        } catch (err) {
          console.error(`Failed to rename ${oldPath}:`, err);
          errorsCount++;
        }
      }
    }
  }
}

// Start processing
try {
  processDirectory(TARGET_DIR);
} catch (err) {
  console.error("Fatal error:", err);
}

console.log('--- Summary ---');
console.log(`Renamed: ${renamedCount}`);
console.log(`Skipped: ${skippedCount}`);
console.log(`Errors:  ${errorsCount}`);

// Optional: Output a mapping file for link fixing
if (!DRY_RUN && renames.length > 0) {
  const mapFile = path.resolve(TARGET_DIR, 'rename-map.json');
  fs.writeFileSync(mapFile, JSON.stringify(renames, null, 2));
  console.log(`Rename map saved to ${mapFile}`);
}
