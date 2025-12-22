#!/bin/bash
# Fix git pull conflict on Linux server

echo "Fixing git pull conflict..."

# Stash local changes to .gitkeep
git stash push deploy/data/mssql/.gitkeep

# Pull latest changes
git pull

# The data files are already ignored, no need to restore .gitkeep changes
echo "Done! Data files in deploy/data/mssql/ are now ignored by git"


