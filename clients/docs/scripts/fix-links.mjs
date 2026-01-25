import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

const MODULES_DIR = path.resolve(__dirname, '../modules');
const MAP_FILE = path.resolve(MODULES_DIR, 'rename-map.json');

// Load generated map
let renames = [];
if (fs.existsSync(MAP_FILE)) {
  renames = JSON.parse(fs.readFileSync(MAP_FILE, 'utf-8'));
}

// Add manually renamed items (that failed in the script)
renames.push(
  { oldName: '01-mvp-features', newName: 'mvp-features', type: 'dir' },
  { oldName: '02-smart-refinement', newName: 'smart-refinement', type: 'dir' },
  { oldName: '02-user-management', newName: 'user-management', type: 'dir' }
);

// Sort by oldName length descending to avoid partial prefix issues
renames.sort((a, b) => b.oldName.length - a.oldName.length);

// Helper to walk directory
function walkSync(dir, filelist = []) {
  const files = fs.readdirSync(dir);
  files.forEach(file => {
    const filepath = path.join(dir, file);
    if (fs.statSync(filepath).isDirectory()) {
      filelist = walkSync(filepath, filelist);
    } else {
      if (file.endsWith('.md')) {
        filelist.push(filepath);
      }
    }
  });
  return filelist;
}

const files = walkSync(MODULES_DIR);
let changedCount = 0;

files.forEach(file => {
  let content = fs.readFileSync(file, 'utf-8');
  let originalContent = content;

  renames.forEach(({ oldName, newName }) => {
    // Replace in links: (path/to/oldName) or (oldName)
    // We use a global replace. 
    // We strictly look for strings that might be part of a path in a link.
    // e.g. "01-foo.md" -> "foo.md"
    // e.g. "01-dir/" -> "dir/"
    
    // Simple string replacement might be dangerous if text contains "01-foo.md" as normal text, 
    // but in docs usually it's fine to update mentions of filenames too.
    
    // We replace occurrences that are likely paths.
    // 1. Literal match of oldName followed by / or ) or end of string
    // 2. Literal match of oldName if it's a file extension
    
    // Let's try a simpler approach: Global replace of oldName
    // But be careful about "01-foo.md" matching inside "101-foo.md" -> "1foo.md" (if we strip prefix)
    // But here oldName includes the prefix "01-".
    // "101-foo.md" does not contain "01-foo.md".
    
    // So global replacement of oldName should be mostly safe given our naming convention.
    
    // Special case: Directory names often appear as "01-dir/" or "01-dir)".
    
    const regex = new RegExp(escapeRegex(oldName), 'g');
    content = content.replace(regex, newName);
  });

  if (content !== originalContent) {
    console.log(`Updated links in: ${path.relative(MODULES_DIR, file)}`);
    fs.writeFileSync(file, content, 'utf-8');
    changedCount++;
  }
});

function escapeRegex(string) {
  return string.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
}

console.log(`Finished. Updated ${changedCount} files.`);
